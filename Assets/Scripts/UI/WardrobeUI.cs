using System;
using System.Collections.Generic;
using System.Linq;
using UI.RoomControllers;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UIElements;

namespace MainGame
{
    public sealed class WardrobeUI : MonoBehaviour
    {
        public static WardrobeUI Instance { get; private set; }
        static readonly ClothingCategory[] Categories = {
            ClothingCategory.Head, ClothingCategory.Face, ClothingCategory.Neck,
            ClothingCategory.Body, ClothingCategory.Feet
        };
        const int PageSize = 4;
        readonly List<(VisualElement root, StyleEnum<DisplayStyle> display)> hidden = new();
        readonly Dictionary<string, LocalizedString> strings = new();
        ClothingManager manager;
        ClothingPreview preview;
        Texture2D normalTabs, selectedTabs;
        UIDocument document;
        VisualElement overlay, cabinet, tabs, shelves, palette;
        Button closeButton;
        Label blockerTip;
        IVisualElementScheduledItem hideTip;
        ClothingCategory category;
        int page;
        Vector2 origin;
        float opened;

        void OnEnable()
        {
            Instance = this;
            manager = GetComponent<ClothingManager>();
        }

        string Text(string key)
        {
            if (!strings.TryGetValue(key, out var value))
                strings[key] = value = new LocalizedString("LocaleTable", "Clothing." + key);
            return value.GetLocalizedString();
        }

        static T Add<T>(VisualElement parent, T element, string style) where T : VisualElement
        {
            element.AddToClassList(style);
            if (element is Button) element.AddToClassList(PawCursor.InteractableUssClassName);
            else element.pickingMode = PickingMode.Ignore;
            parent.Add(element);
            return element;
        }

        Button Control(VisualElement parent, string style, string key, Action click)
        {
            return Add(parent, new Button(click) { tooltip = Text(key), name = key }, style);
        }

        public void Open(Vector2 position)
        {
            if (document || !isActiveAndEnabled) return;
            var hud = FindFirstObjectByType<RoomChangeUIController>().GetComponent<UIDocument>();
            foreach (var ui in FindObjectsByType<UIDocument>(FindObjectsSortMode.None))
            {
                var root = ui.rootVisualElement;
                if (ui.panelSettings != hud.panelSettings || root == null) continue;
                hidden.Add((root, root.style.display));
                root.style.display = DisplayStyle.None;
            }
            document = new GameObject("Wardrobe").AddComponent<UIDocument>();
            document.panelSettings = hud.panelSettings;
            document.sortingOrder = 1000;
            overlay = new VisualElement();
            document.rootVisualElement.Add(overlay);
            overlay.AddToClassList("wardrobe");
            overlay.styleSheets.Add(Resources.Load<StyleSheet>("Wardrobe/Wardrobe"));
            cabinet = Add(overlay, new VisualElement(), "cabinet");
            cabinet.style.opacity = 0;
            origin = new Vector2(position.x / Screen.width, 1 - position.y / Screen.height);
            opened = Time.unscaledTime;
            var title = Add(cabinet, new Label(Text("Wardrobe")), "title");
            title.style.fontSize = Mathf.Min(68, 610f / Mathf.Max(1, title.text.Length));
            closeButton = Control(cabinet, "close", "Close", Close);
            tabs = Add(cabinet, new VisualElement(), "tabs");
            normalTabs = Resources.Load<Texture2D>("Wardrobe/Categories");
            selectedTabs = Resources.Load<Texture2D>("Wardrobe/Selected");
            for (int i = 0; i < Categories.Length; i++)
            {
                var slot = Categories[i];
                var tab = Control(tabs, "tab", slot.ToString(), () => Filter(slot));
                var icon = Add(tab, new Image { image = normalTabs }, "icon");
                icon.uv = new Rect(.022f + i * .193f, .325f, .184f, .35f);
            }
            shelves = Add(cabinet, new VisualElement(), "shelves");
            preview = gameObject.AddComponent<ClothingPreview>();
            Add(cabinet, new Image { image = preview.Texture }, "fox");
            palette = Add(cabinet, new VisualElement(), "palette");
            blockerTip = Add(cabinet, new Label(), "blocker-tip");
            blockerTip.style.position = Position.Absolute;
            blockerTip.style.width = 270;
            blockerTip.style.whiteSpace = WhiteSpace.Normal;
            blockerTip.style.backgroundColor = new Color(.33f, .16f, .05f, .98f);
            blockerTip.style.color = new Color(1, .95f, .8f);
            blockerTip.style.fontSize = 25;
            blockerTip.style.paddingLeft = blockerTip.style.paddingRight = 12;
            blockerTip.style.paddingTop = blockerTip.style.paddingBottom = 8;
            blockerTip.style.display = DisplayStyle.None;
            manager.Changed += Refresh;
            GameState.Instance.onStateChanged.AddListener(Close);
            var first = manager.Items.FirstOrDefault(item => manager.IsEquipped(item.ID))
                ?? manager.Items.FirstOrDefault(item => manager.Owns(item.ID));
            Filter(first?.Category ?? Categories[0]);
        }

