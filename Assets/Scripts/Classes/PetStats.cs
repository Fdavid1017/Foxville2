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

    internal static SaveController<SaveData<PetStatsSaveWrapper>> CreateSaveController() =>
        new(GetSaveLocation(), atomic: true);

    internal static bool IsUsableSave(SaveData<PetStatsSaveWrapper> save) =>
        save.HasValidSaveTime && save.data is { } stats && IsFinite(stats._hunger) && IsFinite(stats._mood) &&
        IsFinite(stats._fatigue) && IsFinite(stats._cleanliness);

    static bool IsFinite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);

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
        UpdateStatsByTime(elapsedTimeSinceSave);
    }

    public void UpdateStatsByTime(float elapsedTime)
    {
        var decay = elapsedTime * (IsSick ? config.sickMultiplier : 1f);
        if (IsSleeping) decay *= Mathf.Max(0, config.sleepingDecayMultiplier);
        _hunger = Mathf.Clamp(_hunger - decay * config.hungerMultiplier, 0, 100);
        _mood = Mathf.Clamp(_mood - decay * config.moodMultiplier, 0, 100);
        _cleanliness = Mathf.Clamp(_cleanliness - decay * config.cleanlinessMultiplier, 0, 100);
        if (IsSleeping)
        {
            AddRestEnergy(elapsedTime * config.sleepingMultiplier);
            onStatChanged?.Invoke(this);
        }
        else Fatigue -= decay * config.fatigueMultiplier;
    }

    public void RestInGame(float seconds)
    {
        if (!IsSleeping) return;
        var duration = config.activeSleepSeconds > 0 ? config.activeSleepSeconds : 10f;
        AddRestEnergy(100f * seconds / duration);
        if (!IsSleeping) onStatChanged?.Invoke(this);
    }

    void AddRestEnergy(float energy)
    {
        _fatigue = Mathf.Clamp(_fatigue + energy, 0, 100);
        if (_fatigue >= 100) IsSleeping = false;
    }
}
