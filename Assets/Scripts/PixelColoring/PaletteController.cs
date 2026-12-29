using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PixelColoring
{
    public class PaletteController : SingletonBehaviour<PaletteController>
    {
        public Transform content;
        public GameObject colorItemPrefab;
        readonly Dictionary<Color32, ColorItem> palette = new();
        Color32? selectedColor;
        bool pencilVisible;
        public Color32? SelectedColor => selectedColor;

        void OnEnable()
        {
            PixelArtController.OnColorCompleted.AddListener(MarkColorCompleted);
        }

        void OnDisable()
        {
            PixelArtController.OnColorCompleted.RemoveListener(MarkColorCompleted);
            CursorController.ResetPencil();
            pencilVisible = false;
        }

        public void Setup(MapData mapData)
        {
            foreach (var item in palette.Values)
                if (item != null) Destroy(item.gameObject);
            palette.Clear();
            selectedColor = null;
            CursorController.ResetPencil();

            Color32[] keys = mapData.Pixels.Keys.ToArray();
            for (int i = 0; i < keys.Length; i++)
            {
                Color32 color = keys[i];
                GameObject item = colorItemPrefab != null
                    ? Instantiate(colorItemPrefab, content, false)
                    : ColorItem.Create(content);
                ColorItem colorItem = item.GetComponent<ColorItem>();
                colorItem.Setup(i + 1, color);
                colorItem.OnSelect.AddListener(SelectColor);
                palette.Add(color, colorItem);
                if (mapData[color].All(x => x.Colored)) colorItem.Disable();
            }

            // Select the first unfinished color for immediate painting.
            foreach (Color32 color in keys)
            {
                if (mapData[color].All(x => x.Colored)) continue;
                SelectColor(color);
                break;
            }
        }

        void SelectColor(Color32 color)
        {
            if (selectedColor.Equals(color)) return;
            if (selectedColor.HasValue && palette.TryGetValue(selectedColor.Value, out ColorItem previous))
            {
                previous.Deselect();
                int index = palette.Keys.ToList().IndexOf(selectedColor.Value);
                PixelArtController.Instance.DehighlightColor(
                    PixelArtController.Instance.MapData[selectedColor.Value], selectedColor.Value,
                    (byte)(index + 1), PixelArtController.Instance.gridColor);
            }

            selectedColor = color;
            palette[color].Select();
            PixelArtController.Instance.HighlightColor(color);
            pencilVisible = false;
            UpdatePencil();
        }

        void Update()
        {
            UpdatePencil();
        }

        void UpdatePencil()
        {
            CameraController cameraController = Camera.main != null ? Camera.main.GetComponent<CameraController>() : null;
            bool show = selectedColor.HasValue && cameraController != null && cameraController.IsPointerInViewport
                && GameManager.Instance != null && GameManager.Instance.gameState == GameState.Game
                && (UnityEngine.EventSystems.EventSystem.current == null || !UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject());
            if (show == pencilVisible) return;
            pencilVisible = show;
            if (show) CursorController.SetPencil(selectedColor.Value);
            else CursorController.ResetPencil();
        }

        void MarkColorCompleted(Color32 color)
        {
            if (!palette.TryGetValue(color, out ColorItem item)) return;
            item.Disable();
            if (!selectedColor.Equals(color)) return;
            selectedColor = null;
            CursorController.ResetPencil();
            pencilVisible = false;
            foreach (var entry in palette)
            {
                if (entry.Value.IsDisabled) continue;
                SelectColor(entry.Key);
                break;
            }
        }
    }
}
