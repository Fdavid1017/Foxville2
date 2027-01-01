using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using MainGame;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UIElements;

namespace UI.RoomControllers
{
    [RequireComponent(typeof(UIDocument))]
    public class ConsumablesShopUIController : MonoBehaviour
    {
        const string ShopTable = "Main";
        const string ConsumablesTable = "Consumables";
        const string SelectedClass = "is-selected";
        const float StageWidth = 1672f;
        const float StageHeight = 941f;

        public ConsumablesInventoryManager InventoryManager;
        [SerializeField] UIDocument[] roomHud = Array.Empty<UIDocument>();

        readonly List<(ConsumableItem item, Button button, Label name, Label price, ShopSaleTag tag, Label[] effects)> products = new();
        SaveController<DailyOffers> saleSave;
        DailyOffers sales;
        ShopSaleTag detailTag;
        readonly List<(VisualElement row, Label value)> detailEffects = new();
        readonly List<(VisualElement element, StyleEnum<DisplayStyle> display)> hiddenHud = new();

        UIDocument document;
        VisualElement overlay, stage, walletSlot, detail, detailIcon;
        ScrollView categories, productList;
        Button closeButton, buyButton, selectedCategory;
        Label balance, detailName, buyPrice, feedback;
        ShopMoneyDisplay wallet;
        VisualElement hungerIcon, moodIcon, energyIcon;
        PetStatsBase petStats;
        GameState gameState;
        Transform pet;
        Camera roomCamera;
        SpriteRenderer backgroundBlur;
        Vector3 petRestPosition;
        ConsumableItem selection;
        IVisualElementScheduledItem feedbackTimer;
        string emptyText, unaffordableText, purchasedText;
        bool purchaseConfirmed;
        CultureInfo numberCulture = CultureInfo.InvariantCulture;

        void OnEnable()
        {
            document = GetComponent<UIDocument>();
            var root = document.rootVisualElement;
            overlay = root.Q("ShopOverlay");
            stage = root.Q("ShopStage");
            stage.style.width = StageWidth;
            stage.style.height = StageHeight;
            categories = root.Q<ScrollView>("CategoryList");
            productList = root.Q<ScrollView>("ProductList");
            detail = root.Q("Detail");
            detailIcon = root.Q("DetailIcon");
            detailName = root.Q<Label>("DetailName");
            closeButton = Interactive(root.Q<Button>("CloseButton"));
            buyButton = Interactive(root.Q<Button>("BuyButton"));
            buyPrice = root.Q<Label>("BuyPrice");
            balance = root.Q<Label>("Balance");
            walletSlot = root.Q("WalletSlot");
            feedback = root.Q<Label>("Feedback");
            hungerIcon = root.Q("ShopHunger");
            moodIcon = root.Q("ShopMood");
            energyIcon = root.Q("ShopEnergy");

            var statsContainer = root.Q("DetailStats");
            detailEffects.Add(CreateDetailEffect(statsContainer, "Hunger"));
            detailEffects.Add(CreateDetailEffect(statsContainer, "Mood"));
            detailEffects.Add(CreateDetailEffect(statsContainer, "Fatigue"));

            Bind(ShopTable, "Shop.Title", text => root.Q<Label>("ShopTitle").text = text);
            Bind(ShopTable, "Shop.Buy", text => root.Q<Label>("BuyLabel").text = text);
            Bind(ShopTable, "Shop.Close", text => closeButton.tooltip = text);
            Bind(ShopTable, "Shop.Wallet", text => balance.parent.tooltip = text);
            Bind(ShopTable, "Shop.Empty", text => { emptyText = text; RefreshFeedback(); });
            Bind(ShopTable, "Shop.NotEnoughMoney", text => { unaffordableText = text; RefreshFeedback(); });
            Bind(ShopTable, "Shop.Purchased", text => { purchasedText = text; RefreshFeedback(); });

            var petController = PetController.Instance;
            petStats = petController.PetStats;
            pet = petController.transform;
            petRestPosition = pet.localPosition;
            roomCamera = Camera.main;
            backgroundBlur = CreateBackgroundBlur(roomCamera);
            gameState = GameState.Instance;
            gameState.onStateChanged.AddListener(CloseWhenLeavingKitchen);
            foreach (var hudDocument in roomHud)
            {
                var hud = hudDocument != null ? hudDocument.rootVisualElement : null;
                if (hud == null) continue;
                hiddenHud.Add((hud, hud.style.display));
                hud.style.display = DisplayStyle.None;
            }

            var manager = new InventoryItemManager<ConsumableItem>(ConsumableItem.ConsumableItemJsonPath);
            saleSave = new SaveController<DailyOffers>($"{Application.persistentDataPath}/ConsumableOffers.json");
            try
            {
                saleSave.Load(out sales, warnIfMissing: false);
            }
            catch (Newtonsoft.Json.JsonException exception)
            {
                Debug.LogWarning($"Consumable offers: {exception.Message}");
                sales = null;
            }
            sales ??= new DailyOffers();
            if (sales.Refresh(DateTime.UtcNow, manager.Items.Keys, 3, 2))
                saleSave.Save(sales);
            detailTag = new ShopSaleTag(true);
            detail.Add(detailTag);
            foreach (var item in manager.Items.Values.OrderBy(InitialOrder))
                CreateProduct(item);

            var all = CreateCategory(categories, ShopTable, "Shop.All");
            var food = CreateCategory(categories, ShopTable, "Shop.Food");
            var drinks = CreateCategory(categories, ConsumablesTable, nameof(ConsumableCategory.Drink));
            all.clicked += () => SelectCategory(all, _ => true);
            food.clicked += () => SelectCategory(food, item => item.Category != ConsumableCategory.Drink);
            drinks.clicked += () => SelectCategory(drinks, item => item.Category == ConsumableCategory.Drink);

            closeButton.clicked += CloseShop;
            buyButton.clicked += BuySelection;
            overlay.RegisterCallback<GeometryChangedEvent>(Resize);
            petStats.onStatChanged.AddListener(RefreshStats);
            SetNumberCulture(LocalizationSettings.SelectedLocale);
            SelectCategory(all, _ => true, preferred: "coffee");
            SetFraming(overlay.layout.size);
        }

