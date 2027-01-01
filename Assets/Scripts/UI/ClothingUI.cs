using System;
using System.Collections.Generic;
using System.Linq;
using UI.RoomControllers;
using UnityEngine;
using UnityEngine.UIElements;

namespace MainGame
{
    public sealed class ClothingUI : MonoBehaviour
    {
        public static ClothingUI Instance { get; private set; }
        readonly Dictionary<string, string> labels = new();
        readonly List<(VisualElement element, StyleEnum<DisplayStyle> display)> hidden = new();
        readonly Dictionary<ClothingCategory, Button> paws = new();
        readonly Dictionary<ClothingItem[], Button> cards = new();
        readonly Dictionary<ClothingItem, Button> swatches = new();
        ClothingItem[] selectedProduct;
        VisualElement palette;
        ClothingManager manager;
        ClothingPreview preview;
        ClothingItem selection;
        UIDocument document;
        VisualElement overlay, stage, tabs, portrait, price, pulse, actionArea;
        Label blockerTip;
        IVisualElementScheduledItem hideTip;
        ScrollView grid;
        Label balance, amount;
        ShopMoneyDisplay wallet;
        ShopSaleTag priceTag;
        Button action;
        SpriteRenderer blur;
        Vector2 origin;
        float opened;
        bool hovering, opening;

        void OnEnable()
        {
            Instance = this;
            manager = GetComponent<ClothingManager>();
            foreach (var key in new[] { "Shop.All", "Clothing.Shop", "Clothing.Close", "Clothing.Buy",
                         "Clothing.Equip", "Clothing.Equipped", "Clothing.Remove", "Shop.NotEnoughMoney", "Clothing.BlockedBy" })
                Bind(key);
            foreach (ClothingCategory category in Enum.GetValues(typeof(ClothingCategory)))
                Bind("Clothing." + category);
            foreach (var item in manager.Items) Bind("Clothing." + item.ID);
        }

        void Bind(string key)
        {
            var table = key.StartsWith("Clothing.") ? "Clothing" : "Main";
            labels[key] = LocalizationHelper.GetLocalizedString(table, key);
        }

        string Text(string key) => labels.GetValueOrDefault(key, "");

        static T Add<T>(VisualElement parent, T child, string style) where T : VisualElement
        {
            child.AddToClassList(style);
            if (child is Button) child.AddToClassList(PawCursor.InteractableUssClassName);
            parent.Add(child);
            return child;
        }

        static VisualElement Box(VisualElement parent, string style) => Add(parent, new VisualElement(), style);

        static Label Money(VisualElement parent, string style)
        {
            var row = Box(parent, style);
            Box(row, "coin");
            return Add(row, new Label(), "number");
        }

