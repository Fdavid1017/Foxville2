using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixelColoring.Quantizatizers
{
    public class OctreeQuantizer : Quantizer
    {
        public override Dictionary<Color32, List<Pixel>> Quantize(Texture2D texture, int maxPalette)
        {
            if (texture is null) throw new ArgumentNullException(nameof(texture));
            if (maxPalette < 1) throw new ArgumentOutOfRangeException(nameof(maxPalette));

            var pixels = texture.GetPixels32();
            if (pixels == null || pixels.Length == 0) throw new ArgumentNullException(nameof(texture));

            Color32 transparentKey = new Color32(0, 0, 0, 0);
            var octree = new Octree(maxPalette);

            // 1) Színek hozzáadása az Octree-hoz (csak ha nem transzparens)
            foreach (var c in pixels)
            {
                if (c.a >= 128)
                    octree.AddColor(c);
            }

            // 2) Paletta csökkentés
            octree.Reduce();

            // 3) Paletta generálás
            var palette = octree.GeneratePalette();

            // 4) PixelColors lista inicializálása
            Dictionary<Color32, List<Pixel>> pixelColors = new Dictionary<Color32, List<Pixel>>();
            for (int i = 0; i < palette.Count; i++)
                pixelColors.Add(palette[i], new List<Pixel>());

            // Transzparens kulcs hozzáadása a szótárhoz
            if (!pixelColors.ContainsKey(transparentKey))
                pixelColors.Add(transparentKey, new List<Pixel>());

            // 5) Minden pixel hozzárendelése a legközelebbi paletta-színhez vagy transzparenciához
            int width = texture.width;
            int height = texture.height;
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int index = y * width + x;
                    Color32 c = pixels[index];
                    Color32 finalColor;

                    if (c.a < 128)
                    {
                        finalColor = transparentKey;
                    }
                    else
                    {
                        int closestIndex = 0;
                        int bestDist = int.MaxValue;

                        for (int i = 0; i < palette.Count; i++)
                        {
                            var p = palette[i];
                            int dr = c.r - p.r;
                            int dg = c.g - p.g;
                            int db = c.b - p.b;
                            int dist = dr * dr + dg * dg + db * db;

                            if (dist < bestDist)
                            {
                                bestDist = dist;
                                closestIndex = i;
                            }
                        }

                        finalColor = palette[closestIndex];
                    }

                    // Textúra frissítése a paletta színére
                    pixels[index] = finalColor;
                    // Hozzárendelés a PixelColors-hoz
                    pixelColors[finalColor].Add(new Pixel(x, y));
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply();

            return pixelColors;
        }

        #region Octree Classes

        class Octree
        {
            int leafCount;
            int maxPalette;
            List<OctreeNode>[] reducibleNodes; // levelek szintenként
            OctreeNode root;

            public Octree(int maxPalette)
            {
                this.maxPalette = maxPalette;

                reducibleNodes = new List<OctreeNode>[9];
                for (var i = 0; i < reducibleNodes.Length; i++)
                    reducibleNodes[i] = new List<OctreeNode>();

                leafCount = 0;

                root = new OctreeNode(0, this);
            }


            public void AddColor(Color32 color)
            {
                root.AddColor(color, 0, this);
            }

            public void AddReducible(OctreeNode node, int level)
            {
                if (level < 0 || level >= reducibleNodes.Length) return;
                reducibleNodes[level].Add(node);
            }

            public void IncrementLeafCount()
            {
                leafCount++;
            }

            public void DecrementLeafCount()
            {
                leafCount--;
            }

            public void Reduce()
            {
                for (var level = reducibleNodes.Length - 1; level >= 0; level--)
                    while (reducibleNodes[level].Count > 0)
                    {
                        var node = reducibleNodes[level][0];
                        node.Reduce();
                        reducibleNodes[level].RemoveAt(0);

                        if (leafCount <= maxPalette) return;
                    }
            }

            public List<Color32> GeneratePalette()
            {
                var palette = new List<Color32>();
                root.FillPalette(palette);
                return palette;
            }

            public Color32 GetNearestColor(Color32 c, List<Color32> palette)
            {
                var bestDist = int.MaxValue;
                var best = palette[0];
                foreach (var p in palette)
                {
                    var dr = c.r - p.r;
                    var dg = c.g - p.g;
                    var db = c.b - p.b;
                    var dist = dr * dr + dg * dg + db * db;
                    if (dist < bestDist)
                    {
                        bestDist = dist;
                        best = p;
                    }
                }

                return best;
            }
        }

        class OctreeNode
        {
            const int MAX_CHILDREN = 8;
            OctreeNode[] children;
            public bool IsLeaf;
            int level;
            public int PixelCount;
            public long RedSum, GreenSum, BlueSum;
            Octree tree;

            public OctreeNode(int level, Octree tree)
            {
                this.level = level;
                this.tree = tree;
                children = new OctreeNode[MAX_CHILDREN];
                IsLeaf = level == 8;
                if (IsLeaf) tree.IncrementLeafCount();
                else tree.AddReducible(this, level);
            }

            public void AddColor(Color32 color, int currentLevel, Octree tree)
            {
                if (IsLeaf)
                {
                    PixelCount++;
                    RedSum += color.r;
                    GreenSum += color.g;
                    BlueSum += color.b;
                }
                else
                {
                    var index = GetChildIndex(color, currentLevel);
                    if (children[index] == null)
                        children[index] = new OctreeNode(currentLevel + 1, tree);

                    children[index].AddColor(color, currentLevel + 1, tree);
                }
            }

            int GetChildIndex(Color32 c, int level)
            {
                var shift = 7 - level;
                var r = (c.r >> shift) & 1;
                var g = (c.g >> shift) & 1;
                var b = (c.b >> shift) & 1;
                return (r << 2) | (g << 1) | b;
            }

            public void Reduce()
            {
                long rSum = 0, gSum = 0, bSum = 0;
                var count = 0;

                for (var i = 0; i < MAX_CHILDREN; i++)
                    if (children[i] != null)
                    {
                        rSum += children[i].RedSum;
                        gSum += children[i].GreenSum;
                        bSum += children[i].BlueSum;
                        count += children[i].PixelCount;

                        if (children[i].IsLeaf) tree.DecrementLeafCount();
                        children[i] = null;
                    }

                IsLeaf = true;
                RedSum = rSum;
                GreenSum = gSum;
                BlueSum = bSum;
                PixelCount = count;
                tree.IncrementLeafCount();
            }

            public void FillPalette(List<Color32> palette)
            {
                if (IsLeaf)
                {
                    if (PixelCount == 0) return;
                    var r = (byte)(RedSum / PixelCount);
                    var g = (byte)(GreenSum / PixelCount);
                    var b = (byte)(BlueSum / PixelCount);
                    palette.Add(new Color32(r, g, b, 255));
                }
                else
                {
                    for (var i = 0; i < MAX_CHILDREN; i++)
                        if (children[i] != null)
                            children[i].FillPalette(palette);
                }
            }
        }

        #endregion
    }
}