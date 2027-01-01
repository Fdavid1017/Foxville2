using System.Data;
using System.IO;
using System.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

public class SaveController<T>
{
    readonly bool _canSave;
    readonly string _path;
    readonly bool _atomic;

    public SaveController(string path, bool canSave = true, bool atomic = false)
    {
        _path = path;
        _canSave = canSave;
        _atomic = atomic;
    }

    public void Save(T item)
    {
        if (!_canSave) throw new DataException("This item cannot be saved.");

        if (_atomic)
        {
            SaveAtomically(item);
            return;
        }

        // Backup készítése
        if (File.Exists(_path))
        {
            string backup = $"{Path.GetDirectoryName(_path)}/{Path.GetFileNameWithoutExtension(_path)}.bak";
            File.Copy(_path, backup, true);
        }

        var output = JsonConvert.SerializeObject(item, Formatting.Indented);
        new FileInfo(_path).Directory?.Create();
        File.WriteAllText(_path, output);
        Debug.Log($"{typeof(T).Name} saved to:\n {_path}");
    }

    void SaveAtomically(T item)
    {
        var output = JsonConvert.SerializeObject(item, Formatting.Indented);
        new FileInfo(_path).Directory?.Create();
        var temporaryPath = _path + ".tmp";
        try
        {
            File.WriteAllText(temporaryPath, output);
            if (File.Exists(_path))
                File.Replace(temporaryPath, _path, Path.ChangeExtension(_path, ".bak"));
            else
                File.Move(temporaryPath, _path);
        }
        finally
        {
            if (File.Exists(temporaryPath)) File.Delete(temporaryPath);
        }
    }

    public async Task SaveAsync(T item)
    {
        await Task.Run(() => Save(item));
    }

    public bool Load(out T item, bool warnIfMissing = true)
    {
        item = default;

        if (File.Exists(_path))
        {
            var json = File.ReadAllText(_path);
            item = JsonConvert.DeserializeObject<T>(json);
            return true;
        }

        if (warnIfMissing) Debug.LogWarning($"File {_path} not found!");
        return false;
    }


    public async Task<(bool loaded, T data)> LoadAsync()
    {
        T item = default;
        bool result = await Task.Run(() => Load(out item));
        return (result, item);
    }
}
