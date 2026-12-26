using MainGame.FoxParts;
using UnityEngine;

namespace MainGame
{
    public class PetLoveDisplayController : SingletonBehaviour<PetLoveDisplayController>
    {
        public FoxEyeParts FoxEyeParts;
        public bool IsLoveEffectActive => FoxEyeParts.leftHeartEye.activeSelf || FoxEyeParts.rightHeartEye.activeSelf;

        GameObject[] EyeBaseParts => new[]
        {
            FoxEyeParts.leftEye,
            FoxEyeParts.leftEyePupil,
            FoxEyeParts.leftEyelash,
            FoxEyeParts.rightEye,
            FoxEyeParts.rightEyePupil,
            FoxEyeParts.rightEyelash
        };

        GameObject[] EyeLoveParts => new[]
        {
            FoxEyeParts.leftHeartEye,
            FoxEyeParts.rightHeartEye
        };

        public void SetLoveEffectBasedOnConsumable(ConsumableItem consumable)
        {
            if (consumable != null && consumable.Loved)
            {
                EnableLoveEffect();
            }
            else
            {
                DisableLoveEffect();
            }
        }

        public void EnableLoveEffect()
        {
            if (TryGetComponent<FoxIdleActionController>(out var idle)) idle.InterruptForInteraction();
            // Restore the normal eye pose before the heart eyes use it as their tracking reference.
            if (TryGetComponent<FoxIdleBlinkController>(out var blink)) blink.CancelBlink();

            for (var i = 0; i < EyeBaseParts.Length; i++)
            {
                EyeBaseParts[i].SetActive(false);
            }

            for (var i = 0; i < EyeLoveParts.Length; i++)
            {
                EyeLoveParts[i].SetActive(true);
            }
        }

        public void DisableLoveEffect()
        {
            foreach (var part in EyeBaseParts)
            {
                part.SetActive(true);
            }

            foreach (var part in EyeLoveParts)
            {
                part.SetActive(false);
            }
        }
    }
}
