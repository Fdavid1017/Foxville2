using System;
using System.Globalization;
using System.IO;
using Newtonsoft.Json;
using Unity.Properties;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

[Serializable]
public class PetStats : PetStatsBase, ISaveable
{
    public const string SAVE_NAME = "petStats.json";

    public string GetSaveLocation() => $"{Application.persistentDataPath}/{SAVE_NAME}";

    private SaveManager<PetStatsSaveWrapper> saveManager = new SaveManager<PetStatsSaveWrapper>();

    public DateTime PreviousSaveTime { get; private set; } = DateTime.Now;

#if DEBUG
    public DateTime LoadedSaveTime = DateTime.Now;
#endif

    #region Save methods

    public void Save()
    {
        saveManager.Save((PetStatsSaveWrapper)this, GetSaveLocation());
        PreviousSaveTime = DateTime.Now;
    }

    public bool Load()
    {
        PetStatsSaveWrapper stats;
        DateTime saveTime;

        bool loadSuccess = saveManager.Load(GetSaveLocation(), out stats, out saveTime);
        if (loadSuccess)
        {
            this._hunger = stats._hunger;
            this._mood = stats._mood;
            this._fatigue = stats._fatigue;
            this._cleanliness = stats._cleanliness;
            this._money = stats._money;
            this._isSick = stats._isSick;
            this._isSleeping = stats._isSleeping;
            this.PreviousSaveTime = saveTime;
            LoadedSaveTime = saveTime;
            this.SetFormatedMoney();
            UpdateStatsByTime();

            // TODO: Random megbetegedes

            this.Save();
        }

        return loadSuccess;
    }

    #endregion

    private void UpdateStatsByTime()
    {
        StatsConfig config = ConfigManager.LoadConfig<StatsConfig>();
        float sicknessMultiplier = IsSick ? config.sickMultiplier : 1;
        float elapsedTime = (float)(DateTime.Now - PreviousSaveTime).TotalHours;

        if (IsSleeping)
        {
            Fatigue += elapsedTime * config.sleepingMultiplier;
        }
        else
        {
            Fatigue -= elapsedTime * (config.fatigueMultiplier * sicknessMultiplier);
        }

        Hunger -= elapsedTime * (config.hungerMultiplier * sicknessMultiplier);
        Mood -= elapsedTime * (config.moodMultiplier * sicknessMultiplier);
        Fatigue -= elapsedTime * (config.fatigueMultiplier * sicknessMultiplier);
        Cleanliness -= elapsedTime * (config.cleanlinessMultiplier * sicknessMultiplier);
    }
}