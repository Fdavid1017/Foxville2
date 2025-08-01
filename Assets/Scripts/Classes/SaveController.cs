using System.Data;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

public class SaveController<T>
{
    readonly bool _canSave = true;
    readonly string _path;

    public SaveController(string path, bool canSave = true)
    {
        _path = path;
        _canSave = canSave;
    }

    public void Save(T item)
    {
        if (!_canSave) throw new DataException("This item cannot be saved.");

        var output = JsonConvert.SerializeObject(item, Formatting.Indented);
        File.WriteAllText(_path, output);
        Debug.Log($"{typeof(T).Name} saved to:\n {_path}");
    }

    public bool Load(out T item)
    {
        item = default;

        if (File.Exists(_path))
        {
            var json = File.ReadAllText(_path);
            item = JsonConvert.DeserializeObject<T>(json);
            return true;
        }

        Debug.LogWarning($"File {_path} not found!");
        return false;
    }
}