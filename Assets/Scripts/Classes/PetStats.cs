using System;
using Configs;
using UnityEngine;

[Serializable]
public class PetStats : PetStatsBase
{
    public const string SaveName = "PetStats.json";
    StatsConfig config = new();

    public void SetConfig(StatsConfig modifiers)
    {
        config = modifiers ?? new StatsConfig();
    }

    public bool TryCure()
    {
        if (IsSleeping || !IsSick) return false;

        IsSick = false;
        _immuneUntilUtcTicks = DateTime.UtcNow.AddHours(Mathf.Max(0, config.immunityHours)).Ticks;
        onStatChanged?.Invoke(this);
        return true;
    }

    public void RollStartupSickness()
    {
        if (IsSick || DateTime.UtcNow.Ticks < _immuneUntilUtcTicks) return;

        var average = (Hunger + Mood + Fatigue + Cleanliness) / 4f;
        if (config.sicknessStatThreshold <= 0 || average >= config.sicknessStatThreshold) return;

        var chance = Mathf.Clamp01(config.maxSicknessChance) * (1f - average / config.sicknessStatThreshold);
        if (UnityEngine.Random.value < chance) BecomeSick();
    }

    public void BecomeSick()
    {
        if (IsSick) return;

        IsSick = true;
        onStatChanged?.Invoke(this);
    }

    public PetStats()
    {
    }

    public PetStats(SaveData<PetStatsSaveWrapper> stats, StatsConfig modifiers)
    {
        UpdateFromSave(stats, modifiers);
    }

    public static string GetSaveLocation()
    {
        return $"{Application.persistentDataPath}/{SaveName}";
    }

    public void UpdateFromSave(SaveData<PetStatsSaveWrapper> stats, StatsConfig modifiers)
    {
        SetConfig(modifiers);
        _hunger = stats.data._hunger;
        _mood = stats.data._mood;
        _fatigue = stats.data._fatigue;
        _cleanliness = stats.data._cleanliness;
        _money = stats.data._money;
        _isSick = stats.data._isSick;
        _isSleeping = stats.data._isSleeping;
        _immuneUntilUtcTicks = stats.data._immuneUntilUtcTicks;
        SetFormatedMoney();

        var elapsedTimeSinceSave = Mathf.Max(0, (float)(stats.LoadTime - stats.SaveTime).TotalHours);
        UpdateStatsByTime(elapsedTimeSinceSave, config);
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
        Cleanliness -= elapsedTime * (modifiers.cleanlinessMultiplier * sicknessMultiplier);
    }
}