        public void Open(Vector2 screenPosition)
        {
            if (document || !isActiveAndEnabled) return;
            manager.OpenShop();
            var hud = FindFirstObjectByType<RoomChangeUIController>().GetComponent<UIDocument>();
            foreach (var ui in FindObjectsByType<UIDocument>(FindObjectsSortMode.None))
            {
                if (ui.panelSettings != hud.panelSettings || ui.rootVisualElement == null) continue;
                var root = ui.rootVisualElement;
                hidden.Add((root, root.style.display));
                root.style.display = DisplayStyle.None;
            }
            document = new GameObject("Clothing shop").AddComponent<UIDocument>();
            document.panelSettings = hud.panelSettings;
            document.sortingOrder = 1000;
            overlay = Box(document.rootVisualElement, "clothes");
            overlay.styleSheets.Add(Resources.Load<StyleSheet>("ClothingShop/Shop"));
            origin = new Vector2(screenPosition.x / Screen.width, 1 - screenPosition.y / Screen.height);
            opened = Time.unscaledTime;
            opening = true;
            stage = Box(overlay, "stage");
            overlay.RegisterCallback<GeometryChangedEvent>(evt => AnimateOpening(evt.newRect.size));
            stage.style.opacity = 0;
            var panel = Box(stage, "panel");
            var header = Box(panel, "header");
            Box(header, "hanger");
            Add(header, new Label(Text("Clothing.Shop")) { name = "Title" }, "title");
            var controls = Box(panel, "shop-controls");
            balance = Money(controls, "wallet");
            CloseButtonLayout.Apply(Add(controls, new Button(Close) { tooltip = Text("Clothing.Close") }, "close"), 1f, balance.parent);
            tabs = Box(panel, "tabs");
            Tab(null);
            var body = Box(panel, "body");
            grid = Add(body, new ScrollView(ScrollViewMode.Vertical), "grid");
            grid.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            grid.verticalScrollerVisibility = ScrollerVisibility.Hidden;
            grid.contentContainer.RegisterCallback<GeometryChangedEvent>(UpdateScrollbar);
            grid.contentViewport.RegisterCallback<GeometryChangedEvent>(UpdateScrollbar);
            var right = Box(body, "right");
            var area = Box(right, "area");
            preview = gameObject.AddComponent<ClothingPreview>();
            portrait = Add(area, new Image { image = preview.Texture }, "portrait");
            area.RegisterCallback<PointerEnterEvent>(_ => Hover(true));
            area.RegisterCallback<PointerLeaveEvent>(_ => Hover(false));
            foreach (ClothingCategory category in Enum.GetValues(typeof(ClothingCategory)))
            {
                Tab(category);
                var paw = Add(portrait, new Button(() => Filter(category)), "hit");
                paw.tooltip = Text("Clothing." + category);
                var dot = Box(paw, "dot");
                Box(dot, "paw");
                var ring = Box(paw, "ring");
                ring.pickingMode = PickingMode.Ignore;
                paw.RegisterCallback<PointerEnterEvent>(_ => pulse = ring);
                paw.RegisterCallback<PointerLeaveEvent>(_ =>
                {
                    ring.style.opacity = 0;
                    if (pulse == ring) pulse = null;
                });
                paws.Add(category, paw);
            }
            Hover(false);
            palette = Box(area, "palette");
            var footer = Box(right, "footer");
            amount = Money(footer, "price");
            price = amount.parent;
            priceTag = new ShopSaleTag();
            price.Insert(0, priceTag);
            actionArea = Box(footer, "action-area");
            actionArea.style.flexGrow = 1;
            actionArea.style.height = 80;
            actionArea.style.justifyContent = Justify.Center;
            action = Add(actionArea, new Button(Apply), "action");
            action.style.width = Length.Percent(100);
            actionArea.RegisterCallback<PointerDownEvent>(_ => ShowBlocker());
            blockerTip = Add(actionArea, new Label(), "blocker-tip");
            blockerTip.pickingMode = PickingMode.Ignore;
            blockerTip.style.position = Position.Absolute;
            blockerTip.style.bottom = Length.Percent(100);
            blockerTip.style.left = 0;
            blockerTip.style.right = 0;
            blockerTip.style.whiteSpace = WhiteSpace.Normal;
            blockerTip.style.backgroundColor = new Color(.12f, .22f, .26f, .98f);
            blockerTip.style.color = Color.white;
            blockerTip.style.fontSize = 24;
            blockerTip.style.paddingLeft = blockerTip.style.paddingRight = 12;
            blockerTip.style.paddingTop = blockerTip.style.paddingBottom = 8;
            blockerTip.style.display = DisplayStyle.None;
            foreach (var (key, variants) in manager.Products)
            {
                var card = Add(grid.contentContainer, new Button(() => SelectProduct(variants)), "card");
                card.name = key;
                var product = Box(card, "product");
                var shadow = Box(product, "product-shadow");
                var artwork = Add(product, new Image(), "artwork");
                artwork.RegisterCallback<GeometryChangedEvent>(evt =>
                {
                    var icon = artwork.sprite;
                    if (!icon) return;
                    var size = evt.newRect.size;
                    var scale = Mathf.Min(size.x / icon.rect.width, size.y / icon.rect.height);
                    shadow.style.width = icon.rect.width * scale * .96f;
                    shadow.style.top = (size.y + icon.rect.height * scale) / 2 - 13;
                });
                Money(card, "cost").parent.Insert(0, new ShopSaleTag());
                Add(card, new Label("✓"), "tick");
                if (variants.Length > 1)
                {
                    var badge = Box(card, "color-badge");
                    Add(badge, new Label(), "color-count");
                    Box(badge, "pipette");
                }
                cards.Add(variants, card);
            }
            manager.Changed += Refresh;
            GameState.Instance.onStateChanged.AddListener(Close);
            Filter(null);
            blur = ConsumablesShopUIController.CreateBackgroundBlur(Camera.main);
        }

        void Tab(ClothingCategory? category)
        {
            var key = category.HasValue ? "Clothing." + category : "Shop.All";
            Add(tabs, new Button(() => Filter(category)) { text = Text(key), name = key }, "tab");
        }

        void UpdateScrollbar(GeometryChangedEvent evt)
        {
            var viewport = grid.contentViewport.layout.height;
            grid.verticalScrollerVisibility = viewport > 0 && grid.contentContainer.layout.height > viewport + 1
                ? ScrollerVisibility.AlwaysVisible : ScrollerVisibility.Hidden;
        }

