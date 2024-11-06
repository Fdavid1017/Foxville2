using System;
using System.Globalization;
using System.IO;
using Newtonsoft.Json;
using Unity.Properties;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

[Serializable]
public class PetStats : ISaveable
{
    public const string SAVE_NAME = "petStats.json";

    public UnityEvent onStatChanged;
    public string GetSaveLocation() => $"{Application.persistentDataPath}/{SAVE_NAME}";

    private SaveManager<PetStats> saveManager = new SaveManager<PetStats>();

    public DateTime PreviousSaveTime { get; private set; } = DateTime.Now;

#if DEBUG
    public DateTime LoadedSaveTime = DateTime.Now;
#endif

    [SerializeField]
    [Range(0, 100)]
    private float _hunger = 100;

    public float Hunger
    {
        get => this._hunger;
        set
        {
            this._hunger = Mathf.Clamp(value, 0, 100);
            onStatChanged?.Invoke();
        }
    }

    [SerializeField]
    [Range(0, 100)]
    private float _mood = 100;

    public float Mood
    {
        get => this._mood;
        set
        {
            this._mood = Mathf.Clamp(value, 0, 100);
            onStatChanged?.Invoke();
        }
    }

    [SerializeField]
    [Range(0, 100)]
    private float _fatigue = 100;

    public float Fatigue
    {
        get => this._fatigue;
        set
        {
            this._fatigue = Mathf.Clamp(value, 0, 100);
            onStatChanged?.Invoke();
        }
    }

    [SerializeField]
    [Range(0, 100)]
    private float _cleanliness = 100;

    public float Cleanliness
    {
        get => this._cleanliness;
        set
        {
            this._cleanliness = Mathf.Clamp(value, 0, 100);
            onStatChanged?.Invoke();
        }
    }

    [SerializeField]
    private int _money = 1000;

    [SerializeField]
    [HideInInspector]
    private string _formatedMoney = "1000";

    public int Money
    {
        get => this._money;
        set
        {
            this._money = value;
            this.SetFormatedMoney();
            onStatChanged?.Invoke();
        }
    }

    protected void SetFormatedMoney()
    {
        _formatedMoney = this.Money.ToString("N0", new System.Globalization.CultureInfo("hu-HU"));
    }

    [SerializeField]
    private bool _isSick = false;

    public bool IsSick
    {
        get => this._isSick;
        set { this._isSick = value; }
    }

    [SerializeField]
    private bool _isSleeping = false;

    public bool IsSleeping
    {
        get => this._isSleeping;
        set { this._isSleeping = value; }
    }

    public void Save()
    {
        saveManager.Save(this, GetSaveLocation());
        PreviousSaveTime = DateTime.Now;
    }

    public bool Load()
    {
        PetStats stats;
        DateTime saveTime;

        bool loadSuccess = saveManager.Load(GetSaveLocation(), out stats, out saveTime);
        if (loadSuccess)
        {
            stats.PreviousSaveTime = saveTime;
            UpdateStatsByTime(stats);

            this._hunger = stats.Hunger;
            this._mood = stats.Mood;
            this._fatigue = stats.Fatigue;
            this._cleanliness = stats.Cleanliness;
            this._money = stats.Money;
            this._isSick = stats.IsSick;
            this._isSleeping = stats.IsSleeping;
            this.PreviousSaveTime = stats.PreviousSaveTime;
            this.SetFormatedMoney();
            LoadedSaveTime = saveTime;

            // TODO: Random megbetegedes

            this.Save();
        }

        return loadSuccess;
    }

    private void UpdateStatsByTime(PetStats stats)
    {
        StatsConfig config = ConfigManager.LoadConfig<StatsConfig>();
        float sicknessMultiplier = stats.IsSick ? config.sickMultiplier : 1;
        float elapsedTime = (float)(DateTime.Now - stats.PreviousSaveTime).TotalHours;

        if (stats.IsSleeping)
        {
            stats.Fatigue += elapsedTime * config.sleepingMultiplier;
        }
        else
        {
            stats.Fatigue -= elapsedTime * (config.fatigueMultiplier * sicknessMultiplier);
        }

        stats.Hunger -= elapsedTime * (config.hungerMultiplier * sicknessMultiplier);
        stats.Mood -= elapsedTime * (config.moodMultiplier * sicknessMultiplier);
        stats.Fatigue -= elapsedTime * (config.fatigueMultiplier * sicknessMultiplier);
        stats.Cleanliness -= elapsedTime * (config.cleanlinessMultiplier * sicknessMultiplier);
    }
}