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

            Color32[] pixels = texture.GetPixels32();
            int totalPixels = pixels.Length;
            Color32 transparentKey = new Color32(0, 0, 0, 0);

            var octree = new Octree(maxPalette);

            // 1) Csak opak színek hozzáadása
            for (int i = 0; i < totalPixels; i++)
            {
                if (pixels[i].a >= 128) octree.AddColor(pixels[i]);
            }

            // 2) Paletta csökkentés és generálás
            octree.Reduce();
            var palette = octree.GeneratePalette();

            // 3) PixelColors inicializálás
            int paletteCount = palette.Count;
            Dictionary<Color32, List<Pixel>> pixelColors = new Dictionary<Color32, List<Pixel>>(paletteCount + 1);
            for (int i = 0; i < paletteCount; i++)
                pixelColors.Add(palette[i], new List<Pixel>());

            if (!pixelColors.ContainsKey(transparentKey))
                pixelColors.Add(transparentKey, new List<Pixel>());

            // 4) Gyors hozzárendelés
            int width = texture.width;
            for (int i = 0; i < totalPixels; i++)
            {
                Color32 c = pixels[i];
                Color32 finalColor;

                if (c.a < 128)
                {
                    finalColor = transparentKey;
                }
                else
                {
                    int closestIndex = 0;
                    int bestDist = int.MaxValue;
                    for (int j = 0; j < paletteCount; j++)
                    {
                        Color32 p = palette[j];
                        int dr = c.r - p.r;
                        int dg = c.g - p.g;
                        int db = c.b - p.b;
                        int dist = dr * dr + dg * dg + db * db;

                        if (dist < bestDist)
                        {
                            bestDist = dist;
                            closestIndex = j;
                        }
                    }

                    finalColor = palette[closestIndex];
                }

                pixels[i] = finalColor;
                pixelColors[finalColor].Add(new Pixel(i % width, i / width));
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

            // Stack-et használunk List helyett a gyorsabb (O(1)) eléréshez
            Stack<OctreeNode>[] reducibleNodes;
            OctreeNode root;

            public Octree(int maxPalette)
            {
                this.maxPalette = maxPalette;
                reducibleNodes = new Stack<OctreeNode>[9];
                for (int i = 0; i < 9; i++) reducibleNodes[i] = new Stack<OctreeNode>();
                root = new OctreeNode(0, this);
            }

            public void AddColor(Color32 color) => root.AddColor(color, 0, this);

            public void AddReducible(OctreeNode node, int level) => reducibleNodes[level].Push(node);

            public void IncrementLeafCount() => leafCount++;
            public void DecrementLeafCount() => leafCount--;

            public void Reduce()
            {
                for (int level = 8; level >= 0; level--)
                {
                    while (reducibleNodes[level].Count > 0)
                    {
                        if (leafCount <= maxPalette) return;
                        var node = reducibleNodes[level].Pop();
                        if (!node.IsLeaf) node.Reduce();
                    }
                }
            }

            public List<Color32> GeneratePalette()
            {
                var palette = new List<Color32>();
                root.FillPalette(palette);
                return palette;
            }
        }

        class OctreeNode
        {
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
                if (level == 8)
                {
                    IsLeaf = true;
                    tree.IncrementLeafCount();
                }
                else
                {
                    tree.AddReducible(this, level);
                }
            }

            public void AddColor(Color32 color, int currentLevel, Octree tree)
            {
                if (IsLeaf)
                {
                    PixelCount++;
                    RedSum += color.r;
                    GreenSum += color.g;
                    BlueSum += color.b;
                    return;
                }

                int shift = 7 - currentLevel;
                int index = (((color.r >> shift) & 1) << 2) |
                            (((color.g >> shift) & 1) << 1) |
                            ((color.b >> shift) & 1);

                if (children == null) children = new OctreeNode[8];
                if (children[index] == null) children[index] = new OctreeNode(currentLevel + 1, tree);

                children[index].AddColor(color, currentLevel + 1, tree);
            }

            public void Reduce()
            {
                if (children == null) return;

                for (int i = 0; i < 8; i++)
                {
                    if (children[i] != null)
                    {
                        RedSum += children[i].RedSum;
                        GreenSum += children[i].GreenSum;
                        BlueSum += children[i].BlueSum;
                        PixelCount += children[i].PixelCount;
                        if (children[i].IsLeaf) tree.DecrementLeafCount();
                        children[i] = null;
                    }
                }

                IsLeaf = true;
                tree.IncrementLeafCount();
            }

            public void FillPalette(List<Color32> palette)
            {
                if (IsLeaf)
                {
                    if (PixelCount > 0)
                    {
                        palette.Add(new Color32(
                            (byte)(RedSum / PixelCount),
                            (byte)(GreenSum / PixelCount),
                            (byte)(BlueSum / PixelCount), 255));
                    }

                    return;
                }

                if (children == null) return;
                for (int i = 0; i < 8; i++)
                    children[i]?.FillPalette(palette);
            }
        }

        #endregion
    }
}