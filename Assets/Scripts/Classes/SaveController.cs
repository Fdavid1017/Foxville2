using System;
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
    bool _preserveBackup;

    string BackupPath => Path.ChangeExtension(_path, ".bak");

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

        var output = JsonConvert.SerializeObject(item, Formatting.Indented);
        new FileInfo(_path).Directory?.Create();
        if (!_preserveBackup && File.Exists(_path))
            File.Copy(_path, BackupPath, true);
        File.WriteAllText(_path, output);
        _preserveBackup = false;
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
                File.Replace(temporaryPath, _path, _preserveBackup ? null : BackupPath);
            else
                File.Move(temporaryPath, _path);
            _preserveBackup = false;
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


    public bool LoadRecoverable(out T item, Func<T, bool> isValid = null)
    {
        if (TryRead(_path, isValid, out item)) return true;
        if (!TryRead(BackupPath, isValid, out item)) return false;

        _preserveBackup = true;
        Debug.LogWarning($"Recovered save from {BackupPath}");
        return true;
    }

    static bool TryRead(string path, Func<T, bool> isValid, out T item)
    {
        item = default;
        try
        {
            var data = JsonConvert.DeserializeObject<T>(File.ReadAllText(path));
            if (data is not null && (isValid == null || isValid(data)))
            {
                item = data;
                return true;
            }
            Debug.LogWarning($"Invalid save: {path}");
        }
        catch (Exception exception) when (exception is FileNotFoundException or DirectoryNotFoundException) { }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException)
        {
            Debug.LogWarning($"Could not load {path}: {exception.Message}");
        }
        return false;
    }

    public async Task<(bool loaded, T data)> LoadAsync()
    {
        T item = default;
        bool result = await Task.Run(() => Load(out item));
        return (result, item);
    }
}
