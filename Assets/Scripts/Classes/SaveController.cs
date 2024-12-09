using System.Data;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

public class SaveController<T> where T : SaveableItem
{
    string _path;
    bool _nonSaveable = false;

    public SaveController(string path, bool nonSaveable = false)
    {
        this._path = path;
        this._nonSaveable = nonSaveable;
    }

    public void Save(T item)
    {
        if (_nonSaveable) throw new DataException("This item cannot be saved.");

        string output = JsonConvert.SerializeObject(item, Formatting.Indented);
        File.WriteAllText(_path, output);
        Debug.Log($"{typeof(T).Name} saved to:\n {_path}");
    }

    public bool Load(out T item)
    {
        item = null;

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