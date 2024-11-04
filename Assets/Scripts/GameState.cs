using System;
using UnityEngine;

[Serializable]
public class GameState : ISaveable
{
    public const string SAVE_NAME = "GameState.json";
    public string GetSaveLocation() => $"{Application.persistentDataPath}/{SAVE_NAME}";

    private SaveManager<GameState> saveManager = new SaveManager<GameState>();

    [SerializeField]
    private Room _currentRoom = 0;

    public Room CurrentRoom
    {
        get => this._currentRoom;
        set { this._currentRoom = value; }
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