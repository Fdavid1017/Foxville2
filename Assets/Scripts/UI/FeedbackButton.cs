using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI
{
    [AddComponentMenu("")]
    internal sealed class FeedbackButton : Button
    {
        internal const float Duration = .12f;
        static readonly Color DefaultFocus = new Color32(255, 208, 112, 255);
        [SerializeField] Outline focusOutline;
        [SerializeField] Color focus;
        bool marked;

        internal void SetMarked(bool value)
        {
            marked = value;
            UpdateOutline(currentSelectionState);
        }

        internal static bool HasSelection => EventSystem.current
            && EventSystem.current.currentSelectedGameObject
            && EventSystem.current.currentSelectedGameObject.TryGetComponent<FeedbackButton>(out var button)
            && button.IsActive() && button.IsInteractable();

        internal static FeedbackButton AddTo(Graphic face, Color? focusColor = null)
        {
            face.raycastTarget = true;
            var button = face.gameObject.AddComponent<FeedbackButton>();
            button.targetGraphic = face;
            button.focusOutline = face.gameObject.AddComponent<Outline>();
            button.focus = focusColor ?? DefaultFocus;
            button.focusOutline.enabled = false;
            button.transition = Transition.ColorTint;
            button.colors = new ColorBlock
            {
                normalColor = Color.white,
                highlightedColor = new Color32(255, 241, 217, 255),
                selectedColor = Color.white,
                pressedColor = new Color32(205, 176, 154, 255),
                disabledColor = new Color32(150, 143, 133, 170),
                colorMultiplier = 1f,
                fadeDuration = Duration
            };
            return button;
        }

        protected override void DoStateTransition(SelectionState state, bool instant)
        {
            base.DoStateTransition(state, instant);
            UpdateOutline(state);
        }

        void UpdateOutline(SelectionState state)
        {
            if (focusOutline == null) return;
            bool selected = state == SelectionState.Selected || (state == SelectionState.Pressed
                && EventSystem.current && EventSystem.current.currentSelectedGameObject == gameObject);
            Color color = marked && !selected ? DefaultFocus : focus;
            color.a = selected || marked ? 1f : .45f;
            focusOutline.effectColor = color;
            focusOutline.effectDistance = Vector2.one * (marked ? 4f : selected ? 3f : 2f);
            focusOutline.enabled = state != SelectionState.Disabled && (marked || selected || state == SelectionState.Highlighted);
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            if (focusOutline != null)
                focusOutline.enabled = false;
        }
    }
}
