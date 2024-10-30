using System;
using System.IO;
using UnityEngine;

#region Configs

[Serializable]
public struct StatsConfig
{
    public float sickMultiplier;
    public float hungerMultiplier;
    public float moodMultiplier;
    public float fatigueMultiplier;
    public float cleanlinessMultiplier;
    public float sleepingMultiplier;
}

#endregion

public static class ConfigManager
{
    public static T LoadConfig<T>()
    {
        string configPath = $"{Application.streamingAssetsPath}/{typeof(T).Name}.cfg";

        if (File.Exists(configPath))
        {
            string json = File.ReadAllText(configPath);
            T config = JsonUtility.FromJson<T>(json);

            Debug.Log($"{typeof(T).Name} loaded");
            return config;
        }

        throw new FileNotFoundException(configPath);
    }
}