        void OnDisable()
        {
            gameState?.onStateChanged.RemoveListener(CloseWhenLeavingKitchen);
            petStats?.onStatChanged.RemoveListener(RefreshStats);
            wallet?.Dispose();
            wallet = null;
            if (overlay != null) overlay.UnregisterCallback<GeometryChangedEvent>(Resize);
            if (closeButton != null) closeButton.clicked -= CloseShop;
            if (buyButton != null) buyButton.clicked -= BuySelection;
            feedbackTimer?.Pause();

            if (backgroundBlur != null)
            {
                backgroundBlur.enabled = false;
                Destroy(backgroundBlur.sprite);
                Destroy(backgroundBlur.sharedMaterial);
                Destroy(backgroundBlur.gameObject);
                backgroundBlur = null;
            }
            if (pet != null) pet.localPosition = petRestPosition;
            foreach (var (element, display) in hiddenHud) element.style.display = display;
            hiddenHud.Clear();

            gameState = null;
            pet = null;
            roomCamera = null;
            petStats = null;
            selectedCategory = null;
            selection = null;
            purchaseConfirmed = false;
            emptyText = unaffordableText = purchasedText = null;
            products.Clear();
            detailEffects.Clear();
        }

        static int InitialOrder(ConsumableItem item) => item.ID switch
        {
            "pizza" => 0,
            "coffee" => 1,
            "pretzel" => 2,
            _ => 3
        };

        void Resize(GeometryChangedEvent evt) => SetFraming(evt.newRect.size);

        public static SpriteRenderer CreateBackgroundBlur(Camera roomCamera)
        {
            if (roomCamera == null) return null;
            var shader = Resources.Load<Shader>("ShopBackgroundBlur");
            if (shader == null || !shader.isSupported) return null;

            var texture = Texture2D.whiteTexture;
            var backgroundBlur = new GameObject("Shop Background Blur").AddComponent<SpriteRenderer>();
            backgroundBlur.sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
                new Vector2(0.5f, 0.5f), texture.width, 0, SpriteMeshType.FullRect);
            backgroundBlur.sharedMaterial = new Material(shader);
            backgroundBlur.sortingOrder = short.MinValue;
            backgroundBlur.transform.SetParent(roomCamera.transform, false);
            backgroundBlur.transform.localPosition = Vector3.forward * (roomCamera.nearClipPlane + 0.1f);
            return backgroundBlur;
        }

        void SetFraming(Vector2 area)
        {
            var scale = Mathf.Min(area.x / StageWidth, area.y / StageHeight);
            if (scale > 0 && !float.IsInfinity(scale))
            {
                stage.style.scale = new Scale(new Vector3(scale, scale, 1));
                CloseButtonLayout.Apply(closeButton, CloseButtonLayout.ReferenceScale(area), walletSlot);
            }
            if (roomCamera == null) return;

            var height = 2f * roomCamera.orthographicSize;
            if (backgroundBlur != null)
                backgroundBlur.transform.localScale = new Vector3(height * roomCamera.aspect, height, 1);

            const float viewportOffset = 0.315f;
            var worldOffset = roomCamera.transform.right *
                (viewportOffset * 2f * roomCamera.orthographicSize * roomCamera.aspect);
            var localOffset = pet.parent != null ? pet.parent.InverseTransformVector(worldOffset) : worldOffset;
            pet.localPosition = petRestPosition + localOffset;
        }

