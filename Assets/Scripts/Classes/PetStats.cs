using System;
using System.Globalization;
using System.IO;
using Newtonsoft.Json;
using Unity.Properties;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

[Serializable]
public class PetStats : PetStatsBase
{
    public const string SAVE_NAME = "petStats.json";

    public static string GetSaveLocation() => $"{Application.persistentDataPath}/{SAVE_NAME}";

    public void InitModel(PetStatsSaveWrapper stats, float elapsedTimeSinceSave, StatsConfig modifiers)
    {
        this._hunger = stats._hunger;
        this._mood = stats._mood;
        this._fatigue = stats._fatigue;
        this._cleanliness = stats._cleanliness;
        this._money = stats._money;
        this._isSick = stats._isSick;
        this._isSleeping = stats._isSleeping;
        this.SetFormatedMoney();

        // TODO: Random megbetegedes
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