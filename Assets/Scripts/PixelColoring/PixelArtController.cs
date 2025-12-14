using System;
using System.Linq;
using SaintsField;
using UnityEngine;

namespace PixelColoring
{
    public class PixelArtController : SingletonBehaviour<PixelArtController>
    {
        public static bool Measure = true;

        public MeshRenderer pixelArtMap;
        public MeshRenderer gridMap;
        public Vector2 maxMapSize = new(16f, 10f);
        public Color gridColor = Color.black;
        public float gridLineWidth = 0.5f;
        public Color32 selectedColor = Color.deepPink;

        [MinMaxSlider(0, 1)]
        public readonly Vector2 greyRange = new Vector2(0.6f, 1f);

        public int upscaledCellSize = 10;

        [ReadOnly]
        public bool isLoading = false;

        [HideInInspector]
        public Bounds mapBounds;

        public MapData MapData => mapData;

        PixelArtDrawer drawer;
        Texture2D gridTexture = null;
        MapData mapData;
        Material mapMaterial;
        MeshRenderer pixelArtRenderer;
        Camera mainCamera;

        SaveController<MapData> saveController;

        void Start()
        {
            mainCamera = Camera.main;
            pixelArtRenderer = pixelArtMap.GetComponent<MeshRenderer>();
        }

        void Update()
        {
            if (PaletteController.Instance.SelectedColor.HasValue && Input.GetMouseButtonDown(0))
            {
                ColorClickedPixel();
            }
        }

        void ColorClickedPixel()
        {
            var pixel = GetCursorPixel.Get(pixelArtRenderer, mainCamera);
            if (!pixel.HasValue) return;

            var blockPosition = drawer.MapPixelPositionToBlock(pixel.Value);

            if (mapData.FilledPixels.Contains(blockPosition)) return;

            Color32 pixelColor =
                MethodMeasure.MeasureExecutionTime<Color32>(() => GetPixelColorForPosition(blockPosition),
                    "GetPixelColorForPosition", Measure);

            if (!pixelColor.Equals(PaletteController.Instance.SelectedColor.Value)) return;

            MethodMeasure.MeasureExecutionTime(() => drawer.SetPixelColor(blockPosition, pixelColor),
                "SetPixelColor", Measure);

            MethodMeasure.MeasureExecutionTime<Texture2D>(
                () => drawer.DrawSmartGrid(gridLineWidth, gridColor, mapData.FilledPixels, gridTexture),
                "DrawGrid", Measure);

            mapData.FilledPixels.Add(blockPosition);

            if (mapData.ColorMap[pixelColor].All(x => mapData.FilledPixels.Contains(x)))
            {
                Debug.Log($"All pixels of this color ({pixelColor}) are filled.");
            }

            if (mapData.ColorMap.All(x => x.Value.All(y => mapData.FilledPixels.Contains(y))))
            {
                Debug.Log("Map completed!");
            }
        }


        public void SetupImage(MapData data)
        {
            isLoading = true;
            mapData = data;
            mapMaterial = pixelArtMap.material;

            drawer = new PixelArtDrawer
            {
                cellSize = data.CellSize,
                pixelatedImage = data.PixelatedImage
            };

            PixelColoringSaveManager.Instance.MapData = mapData;

            MethodMeasure.MeasureExecutionTime(() => drawer.ToGrayscale(greyRange.x, greyRange.y), "ToGrayscale");

            if (mapData.CellSize < 10 || mapData.CellSize != upscaledCellSize)
            {
                Debug.Log("Upscaling image");
                MethodMeasure.MeasureExecutionTime(() => drawer.UpscalePixelArt(upscaledCellSize), "UpscalePixelArt");
                mapMaterial.mainTexture = drawer.pixelatedImage;
                drawer.cellSize = upscaledCellSize;
                mapData.CellSize = upscaledCellSize;
            }

            // Draws visible pixels to the bottom of the texture
            // for (int i = 0; i < drawer.pixelatedImage.width; i++)
            // {
            //     drawer.pixelatedImage.SetPixel(i, 0, i % 2 == 0 ? Color.mediumBlue : Color.violetRed);
            // }


            MethodMeasure.MeasureExecutionTime(() => drawer.DrawPaletteNumbers(mapData.Palette, gridColor, false),
                "DrawPaletteNumbers");

            foreach (Vector2Int filledPixel in mapData.FilledPixels)
            {
                Color32 pixelColor = GetPixelColorForPosition(filledPixel);
                drawer.SetPixelColor(filledPixel, pixelColor, false);
            }

            drawer.pixelatedImage.Apply();

            gridTexture =
                MethodMeasure.MeasureExecutionTime<Texture2D>(
                    () => drawer.DrawSmartGrid(gridLineWidth, gridColor, mapData.FilledPixels),
                    "DrawGrid");
            gridMap.material.mainTexture = gridTexture;

            SetMap(drawer.pixelatedImage);
            isLoading = false;
        }

        void SetMap(Texture2D newTex)
        {
            if (pixelArtMap == null) throw new ArgumentNullException(nameof(newTex));

            mapMaterial.mainTexture = newTex;

            float width = newTex.width;
            float height = newTex.height;
            float scaleX = maxMapSize.x / width;
            float scaleY = maxMapSize.y / height;
            float scaleFactor = Mathf.Min(scaleX, scaleY);

            float scaledWidth = scaleFactor * width;
            float scaledHeight = scaleFactor * height;


            pixelArtMap.transform.localScale = new Vector3(scaledWidth, scaledHeight, 1f);
            gridMap.transform.localScale = new Vector3(scaledWidth, scaledHeight, 1f);

            mapBounds = pixelArtMap.bounds;
        }

        public void HighlightColor(Color32 color)
        {
            var toHighlight = mapData.ColorMap[color]
                .Where(x => !mapData.FilledPixels.Contains(x)).ToList();
            MethodMeasure.MeasureExecutionTime(() => drawer.SetPixelsColor(toHighlight, selectedColor, 1),
                "HighlightPixels", Measure);
        }

        public void DehighlightColor(PixelColors pixels, byte number, Color32 numberColor)
        {
            MethodMeasure.MeasureExecutionTime(() => drawer.RestoreGrayscalePixels(pixels, number, numberColor),
                "HighlightPixels", Measure);
        }


        Color32 GetPixelColorForPosition(Vector2Int position)
        {
            foreach (var color in mapData.Palette)
            {
                foreach (var pixel in color.Pixels)
                {
                    if (pixel.Equals(position))
                        return color.Color;
                }
            }

            throw new Exception("Pixel not found");
        }
    }
}