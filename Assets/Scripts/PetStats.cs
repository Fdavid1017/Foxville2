using System;
using System.IO;
using DefaultNamespace;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class PetStats : ISaveable
{
    public const string SAVE_NAME = "petStats.json";

    public UnityEvent onStatChanged;
    public string GetSaveLocation() => $"{Application.persistentDataPath}/{SAVE_NAME}";

    private SaveManager<PetStats> saveManager = new SaveManager<PetStats>();

    [SerializeField]
    [Range(0, 100)]
    private float _hunger = 100;

    public float Hunger
    {
        get => this._hunger;
        set
        {
            this._hunger = value;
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
            this._mood = value;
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
            this._fatigue = value;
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
            this._cleanliness = value;
            onStatChanged?.Invoke();
        }
    }

    [SerializeField]
    private int _money = 100;

    public int Money
    {
        get => this._money;
        set
        {
            this._money = value;
            onStatChanged?.Invoke();
        }
    }

    [SerializeField]
    private bool _isSick = false;

    public bool IsSick
    {
        get => this._isSick;
        set { this._isSick = value; }
    }

    public void Save() => saveManager.Save(this, GetSaveLocation());

    public bool Load()
    {
        PetStats stats;
        DateTime saveTime;
        bool loadSuccess = saveManager.Load(GetSaveLocation(), out stats, out saveTime);
        if (loadSuccess)
        {
            this._hunger = stats.Hunger;
            this._mood = stats.Mood;
            this._fatigue = stats.Fatigue;
            this._cleanliness = stats.Cleanliness;
            this._money = stats.Money;
            this._isSick = stats.IsSick;

            Debug.Log(saveTime);

            // TODO stat change based on save time
            // this.Save();
            // TODO trigger change event manually
        }

        return loadSuccess;
    }
}