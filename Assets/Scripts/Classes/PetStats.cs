using System;
using System.Globalization;
using System.IO;
using Newtonsoft.Json;
using Unity.Properties;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;
using Configs;

namespace MainGame
{
    [Serializable]
    public class PetStats : PetStatsBase
    {
        public const string SAVE_NAME = "PetStats.json";

        public static string GetSaveLocation() => $"{Application.persistentDataPath}/{SAVE_NAME}";

        public PetStats()
        {
        }

        public PetStats(SaveData<PetStatsSaveWrapper> stats, StatsConfig modifiers)
        {
            this._hunger = stats.data._hunger;
            this._mood = stats.data._mood;
            this._fatigue = stats.data._fatigue;
            this._cleanliness = stats.data._cleanliness;
            this._money = stats.data._money;
            this._isSick = stats.data._isSick;
            this._isSleeping = stats.data._isSleeping;
            this.SetFormatedMoney();

            // TODO: Random megbetegedes
            float elapsedTimeSinceSave = (float)(stats.LoadTime - stats.SaveTime).TotalHours;
            UpdateStatsByTime(elapsedTimeSinceSave, modifiers);
        }

        void UpdateStatsByTime(float elapsedTime, StatsConfig modifiers)
        {
            float sicknessMultiplier = IsSick ? modifiers.sickMultiplier : 1;

            if (IsSleeping)
            {
                Fatigue += elapsedTime * modifiers.sleepingMultiplier;
            }
            else
            {
                Fatigue -= elapsedTime * (modifiers.fatigueMultiplier * sicknessMultiplier);
            }

            Hunger -= elapsedTime * (modifiers.hungerMultiplier * sicknessMultiplier);
            Mood -= elapsedTime * (modifiers.moodMultiplier * sicknessMultiplier);
            Fatigue -= elapsedTime * (modifiers.fatigueMultiplier * sicknessMultiplier);
            Cleanliness -= elapsedTime * (modifiers.cleanlinessMultiplier * sicknessMultiplier);
        }
    }
}