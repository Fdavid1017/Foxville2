using System.Collections;
using System.Collections.Generic;
using UI.RoomControllers;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UIElements;

namespace MainGame
{
    public sealed class SmoothieBlenderController : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] GameObject shop;
        [SerializeField] UIDocument roomControls;
        [SerializeField] UIDocument statsUI;
        readonly List<string> selection = new();
        readonly List<(VisualElement icon, Vector2 rest, float start)> drops = new();
        readonly List<(VisualElement element, StyleEnum<DisplayStyle> display)> hiddenNavigation = new();
        ConsumablesInventoryManager inventory;
        SpriteRenderer worldBlender;
        SpriteRenderer backgroundBlur;
        Coroutine entrance;
        PanelSettings panel;
        VisualElement root, shade, stage, machine, outline, jar, ghost, stream, glass, glassFill, filledGlass;
        ScrollView ingredients;
        Label heading, count, status, mixLabel;
        Button close, power;
        bool opened, blending, failed, dragged;
        int pointer = -1;
        int sourceSlot;
        string sourceItem, finishedId;
        Vector2 press, streamStart;
        float liquidAmount, liquidPhase, streamWidth;
        Color liquidColor;

        static string T(string key, params object[] args) =>
            LocalizationHelper.GetLocalizedString("Consumables", "Smoothie." + key, args);

        public void OnPointerClick(PointerEventData evt)
        {
            if (opened || PauseMenu.Blocked || evt.button != PointerEventData.InputButton.Left ||
                GameState.Instance.CurrentRoom != Room.Kitchen || (shop != null && shop.activeInHierarchy) ||
                KitchenConsumablesController.Instance?.HasDraggedItem == true) return;

            if (root == null) Build();
            opened = true;
            shade.style.display = DisplayStyle.Flex;
            KitchenConsumablesController.Instance?.HideFoodDetails();
            backgroundBlur = ConsumablesShopUIController.CreateBackgroundBlur(Camera.main);
            FrameOverlay(shade.layout.size);
            if (roomControls != null) HideNavigation(roomControls.rootVisualElement);
            if (statsUI != null) HideNavigation(statsUI.rootVisualElement.Q(className: "money-row"));
            var pauseMenu = FindFirstObjectByType<PauseMenu>();
            if (pauseMenu != null && pauseMenu.TryGetComponent<UIDocument>(out var pauseDocument))
                HideNavigation(pauseDocument.rootVisualElement.Q("pause"));
            LocalizationSettings.SelectedLocaleChanged += UpdateLocale;
            inventory.onItemAdded.AddListener(StockChanged);
            inventory.onItemRemoved.AddListener(StockChanged);
            inventory.onItemModified.AddListener(StockChanged);
            UpdateLocale(null);
            close.Focus();
            entrance = StartCoroutine(MoveToCounter());
            FoxAudio.Play(FoxAudio.Cue.Tap);
        }

        void Update()
        {
            if (!opened) return;
            if (GameState.Instance.CurrentRoom != Room.Kitchen || (shop != null && shop.activeInHierarchy))
            {
                Close();
                return;
            }
            if (!PauseMenu.Blocked && PauseMenu.TakeEscape()) Close();
            if (PauseMenu.Blocked) CancelDrag();
            if (PauseMenu.Blocked || blending) return;

            for (var index = drops.Count - 1; index >= 0; index--)
            {
                var drop = drops[index];
                var t = (Time.unscaledTime - drop.start) / .32f;
                var fall = 1f - Mathf.Clamp01(t / .72f);
                var bounce = Mathf.Sin(Mathf.PI * Mathf.InverseLerp(.72f, 1f, t)) * 14f;
                drop.icon.style.translate = new Translate(drop.rest.x, drop.rest.y - 72f * fall * fall - bounce);
                if (t >= 1f) drops.RemoveAt(index);
            }
        }

        void OnDisable() => Close();

        void OnApplicationFocus(bool focused)
        {
            if (!focused) CancelDrag();
        }

        void OnDestroy()
        {
            if (panel != null) Destroy(panel);
        }

        void Build()
        {
            inventory = ConsumablesInventoryManager.Instance;
            worldBlender = GetComponent<SpriteRenderer>();
            var host = new GameObject("Smoothie workspace");
            host.SetActive(false);
            host.transform.SetParent(transform, false);
            panel = Instantiate(Resources.Load<PanelSettings>("MoonlightHudPanel"));
            panel.sortingOrder = 950;
            var document = host.AddComponent<UIDocument>();
            document.panelSettings = panel;
            host.SetActive(true);
            root = document.rootVisualElement;
            root.pickingMode = PickingMode.Ignore;
            root.styleSheets.Add(Resources.Load<StyleSheet>("Smoothie/Workspace"));
            shade = Element(root, "smoothie-shade");
            shade.style.display = DisplayStyle.None;
            var card = Element(shade, "smoothie-card");
            var pantry = Element(card, "smoothie-pantry");
            pantry.style.backgroundImage = new StyleBackground(Resources.Load<Texture2D>("Smoothie/Notebook"));
            heading = Label(pantry, "smoothie-heading");
            ingredients = new ScrollView();
            ingredients.AddToClassList("smoothie-ingredients");
            pantry.Add(ingredients);
            var worktop = Element(card, "smoothie-worktop");
            close = new Button(Close);
            close.AddToClassList("smoothie-close");
            close.AddToClassList(PawCursor.InteractableUssClassName);
            shade.Add(close);
            stage = Element(worktop, "smoothie-stage");
            Element(stage, "smoothie-counter", false);
            machine = Element(stage, "smoothie-machine", false);
            machine.style.backgroundImage = new StyleBackground(worldBlender.sprite);
            outline = Element(machine, "smoothie-outline", false);
            outline.style.backgroundImage = new StyleBackground(Resources.Load<Texture2D>("Smoothie/BlenderOutline"));
            jar = Element(machine, "smoothie-jar");
            jar.generateVisualContent += DrawLiquid;
            power = new Button(BeginBlend);
            power.AddToClassList("smoothie-power");
            power.AddToClassList(PawCursor.InteractableUssClassName);
            machine.Add(power);
            glass = Element(stage, "smoothie-glass", false);
            glass.style.backgroundImage = new StyleBackground(Resources.Load<Sprite>("Smoothie/Glass"));
            glassFill = Element(glass, "smoothie-glass-fill", false);
            filledGlass = Element(glassFill, "smoothie-filled-glass", false);
            stream = Element(stage, "smoothie-stream", false);
            stream.generateVisualContent += DrawStream;
            count = Label(stage, "smoothie-count");
            mixLabel = Label(stage, "smoothie-mix-label");
            status = Label(worktop, "smoothie-status");
            ghost = Element(shade, "smoothie-ghost", false);
            ghost.style.display = DisplayStyle.None;
            shade.RegisterCallback<GeometryChangedEvent>(evt => FrameOverlay(evt.newRect.size));
            root.RegisterCallback<PointerMoveEvent>(MoveDrag);
            root.RegisterCallback<PointerUpEvent>(EndDrag);
            root.RegisterCallback<PointerCancelEvent>(_ => CancelDrag());
            root.RegisterCallback<PointerCaptureOutEvent>(evt =>
            {
                if (evt.pointerId == pointer) CancelDrag();
            });
        }

        void FrameOverlay(Vector2 size)
        {
            if (size.x > 0f && size.y > 0f)
                CloseButtonLayout.Apply(close, CloseButtonLayout.ReferenceScale(size));
            if (backgroundBlur == null) return;
            var camera = backgroundBlur.GetComponentInParent<Camera>();
            var height = 2f * camera.orthographicSize;
            backgroundBlur.transform.localScale = new Vector3(height * camera.aspect, height, 1f);
        }

        static VisualElement Element(VisualElement parent, string css, bool pickable = true)
        {
            var element = new VisualElement { pickingMode = pickable ? PickingMode.Position : PickingMode.Ignore };
            element.AddToClassList(css);
            parent.Add(element);
            return element;
        }

        static Label Label(VisualElement parent, string css)
        {
            var label = new Label { pickingMode = PickingMode.Ignore };
            label.AddToClassList(css);
            parent.Add(label);
            return label;
        }

        void HideNavigation(VisualElement element)
        {
            if (element == null) return;
            hiddenNavigation.Add((element, element.style.display));
            element.style.display = DisplayStyle.None;
        }

        void UpdateLocale(Locale _)
        {
            heading.text = T("Ingredients");
            close.tooltip = T("Close");
            power.tooltip = T("Blend");
            mixLabel.text = power.tooltip;
            Refresh();
        }

        void StockChanged(string _)
        {
            if (!opened || blending) return;
            CancelDrag();
            var taken = new Dictionary<string, int>();
            selection.RemoveAll(id =>
            {
                var remaining = inventory.GetItemCount(id) - taken.GetValueOrDefault(id);
                taken[id] = taken.GetValueOrDefault(id) + 1;
                return remaining <= 0;
            });
            Refresh();
        }

        void Refresh()
        {
            var scrollOffset = ingredients.scrollOffset;
            ingredients.Clear();
            jar.Clear();
            drops.Clear();
            var hasStock = false;
            foreach (var entry in inventory.ConsumablesInventory)
            {
                if (entry.Value < 1 || !inventory.TryGetIngredient(entry.Key, out var item)) continue;
                hasStock = true;
                var available = entry.Value - selection.FindAll(id => id == item.ID).Count;
                var canAdd = !blending && SmoothieRecipe.CanAdd(item, entry.Value, selection);
                var row = new Button(() => TakeIngredient(item.ID));
                row.AddToClassList("smoothie-ingredient");
                row.AddToClassList(PawCursor.InteractableUssClassName);
                row.SetEnabled(canAdd);
                ingredients.Add(row);
                SetIcon(Element(row, "smoothie-ingredient-icon", false), item.Icon);
                Label(row, "smoothie-ingredient-name").text =
                    LocalizationHelper.GetLocalizedString("Consumables", "Item." + item.ID);
                Label(row, "smoothie-ingredient-amount").text = T("Quantity", available);
                row.RegisterCallback<PointerDownEvent>(evt => StartDrag(evt, item.ID, -1), TrickleDown.TrickleDown);
            }
            ingredients.scrollOffset = scrollOffset;

            for (var index = 0; index < selection.Count; index++)
            {
                var slot = index;
                var piece = new Button(() => ReturnIngredient(slot));
                piece.AddToClassList("smoothie-piece");
                piece.AddToClassList(PawCursor.InteractableUssClassName);
                piece.style.translate = new Translate(PiecePosition(slot).x, PiecePosition(slot).y);
                var item = inventory.GetItem(selection[slot]);
                SetIcon(piece, item.Icon);
                piece.tooltip = T("Remove", LocalizationHelper.GetLocalizedString("Consumables", "Item." + item.ID));
                piece.RegisterCallback<PointerDownEvent>(evt => StartDrag(evt, item.ID, slot), TrickleDown.TrickleDown);
                jar.Add(piece);
            }

            var ready = !blending && selection.Count >= SmoothieRecipe.MinIngredients;
            power.SetEnabled(ready);
            mixLabel.EnableInClassList("smoothie-ready", ready);
            count.text = T("Count", selection.Count, SmoothieRecipe.MaxIngredients);
            if (!blending)
                status.text = failed ? T("Failed") : hasStock ? T("Hint") : T("Empty");
        }

        static Vector2 PiecePosition(int slot) =>
            new(slot == 0 ? -13f : slot == 1 ? 14f : 0f, slot == 0 ? 1f : slot == 1 ? -14f : -34f);

        static void SetIcon(VisualElement element, Sprite icon) => element.style.backgroundImage = new StyleBackground(icon);

        void TakeIngredient(string id)
        {
            if (blending || PauseMenu.Blocked || !inventory.TryGetIngredient(id, out var item) ||
                !SmoothieRecipe.CanAdd(item, inventory.GetItemCount(id), selection)) return;
            failed = false;
            selection.Add(id);
            Refresh();
            var index = selection.Count - 1;
            var piece = jar[index];
            var position = PiecePosition(index);
            piece.style.translate = new Translate(position.x, position.y - 72f);
            drops.Add((piece, position, Time.unscaledTime));
            FoxAudio.Play(FoxAudio.Cue.Bubble, .62f);
        }

        void ReturnIngredient(int index)
        {
            if (blending || PauseMenu.Blocked || index >= selection.Count) return;
            selection.RemoveAt(index);
            failed = false;
            Refresh();
            FoxAudio.Play(FoxAudio.Cue.Place, .40f);
        }

        void StartDrag(PointerDownEvent evt, string id, int slot)
        {
            if (pointer != -1 || blending || PauseMenu.Blocked || evt.button != 0) return;
            pointer = evt.pointerId;
            sourceItem = id;
            sourceSlot = slot;
            press = evt.position;
            dragged = false;
            SetIcon(ghost, inventory.GetItem(id).Icon);
            root.CapturePointer(pointer);
            evt.StopImmediatePropagation();
        }

        void MoveDrag(PointerMoveEvent evt)
        {
            if (evt.pointerId != pointer) return;
            dragged |= ((Vector2)evt.position - press).sqrMagnitude > 64;
            if (!dragged) return;
            var local = shade.WorldToLocal((Vector2)evt.position);
            ghost.style.display = DisplayStyle.Flex;
            ghost.style.left = local.x - 26f;
            ghost.style.top = local.y - 26f;
            outline.EnableInClassList("smoothie-drop-target", sourceSlot < 0 && jar.worldBound.Contains(evt.position));
            evt.StopPropagation();
        }

        void EndDrag(PointerUpEvent evt)
        {
            if (evt.pointerId != pointer) return;
            var inJar = jar.worldBound.Contains(evt.position);
            var slot = sourceSlot;
            var id = sourceItem;
            var moved = dragged || ((Vector2)evt.position - press).sqrMagnitude > 64;
            CancelDrag();
            if (slot < 0 && (inJar || !moved)) TakeIngredient(id);
            if (slot >= 0 && (!inJar || !moved)) ReturnIngredient(slot);
            evt.StopPropagation();
        }

        void CancelDrag()
        {
            if (pointer < 0) return;
            var previous = pointer;
            pointer = -1;
            root.ReleasePointer(previous);
            ghost.style.display = DisplayStyle.None;
            outline.RemoveFromClassList("smoothie-drop-target");
        }

        void BeginBlend()
        {
            if (blending || PauseMenu.Blocked || selection.Count < SmoothieRecipe.MinIngredients) return;
            CancelDrag();
            FinishEntrance();
            blending = true;
            if (!inventory.TryBlend(selection, out var id, out var recipe))
            {
                blending = false;
                failed = true;
                StockChanged(null);
                return;
            }

            finishedId = id;
            selection.Clear();
            Refresh();
            count.text = T("Count", recipe.ingredients.Length, SmoothieRecipe.MaxIngredients);
            ColorUtility.TryParseHtmlString(recipe.color, out liquidColor);
            SetIcon(filledGlass, inventory.GetSmoothieCup(recipe.color));
            StartCoroutine(BlendAndPour(recipe));
        }

        IEnumerator MoveToCounter()
        {
            machine.style.opacity = 0f;
            yield return null;
            var camera = Camera.main;
            if (camera != null)
            {
                var screen = camera.WorldToScreenPoint(transform.position);
                var projected = RuntimePanelUtils.ScreenToPanel(root.panel, new Vector2(screen.x, Screen.height - screen.y));
                var from = projected - machine.worldBound.center;
                worldBlender.enabled = false;
                machine.style.opacity = 1f;
                for (var time = 0f; time < .32f; time += Time.unscaledDeltaTime)
                {
                    var t = Mathf.SmoothStep(0f, 1f, time / .32f);
                    var offset = from * (1f - t) + Vector2.up * (-25f * Mathf.Sin(Mathf.PI * t));
                    var scale = Mathf.Lerp(.23f, 1f, t);
                    machine.style.translate = new Translate(offset.x, offset.y);
                    machine.style.scale = new Scale(new Vector3(scale, scale, 1f));
                    yield return null;
                }
            }
            entrance = null;
            FinishEntrance();
        }

        void FinishEntrance()
        {
            if (entrance != null) StopCoroutine(entrance);
            entrance = null;
            worldBlender.enabled = false;
            machine.style.opacity = 1f;
            machine.style.scale = new Scale(Vector3.one);
            machine.style.translate = new Translate(0, 0);
        }

        IEnumerator BlendAndPour(SmoothieRecipe recipe)
        {
            var full = recipe.ingredients.Length == 3 ? .89f : .65f;
            liquidAmount = full;
            status.text = T("Blending");
            FoxAudio.Play(FoxAudio.Cue.Boost, .48f);
            var nextAgitation = .32f;
            for (var time = 0f; time < 1.28f; time += Time.deltaTime)
            {
                if (time >= nextAgitation)
                {
                    FoxAudio.Play(FoxAudio.Cue.Scrub, .35f, .20f);
                    nextAgitation += .28f;
                }
                liquidPhase = time * 28f;
                jar.MarkDirtyRepaint();
                machine.style.translate = new Translate(Mathf.Sin(time * 61f) * 2.7f, Mathf.Sin(time * 42f) * 1.8f);
                yield return null;
            }

            machine.style.translate = new Translate(0, 0);
            glass.style.opacity = 1f;
            status.text = T("Pouring");
            for (var time = 0f; time < .32f; time += Time.deltaTime)
            {
                machine.style.rotate = new Rotate(Mathf.SmoothStep(0f, -39f, time / .32f));
                yield return null;
            }

            FoxAudio.Play(FoxAudio.Cue.Splash, .65f);
            for (var time = 0f; time < .76f; time += Time.deltaTime)
            {
                var t = time / .76f;
                streamStart = stage.WorldToLocal(machine.LocalToWorld(new Vector2(6f, 68f)));
                streamWidth = Mathf.Sin(t * Mathf.PI) * 10f;
                stream.MarkDirtyRepaint();
                liquidAmount = full * (1f - t);
                liquidPhase += Time.deltaTime * 9f;
                jar.MarkDirtyRepaint();
                glassFill.style.height = 110f * t;
                yield return null;
            }

            liquidAmount = streamWidth = 0f;
            glassFill.style.height = 110f;
            stream.MarkDirtyRepaint();
            jar.MarkDirtyRepaint();
            machine.style.rotate = new Rotate(0);
            status.text = T("Ready");
            yield return new WaitForSeconds(.4f);
            Close();
        }

        void DrawLiquid(MeshGenerationContext context)
        {
            if (liquidAmount <= 0f) return;
            var painter = context.painter2D;
            var y = Mathf.Lerp(143f, 22f, liquidAmount);
            var wave = Mathf.Sin(liquidPhase) * 10f * liquidAmount;
            painter.fillColor = Color.Lerp(liquidColor, new Color(.22f, .11f, .07f), .18f);
            painter.BeginPath();
            painter.MoveTo(new Vector2(15f, y));
            painter.BezierCurveTo(new Vector2(54f, y + wave), new Vector2(119f, y - wave), new Vector2(145f, y - 2f));
            painter.LineTo(new Vector2(129f, 144f));
            painter.BezierCurveTo(new Vector2(109f, 158f), new Vector2(53f, 158f), new Vector2(32f, 146f));
            painter.ClosePath();
            painter.Fill();
            painter.fillColor = Color.Lerp(liquidColor, new Color(1f, .91f, .73f), .24f);
            painter.BeginPath();
            painter.MoveTo(new Vector2(15f, y));
            painter.BezierCurveTo(new Vector2(49f, y - 15f + wave), new Vector2(120f, y - 15f - wave), new Vector2(145f, y - 2f));
            painter.BezierCurveTo(new Vector2(115f, y + 13f - wave), new Vector2(52f, y + 13f + wave), new Vector2(15f, y));
            painter.ClosePath();
            painter.Fill();
        }

        void DrawStream(MeshGenerationContext context)
        {
            if (streamWidth <= 0f) return;
            var painter = context.painter2D;
            var end = new Vector2(103f, 284f);
            painter.strokeColor = liquidColor;
            painter.lineWidth = streamWidth;
            painter.lineCap = LineCap.Round;
            painter.BeginPath();
            painter.MoveTo(streamStart);
            painter.BezierCurveTo(streamStart + new Vector2(-14f, 29f), end + new Vector2(0f, -48f), end);
            painter.Stroke();
        }

        void Close()
        {
            if (!opened) return;
            StopAllCoroutines();
            entrance = null;
            worldBlender.enabled = true;
            CancelDrag();
            opened = blending = failed = false;
            selection.Clear();
            drops.Clear();
            LocalizationSettings.SelectedLocaleChanged -= UpdateLocale;
            inventory.onItemAdded.RemoveListener(StockChanged);
            inventory.onItemRemoved.RemoveListener(StockChanged);
            inventory.onItemModified.RemoveListener(StockChanged);
            shade.style.display = DisplayStyle.None;
            if (backgroundBlur != null)
            {
                backgroundBlur.enabled = false;
                Destroy(backgroundBlur.sprite);
                Destroy(backgroundBlur.sharedMaterial);
                Destroy(backgroundBlur.gameObject);
                backgroundBlur = null;
            }
            foreach (var (element, display) in hiddenNavigation) element.style.display = display;
            hiddenNavigation.Clear();
            machine.style.rotate = new Rotate(0);
            machine.style.translate = new Translate(0, 0);
            machine.style.scale = new Scale(Vector3.one);
            glass.style.opacity = 0f;
            glassFill.style.height = 0f;
            liquidAmount = streamWidth = 0f;
            stream.MarkDirtyRepaint();
            jar.MarkDirtyRepaint();
            if (finishedId == null) return;
            KitchenConsumablesController.Instance?.Spotlight(finishedId);
            finishedId = null;
        }
    }
}