        void Bind(string table, string key, Action<string> callback)
        {
            callback(LocalizationHelper.GetLocalizedString(table, key));
        }

        static T Styled<T>(T element, string className) where T : VisualElement
        {
            element.AddToClassList(className);
            return element;
        }

        static Button Interactive(Button button)
        {
            return Styled(button, PawCursor.InteractableUssClassName);
        }

        Button CreateCategory(ScrollView container, string table, string key)
        {
            var button = Styled(Interactive(new Button()), "shop-category");
            container.Add(button);
            Bind(table, key, text => button.text = text);
            return button;
        }

        void CreateProduct(ConsumableItem item)
        {
            var button = Styled(Interactive(new Button(() => Select(item))), "shop-product");
            button.name = item.ID;
            var icon = Styled(new VisualElement(), "shop-product-icon");
            icon.style.backgroundImage = new StyleBackground(item.Icon);
            var info = Styled(new VisualElement(), "shop-product-info");
            var name = Styled(new Label(), "shop-product-name");
            var effects = Styled(new VisualElement(), "shop-product-effects");
            var values = new[]
            {
                CreateEffect(effects, "Hunger", item.HungerModifier),
                CreateEffect(effects, "Mood", item.MoodModifier),
                CreateEffect(effects, "Fatigue", item.FatigueModifier)
            };
            info.Add(name);
            info.Add(effects);

            var price = Styled(new VisualElement(), "shop-product-price");
            price.Add(Styled(new VisualElement(), "shop-coin"));
            var value = new Label();
            price.Add(value);
            button.Add(icon);
            button.Add(info);
            button.Add(price);
            productList.Add(button);
            var tag = new ShopSaleTag(true);
            if (effects.childCount == 3 && sales.Find(item.ID) != null)
                button.AddToClassList("compact-effects");
            button.Add(tag);
            products.Add((item, button, name, value, tag, values));
            Bind(ConsumablesTable, $"Item.{item.ID}", text =>
            {
                name.text = text;
                if (selection == item) detailName.text = text;
            });
        }

        Label CreateEffect(VisualElement parent, string stat, int change)
        {
            if (change == 0) return null;

            var effect = Styled(new VisualElement(), "shop-effect");
            var icon = Styled(new VisualElement(), $"shop-icon-{stat.ToLowerInvariant()}");
            var value = Styled(new Label(), "shop-effect-value");
            value.EnableInClassList("is-negative", change < 0);
            effect.Add(icon);
            effect.Add(value);
            parent.Add(effect);
            Bind(ShopTable, $"Shop.{stat}", text => effect.tooltip = text);
            return value;
        }

        (VisualElement row, Label value) CreateDetailEffect(VisualElement parent, string stat)
        {
            var row = Styled(new VisualElement(), "shop-detail-effect");
            var icon = Styled(new VisualElement(), "shop-detail-effect-icon");
            icon.AddToClassList($"shop-icon-{stat.ToLowerInvariant()}");
            var name = Styled(new Label(), "shop-detail-effect-name");
            var value = Styled(new Label(), "shop-detail-effect-value");
            row.Add(icon);
            row.Add(name);
            row.Add(value);
            parent.Add(row);
            Bind(ShopTable, $"Shop.{stat}", text => name.text = text);
            return (row, value);
        }

        void SelectCategory(Button category, Predicate<ConsumableItem> matches, string preferred = null)
        {
            selectedCategory?.RemoveFromClassList(SelectedClass);
            selectedCategory = category;
            category.AddToClassList(SelectedClass);
            ConsumableItem first = null;
            ConsumableItem preferredItem = null;
            foreach (var row in products)
            {
                var visible = matches(row.item);
                row.button.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
                if (!visible) continue;

                first ??= row.item;
                if (row.item.ID == preferred) preferredItem = row.item;
            }

            productList.scrollOffset = Vector2.zero;
            Select(preferredItem ?? first);
        }

