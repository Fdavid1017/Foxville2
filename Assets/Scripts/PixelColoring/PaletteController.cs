using System;
using System.Collections.Generic;
using System.Linq;
using PixelColoring;
using SaintsField;
using UnityEngine;

namespace PixelColoring
{
    public class PaletteController : SingletonBehaviour<PaletteController>
    {
        public Transform content;
        public GameObject colorItemPrefab;

        Color32? selectedColor = null;

        public Color32? SelectedColor => selectedColor;

        Dictionary<Color32, ColorItem> palette = new();

        public void Setup(List<PixelColors> colorPalette)
        {
            palette.Clear();
            for (var i = 0; i < colorPalette.Count; i++)
            {
                var paletteItem = colorPalette[i];
                GameObject newColorItem = Instantiate(colorItemPrefab, Vector3.zero, Quaternion.identity, content);
                ColorItem colorItem = newColorItem.GetComponent<ColorItem>();
                colorItem.Setup(i + 1, paletteItem.Color);
                colorItem.OnSelect.AddListener(SelectColor);

                palette.Add(paletteItem.Color, colorItem);
            }
        }

        void SelectColor(Color32 color)
        {
            Debug.Log($"Current selected color: {selectedColor}");
            if (selectedColor.HasValue)
            {
                palette[selectedColor.Value].Deselect();

                int colorIndex = palette.Keys.ToList().IndexOf(selectedColor.Value);
                Debug.Log($"Selected color index: {colorIndex}");
                if (colorIndex < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(colorIndex));
                }

                Debug.Log($"Pixels with color: {PixelArtController.Instance.MapData.Palette[colorIndex].Pixels.Count}");
                PixelArtController.Instance.DehighlightColor(
                    PixelArtController.Instance.MapData.Palette[colorIndex], (byte)(colorIndex + 1),
                    PixelArtController.Instance.gridColor);
            }

            selectedColor = color;
            PixelArtController.Instance.HighlightColor(selectedColor.Value);
        }
    }
}