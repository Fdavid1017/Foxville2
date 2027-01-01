using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MainGame
{
    public class KitchenConsumablesController : SingletonBehaviour<KitchenConsumablesController>,
        IBeginDragHandler, IDragHandler, IEndDragHandler, IScrollHandler
    {
        public GameObject consumableTableItemPrefab;
        public Transform scrollbarContentPanel;
        public ScrollRect scrollController;

        readonly List<ConsumableTableItemController> items = new();
        ConsumablesInventoryManager inventory;
        KitchenFeedingPresentation presentation;
        RectTransform tray;
        CanvasGroup navigation;
        Sprite disc;
        Sprite shadow;
        Camera worldCamera;
        Camera eventCamera;
        ConsumableTableItemController liftedItem;
        Vector2 pointer;
        Vector2 swipeStart;
        int? swipePointer;
        int foodPointer;
        float rotation;
        float targetRotation;
        bool stockChanged;
        bool trackingFood;
        KitchenFoodDetails foodDetails;
        ConsumableTableItemController describedItem;
        string spotlightId;

        internal bool HasDraggedItem => trackingFood;
        internal Vector2? LookTarget { get; private set; }

        void Start()
        {
            inventory = ConsumablesInventoryManager.Instance;
            var canvas = GetComponent<Canvas>();
            worldCamera = canvas.worldCamera != null ? canvas.worldCamera : Camera.main;
            var viewport = scrollController.viewport;
            var center = (Vector2)transform.InverseTransformPoint(viewport.TransformPoint(viewport.rect.center)) +
                         new Vector2(15f, -9f);
            scrollController.gameObject.SetActive(false);

            disc = KitchenFeedingPresentation.CreateDisc();
            shadow = KitchenFeedingPresentation.CreateDisc(10f);
            var art = Resources.Load<Sprite>("Feeding/ServingPlatter");
            CreateImage("Platter shadow", transform, center + Vector2.down * 13f,
                new Vector2(233f, 20f), shadow, new Color(.26f, .14f, .075f, .36f));
            var platter = CreateImage("Serving platter", transform, center, new Vector2(243f, 37f),
                art != null ? art : disc, art != null ? Color.white : new Color(.57f, .33f, .17f), true);
            tray = platter.rectTransform;
            if (art == null)
            {
                CreateImage("Glazed rim", tray, Vector2.up * 2f, new Vector2(239f, 34f),
                    disc, new Color(.46f, .55f, .38f));
                CreateImage("Glazed center", tray, Vector2.up * 3f, new Vector2(226f, 28f),
                    disc, new Color(.99f, .91f, .76f));
            }

            var navigationHost = new GameObject("Platter navigation", typeof(RectTransform), typeof(CanvasGroup));
            navigationHost.layer = gameObject.layer;
            navigationHost.transform.SetParent(transform, false);
            navigation = navigationHost.GetComponent<CanvasGroup>();
            CreateTurnButton(-1);
            CreateTurnButton(1);
            foodDetails = new KitchenFoodDetails(transform, inventory);
            presentation = new KitchenFeedingPresentation((RectTransform)transform, disc,
                gameObject.AddComponent<AudioSource>());
            inventory.onItemAdded.AddListener(StockChanged);
            inventory.onItemRemoved.AddListener(StockChanged);
            SpawnItems();
        }

        void OnDisable()
        {
            if (presentation == null) return;
            StopAllCoroutines();
            presentation.Clear();
            if (liftedItem != null) ClearInteraction();
            LookTarget = null;
            HideFoodDetails();
            foodDetails.Reset();
            swipePointer = null;
            rotation = targetRotation = Mathf.Round(targetRotation);
            ArrangeItems();
        }

        void OnApplicationFocus(bool focused)
        {
            if (focused || presentation == null) return;
            HideFoodDetails();
            if (trackingFood)
            {
                presentation.Clear();
                ClearInteraction();
            }

            if (!swipePointer.HasValue) return;
            swipePointer = null;
            targetRotation = Mathf.Round(rotation);
            ArrangeItems();
        }

        void OnDestroy()
        {
            foodDetails?.Dispose();
            if (inventory != null)
            {
                inventory.onItemAdded.RemoveListener(StockChanged);
                inventory.onItemRemoved.RemoveListener(StockChanged);
            }

            if (disc != null)
            {
                Destroy(disc.texture);
                Destroy(disc);
            }
            if (shadow != null)
            {
                Destroy(shadow.texture);
                Destroy(shadow);
            }
        }

        void StockChanged(string _) => stockChanged = true;

        internal void Spotlight(string itemId)
        {
            spotlightId = itemId;
            SpawnItems();
        }

        internal void DescribeItem(ConsumableTableItemController view)
        {
            if (PauseMenu.Blocked || swipePointer.HasValue || liftedItem != null ||
                GameState.Instance.CurrentRoom != Room.Kitchen) return;
            describedItem = view;
            foodDetails.Show(view.Item);
        }

        internal void ClearItemDescription(ConsumableTableItemController view)
        {
            if (describedItem == view) HideFoodDetails();
        }

        internal void HideFoodDetails()
        {
            describedItem = null;
            foodDetails?.Show(null);
        }

        public void SpawnItems()
        {
            if (inventory == null || liftedItem != null) return;

            var previousIndex = items.Count == 0 ? 0 : Wrap(Mathf.RoundToInt(targetRotation), items.Count);
            var selected = items.Count == 0 ? null : items[previousIndex];
            for (var index = items.Count - 1; index >= 0; index--)
            {
                var view = items[index];
                if (inventory.ConsumablesInventory.TryGetValue(view.Item.ID, out var remaining) && remaining > 0) continue;
                ClearItemDescription(view);
                items.RemoveAt(index);
                view.gameObject.SetActive(false);
                Destroy(view.gameObject);
            }

            foreach (var entry in inventory.ConsumablesInventory)
            {
                if (entry.Value < 1 || items.Exists(view => view.Item.ID == entry.Key)) continue;
                var item = inventory.GetItem(entry.Key);
                var view = Instantiate(consumableTableItemPrefab, tray)
                    .GetComponent<ConsumableTableItemController>();
                view.name = item.ID;
                view.Initialize(this, item, shadow);
                view.gameObject.SetActive(true);
                items.Add(view);
            }

            var spotlight = spotlightId == null ? null : items.Find(view => view.Item.ID == spotlightId);
            var selectedIndex = items.IndexOf(spotlight != null ? spotlight : selected);
            rotation = targetRotation = items.Count <= 3 ? 0f :
                selectedIndex >= 0 ? selectedIndex : Wrap(previousIndex, items.Count);
            spotlightId = null;
            RefreshNavigation(!PauseMenu.Blocked && GameState.Instance.CurrentRoom == Room.Kitchen);
            stockChanged = false;
            ArrangeItems();
        }

        void LateUpdate()
        {
            var paused = PauseMenu.Blocked;
            var inKitchen = GameState.Instance.CurrentRoom == Room.Kitchen;
            if (paused || !inKitchen) HideFoodDetails();
            foodDetails.Tick();
            RefreshNavigation(inKitchen && !paused);
            if (paused) return;
            if (trackingFood)
            {
                if (inKitchen)
                {
                    UpdateDrag(false);
                }
                else
                {
                    presentation.Clear();
                    ClearInteraction();
                }
            }
            if (liftedItem != null) return;
            if (stockChanged) SpawnItems();

            if (swipePointer == null && !Mathf.Approximately(rotation, targetRotation))
            {
                rotation = Mathf.MoveTowards(rotation, targetRotation, 5.5f * Time.unscaledDeltaTime);
                ArrangeItems();
            }
            else if (swipePointer == null && LookTarget.HasValue)
            {
                LookTarget = null;
            }
        }

        void ArrangeItems()
        {
            var count = items.Count;
            for (var index = 0; index < count; index++)
            {
                var offset = count <= 3 ? index - (count - 1) * .5f :
                    Mathf.Repeat(index - rotation + count * .5f, count) - count * .5f;
                var angle = offset * .69f;
                var depth = Mathf.Clamp01((1f - Mathf.Cos(angle)) * 1.1f);
                var distance = Mathf.Abs(offset);
                var visibility = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(1.32f, 2f, distance));
                var position = new Vector2(Mathf.Sin(angle) * 112f, 9f + depth * 13f);
                var scale = Mathf.Lerp(1.07f, .67f, depth);
                items[index].SetPlacement(position, scale, visibility,
                    distance <= 1.1f && swipePointer == null && Mathf.Abs(rotation - targetRotation) < .15f);

                if (count > 3 && index == Wrap(Mathf.RoundToInt(targetRotation), count) &&
                    (swipePointer.HasValue || Mathf.Abs(rotation - targetRotation) > .01f) && worldCamera != null)
                    LookTarget = worldCamera.WorldToScreenPoint(items[index].IconPosition);
            }
        }

        void RefreshNavigation(bool active)
        {
            bool available = active && items.Count > 3 && liftedItem == null && !swipePointer.HasValue;
            navigation.interactable = navigation.blocksRaycasts = available;
            navigation.alpha = available ? 1f : .45f;
        }

        void CreateTurnButton(int direction)
        {
            var button = CreateImage(direction < 0 ? "Turn left" : "Turn right", navigation.transform,
                tray.anchoredPosition + new Vector2(direction * 140f, 1f), new Vector2(30f, 30f),
                disc, new Color(.36f, .44f, .27f));
            var inset = CreateImage("Inset", button.transform, Vector2.up * 1.8f, new Vector2(27f, 26f),
                disc, new Color(.81f, .87f, .63f));
            CreateImage("Glaze highlight", inset.transform, Vector2.up * 8f, new Vector2(12f, 2.4f),
                shadow, new Color(1f, .96f, .78f, .54f));
            for (var arm = -1; arm <= 1; arm += 2)
            {
                var stroke = CreateImage("Chevron", inset.transform, new Vector2(0f, arm * 3.3f),
                    new Vector2(10f, 2.7f), null, new Color(.22f, .30f, .17f));
                stroke.rectTransform.localEulerAngles = Vector3.forward * (-direction * arm * 42f);
            }

            var control = UI.FeedbackButton.AddTo(inset);
            var colors = control.colors;
            colors.highlightedColor = new Color(1f, 1f, .8f);
            colors.normalColor = new Color(.82f, .87f, .79f);
            control.colors = colors;
            control.onClick.AddListener(() => Turn(direction));
        }

        void Turn(int direction)
        {
            if (PauseMenu.Blocked || GameState.Instance.CurrentRoom != Room.Kitchen ||
                items.Count <= 3 || liftedItem != null || swipePointer.HasValue) return;
            HideFoodDetails();
            targetRotation = Mathf.Clamp(targetRotation + direction, rotation - 2f, rotation + 2f);
            targetRotation = Mathf.Round(targetRotation);
            ArrangeItems();
        }

        public void OnScroll(PointerEventData eventData)
        {
            var scroll = eventData.scrollDelta;
            var delta = Mathf.Abs(scroll.x) > Mathf.Abs(scroll.y) ? scroll.x : scroll.y;
            if (delta != 0f) Turn(delta > 0f ? -1 : 1);
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (items.Count <= 3 || liftedItem != null || swipePointer.HasValue ||
                eventData.button != PointerEventData.InputButton.Left) return;
            HideFoodDetails();
            swipePointer = eventData.pointerId;
            swipeStart = ToLocal(eventData.pressPosition, eventData.pressEventCamera);
            targetRotation = rotation;
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (swipePointer != eventData.pointerId) return;
            var position = ToLocal(eventData.position, eventData.pressEventCamera);
            rotation = targetRotation + (swipeStart.x - position.x) / 63f;
            ArrangeItems();
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (swipePointer != eventData.pointerId) return;
            swipePointer = null;
            targetRotation = Mathf.Round(rotation);
            ArrangeItems();
        }

        internal void BeginItemDrag(ConsumableTableItemController view, PointerEventData eventData)
        {
            if (liftedItem != null || swipePointer.HasValue || worldCamera == null ||
                GameState.Instance.CurrentRoom != Room.Kitchen ||
                eventData.button != PointerEventData.InputButton.Left) return;
            eventCamera = eventData.pressEventCamera;
            foodPointer = eventData.pointerId;
            FoxAudio.Play(FoxAudio.Cue.Place, .32f);
            HideFoodDetails();
            liftedItem = view;
            trackingFood = true;
            view.SetLifted(true);
            presentation.Lift(view.Item.Icon, ToLocal(worldCamera.WorldToScreenPoint(view.IconPosition), eventCamera));
            PetLoveDisplayController.Instance?.SetLoveEffectBasedOnConsumable(view.Item);
            MoveItemDrag(view, eventData);
        }

        internal void MoveItemDrag(ConsumableTableItemController view, PointerEventData eventData)
        {
            if (!trackingFood || view != liftedItem || foodPointer != eventData.pointerId) return;
            pointer = eventData.position;
        }

        internal void ReleaseItemDrag(ConsumableTableItemController view, PointerEventData eventData)
        {
            if (!trackingFood || view != liftedItem || foodPointer != eventData.pointerId) return;
            pointer = eventData.position;
            var accepted = GameState.Instance.CurrentRoom == Room.Kitchen && UpdateDrag(true);
            for (var index = 0; index < Input.touchCount; index++)
            {
                var touch = Input.GetTouch(index);
                if (touch.fingerId == foodPointer && touch.phase == TouchPhase.Canceled) accepted = false;
            }
            trackingFood = false;
            var mouth = MouthController.Instance;
            var item = view.Item;
            var stats = PetController.Instance != null ? PetController.Instance.PetStats : null;
            if (accepted && mouth != null && stats != null &&
                inventory.ConsumablesInventory.TryGetValue(item.ID, out var quantity) && quantity > 0)
            {
                inventory.AddItem(item.ID, -1);
                stats.UpdateByConsumable(item);
                StartCoroutine(presentation.React(item, mouth, () => ToLocal(
                    worldCamera.WorldToScreenPoint(mouth.FeedingAnchor), eventCamera), ClearInteraction));
            }
            else
            {
                ClearPose();
                StartCoroutine(presentation.ReturnTo(ToLocal(worldCamera.WorldToScreenPoint(view.IconPosition),
                    eventCamera), ClearInteraction));
            }
        }

        bool UpdateDrag(bool releasing)
        {
            var mouth = MouthController.Instance;
            var intended = ToLocal(pointer, eventCamera);
            var target = intended;
            if (mouth != null && mouth.isActiveAndEnabled)
            {
                var anchor = ToLocal(worldCamera.WorldToScreenPoint(mouth.FeedingAnchor), eventCamera);
                var offset = intended - anchor;
                var proximity = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(5f, 27f, offset.magnitude));
                var inReach = offset.magnitude <= 10f || mouth.ContainsPointer(worldCamera, pointer);
                mouth.SetFeedingPose(proximity > .09f || inReach);
                var aim = Vector2.ClampMagnitude(offset * .32f, 2.4f) * proximity;
                if (mouth.IsFeeding)
                {
                    var visualOffset = transform.TransformVector(aim);
                    mouth.SetFeedingMotion(visualOffset, Mathf.Lerp(.85f, 1.07f, proximity));
                }
                target = Vector2.Lerp(intended, anchor + aim, .82f * proximity);
                LookTarget = RectTransformUtility.WorldToScreenPoint(eventCamera, transform.TransformPoint(target));
                if (releasing) return inReach;
            }
            else
            {
                LookTarget = pointer;
            }

            if (!releasing) presentation.Follow(target);
            return false;
        }

        void ClearInteraction()
        {
            if (liftedItem != null) liftedItem.SetLifted(false);
            liftedItem = null;
            trackingFood = false;
            ClearPose();
        }

        void ClearPose()
        {
            LookTarget = null;
            PetLoveDisplayController.Instance?.DisableLoveEffect();
            MouthController.Instance?.SetFeedingPose(false);
        }

        Vector2 ToLocal(Vector2 position, Camera camera)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform, position, camera,
                out var local);
            return local;
        }

        static int Wrap(int index, int count) => (index % count + count) % count;

        internal static Image CreateImage(string name, Transform parent, Vector2 position, Vector2 size,
            Sprite sprite, Color color, bool acceptsInput = false)
        {
            var child = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            child.layer = parent.gameObject.layer;
            var image = child.GetComponent<Image>();
            var rect = image.rectTransform;
            rect.SetParent(parent, false);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            image.sprite = sprite;
            image.color = color;
            image.raycastTarget = acceptsInput;
            return image;
        }
    }
}
