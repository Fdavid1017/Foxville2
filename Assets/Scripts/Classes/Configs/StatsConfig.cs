using System;
using UnityEngine;

namespace Configs
{
    [Serializable]
    public class StatsConfig : SaveableItem
    {
        public static string ConfigLocation => $"{Application.streamingAssetsPath}/StatsConfig.cfg";

        public float sickMultiplier;
        public float hungerMultiplier;
        public float moodMultiplier;
        public float fatigueMultiplier;
        public float cleanlinessMultiplier;
        public float sleepingMultiplier;
    }
}