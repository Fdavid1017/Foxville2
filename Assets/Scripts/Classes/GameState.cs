using System;
using UnityEngine;
using UnityEngine.Events;

namespace MainGame
{
    public class GameState
    {
        public const string SaveName = "GameState.json";

        public UnityEvent onStateChanged = new();

        static GameState instance;

        public static GameState Instance => instance ??= Load();

        Room _currentRoom;
        readonly SaveController<GameStateSaveWrapper> saveController;

        GameState(SaveController<GameStateSaveWrapper> saveController, Room currentRoom)
        {
            this.saveController = saveController;
            _currentRoom = currentRoom;
        }

        static GameState Load()
        {
            var saveController = new SaveController<GameStateSaveWrapper>(GetSaveLocation(), atomic: true);
            saveController.LoadRecoverable(out var save, data => Enum.IsDefined(typeof(Room), data._currentRoom));

            var state = new GameState(saveController, save?._currentRoom ?? Room.GamingRoom);
            state.onStateChanged.AddListener(state.Save);
            return state;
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
            saveController.Save((GameStateSaveWrapper)this);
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
