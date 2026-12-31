using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.EventSystems;

namespace MainGame.RoomControllers
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class RoomNeonFlicker : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] Light2D[] lights;
        [SerializeField] Vector2 interval = new(7f, 18f);
        [SerializeField, Range(0f, 1f)] float dimFactor = .3f;
        SpriteRenderer sign;
        Color originalColor;
        float[] originalIntensities;
        Coroutine flicker;

        void OnEnable()
        {
            sign = GetComponent<SpriteRenderer>();
            originalColor = sign.color;
            originalIntensities = new float[lights.Length];
            for (int i = 0; i < lights.Length; i++)
                if (lights[i] != null) originalIntensities[i] = lights[i].intensity;
            flicker = StartCoroutine(Flicker());
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left) Flash();
        }

        public void Flash()
        {
            if (!isActiveAndEnabled) return;
            if (flicker != null) StopCoroutine(flicker);
            FoxAudio.Play(FoxAudio.Cue.Switch);
            flicker = StartCoroutine(FlashThenFlicker());
        }

        IEnumerator FlashThenFlicker()
        {
            SetBrightness(1.7f);
            yield return new WaitForSecondsRealtime(.14f);
            SetBrightness(dimFactor);
            yield return new WaitForSecondsRealtime(.12f);
            SetBrightness(1.7f);
            yield return new WaitForSecondsRealtime(.14f);
            SetBrightness(1f);
            yield return Flicker();
        }

        IEnumerator Flicker()
        {
            while (true)
            {
                yield return new WaitForSeconds(Random.Range(interval.x, interval.y));
                SetBrightness(dimFactor);
                yield return new WaitForSeconds(Random.Range(.06f, .14f));
                SetBrightness(1f);
                if (Random.value < .3f)
                {
                    yield return new WaitForSeconds(.10f);
                    SetBrightness(.55f);
                    yield return new WaitForSeconds(.08f);
                    SetBrightness(1f);
                }
            }
        }

        void SetBrightness(float factor)
        {
            sign.color = new Color(originalColor.r * factor, originalColor.g * factor, originalColor.b * factor, originalColor.a);
            for (int i = 0; i < lights.Length; i++)
                if (lights[i] != null) lights[i].intensity = originalIntensities[i] * factor;
        }

        void OnDisable()
        {
            if (flicker != null) StopCoroutine(flicker);
            if (sign != null && originalIntensities != null) SetBrightness(1f);
        }
    }
}