        void Select(ConsumableItem item)
        {
            selection = item;
            purchaseConfirmed = false;
            feedbackTimer?.Pause();
            foreach (var row in products)
            {
                row.button.EnableInClassList(SelectedClass, row.item == item);
                if (row.item == item) detailName.text = row.name.text;
            }

            detail.style.display = item != null ? DisplayStyle.Flex : DisplayStyle.None;
            if (item != null) detailIcon.style.backgroundImage = new StyleBackground(item.Icon);
            RefreshDetail();
            RefreshStats(petStats);
        }

        int Price(ConsumableItem item) => sales.Find(item.ID)?.Price(item.Price) ?? item.Price;

        void BuySelection()
        {
            var item = selection;
            if (item == null) return;
            int price = Price(item);
            if (petStats.Money < price) return;

            InventoryManager.AddItem(item.ID);
            var offer = sales.Find(item.ID);
            if (offer != null)
            {
                offer.Remaining--;
                saleSave.Save(sales);
                var row = products.Find(product => product.item == item);
                row.price.text = Price(item).ToString("N0", numberCulture);
                row.tag.Show(sales.Find(item.ID), item.Price);
                if (offer.Remaining == 0) row.button.RemoveFromClassList("compact-effects");
                RefreshDetail();
            }
            FoxAudio.Play(FoxAudio.Cue.Coin);
            MoneyFeedback.MarkShopTransaction(petStats.Money, petStats.Money - price);
            petStats.Money -= price;
            purchaseConfirmed = true;
            RefreshFeedback();
            feedbackTimer?.Pause();
            feedbackTimer = feedback.schedule.Execute(() =>
            {
                purchaseConfirmed = false;
                RefreshFeedback();
            }).StartingIn(2000);
        }

        void CloseShop() => gameObject.SetActive(false);

        void CloseWhenLeavingKitchen()
        {
            if (gameState.CurrentRoom != Room.Kitchen) CloseShop();
        }

        void SetNumberCulture(Locale locale)
        {
            numberCulture = locale?.Identifier.CultureInfo ?? CultureInfo.InvariantCulture;
            foreach (var row in products)
            {
                row.price.text = Price(row.item).ToString("N0", numberCulture);
                row.tag.Show(sales.Find(row.item.ID), row.item.Price);
                SetEffect(row.effects[0], row.item.HungerModifier);
                SetEffect(row.effects[1], row.item.MoodModifier);
                SetEffect(row.effects[2], row.item.FatigueModifier);
            }
            RefreshDetail();
            RefreshStats(petStats);
        }

        void SetEffect(Label label, int value)
        {
            if (label == null) return;
            var sign = value > 0 ? numberCulture.NumberFormat.PositiveSign : numberCulture.NumberFormat.NegativeSign;
            label.text = sign + Math.Abs(value).ToString(numberCulture);
        }

        void RefreshStats(PetStatsBase stats)
        {
            StatsUIController.SetStatIconState(hungerIcon, stats.Hunger);
            StatsUIController.SetStatIconState(moodIcon, stats.Mood);
            StatsUIController.SetStatIconState(energyIcon, stats.Fatigue);
            wallet ??= new ShopMoneyDisplay(balance, stats.Money);
            wallet.Set(stats.Money);
            if (selection != null)
            {
                int price = Price(selection);
                buyPrice.text = price.ToString("N0", numberCulture);
                buyButton.SetEnabled(stats.Money >= price);
            }
            RefreshFeedback();
        }

        void RefreshDetail()
        {
            if (selection == null) return;

            detailTag.Show(sales.Find(selection.ID), selection.Price);
            UpdateDetailEffect(detailEffects[0], selection.HungerModifier);
            UpdateDetailEffect(detailEffects[1], selection.MoodModifier);
            UpdateDetailEffect(detailEffects[2], selection.FatigueModifier);
        }

        void UpdateDetailEffect((VisualElement row, Label value) effect, int modifier)
        {
            effect.row.style.display = modifier == 0 ? DisplayStyle.None : DisplayStyle.Flex;
            if (modifier == 0) return;

            effect.value.EnableInClassList("is-negative", modifier < 0);
            SetEffect(effect.value, modifier);
        }

        void RefreshFeedback()
        {
            var unaffordable = selection != null && petStats != null && petStats.Money < Price(selection);
            feedback.text = selection == null ? emptyText : purchaseConfirmed ? purchasedText :
                unaffordable ? unaffordableText : string.Empty;
            feedback.style.display = string.IsNullOrEmpty(feedback.text) ? DisplayStyle.None : DisplayStyle.Flex;
            feedback.EnableInClassList("is-error", unaffordable && !purchaseConfirmed);
            feedback.EnableInClassList("is-success", purchaseConfirmed);
        }
    }
}
