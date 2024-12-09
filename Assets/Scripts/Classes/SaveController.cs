using System.Collections.Generic;
using System.Data;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

public class SaveController<T>
{
    string _path;
    bool _canSave = true;

    public SaveController(string path, bool canSave = true)
    {
        this._path = path;
        this._canSave = canSave;
    }

    public void Save(T item)
    {
        if (!_canSave) throw new DataException("This item cannot be saved.");

        string output = JsonConvert.SerializeObject(item, Formatting.Indented);
        File.WriteAllText(_path, output);
        Debug.Log($"{typeof(T).Name} saved to:\n {_path}");
    }

    public bool Load(out T item)
    {
        item = default(T);

        if (File.Exists(_path))
        {
            string json = File.ReadAllText(_path);
            item = JsonConvert.DeserializeObject<T>(json);
            return true;
        }

        Debug.LogWarning($"File {_path} not found!");
        return false;
    }
}