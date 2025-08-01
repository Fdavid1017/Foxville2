using System;
using UnityEngine;
using UnityEngine.Events;

namespace MainGame
{
    [Serializable]
    public class GameState : Singleton<GameState>
    {
        public const string SaveName = "GameState.json";

        public UnityEvent onStateChanged = new();

        [SerializeField]
        Room _currentRoom = 0;

        SaveController<GameStateSaveWrapper> SaveController;

        public GameState()
        {
            SaveController = new SaveController<GameStateSaveWrapper>(GetSaveLocation());
            var loaded = SaveController.Load(out var save);

            CurrentRoom = loaded ? save._currentRoom : 0;

            onStateChanged.AddListener(Save);
        }

        public Room CurrentRoom
        {
            get => _currentRoom;
            set
            {
                _currentRoom = value;
                onStateChanged?.Invoke();
            }
        }

        public void Save()
        {
            SaveController.Save((GameStateSaveWrapper)this);
        }

        public static string GetSaveLocation()
        {
            return $"{Application.persistentDataPath}/{SaveName}";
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