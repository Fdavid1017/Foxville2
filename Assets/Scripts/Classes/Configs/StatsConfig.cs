using System;
using UnityEngine;

namespace Configs
{
    [Serializable]
    public class StatsConfig : SaveableItem
    {
        public float sickMultiplier = 1.5f;
        public float hungerMultiplier;
        public float moodMultiplier;
        public float fatigueMultiplier;
        public float cleanlinessMultiplier;
        public float sleepingMultiplier;
        public float activeSleepSeconds = 10f;
        public float sleepingDecayMultiplier = .75f;
        public float sicknessStatThreshold = 50f;
        public float maxSicknessChance = 0.8f;
        public float immunityHours = 6f;
        public static string ConfigLocation => $"{Application.streamingAssetsPath}/StatsConfig.cfg";
    }
}
