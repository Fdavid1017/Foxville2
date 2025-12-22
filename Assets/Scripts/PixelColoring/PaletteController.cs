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

        Dictionary<Color32, ColorItem> palette = new();

        Color32? selectedColor = null;

        public Color32? SelectedColor => selectedColor;

        void Start()
        {
            PixelArtController.OnColorCompleted.AddListener(MarkColorCompleted);
        }

        public void Setup(MapData mapData)
        {
            palette.Clear();
            Dictionary<Color32, List<Pixel>> colorPalette = mapData.Pixels;
            Color32[] keys = colorPalette.Keys.ToArray();
            for (var i = 0; i < keys.Length; i++)
            {
                Color32 color = keys[i];
                GameObject newColorItem = Instantiate(colorItemPrefab, Vector3.zero, Quaternion.identity, content);
                ColorItem colorItem = newColorItem.GetComponent<ColorItem>();
                colorItem.Setup(i + 1, color);
                colorItem.OnSelect.AddListener(SelectColor);
                palette.Add(color, colorItem);

                if (mapData[color].All(x => x.Colored))
                {
                    colorItem.Disable();
                }
            }
        }

        void SelectColor(Color32 color)
        {
            if (selectedColor.HasValue)
            {
                palette[selectedColor.Value].Deselect();

                int colorIndex = palette.Keys.ToList().IndexOf(selectedColor.Value);

                PixelArtController.Instance.DehighlightColor(
                    PixelArtController.Instance.MapData[selectedColor.Value], selectedColor.Value,
                    (byte)(colorIndex + 1),
                    PixelArtController.Instance.gridColor);
            }

            selectedColor = color;
            PixelArtController.Instance.HighlightColor(selectedColor.Value);
        }

        void MarkColorCompleted(Color32 color)
        {
            palette[color].Disable();
        }
    }
}