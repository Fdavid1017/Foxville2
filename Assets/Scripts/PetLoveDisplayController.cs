using MainGame.FoxParts;
using UnityEngine;

namespace MainGame
{
    public class PetLoveDisplayController : SingletonBehaviour<PetLoveDisplayController>
    {
        public FoxEyeParts FoxEyeParts;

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
            FoxEyeParts.leftEye,
            FoxEyeParts.leftEyePupil,
            FoxEyeParts.leftEyelash,
            FoxEyeParts.rightEye,
            FoxEyeParts.rightEyePupil,
            FoxEyeParts.rightEyelash
        };

        public void EnableLoveEffect()
        {
            foreach (var part in EyeBaseParts)
            {
                part.SetActive(false);
            }

            foreach (var part in EyeLoveParts)
            {
                part.SetActive(true);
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