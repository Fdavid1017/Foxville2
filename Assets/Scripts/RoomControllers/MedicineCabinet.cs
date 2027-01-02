using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;
using Button = UnityEngine.UI.Button;
using Image = UnityEngine.UI.Image;

namespace MainGame.RoomControllers
{
    internal sealed class MedicineCabinet : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        const float OpenBodyCenter = .636f;
        static readonly Vector2[] ShelfCenters = { new(OpenBodyCenter, .51f), new(OpenBodyCenter, .24f) };
        static readonly Vector2[] PackageSizes = { new(.15f, .19f), new(.18f, .15f) };
        static readonly Color HoverTint = new Color32(255, 232, 179, 255);
        static readonly Color DropTint = new Color32(202, 255, 164, 255);
        readonly List<(VisualElement root, StyleEnum<DisplayStyle> display)> hiddenDocuments = new();
        [SerializeField] Image[] packages = new Image[2];
        [SerializeField] SpriteRenderer[] shelfPackages = new SpriteRenderer[2];
        [SerializeField] Sprite[] doses = new Sprite[2];
        [SerializeField] Camera worldCamera;
        [SerializeField] SpriteRenderer cabinet, dim;
        [SerializeField] BoxCollider2D hitbox;
        [SerializeField] Sprite closed, open;
        [SerializeField] Vector2 cabinetCenter;
        [SerializeField] float cabinetScale;
        [SerializeField] GameObject overlay;
        [SerializeField] RectTransform panel;
        [SerializeField] Image cabinetArt, held, closeButton;
        Transform fox;
        Vector3 foxLocalPosition, foxLocalScale, foxCenterOffset;
        Vector2 foxSize;
        MouthController feedingMouth;
        int source = -1;
        int pointerId;
        Vector2 pointer, returnStart;
        float returnElapsed;
        float closeAt;
        bool hovering, dragging, returning;
        bool aiming;

        internal bool IsOpen => overlay != null && overlay.activeSelf;
        bool PetAwake => PetController.Instance != null &&
            PetController.Instance.PetStats != null && !PetController.Instance.PetStats.IsSleeping;

        void Awake()
        {
            for (int i = 0; i < packages.Length; i++)
                BindPackage(packages[i], i);
            closeButton.GetComponent<Button>().onClick.AddListener(Close);
        }

        internal void SetAvailable(bool available)
        {
            if (!available) Close();
            cabinet.enabled = !IsOpen;
            hitbox.enabled = available && cabinet.enabled && PetAwake;
            if (!hitbox.enabled && hovering) SetHovered(false);
        }

        void SetHovered(bool value)
        {
            hovering = value;
            var sprite = value ? open : closed;
            cabinet.sprite = sprite;
            var bounds = sprite.bounds;
            transform.localScale = Vector3.one * cabinetScale;
            float bodyX = value ? Mathf.Lerp(bounds.min.x, bounds.max.x, OpenBodyCenter) : bounds.center.x;
            transform.position = new Vector3(cabinetCenter.x - bodyX * cabinetScale,
                cabinetCenter.y - bounds.center.y * cabinetScale, transform.parent.position.z);
            hitbox.size = bounds.size;
            hitbox.offset = bounds.center;
            foreach (var package in shelfPackages) package.enabled = value;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (PetAwake && !IsOpen) SetHovered(true);
        }