        void Filter(ClothingCategory? category)
        {
            foreach (var tab in tabs.Children())
                tab.EnableInClassList("chosen", tab.name == (category.HasValue ? "Clothing." + category : "Shop.All"));
            ClothingItem[] first = null;
            foreach (var (variants, card) in cards)
            {
                bool show = category == null || variants[0].Category == category;
                card.style.display = show ? DisplayStyle.Flex : DisplayStyle.None;
                if (show) first ??= variants;
            }
            grid.scrollOffset = Vector2.zero;
            SelectProduct(first);
        }

        ClothingItem Preferred(ClothingItem[] variants) =>
            variants.FirstOrDefault(item => manager.OfferFor(item) != null)
            ?? variants.FirstOrDefault(item => manager.IsEquipped(item.ID))
            ?? variants.FirstOrDefault(item => manager.Owns(item.ID))
            ?? variants[0];

        void SelectProduct(ClothingItem[] variants)
        {
            selectedProduct = variants;
            palette.Clear();
            swatches.Clear();
            bool multiple = variants is { Length: > 1 };
            palette.style.display = multiple ? DisplayStyle.Flex : DisplayStyle.None;
            if (multiple)
            {
                foreach (var item in variants)
                {
                    var button = Add(palette, new Button(() => Select(item)) { name = item.ID }, "swatch");
                    button.style.backgroundColor = item.Swatch;
                    Add(button, new Label("✓"), "owned-mark");
                    swatches.Add(item, button);
                }
            }
            Select(variants == null ? null : Preferred(variants));
        }

        void Select(ClothingItem item)
        {
            selection = item;
            if (blockerTip != null) blockerTip.style.display = DisplayStyle.None;
            preview.Show(item);
            Refresh();
            ShowBlocker();
        }

        string BlockerText(ClothingItem blocker) => LocalizationHelper.GetLocalizedString("Clothing", "Clothing.BlockedBy", Text("Clothing." + blocker.ID));

        void ShowBlocker()
        {
            if (selection == null || blockerTip == null || !manager.Owns(selection.ID) || manager.IsEquipped(selection.ID)) return;
            var blocker = manager.GetBlocker(selection.ID);
            if (blocker == null) return;
            blockerTip.text = BlockerText(blocker);
            blockerTip.style.display = DisplayStyle.Flex;
            hideTip?.Pause();
            hideTip = blockerTip.schedule.Execute(() => blockerTip.style.display = DisplayStyle.None).StartingIn(3000);
        }

        void Apply()
        {
            if (selection == null) return;
            if (manager.IsEquipped(selection.ID))
            {
                manager.Toggle(selection.ID);
                preview.Show(null);
            }
            else if (manager.Owns(selection.ID)) manager.Equip(selection.ID);
            else manager.Buy(selection.ID);
        }

        void Refresh()
        {
            if (action == null) return;
            wallet ??= new ShopMoneyDisplay(balance, manager.Balance, compact: true);
            wallet.Set(manager.Balance);
            foreach (var (variants, card) in cards)
            {
                var item = variants == selectedProduct ? selection : Preferred(variants);
                card.Q<Image>().sprite = item.Icon;
                var blocker = manager.IsEquipped(item.ID) ? null : manager.GetBlocker(item.ID);
                card.tooltip = blocker == null ? Text("Clothing." + item.ID) : BlockerText(blocker);
                card.style.opacity = blocker == null ? 1 : .65f;
                card.EnableInClassList("selected", variants == selectedProduct);
                if (variants.Length > 1)
                {
                    int count = variants.Count(variant => manager.Owns(variant.ID));
                    card.Q<Label>(className: "color-count").text = count == 0 ? "" : $"{count}/{variants.Length}";
                }
                var offer = manager.OfferFor(item);
                card.Q<ShopSaleTag>().Show(offer, item.Price);
                card.Q(className: "coin").style.display = manager.Owns(item.ID) ? DisplayStyle.None : DisplayStyle.Flex;
                card.Q<Label>(className: "number").text = manager.IsEquipped(item.ID) ? Text("Clothing.Equipped")
                    : manager.Owns(item.ID) ? Text("Clothing.Equip") : (offer?.Price(item.Price) ?? item.Price).ToString();
            }
            foreach (var (variant, button) in swatches)
            {
                button.tooltip = Text("Clothing." + variant.ID);
                button.EnableInClassList("picked", variant == selection);
                button.Q<Label>().style.visibility = manager.Owns(variant.ID) ? Visibility.Visible : Visibility.Hidden;
            }
            actionArea.style.visibility = selection == null ? Visibility.Hidden : Visibility.Visible;
            if (selection == null) return;
            var owned = manager.Owns(selection.ID);
            var selectedOffer = manager.OfferFor(selection);
            int cost = selectedOffer?.Price(selection.Price) ?? selection.Price;
            priceTag.Show(selectedOffer, selection.Price);
            var affordable = owned || manager.Balance >= cost;
            var blockingItem = manager.IsEquipped(selection.ID) ? null : manager.GetBlocker(selection.ID);
            bool blocked = owned && blockingItem != null;
            price.style.display = owned ? DisplayStyle.None : DisplayStyle.Flex;
            amount.text = cost.ToString();
            action.text = Text(manager.IsEquipped(selection.ID) ? "Clothing.Remove" :
                owned ? "Clothing.Equip" : "Clothing.Buy");
            action.SetEnabled(affordable && !blocked);
            action.pickingMode = blocked ? PickingMode.Ignore : PickingMode.Position;
            action.tooltip = blocked ? BlockerText(blockingItem) : affordable ? Text("Clothing." + selection.ID) : Text("Shop.NotEnoughMoney");
        }