        ClothingItem[][] OwnedProducts() => manager.Products.Values
            .Where(product => product.Length > 0 && product[0].Category == category)
            .Select(product => product.Where(item => manager.Owns(item.ID)).ToArray())
            .Where(product => product.Length > 0).ToArray();

        void Filter(ClothingCategory slot)
        {
            category = slot;
            int worn = Array.FindIndex(OwnedProducts(), product => product.Any(item => manager.IsEquipped(item.ID)));
            page = Mathf.Max(0, worn) / PageSize;
            Refresh();
        }

        void Refresh()
        {
            foreach (var tab in tabs.Children())
            {
                bool chosen = tab.name == category.ToString();
                tab.EnableInClassList("chosen", chosen);
                tab.Q<Image>().image = chosen ? selectedTabs : normalTabs;
            }
            shelves.Clear();
            palette.Clear();
            var products = OwnedProducts();
            if (products.Length == 0)
                Add(shelves, new Label(Text("Empty")), "empty");
            int start = page * PageSize;
            for (int i = 0; i < PageSize && start + i < products.Length; i++)
            {
                var variants = products[start + i];
                var worn = variants.FirstOrDefault(item => manager.IsEquipped(item.ID));
                var item = worn ?? variants[0];
                var holder = Add(shelves, new VisualElement(), "card-holder");
                holder.pickingMode = PickingMode.Position;
                int left = 222 + (i % 2) * 269;
                int top = 304 + (i / 2) * 227;
                holder.style.position = Position.Absolute;
                holder.style.left = left;
                holder.style.top = top;
                holder.style.width = 246;
                holder.style.height = 193;
                var blocker = worn == null ? manager.GetBlocker(item.ID) : null;
                var card = Control(holder, "card", item.ID, () => manager.Toggle(item.ID));
                card.style.position = Position.Relative;
                if (blocker != null)
                {
                    card.tooltip = BlockerText(blocker);
                    card.style.opacity = .55f;
                    card.SetEnabled(false);
                    card.pickingMode = PickingMode.Ignore;
                    holder.RegisterCallback<PointerDownEvent>(_ => ShowBlocker(blocker, left, top));
                }
                Add(card, new Image { sprite = item.Icon }, "art");
                if (variants.Length > 1) Add(card, new VisualElement(), "pipette");
                if (worn == null) continue;
                card.AddToClassList("worn");
                card.tooltip = Text("Remove") + " · " + Text(item.ID);
                Add(card, new Label("✓"), "check");
                if (variants.Length < 2) continue;
                foreach (var color in variants)
                {
                    var swatch = Control(palette, "swatch", color.ID, () => manager.Equip(color.ID));
                    swatch.style.backgroundColor = color.Swatch;
                    swatch.EnableInClassList("picked", color == worn);
                }
            }
            if (start > 0) Arrow(-1, "Previous");
            if (start + PageSize < products.Length) Arrow(1, "Next");
        }

        string BlockerText(ClothingItem blocker) => string.Format(Text("BlockedBy"), Text(blocker.ID));

        void ShowBlocker(ClothingItem blocker, int left, int top)
        {
            blockerTip.text = BlockerText(blocker);
            blockerTip.style.left = left;
            blockerTip.style.top = top - 74;
            blockerTip.style.display = DisplayStyle.Flex;
            hideTip?.Pause();
            hideTip = blockerTip.schedule.Execute(() => blockerTip.style.display = DisplayStyle.None).StartingIn(3000);
        }

        void Arrow(int direction, string key)
        {
            var holder = Add(shelves, new VisualElement(), "arrow-holder");
            holder.pickingMode = PickingMode.Position;
            holder.style.left = direction < 0 ? 132 : 741;
            var arrow = Control(holder, "arrow", key, () =>
            {
                page += direction;
                Refresh();
            });
            var mark = Add(arrow, new VisualElement(), "chevron");
            mark.style.translate = new Translate(-direction * 4, 0);
            mark.style.rotate = new Rotate(new Angle(direction < 0 ? 45 : 225));
        }

        void Update()
        {
            if (!document) return;
            if (Input.GetKeyDown(KeyCode.Escape)) { Close(); return; }
            var size = overlay.layout.size;
            if (!(size.x > 0 && size.y > 0)) return;
            var t = Mathf.SmoothStep(0, 1, (Time.unscaledTime - opened) / .32f);
            var scale = Mathf.Min(size.x / 1675, size.y / 939);
            CloseButtonLayout.Apply(closeButton, CloseButtonLayout.ReferenceScale(size) / scale);
            cabinet.style.scale = new Scale(Vector3.one * scale * Mathf.Lerp(.12f, 1, t));
            cabinet.style.translate = new Translate((origin.x - .5f) * size.x * (1-t), (origin.y - .5f) * size.y * (1-t));
            cabinet.style.opacity = t;
        }

        public void Close()
        {
            if (!document) return;
            GameState.Instance.onStateChanged.RemoveListener(Close);
            manager.Changed -= Refresh;
            foreach (var (root, display) in hidden) root.style.display = display;
            hidden.Clear();
            Destroy(preview);
            Destroy(document.gameObject);
            document = null;
            hideTip?.Pause();
            hideTip = null;
            blockerTip = null;
            overlay = cabinet = tabs = shelves = palette = null;
        }

        void OnDisable()
        {
            Close();
            Instance = null;
        }
    }
}
