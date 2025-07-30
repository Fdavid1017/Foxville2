using System;
using UnityEngine;
using UnityEngine.Events;

namespace MainGame
{
    [Serializable]
    public class GameState : Singleton<GameState>
    {
        public GameState()
        {
            SaveController = new SaveController<GameStateSaveWrapper>(GetSaveLocation());
            var loaded = SaveController.Load(out var save);

            if (loaded)
                CurrentRoom = save._currentRoom;
            else
                CurrentRoom = 0;

            onStateChanged.AddListener(Save);
        }

        public void Save()
        {
            SaveController.Save((GameStateSaveWrapper)this);
        }

        public const string SAVE_NAME = "GameState.json";

        public static string GetSaveLocation()
        {
            return $"{Application.persistentDataPath}/{SAVE_NAME}";
        }

        public UnityEvent onStateChanged = new();

        SaveController<GameStateSaveWrapper> SaveController;

        [SerializeField]
        Room _currentRoom = 0;

        public Room CurrentRoom
        {
            get => _currentRoom;
            set
            {
                _currentRoom = value;
                onStateChanged?.Invoke();
            }
        }

        public static explicit operator GameStateSaveWrapper(GameState state)
        {
            return new GameStateSaveWrapper
            {
                _currentRoom = state.CurrentRoom
            };
        }

        [Serializable]
        public class GameStateSaveWrapper
        {
            public Room _currentRoom;
        }
    }
}