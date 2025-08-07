using System;
using UnityEngine;

namespace MainGame.FoxParts
{
    [Serializable]
    public class FoxEyeParts
    {
        [Header("Left Eye")]
        public GameObject leftEye;

        public GameObject leftEyePupil;
        public GameObject leftEyelash;
        public GameObject leftHeartEye;

        [Header("Right Eye")]
        public GameObject rightEye;

        public GameObject rightEyePupil;
        public GameObject rightEyelash;
        public GameObject rightHeartEye;
    }
}