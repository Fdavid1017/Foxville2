using System.IO;
using UnityEngine;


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