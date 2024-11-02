using System;
using UnityEngine;

[Serializable]
public class GameState : ISaveable
{
    public const string SAVE_NAME = "GameState.json";
    public string GetSaveLocation() => $"{Application.persistentDataPath}/{SAVE_NAME}";

    private SaveManager<GameState> saveManager = new SaveManager<GameState>();

    [SerializeField]
    [Min(0)]
    private byte _currentRoom = 0;

    public byte CurrentRoom
    {
        get => this._currentRoom;
        set { this._currentRoom = (byte)Mathf.Max(0, value); }
    }

    public void Save()
    {
        saveManager.Save(this, GetSaveLocation());
    }

    public bool Load()
    {
        GameState state;

        bool loadSuccess = saveManager.Load(GetSaveLocation(), out state, out _);
        if (loadSuccess)
        {
            this._currentRoom = state.CurrentRoom;
        }

        return loadSuccess;
    }
}