        void Hover(bool active)
        {
            hovering = active;
            foreach (var paw in paws.Values)
                paw.style.display = active ? DisplayStyle.Flex : DisplayStyle.None;
            if (!active && pulse != null)
            {
                pulse.style.opacity = 0;
                pulse = null;
            }
        }

        void LateUpdate()
        {
            if (PauseMenu.Blocked) return;
            if (!document) return;
            if (PauseMenu.TakeEscape()) { Close(); return; }
            var size = overlay.layout.size;
            if (!(size.x > 0 && size.y > 0)) return;
            if (opening) AnimateOpening(size);
            if (!hovering) return;
            foreach (var (category, paw) in paws)
            {
                var point = preview.Anchor(category);
                float offset = category switch
                {
                    ClothingCategory.Neck => -48,
                    ClothingCategory.Body => 44,
                    _ => 0
                };
                paw.style.left = Mathf.Clamp(point.x * portrait.layout.width + offset, 30, portrait.layout.width - 30) - 30;
                paw.style.top = Mathf.Clamp(point.y * portrait.layout.height, 30, portrait.layout.height - 30) - 30;
            }
            if (pulse == null) return;
            float phase = Mathf.Repeat(Time.unscaledTime, 1);
            pulse.style.scale = new Scale(Vector3.one * (1 + phase * .85f));
            pulse.style.opacity = 1 - phase;
        }

        void AnimateOpening(Vector2 size)
        {
            float elapsed = Time.unscaledTime - opened;
            float t = Mathf.SmoothStep(0, 1, (elapsed - .12f) / .34f);
            float scale = CloseButtonLayout.ReferenceScale(size);
            stage.style.scale = new Scale(Vector3.one * (scale * Mathf.Lerp(.08f, 1, t)));
            stage.style.translate = new Translate((origin.x - .5f) * size.x * (1-t), (origin.y - .5f) * size.y * (1-t));
            stage.style.opacity = t;
            if (blur)
            {
                var cam = blur.GetComponentInParent<Camera>();
                float height = cam.orthographicSize * 2;
                blur.transform.localScale = new Vector3(height * cam.aspect, height, 1);
            }
            int index = 0;
            foreach (var card in grid.contentContainer.Children().Take(6))
            {
                float progress = Mathf.SmoothStep(0, 1, (elapsed - .17f - index * .035f) / .32f);
                card.style.opacity = progress;
                card.style.translate = new Translate((index % 2 == 0 ? 105 : -105) * (1 - progress), 145 * (1 - progress));
                card.style.rotate = new Rotate(new Angle((index % 2 == 0 ? -12 : 12) * (1 - progress)));
                index++;
            }
            opening = elapsed < .7f;
        }

        public void Close()
        {
            if (!document) return;
            GameState.Instance.onStateChanged.RemoveListener(Close);
            manager.Changed -= Refresh;
            wallet?.Dispose();
            wallet = null;
            foreach (var (element, display) in hidden) element.style.display = display;
            hidden.Clear();
            if (blur)
            {
                Destroy(blur.sharedMaterial);
                Destroy(blur.sprite);
                Destroy(blur.gameObject);
            }
            Destroy(preview);
            Destroy(document.gameObject);
            document = null;
            action = null;
            hideTip?.Pause();
            hideTip = null;
            blockerTip = null;
            overlay = null;
            pulse = null;
            paws.Clear();
            cards.Clear();
            swatches.Clear();
            selectedProduct = null;
        }

        void OnDisable()
        {
            Close();
            Instance = null;
        }
    }
}