        public void OnPointerExit(PointerEventData eventData) => SetHovered(false);

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left || !PetAwake || IsOpen) return;

            FoxAudio.Play(FoxAudio.Cue.Latch);
            fox = PetController.Instance.transform;
            foxLocalPosition = fox.localPosition;
            foxLocalScale = fox.localScale;
            var bounds = new Bounds(fox.position, Vector3.zero);
            bool found = false;
            foreach (var renderer in fox.GetComponentsInChildren<SpriteRenderer>())
            {
                if (!renderer.enabled || renderer.sprite == null || renderer.sortingLayerName != "Fox") continue;
                if (found) bounds.Encapsulate(renderer.bounds);
                else bounds = renderer.bounds;
                found = true;
            }
            foxCenterOffset = bounds.center - fox.position;
            foxSize = bounds.size;

            foreach (var document in FindObjectsByType<UIDocument>(FindObjectsSortMode.None))
            {
                if (document.TryGetComponent<PauseMenu>(out _)) continue;
                var root = document.rootVisualElement;
                if (root == null) continue;
                hiddenDocuments.Add((root, root.style.display));
                root.style.display = DisplayStyle.None;
            }

            overlay.SetActive(true);
            dim.enabled = true;
            foreach (var package in packages) package.enabled = true;
            SetAvailable(true);
            UpdateLayout();
        }

        void BindPackage(Image image, int index)
        {
            var trigger = image.GetComponent<EventTrigger>();
            AddDragEvent(trigger, EventTriggerType.PointerEnter, _ => Tint(image, HoverTint));
            AddDragEvent(trigger, EventTriggerType.PointerExit, _ => Tint(image, Color.white));
            AddDragEvent(trigger, EventTriggerType.BeginDrag, data => BeginDrag(index, (PointerEventData)data));
            AddDragEvent(trigger, EventTriggerType.Drag, data => Drag((PointerEventData)data));
            AddDragEvent(trigger, EventTriggerType.EndDrag, data => EndDrag((PointerEventData)data));
        }

        static void AddDragEvent(EventTrigger trigger, EventTriggerType type, UnityEngine.Events.UnityAction<BaseEventData> callback)
        {
            var entry = new EventTrigger.Entry { eventID = type };
            entry.callback.AddListener(callback);
            trigger.triggers.Add(entry);
        }

        static void Tint(Image image, Color color, float duration = UI.FeedbackButton.Duration) =>
            image.CrossFadeColor(color, duration, true, true);

        void UpdateLayout()
        {
            var size = panel.rect.size;
            if (size.x <= 0f || size.y <= 0f) return;
            var spriteSize = open.rect.size;
            float scale = Mathf.Min(size.x * .46f / spriteSize.x, size.y * .64f / spriteSize.y);
            var artSize = spriteSize * scale;
            var artCenter = new Vector2(size.x * .22f, 0f);
            cabinetArt.rectTransform.anchoredPosition = artCenter;
            cabinetArt.rectTransform.sizeDelta = artSize;
            for (int i = 0; i < packages.Length; i++)
            {
                var rect = packages[i].rectTransform;
                rect.anchoredPosition = artCenter + Vector2.Scale(artSize, ShelfCenters[i] - Vector2.one * .5f);
                rect.sizeDelta = artSize.y * PackageSizes[i];
            }

            CloseButtonLayout.Apply(closeButton.rectTransform, size);

            float worldHeight = 2f * worldCamera.orthographicSize;
            float worldWidth = worldHeight * worldCamera.aspect;
            float foxScale = Mathf.Min(1f, worldWidth * .42f / Mathf.Max(.01f, foxSize.x),
                worldHeight * .74f / Mathf.Max(.01f, foxSize.y));
            fox.localScale = foxLocalScale * foxScale;
            var foxRest = fox.parent != null ? fox.parent.TransformPoint(foxLocalPosition) : foxLocalPosition;
            var foxCenter = worldCamera.ViewportToWorldPoint(new Vector3(.26f, .46f,
                worldCamera.WorldToViewportPoint(foxRest).z));
            fox.position = foxCenter - new Vector3(foxCenterOffset.x, foxCenterOffset.y) * foxScale;

            dim.transform.position = worldCamera.ViewportToWorldPoint(new Vector3(.5f, .5f,
                worldCamera.WorldToViewportPoint(cabinet.transform.position).z));
            dim.transform.localScale = new Vector3(worldWidth, worldHeight, 1f);
        }

        void BeginDrag(int index, PointerEventData eventData)
        {
            if (!IsOpen || source >= 0 || closeAt > 0f || !PetAwake ||
                eventData.button != PointerEventData.InputButton.Left) return;
            pointerId = eventData.pointerId;
            pointer = eventData.position;
            source = index;
            dragging = true;
            FoxAudio.Play(FoxAudio.Cue.Place);
            held.sprite = doses[index];
            held.preserveAspect = true;
            held.enabled = true;
            Tint(packages[index], Color.white);
            Tint(held, Color.white, 0f);
            held.rectTransform.anchoredPosition = packages[index].rectTransform.anchoredPosition;
        }

        void Drag(PointerEventData eventData)
        {
            if (dragging && pointerId == eventData.pointerId) pointer = eventData.position;
        }

        void EndDrag(PointerEventData eventData)
        {
            if (!dragging || pointerId != eventData.pointerId) return;
            pointer = eventData.position;
            dragging = false;
            aiming = false;
            Tint(held, Color.white);
            bool touchesMouth = AimAtMouth(out _, out _);
            foreach (var touch in Input.touches)
                if (touch.fingerId == pointerId && touch.phase == TouchPhase.Canceled) touchesMouth = false;

            ReleaseMouth();
            if (touchesMouth && PetAwake)
            {
                if (PetController.Instance.PetStats.TryCure())
                {
                    held.enabled = false;
                    FoxAudio.Play(FoxAudio.Cue.Cure);
                    packages[source].enabled = false;
                    source = -1;
                    closeAt = Time.unscaledTime + 2.5f;
                    return;
                }
                MouthController.Instance?.GetComponent<SickFoxVisuals>()?.Refuse();
            }

            returnStart = held.rectTransform.anchoredPosition;
            returnElapsed = 0f;
            returning = true;
        }

        bool AimAtMouth(out Vector2 anchor, out float magnet)
        {
            var mouth = MouthController.Instance;
            if (mouth == null || !mouth.isActiveAndEnabled)
            {
                anchor = default;
                magnet = 0f;
                return false;
            }
            var mouthScreen = (Vector2)worldCamera.WorldToScreenPoint(mouth.FeedingAnchor);
            anchor = ToLocal(mouthScreen);
            var distance = Vector2.Distance(pointer, mouthScreen);
            float reach = Mathf.Min(Screen.width, Screen.height) * .022f;
            magnet = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(reach * .5f, reach * 2.8f, distance));
            return distance <= reach || mouth.ContainsPointer(worldCamera, pointer);
        }

        Vector2 ToLocal(Vector2 screenPosition)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(panel, screenPosition, null, out var local);
            return local;
        }

        void LateUpdate()
        {
            if (PauseMenu.Blocked) return;
            if (!IsOpen) return;
            if (!PetAwake || PauseMenu.TakeEscape() || (closeAt > 0f && Time.unscaledTime >= closeAt))
            {
                Close();
                return;
            }
            UpdateLayout();
            if (dragging)
            {
                var intended = ToLocal(pointer);
                bool inReach = AimAtMouth(out var anchor, out var magnet);
                bool sick = PetController.Instance.PetStats.IsSick;
                bool valid = sick && inReach;
                if (aiming != valid)
                {
                    aiming = valid;
                    Tint(held, valid ? DropTint : Color.white);
                }
                if (sick && (magnet > .09f || inReach))
                {
                    feedingMouth = MouthController.Instance;
                    feedingMouth?.SetFeedingPose(true);
                }
                else ReleaseMouth();

                float ease = 1f - Mathf.Exp(-24f * Time.unscaledDeltaTime);
                var target = Vector2.Lerp(intended, anchor, .82f * magnet);
                held.rectTransform.anchoredPosition = Vector2.Lerp(held.rectTransform.anchoredPosition, target, ease);
                held.rectTransform.sizeDelta = cabinetArt.rectTransform.sizeDelta.y * Vector2.one * (source == 0 ? .25f : .11f);
            }
            if (!returning) return;
            returnElapsed += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(returnElapsed / .28f);
            var destination = packages[source].rectTransform.anchoredPosition;
            held.rectTransform.anchoredPosition = Vector2.Lerp(returnStart, destination, Mathf.SmoothStep(0f, 1f, progress)) +
                Vector2.up * (panel.rect.height * .016f * Mathf.Sin(progress * Mathf.PI));
            if (progress < 1f) return;
            held.enabled = false;
            source = -1;
            returning = false;
        }

        void ReleaseMouth()
        {
            if (feedingMouth != null) feedingMouth.SetFeedingPose(false);
            feedingMouth = null;
        }

        internal void Close()
        {
            if (!IsOpen) return;
            ReleaseMouth();
            if (fox != null)
            {
                fox.localPosition = foxLocalPosition;
                fox.localScale = foxLocalScale;
                fox = null;
            }
            foreach (var (root, display) in hiddenDocuments) root.style.display = display;
            hiddenDocuments.Clear();
            closeAt = 0f;
            dragging = returning = false;
            aiming = false;
            source = -1;
            foreach (var package in packages) Tint(package, Color.white, 0f);
            held.enabled = false;
            dim.enabled = false;
            overlay.SetActive(false);
        }

        void OnApplicationFocus(bool focused)
        {
            if (!focused && dragging) Close();
        }

        void OnDisable() => Close();
    }
}
