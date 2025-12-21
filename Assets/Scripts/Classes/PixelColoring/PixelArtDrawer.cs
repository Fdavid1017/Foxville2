using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PixelColoring
{
    public class PixelArtDrawer
    {
        /// <summary>
        ///     Digit fonts used to the block drawing
        /// </summary>
        static readonly byte[][] DigitFont = new byte[][]
        {
            // 0
            new byte[]
            {
                1, 1, 1,
                1, 0, 1,
                1, 0, 1,
                1, 0, 1,
                1, 1, 1
            },
            // 1
            new byte[]
            {
                0, 1, 0,
                1, 1, 0,
                0, 1, 0,
                0, 1, 0,
                1, 1, 1
            },
            // 2
            new byte[]
            {
                1, 1, 1,
                0, 0, 1,
                1, 1, 1,
                1, 0, 0,
                1, 1, 1
            },
            // 3
            new byte[]
            {
                1, 1, 1,
                0, 0, 1,
                0, 1, 1,
                0, 0, 1,
                1, 1, 1
            },
            // 4
            new byte[]
            {
                1, 0, 1,
                1, 0, 1,
                1, 1, 1,
                0, 0, 1,
                0, 0, 1
            },
            // 5
            new byte[]
            {
                1, 1, 1,
                1, 0, 0,
                1, 1, 1,
                0, 0, 1,
                1, 1, 1
            },
            // 6
            new byte[]
            {
                1, 1, 1,
                1, 0, 0,
                1, 1, 1,
                1, 0, 1,
                1, 1, 1
            },
            // 7
            new byte[]
            {
                1, 1, 1,
                0, 0, 1,
                0, 1, 0,
                1, 0, 0,
                1, 0, 0
            },
            // 8
            new byte[]
            {
                1, 1, 1,
                1, 0, 1,
                1, 1, 1,
                1, 0, 1,
                1, 1, 1
            },
            // 9
            new byte[]
            {
                1, 1, 1,
                1, 0, 1,
                1, 1, 1,
                0, 0, 1,
                1, 1, 1
            }
        };

        public int cellSize;

        float lumMin;
        float lumRange;
        float maxGrayGlobal;
        float minGrayGlobal;
        public Texture2D pixelatedImage;

        public Texture2D DrawSmartGrid(
            float gridLineWidth,
            Color32 borderColor,
            List<Vector2Int> filled,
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
                int cy = y / cellSize;
                int rowOffset = y * texWidth;
                bool horiz = (y % cellSize) < gridLineWidth;
                bool isTopBorder = y < gridLineWidth;

                for (int x = 0; x < texWidth; x++)
                {
                    int cx = x / cellSize;
                    bool vert = (x % cellSize) < gridLineWidth;
                    bool isLeftBorder = x < gridLineWidth;
                    bool draw = false;

                    // 1. Vízszintes és függőleges vonalak ellenőrzése
                    if (horiz && y > 0)
                    {
                        if (!(imgPixels[rowOffset + x].a < 128 && imgPixels[rowOffset - texWidth + x].a < 128))
                        {
                            if (!(filledSet.Contains(new Vector2Int(cx, cy)) &&
                                  filledSet.Contains(new Vector2Int(cx, cy - 1))))
                                draw = true;
                        }
                    }

                    if (!draw && vert && x > 0)
                    {
                        if (!(imgPixels[rowOffset + x].a < 128 && imgPixels[rowOffset + x - 1].a < 128))
                        {
                            if (!(filledSet.Contains(new Vector2Int(cx, cy)) &&
                                  filledSet.Contains(new Vector2Int(cx - 1, cy))))
                                draw = true;
                        }
                    }

                    // 2. Sarok-pixel javítás (L-alakú és T-alakú metszéspontok betöltése)
                    if (!draw && horiz && vert && x > 0 && y > 0)
                    {
                        // A sarok körüli 4 blokk állapota (Filled: true/false)
                        bool tl = filledSet.Contains(new Vector2Int(cx - 1, cy - 1));
                        bool tr = filledSet.Contains(new Vector2Int(cx, cy - 1));
                        bool bl = filledSet.Contains(new Vector2Int(cx - 1, cy));
                        bool br = filledSet.Contains(new Vector2Int(cx, cy));

                        // A sarok körüli 4 pixel transzparenciája
                        bool tlT = imgPixels[rowOffset - texWidth + x - 1].a < 128;
                        bool trT = imgPixels[rowOffset - texWidth + x].a < 128;
                        bool blT = imgPixels[rowOffset + x - 1].a < 128;
                        bool brT = imgPixels[rowOffset + x].a < 128;

                        // Ha nem mind a négy transzparens
                        if (!(tlT && trT && blT && brT))
                        {
                            // Ha nem mind a négy színezett, akkor a metszéspont a rács része
                            if (!(tl && tr && bl && br)) draw = true;
                        }
                    }

                    // 3. Szélek
                    if (!draw && (x == 0 || y == 0 || x == texWidth - 1 || y == texHeight - 1))
                    {
                        if (imgPixels[rowOffset + x].a >= 128) draw = true;
                    }

                    gridPixels[rowOffset + x] = draw ? borderColor : transparent;
                }
            }

            gridTex.SetPixels32(gridPixels);
            gridTex.Apply(false, false);
            return gridTex;
        }

        /// <summary>
        ///     Dinamikus fekete-fehér előnézet: a kép világos-sötét arányát a min/max luminancia alapján skálázza.
        /// </summary>
        /// <param name="minGray">A legalacsonyabb szürke érték (0-1)</param>
        /// <param name="maxGray">A legmagasabb szürke érték (0-1)</param>
        public void ToGrayscale(float minGray, float maxGray)
        {
            if (pixelatedImage is null) throw new ArgumentNullException(nameof(pixelatedImage));

            pixelatedImage.filterMode = FilterMode.Point;
            Color32[] pixels = pixelatedImage.GetPixels32();

            lumMin = float.MaxValue;
            float lumMax = float.MinValue;
            bool hasOpaque = false;

            // 1) Luminancia tartomány meghatározása (csak opak pixeleken)
            for (int i = 0; i < pixels.Length; i++)
            {
                if (pixels[i].a < 128) continue;

                hasOpaque = true;
                // Átváltás 0-1 tartományra a bájtokból
                float lum = (pixels[i].r * 0.299f + pixels[i].g * 0.587f + pixels[i].b * 0.114f) / 255f;
                if (lum < lumMin) lumMin = lum;
                if (lum > lumMax) lumMax = lum;
            }

            if (!hasOpaque) return;

            lumRange = lumMax - lumMin;
            if (lumRange < 0.0001f) lumRange = 1f;

            minGrayGlobal = minGray;
            maxGrayGlobal = maxGray;

            // 2) Konverzió a különálló metódus használatával
            for (int i = 0; i < pixels.Length; i++)
            {
                if (pixels[i].a >= 128)
                {
                    // Visszaalakítjuk Color-ra a metódus kedvéért, de az alfát megőrizzük
                    Color originalColor = pixels[i];
                    Color grayColor = ToGrayscaleColor(originalColor);

                    // Visszaírjuk a Color32 tömbbe (alfa megtartásával)
                    byte g = (byte)(Mathf.Clamp01(grayColor.r) * 255);
                    pixels[i] = new Color32(g, g, g, pixels[i].a);
                }
            }

            pixelatedImage.SetPixels32(pixels);
            pixelatedImage.Apply();
        }

        Color ToGrayscaleColor(Color color)
        {
            float lum = color.r * 0.299f + color.g * 0.587f + color.b * 0.114f;
            float normalized = (lum - lumMin) / lumRange;
            var gray = minGrayGlobal + normalized * (maxGrayGlobal - minGrayGlobal);
            return new Color(gray, gray, gray, 1f);
        }

        public void UpscalePixelArt(int newCellSize)
        {
            if (pixelatedImage is null) throw new ArgumentNullException(nameof(pixelatedImage));


            int oldCell = cellSize;
            cellSize = newCellSize;

            int blocksX = pixelatedImage.width / oldCell;
            int blocksY = pixelatedImage.height / oldCell;

            Texture2D result = new Texture2D(
                blocksX * newCellSize,
                blocksY * newCellSize,
                TextureFormat.RGBA32,
                false
            )
            {
                filterMode = FilterMode.Point
            };

            Color[] blockBuffer = new Color[newCellSize * newCellSize];

            for (int y = 0; y < blocksY; y++)
            {
                for (int x = 0; x < blocksX; x++)
                {
                    Color c = pixelatedImage.GetPixel(x * oldCell, y * oldCell);

                    for (int i = 0; i < blockBuffer.Length; i++)
                        blockBuffer[i] = c;

                    result.SetPixels(
                        x * newCellSize,
                        y * newCellSize,
                        newCellSize,
                        newCellSize,
                        blockBuffer
                    );
                }
            }

            result.Apply();
            pixelatedImage = result;
            pixelatedImage.Apply();
        }

        /// <summary>
        ///     Renders numeric identifiers (1..palette.Count) onto each pixel block defined in the palette.
        ///     Each PixelColors entry receives its own index-based number, drawn at the center of every
        ///     block position listed in <see cref="PixelColors.Pixels" />.
        /// </summary>
        /// <param name="palette">
        ///     List of PixelColors entries, where each entry represents a set of block coordinates
        ///     and an associated color palette item. Every entry is assigned a number starting from 1.
        /// </param>
        /// <param name="numberColor">
        ///     The color used to render the digits onto the texture.
        /// </param>
        /// <param name="apply">
        ///     Apply the modifications to the texture.
        /// </param>
        public void DrawPaletteNumbers(Dictionary<Color32, List<Pixel>> palette, Color32 numberColor, bool apply = true)
        {
            var pixels = pixelatedImage.GetPixels32();
            int texW = pixelatedImage.width;
            int texH = pixelatedImage.height;

            Color32[] keys = palette.Keys.ToArray();
            int currentNumber = 1;
            for (int i = 0; i < keys.Length; i++)
            {
                // Ha a kulcs teljesen transzparens, átugorjuk a számozást
                if (keys[i].a < 128) continue;

                int value = i + 1;
                var blockPositions = new List<Vector2Int>();
                foreach (var p in palette[keys[i]]) blockPositions.Add(p.Position);

                DrawNumberOnBlocks(pixels, texW, texH, blockPositions, currentNumber, numberColor);
                currentNumber++;
            }

            pixelatedImage.SetPixels32(pixels);

            if (apply)
                pixelatedImage.Apply();
        }

        /// <summary>
        ///     Draws a numeric value onto a list of pixel blocks. Each block in the list
        ///     receives the number centered within its area. Supports two-digit numbers
        ///     by splitting tens and ones and spacing them appropriately.
        /// </summary>
        /// <param name="pixels">
        ///     The target texture pixel buffer obtained from <c>Texture2D.GetPixels32()</c>.
        /// </param>
        /// <param name="texW">Width of the target texture in pixels.</param>
        /// <param name="texH">Height of the target texture in pixels.</param>
        /// <param name="blocks">List of block positions (Vector2Int) where the number will be drawn.</param>
        /// <param name="number">The numeric value to render on the blocks.</param>
        /// <param name="numberColor">The color used for the number's pixels.</param>
        void DrawNumberOnBlocks(
            Color32[] pixels, int texW, int texH,
            List<Vector2Int> blocks, int number,
            Color32 numberColor)
        {
            const int digitW = 3;
            const int digitH = 5;

            int tens = number >= 10 ? number / 10 : -1;
            int ones = number % 10;

            int halfCell = cellSize >> 1;
            int halfDigitH = digitH >> 1;

            bool twoDigits = tens >= 0;
            int totalW = twoDigits ? digitW * 2 + 1 : digitW;
            int halfTotalW = totalW >> 1;

            foreach (var block in blocks)
            {
                int baseX = block.x * cellSize;
                int baseY = block.y * cellSize;

                int centerX = baseX + halfCell;
                int centerY = baseY + halfCell;

                int startX = centerX - halfTotalW;
                int startY = centerY - halfDigitH;

                int xPos = startX;

                if (twoDigits)
                {
                    DrawDigit(pixels, texW, texH, xPos, startY, tens, numberColor);
                    xPos += digitW + 1;
                }

                DrawDigit(pixels, texW, texH, xPos, startY, ones, numberColor);
            }
        }

        /// <summary>
        ///     Draws a single 3×5 bitmap digit onto the texture pixel buffer at the given position.
        ///     The digit is rendered using a pre-defined bitmap stored in <see cref="digitFont" />.
        ///     The drawing writes directly into the provided Color32 array without applying changes
        ///     to the Texture2D; the caller is responsible for applying the final texture update.
        /// </summary>
        /// <param name="pixels">
        ///     The target texture pixel buffer obtained from <c>Texture2D.GetPixels32()</c>.
        /// </param>
        /// <param name="texW">Width of the target texture in pixels.</param>
        /// <param name="texH">Height of the target texture in pixels.</param>
        /// <param name="startX">
        ///     The x-coordinate of the top-left corner where the digit will be drawn.
        /// </param>
        /// <param name="startY">
        ///     The y-coordinate of the top-left corner where the digit will be drawn.
        /// </param>
        /// <param name="digit">
        ///     The numeric digit (0–9) to be drawn.
        /// </param>
        /// <param name="color">
        ///     The color used for pixels that belong to the digit.
        /// </param>
        void DrawDigit(Color32[] pixels, int texW, int texH,
            int startX, int startY, int digit,
            Color32 color)
        {
            const int digitW = 3;
            const int digitH = 5;

            var bitmap = DigitFont[digit];

            for (int y = 0; y < digitH; y++)
            {
                int srcRow = (digitH - 1 - y) * digitW;
                int py = startY + y;

                if (py < 0 || py >= texH) continue;

                int rowOffset = py * texW;

                for (int x = 0; x < digitW; x++)
                {
                    if (bitmap[srcRow + x] == 1)
                    {
                        int px = startX + x;
                        if ((uint)px < (uint)texW)
                            pixels[rowOffset + px] = color;
                    }
                }
            }
        }

        public void SetPixelsColor(List<Vector2Int> pixels, Color32 color, int offset = 0, bool apply = true)
        {
            var blockBuffer = CreateColorBuffer(color);
            foreach (var pixel in pixels)
                SetPixelColor(pixel, blockBuffer, offset, false);

            if (apply)
                pixelatedImage.Apply();
        }

        public void SetPixelColor(Vector2Int position, Color32 color, bool apply = true)
        {
            SetPixelColor(position, CreateColorBuffer(color), apply: apply);
        }

        Color[] CreateColorBuffer(Color color)
        {
            int size = (cellSize + 1) * (cellSize + 1);
            Color[] blockBuffer = new Color[size];
            for (int i = 0; i < size; i++)
                blockBuffer[i] = color;

            return blockBuffer;
        }

        public void SetPixelColor(Vector2Int position, Color[] blockBuffer, int offset = 0, bool apply = true)
        {
            int positionOffset = offset == 0 ? 0 : offset + 1;
            int px = position.x * cellSize + positionOffset;
            int py = position.y * cellSize + positionOffset;

            int cellSizeOffset = offset == 0 ? 0 : offset * 2 + 1;
            pixelatedImage.SetPixels(px, py, cellSize - cellSizeOffset, cellSize - cellSizeOffset, blockBuffer);

            if (apply)
                pixelatedImage.Apply();
        }

        public void RestoreGrayscalePixels(List<Pixel> pixels, Color32 originalColor, byte number,
            Color32 numberColor)
        {
            Color32 originalGray = ToGrayscaleColor(originalColor);

            List<Vector2Int> emptyBlocks = pixels.Where(p => !p.Colored)
                .Select(p => p.Position)
                .ToList();

            SetPixelsColor(emptyBlocks, originalGray, apply: false);

            var buffer = pixelatedImage.GetPixels32();
            int texW = pixelatedImage.width;
            int texH = pixelatedImage.height;

            DrawNumberOnBlocks(buffer, texW, texH, emptyBlocks, number, numberColor);

            pixelatedImage.SetPixels32(buffer);
            pixelatedImage.Apply();
        }

        public Vector2Int MapPixelPositionToBlock(Vector2Int position)
        {
            return new Vector2Int(position.x / cellSize, position.y / cellSize);
        }
    }
}