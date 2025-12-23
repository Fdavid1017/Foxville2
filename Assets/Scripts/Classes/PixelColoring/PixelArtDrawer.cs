using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixelColoring
{
    /// <summary>
    ///     Pixel art képek feldolgozásáért, rácsozásáért és számozásáért felelős osztály.
    /// </summary>
    public class PixelArtDrawer
    {
        /// <summary>
        ///     3x5-ös bitmap font készlet a számok kirajzolásához (0-9).
        /// </summary>
        static readonly byte[][] DigitFont = new byte[][]
        {
            new byte[] { 1, 1, 1, 1, 0, 1, 1, 0, 1, 1, 0, 1, 1, 1, 1 }, // 0
            new byte[] { 0, 1, 0, 1, 1, 0, 0, 1, 0, 0, 1, 0, 1, 1, 1 }, // 1
            new byte[] { 1, 1, 1, 0, 0, 1, 1, 1, 1, 1, 0, 0, 1, 1, 1 }, // 2
            new byte[] { 1, 1, 1, 0, 0, 1, 0, 1, 1, 0, 0, 1, 1, 1, 1 }, // 3
            new byte[] { 1, 0, 1, 1, 0, 1, 1, 1, 1, 0, 0, 1, 0, 0, 1 }, // 4
            new byte[] { 1, 1, 1, 1, 0, 0, 1, 1, 1, 0, 0, 1, 1, 1, 1 }, // 5
            new byte[] { 1, 1, 1, 1, 0, 0, 1, 1, 1, 1, 0, 1, 1, 1, 1 }, // 6
            new byte[] { 1, 1, 1, 0, 0, 1, 0, 1, 0, 1, 0, 0, 1, 0, 0 }, // 7
            new byte[] { 1, 1, 1, 1, 0, 1, 1, 1, 1, 1, 0, 1, 1, 1, 1 }, // 8
            new byte[] { 1, 1, 1, 1, 0, 1, 1, 1, 1, 0, 0, 1, 1, 1, 1 } // 9
        };

        /// <summary>
        ///     Egy pixel blokk mérete világkoordinátákban/pixelben.
        /// </summary>
        public int cellSize;

        float lumMin, lumRange, maxGrayGlobal, minGrayGlobal;

        /// <summary>
        ///     A forrás textúra, amin a műveletek futnak.
        /// </summary>
        public Texture2D pixelatedImage;

        /// <summary>
        ///     Intelligens rácshálót rajzol, amely csak a kitöltött és üres területek határán jelenik meg.
        /// </summary>
        /// <param name="gridLineWidth">A rácsvonal vastagsága.</param>
        /// <param name="borderColor">A rács színe.</param>
        /// <param name="filled">A már kiszínezett blokkok listája.</param>
        /// <param name="gridTexture">Opcionális célextúra a rácsnak.</param>
        /// <returns>A ráccsal ellátott textúra.</returns>
        public Texture2D DrawSmartGrid(float gridLineWidth, Color32 borderColor, List<Vector2Int> filled,
            Texture2D gridTexture = null)
        {
            int texWidth = pixelatedImage.width;
            int texHeight = pixelatedImage.height;
            HashSet<Vector2Int> filledSet = new HashSet<Vector2Int>(filled);
            Color32[] imgPixels = pixelatedImage.GetPixels32();

            Texture2D gridTex = gridTexture ?? new Texture2D(texWidth, texHeight, TextureFormat.RGBA32, false)
                { filterMode = FilterMode.Point };
            Color32[] gridPixels = new Color32[texWidth * texHeight];
            Color32 transparent = new Color32(0, 0, 0, 0);

            for (int y = 0; y < texHeight; y++)
            {
                int cy = y / cellSize, rowOffset = y * texWidth;
                bool horiz = y % cellSize < gridLineWidth;

                for (int x = 0; x < texWidth; x++)
                {
                    int cx = x / cellSize;
                    bool vert = x % cellSize < gridLineWidth;
                    bool draw = false;

                    if (horiz && y > 0)
                    {
                        if (!(imgPixels[rowOffset + x].a < 128 && imgPixels[rowOffset - texWidth + x].a < 128))
                            if (!(filledSet.Contains(new Vector2Int(cx, cy)) &&
                                  filledSet.Contains(new Vector2Int(cx, cy - 1))))
                                draw = true;
                    }

                    if (!draw && vert && x > 0)
                    {
                        if (!(imgPixels[rowOffset + x].a < 128 && imgPixels[rowOffset + x - 1].a < 128))
                            if (!(filledSet.Contains(new Vector2Int(cx, cy)) &&
                                  filledSet.Contains(new Vector2Int(cx - 1, cy))))
                                draw = true;
                    }

                    if (!draw && horiz && vert && x > 0 && y > 0)
                    {
                        if (!(imgPixels[rowOffset + x].a < 128 && imgPixels[rowOffset - texWidth + x].a < 128 &&
                              imgPixels[rowOffset + x - 1].a < 128 && imgPixels[rowOffset - texWidth + x - 1].a < 128))
                        {
                            if (!(filledSet.Contains(new Vector2Int(cx, cy)) &&
                                  filledSet.Contains(new Vector2Int(cx - 1, cy)) &&
                                  filledSet.Contains(new Vector2Int(cx, cy - 1)) &&
                                  filledSet.Contains(new Vector2Int(cx - 1, cy - 1))))
                                draw = true;
                        }
                    }

                    if (!draw && (x == 0 || y == 0 || x == texWidth - 1 || y == texHeight - 1))
                        if (imgPixels[rowOffset + x].a >= 128)
                            draw = true;

                    gridPixels[rowOffset + x] = draw ? borderColor : transparent;
                }
            }

            gridTex.SetPixels32(gridPixels);
            gridTex.Apply(false);
            return gridTex;
        }

        /// <summary>
        ///     Szürkeárnyalatossá konvertálja a képet a relatív luminancia tartomány alapján.
        /// </summary>
        public void ToGrayscale(float minGray, float maxGray)
        {
            if (pixelatedImage == null) return;
            Color32[] pixels = pixelatedImage.GetPixels32();
            lumMin = 1f;
            float lumMax = 0f;
            bool hasOpaque = false;

            for (int i = 0; i < pixels.Length; i++)
            {
                if (pixels[i].a < 128) continue;
                float lum = (pixels[i].r * 0.299f + pixels[i].g * 0.587f + pixels[i].b * 0.114f) / 255f;
                if (lum < lumMin) lumMin = lum;
                if (lum > lumMax) lumMax = lum;
                hasOpaque = true;
            }

            if (!hasOpaque) return;
            lumRange = Mathf.Max(lumMax - lumMin, 0.0001f);
            minGrayGlobal = minGray;
            maxGrayGlobal = maxGray;

            for (int i = 0; i < pixels.Length; i++)
            {
                if (pixels[i].a < 128) continue;
                byte g = (byte)(Mathf.Clamp01(minGray +
                                              ((pixels[i].r * 0.299f + pixels[i].g * 0.587f + pixels[i].b * 0.114f) /
                                                  255f - lumMin) / lumRange * (maxGray - minGray)) * 255);
                pixels[i] = new Color32(g, g, g, pixels[i].a);
            }

            pixelatedImage.SetPixels32(pixels);
            pixelatedImage.Apply();
        }

        /// <summary>
        ///     Kiszámítja egy adott szín szürkeárnyalatos megfelelőjét a globális tartomány alapján.
        /// </summary>
        Color ToGrayscaleColor(Color color)
        {
            float lum = color.r * 0.299f + color.g * 0.587f + color.b * 0.114f;
            float gray = minGrayGlobal + (lum - lumMin) / lumRange * (maxGrayGlobal - minGrayGlobal);
            return new Color(gray, gray, gray, color.a);
        }

        /// <summary>
        ///     Felnagyítja a pixel artot az új cellaméretnek megfelelően, éles szélek megtartásával.
        /// </summary>
        public void UpscalePixelArt(int newCellSize)
        {
            int oldCell = cellSize;
            int blocksX = pixelatedImage.width / oldCell, blocksY = pixelatedImage.height / oldCell;
            Color32[] oldPixels = pixelatedImage.GetPixels32();
            int oldW = pixelatedImage.width;

            cellSize = newCellSize;
            Texture2D result = new Texture2D(blocksX * newCellSize, blocksY * newCellSize, TextureFormat.RGBA32, false)
                { filterMode = FilterMode.Point };
            Color32[] newPixels = new Color32[result.width * result.height];

            for (int y = 0; y < blocksY; y++)
            for (int x = 0; x < blocksX; x++)
            {
                Color32 c = oldPixels[y * oldCell * oldW + x * oldCell];
                for (int dy = 0; dy < newCellSize; dy++)
                for (int dx = 0; dx < newCellSize; dx++)
                    newPixels[(y * newCellSize + dy) * result.width + x * newCellSize + dx] = c;
            }

            result.SetPixels32(newPixels);
            result.Apply();
            pixelatedImage = result;
        }

        /// <summary>
        ///     Felrajzolja a paletta azonosító számokat minden egyes blokkra.
        /// </summary>
        public void DrawPaletteNumbers(Dictionary<Color32, List<Pixel>> palette, Color32 numberColor, bool apply = true)
        {
            var pixels = pixelatedImage.GetPixels32();
            int texW = pixelatedImage.width, texH = pixelatedImage.height;
            int currentNumber = 1;

            foreach (var pair in palette)
            {
                if (pair.Key.a < 128) continue;
                DrawNumberOnBlocksInternal(pixels, texW, texH, pair.Value, currentNumber++, numberColor);
            }

            pixelatedImage.SetPixels32(pixels);
            if (apply) pixelatedImage.Apply();
        }

        /// <summary>
        /// Számok kirajzolása egy adott pixel listára, kihagyva a már színezett blokkokat.
        /// </summary>
        void DrawNumberOnBlocksInternal(Color32[] pixels, int texW, int texH, List<Pixel> blocks, int number,
            Color32 color)
        {
            int tens = number / 10, ones = number % 10;
            bool twoDigits = number >= 10;
            int totalW = twoDigits ? 7 : 3, startOffsetW = totalW >> 1, startOffsetH = 2;
            int halfCell = cellSize >> 1;

            foreach (var block in blocks)
            {
                if (block.Colored) continue;

                int startX = block.Position.x * cellSize + halfCell - startOffsetW;
                int startY = block.Position.y * cellSize + halfCell - startOffsetH;

                if (twoDigits)
                {
                    DrawDigitFast(pixels, texW, texH, startX, startY, tens, color);
                    startX += 4;
                }

                DrawDigitFast(pixels, texW, texH, startX, startY, ones, color);
            }
        }

        /// <summary>
        ///     Egyetlen számjegy kirajzolása közvetlenül a pixelbufferbe.
        /// </summary>
        void DrawDigitFast(Color32[] pixels, int texW, int texH, int startX, int startY, int digit, Color32 color)
        {
            byte[] bitmap = DigitFont[digit];
            for (int y = 0; y < 5; y++)
            {
                int py = startY + y;
                if (py < 0 || py >= texH) continue;
                int rowOffset = py * texW, srcRow = (4 - y) * 3;
                for (int x = 0; x < 3; x++)
                {
                    int px = startX + x;
                    if (px >= 0 && px < texW && bitmap[srcRow + x] == 1) pixels[rowOffset + px] = color;
                }
            }
        }

        /// <summary>
        ///     Blokkok csoportos színezése a textúrán belül, opcionális margóval.
        /// </summary>
        public void SetPixelsColor(List<Vector2Int> pixels, Color32 color, int offset = 0, bool apply = true)
        {
            Color32[] buffer = pixelatedImage.GetPixels32();
            int texW = pixelatedImage.width;
            int shrink = offset == 0 ? 0 : offset * 2 + 1;
            int startOff = offset == 0 ? 0 : offset + 1;

            foreach (var pos in pixels)
            {
                int startX = pos.x * cellSize + startOff, startY = pos.y * cellSize + startOff;
                for (int y = 0; y < cellSize - shrink; y++)
                {
                    int row = (startY + y) * texW;
                    for (int x = 0; x < cellSize - shrink; x++) buffer[row + startX + x] = color;
                }
            }

            pixelatedImage.SetPixels32(buffer);
            if (apply) pixelatedImage.Apply();
        }

        /// <summary>
        /// Visszaállítja a megadott blokkokat az eredeti szürkeárnyalatukra és újrarajzolja a számot.
        /// </summary>
        public void RestoreGrayscalePixels(List<Pixel> pixels, Color32 originalColor, byte number, Color32 numberColor)
        {
            List<Vector2Int> emptyPositions = new List<Vector2Int>();
            foreach (var p in pixels)
                if (!p.Colored)
                    emptyPositions.Add(p.Position);

            // Szürkeárnyalat visszaállítása
            SetPixelsColor(emptyPositions, ToGrayscaleColor(originalColor), 0, false);

            var buffer = pixelatedImage.GetPixels32();
            DrawNumberOnBlocksInternal(buffer, pixelatedImage.width, pixelatedImage.height, pixels, number,
                numberColor);

            pixelatedImage.SetPixels32(buffer);
            pixelatedImage.Apply();
        }

        /// <summary>
        ///     Egyetlen blokk színének beállítása.
        /// </summary>
        public void SetPixelColor(Vector2Int position, Color32 color, bool apply = true)
        {
            SetPixelsColor(new List<Vector2Int> { position }, color, 0, apply);
        }

        /// <summary>
        ///     Képernyő/Pixel pozíció leképezése blokk koordinátára.
        /// </summary>
        public Vector2Int MapPixelPositionToBlock(Vector2Int position) =>
            new Vector2Int(position.x / cellSize, position.y / cellSize);

        /// <summary>
        ///     Pixel objektumok listája alapján színezi ki a blokkokat.
        /// </summary>
        public void SetPixelsColor(List<Pixel> pixels, Color32 color, int offset = 0, bool apply = true)
        {
            Color32[] buffer = pixelatedImage.GetPixels32();
            int texW = pixelatedImage.width;
            int shrink = offset == 0 ? 0 : offset * 2 + 1;
            int startOff = offset == 0 ? 0 : offset + 1;

            foreach (var p in pixels)
            {
                if (!p.Colored) continue; // Csak ha tényleg ki van színezve

                int startX = p.Position.x * cellSize + startOff;
                int startY = p.Position.y * cellSize + startOff;
                for (int y = 0; y < cellSize - shrink; y++)
                {
                    int row = (startY + y) * texW;
                    for (int x = 0; x < cellSize - shrink; x++)
                        buffer[row + startX + x] = color;
                }
            }

            pixelatedImage.SetPixels32(buffer);
            if (apply) pixelatedImage.Apply();
        }
    }
}