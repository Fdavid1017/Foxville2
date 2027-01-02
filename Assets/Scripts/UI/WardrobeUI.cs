using System;
using System.Collections.Generic;
using System.Linq;
using UI.RoomControllers;
using UnityEngine;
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
        ClothingManager manager;
        ClothingPreview preview;
        VisualTreeAsset cardTemplate;
        Texture2D normalTabs, selectedTabs;
        [SerializeField] UIDocument document;
        bool visible;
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

        string Text(string key) => LocalizationHelper.GetLocalizedString("Clothing", "Clothing." + key);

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
            if (visible || !isActiveAndEnabled) return;
            var hud = FindFirstObjectByType<RoomChangeUIController>().GetComponent<UIDocument>();
            foreach (var ui in FindObjectsByType<UIDocument>(FindObjectsSortMode.None))
            {
                var root = ui.rootVisualElement;
                if (ui.panelSettings != hud.panelSettings || root == null) continue;
                hidden.Add((root, root.style.display));
                root.style.display = DisplayStyle.None;
            }
            document.enabled = true;
            visible = true;
            overlay = document.rootVisualElement.Q("overlay");
            cabinet = overlay.Q("cabinet");
            cabinet.style.opacity = 0;
            origin = new Vector2(position.x / Screen.width, 1 - position.y / Screen.height);
            opened = Time.unscaledTime;
            var title = cabinet.Q<Label>("title");
            title.text = Text("Wardrobe");
            title.style.fontSize = Mathf.Min(68, 610f / Mathf.Max(1, title.text.Length));
            closeButton = cabinet.Q<Button>("Close");
            closeButton.tooltip = Text("Close");
            closeButton.clicked += Close;
            tabs = cabinet.Q("tabs");
            normalTabs = Resources.Load<Texture2D>("Wardrobe/Categories");
            selectedTabs = Resources.Load<Texture2D>("Wardrobe/Selected");
            for (int i = 0; i < Categories.Length; i++)
            {
                var slot = Categories[i];
                var tab = tabs.Q<Button>(slot.ToString());
                tab.tooltip = Text(slot.ToString());
                tab.clicked += () => Filter(slot);
                var icon = tab.Q<Image>();
                icon.image = normalTabs;
                icon.uv = new Rect(.022f + i * .193f, .325f, .184f, .35f);
            }
            shelves = cabinet.Q("shelves");
            cardTemplate ??= Resources.Load<VisualTreeAsset>("Wardrobe/Card");
            preview = gameObject.AddComponent<ClothingPreview>();
            cabinet.Q<Image>("fox").image = preview.Texture;
            palette = cabinet.Q("palette");
            blockerTip = cabinet.Q<Label>("blocker-tip");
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
                var holder = cardTemplate.Instantiate().Q("CardHolder");
                holder.RemoveFromHierarchy();
                shelves.Add(holder);
                int left = 222 + (i % 2) * 269;
                int top = 304 + (i / 2) * 227;
                holder.style.left = left;
                holder.style.top = top;
                var blocker = worn == null ? manager.GetBlocker(item.ID) : null;
                var card = holder.Q<Button>("Card");
                card.name = item.ID;
                card.tooltip = Text(item.ID);
                card.clicked += () => manager.Toggle(item.ID);
                card.Q<Image>("Art").sprite = item.Icon;
                if (variants.Length < 2) card.Q("Pipette").RemoveFromHierarchy();
                if (worn == null) card.Q("Check").RemoveFromHierarchy();
                if (blocker != null)
                {
                    card.tooltip = BlockerText(blocker);
                    card.style.opacity = .55f;
                    card.SetEnabled(false);
                    card.pickingMode = PickingMode.Ignore;
                    holder.RegisterCallback<PointerDownEvent>(_ => ShowBlocker(blocker, left, top));
                }
                if (worn == null) continue;
                card.AddToClassList("worn");
                card.tooltip = Text("Remove") + " · " + Text(item.ID);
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

        string BlockerText(ClothingItem blocker) => LocalizationHelper.GetLocalizedString("Clothing", "Clothing.BlockedBy", Text(blocker.ID));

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
            if (PauseMenu.Blocked) return;
            if (!visible) return;
            if (PauseMenu.TakeEscape()) { Close(); return; }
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
            if (!visible) return;
            GameState.Instance.onStateChanged.RemoveListener(Close);
            manager.Changed -= Refresh;
            foreach (var (root, display) in hidden) root.style.display = display;
            hidden.Clear();
            Destroy(preview);
            document.enabled = false;
            visible = false;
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
