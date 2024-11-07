using System;
using System.IO;
using UnityEngine;

public class SaveManager<T> where T : new()
{
    [Serializable]
    private class SaveData : ISerializationCallbackReceiver
    {
        [SerializeField]
        public T data;

        [SerializeField]
        public long saveTime = DateTime.Now.ToFileTime();

        public SaveData(T data)
        {
            this.data = data;
        }

        public void OnBeforeSerialize()
        {
            saveTime = DateTime.Now.ToFileTime();
        }

        public void OnAfterDeserialize()
        {
        }
    }

    public void Save(T data, string path)
    {
        SaveData sd = new SaveData(data);

        string json = JsonUtility.ToJson(sd, true);
        File.WriteAllText(path, json);
        Debug.Log($"{typeof(T).Name} saved to:\n {path}");
    }

    public bool Load(string path, out T data, out DateTime saveTime)
    {
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            SaveData sd = JsonUtility.FromJson<SaveData>(json);
            data = sd.data;
            saveTime = DateTime.FromFileTime(sd.saveTime);

            Debug.Log($"{typeof(T).Name} loaded");
            return true;
        }

        data = new T();
        saveTime = DateTime.Now;
        Debug.LogWarning($"Failed to load {typeof(T).Name}! File not found: {path}");
        return false;
    }
}