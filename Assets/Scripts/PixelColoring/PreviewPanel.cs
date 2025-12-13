using UnityEngine;
using UnityEngine.EventSystems;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using UnityEngine.Events;
using UnityEngine.UI;

namespace PixelColoring
{
    [RequireComponent(typeof(RectTransform))]
    public class PreviewPanel : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        public static UnityEvent<QuantizationType> OnSelected = new();

        public UnityEvent<MapDataMinimal> OnSelectedWData = new();

        [Min(1)]
        public float hoverScaleMultiplier = 1.1f;

        public float animationDuration = 0.25f;
        public LeanTweenType ease = LeanTweenType.easeOutCubic;
        public QuantizationType type;
        public float hoverRotation = 0;

        [HideInInspector]
        [CanBeNull]
        public MapDataMinimal mapData;

        float originalRotationZ;
        int originalIndex;
        Vector3 originalScale;
        public RectTransform target;
        public DropShadow dropShadow;
        Vector2 originalShadowSpread;
        Vector2 originalDistance;

        private void Awake()
        {
            originalScale = target.localScale;
            originalRotationZ = target.localEulerAngles.z;
            originalIndex = target.GetSiblingIndex();
            originalShadowSpread = dropShadow.ShadowSpread;
            originalDistance = dropShadow.EffectDistance;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            target.SetSiblingIndex(target.parent.childCount);
            LeanTween.rotateZ(gameObject, hoverRotation, animationDuration).setEase(ease);
            LeanTween.scale(gameObject, target.localScale * hoverScaleMultiplier, animationDuration).setEase(ease);

            LeanTween.value(gameObject, dropShadow.ShadowSpread, new Vector2(5, 5), animationDuration)
                .setOnUpdate((Vector2 val) => { dropShadow.ShadowSpread = val; })
                .setEase(ease);

            LeanTween.value(gameObject, dropShadow.EffectDistance, new Vector2(0, -10), animationDuration)
                .setOnUpdate((Vector2 val) => { dropShadow.EffectDistance = val; })
                .setEase(ease);
        }


        public void OnPointerExit(PointerEventData eventData)
        {
            LeanTween.rotateZ(gameObject, originalRotationZ, animationDuration).setEase(ease);
            LeanTween.scale(gameObject, originalScale, animationDuration).setEase(ease);

            LeanTween.value(gameObject, dropShadow.ShadowSpread, originalShadowSpread, animationDuration)
                .setOnUpdate((Vector2 val) => { dropShadow.ShadowSpread = val; })
                .setEase(ease);

            LeanTween.value(gameObject, dropShadow.EffectDistance, originalDistance, animationDuration)
                .setOnUpdate((Vector2 val) => { dropShadow.EffectDistance = val; })
                .setEase(ease);

            target.SetSiblingIndex(originalIndex);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            OnSelected?.Invoke(type);
            OnSelectedWData?.Invoke(mapData);
        }

        public void SetupPreview(Texture2D preview, QuantizationType? type = null, string title = "")
        {
        }
    }
}