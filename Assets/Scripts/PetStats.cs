using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[System.Serializable]
public class PetStats : ISaveable
{
    private const string SAVE_NAME = "petStats.json";

    private string GetSavePath() => $"{Application.persistentDataPath}/{SAVE_NAME}";

    [SerializeField]
    private float _hunger = 100;
    public float Hunger
    {
        get => this._hunger;
        set { this._hunger = value; }
    }

    [SerializeField]
    private float _mood = 100;
    public float Mood
    {
        get => this._mood;
        set { this._mood = value; }
    }

    [SerializeField]
    private float _fatigue = 100;
    public float Fatigue
    {
        get => this._fatigue;
        set { this._fatigue = value; }
    }

    [SerializeField]
    private float _cleanliness = 100;
    public float Cleanliness
    {
        get => this._cleanliness;
        set { this._cleanliness = value; }
    }

    public void Save()
    {
        string json = JsonUtility.ToJson(this);
        File.WriteAllText(GetSavePath(), json);
    }

    public bool Load()
    {
        string path = GetSavePath();
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            PetStats stats = JsonUtility.FromJson<PetStats>(json);
            this.Hunger = stats.Hunger;
            this.Mood = stats.Mood;
            this.Fatigue = stats.Fatigue;
            this.Cleanliness = stats.Cleanliness;

            return true;
        }

        return false;
    }
}
