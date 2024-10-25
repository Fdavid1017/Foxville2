using System.IO;
using UnityEngine;

[System.Serializable]
public class PetStats : ISaveable
{
    public const string SAVE_NAME = "petStats.json";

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
    [SerializeField]
    private float _money = 100;
    public float Money
    {
        get => this._money;
        set { this._money = value; }
    }

    public void Save()
    {
        string json = JsonUtility.ToJson(this, true);
        File.WriteAllText(GetSavePath(), json);
        Debug.Log("Stats saved to:\n" + GetSavePath());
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
            this.Money = stats.Money;

            Debug.Log("Stats loaded!");
            return true;
        }

        Debug.LogWarning("Failed to load stats! No save file found.");
        return false;
    }
}
