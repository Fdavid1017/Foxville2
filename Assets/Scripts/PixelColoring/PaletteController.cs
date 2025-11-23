using System.Collections.Generic;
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

        Dictionary<Color32, ColorItem> palette = new();

        public void Setup(List<PixelColors> colorPalette)
        {
            palette.Clear();
            for (var i = 0; i < colorPalette.Count; i++)
            {
                var paletteItem = colorPalette[i];
                GameObject newColorItem = Instantiate(colorItemPrefab, Vector3.zero, Quaternion.identity, content);
                ColorItem colorItem = newColorItem.GetComponent<ColorItem>();
                colorItem.Setup(i, paletteItem.Color);
                colorItem.OnSelect.AddListener(SelectColor);

                palette.Add(paletteItem.Color, colorItem);
            }
        }

        void SelectColor(Color32 color)
        {
            if (selectedColor.HasValue)
                palette[selectedColor.Value].Deselect();
            selectedColor = color;
        }
    }
}