using System;
using System.Collections.Generic;
using System.Linq;
using SaintsField;
using UnityEngine;
using UnityEngine.Events;

namespace PixelColoring
{
    public class PixelArtController : SingletonBehaviour<PixelArtController>
    {
        public static UnityEvent<Color32> OnColorCompleted = new();
        public static UnityEvent OnImageCompleted = new();

        public bool measure = true;

        public MeshRenderer pixelArtMap;
        public MeshRenderer gridMap;
        public Vector2 maxMapSize = new(16f, 10f);
        public Color gridColor = Color.black;
        public float gridLineWidth = 0.5f;

        [HideInInspector]
        public Color32 selectedColor = Color.deepPink;

        [MinMaxSlider(0, 1)]
        public readonly Vector2 greyRange = new Vector2(0.6f, 1f);

        public int upscaledCellSize = 10;

        [ReadOnly]
        public bool isLoading = false;

        [HideInInspector]
        public Bounds mapBounds;

        public CompletedUiController completedUiController;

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

            if (mapData.IsPixelFilled(blockPosition)) return;

            Color32? pc =
                MethodMeasure.MeasureExecutionTime<Color32?>(() => mapData.PixelColor(blockPosition),
                    "GetPixelColorForPosition", !measure);

            if (!pc.HasValue) return;
            if (!pc.Equals(PaletteController.Instance.SelectedColor.Value)) return;

            Color32 pixelColor = pc.Value;
            MethodMeasure.MeasureExecutionTime(() => drawer.SetPixelColor(blockPosition, pixelColor),
                "SetPixelColor", !measure);

            Pixel currentPixel = mapData[blockPosition];
            currentPixel.Colored = true;

            List<Vector2Int> coloredPixels = mapData.GetAllColoredPixel();
            MethodMeasure.MeasureExecutionTime(
                () => drawer.DrawSmartGrid(gridLineWidth, gridColor, coloredPixels, gridTexture),
                "DrawGrid", !measure);

            if (mapData.Pixels.All(x => x.Value.All(y => y.Colored)))
            {
                Debug.Log("Map completed!");
                mapData.Completed = true;
                _ = new SaveController<MapData>(mapData.SavePath).SaveAsync(mapData);

                GameManager.Instance.gameState = GameState.Menu;
                completedUiController.gameObject.SetActive(true);
                completedUiController.Setup(mapData.PixelatedImage, mapData.MapName);
                OnImageCompleted?.Invoke();
            }
            else if (mapData[pixelColor].All(x => x.Colored))
            {
                Debug.Log($"All pixels of this color ({pixelColor}) are filled.");
                OnColorCompleted?.Invoke(pixelColor);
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

            MethodMeasure.MeasureExecutionTime(() => drawer.ToGrayscale(greyRange.x, greyRange.y), "ToGrayscale",
                !measure);

            if (mapData.CellSize < 10 || mapData.CellSize != upscaledCellSize)
            {
                Debug.Log("Upscaling image");
                MethodMeasure.MeasureExecutionTime(() => drawer.UpscalePixelArt(upscaledCellSize), "UpscalePixelArt",
                    !measure);
                mapMaterial.mainTexture = drawer.pixelatedImage;
                drawer.cellSize = upscaledCellSize;
                mapData.CellSize = upscaledCellSize;
            }

            // Draws visible pixels to the bottom of the texture
            // for (int i = 0; i < drawer.pixelatedImage.width; i++)
            // {
            //     drawer.pixelatedImage.SetPixel(i, 0, i % 2 == 0 ? Color.mediumBlue : Color.violetRed);
            // }
            
            MethodMeasure.MeasureExecutionTime(() => drawer.DrawPaletteNumbers(mapData.Pixels, gridColor, false),
                "DrawPaletteNumbers", !measure);


            MethodMeasure.MeasureExecutionTime(() =>
            {
                foreach (var entry in mapData.Pixels)
                {
                    drawer.SetPixelsColor(entry.Value, entry.Key, 0, false);
                }
            }, "Color filled pixels", !measure);

            drawer.pixelatedImage.Apply();

            List<Vector2Int> coloredPixels = mapData.GetAllColoredPixel();
            gridTexture =
                MethodMeasure.MeasureExecutionTime<Texture2D>(
                    () => drawer.DrawSmartGrid(gridLineWidth, gridColor, coloredPixels),
                    "DrawGrid", !measure);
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
            var toHighlight = mapData.Pixels[color].Where(x => !x.Colored).Select(p => p.Position).ToList();
            MethodMeasure.MeasureExecutionTime(() => drawer.SetPixelsColor(toHighlight, selectedColor, 1),
                "HighlightPixels", !measure);
        }

        public void DehighlightColor(List<Pixel> pixels, Color32 originalColor, byte number, Color32 numberColor)
        {
            MethodMeasure.MeasureExecutionTime(
                () => drawer.RestoreGrayscalePixels(pixels, originalColor, number, numberColor),
                "HighlightPixels", !measure);
        }
    }
}