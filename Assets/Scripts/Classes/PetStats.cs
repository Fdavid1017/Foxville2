using System;
using UnityEngine;
using Configs;

[Serializable]
public class PetStats : PetStatsBase
{
    public const string SAVE_NAME = "PetStats.json";

    public static string GetSaveLocation()
    {
        return $"{Application.persistentDataPath}/{SAVE_NAME}";
    }

    public PetStats()
    {
    }

    public PetStats(SaveData<PetStatsSaveWrapper> stats, StatsConfig modifiers)
    {
        UpdateFromSave(stats, modifiers);
    }

    public void UpdateFromSave(SaveData<PetStatsSaveWrapper> stats, StatsConfig modifiers)
    {
        _hunger = stats.data._hunger;
        _mood = stats.data._mood;
        _fatigue = stats.data._fatigue;
        _cleanliness = stats.data._cleanliness;
        _money = stats.data._money;
        _isSick = stats.data._isSick;
        _isSleeping = stats.data._isSleeping;
        SetFormatedMoney();

        // TODO: Random megbetegedes
        var elapsedTimeSinceSave = (float)(stats.LoadTime - stats.SaveTime).TotalHours;
        UpdateStatsByTime(elapsedTimeSinceSave, modifiers);
    }

    void UpdateStatsByTime(float elapsedTime, StatsConfig modifiers)
    {
        var sicknessMultiplier = IsSick ? modifiers.sickMultiplier : 1;

        if (IsSleeping)
            Fatigue += elapsedTime * modifiers.sleepingMultiplier;
        else
            Fatigue -= elapsedTime * (modifiers.fatigueMultiplier * sicknessMultiplier);

        Hunger -= elapsedTime * (modifiers.hungerMultiplier * sicknessMultiplier);
        Mood -= elapsedTime * (modifiers.moodMultiplier * sicknessMultiplier);
        Fatigue -= elapsedTime * (modifiers.fatigueMultiplier * sicknessMultiplier);
        Cleanliness -= elapsedTime * (modifiers.cleanlinessMultiplier * sicknessMultiplier);
    }
}