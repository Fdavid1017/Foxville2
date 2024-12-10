using System;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class GameState : ISaveable
{
    private static GameState instance = null;

    public static GameState Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new GameState();
                instance.Load();
            }

            return instance;
        }
    }

    private GameState()
    {
    }


    public const string SAVE_NAME = "GameState.json";
    public static string GetSaveLocation() => $"{Application.persistentDataPath}/{SAVE_NAME}";

    public UnityEvent onStateChanged = new UnityEvent();

    private SaveManager<GameStateSaveWrapper> saveManager = new SaveManager<GameStateSaveWrapper>();

    [SerializeField]
    private Room _currentRoom = 0;

    public Room CurrentRoom
    {
        get => this._currentRoom;
        set
        {
            this._currentRoom = value;
            onStateChanged?.Invoke();
        }
    }

    public void Save()
    {
        saveManager.Save((GameStateSaveWrapper)this, GetSaveLocation());
    }

    public bool Load()
    {
        GameStateSaveWrapper state;

        bool loadSuccess = saveManager.Load(GetSaveLocation(), out state, out _);
        if (loadSuccess)
        {
            this.CurrentRoom = state._currentRoom;
        }

        return loadSuccess;
    }

    public static explicit operator GameStateSaveWrapper(GameState state) => new GameStateSaveWrapper()
    {
        _currentRoom = state.CurrentRoom,
    };

    [Serializable]
    public class GameStateSaveWrapper
    {
        public Room _currentRoom;
    }
}