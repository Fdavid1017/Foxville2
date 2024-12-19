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
            bool loaded = SaveController.Load(out GameStateSaveWrapper save);

            if (loaded)
            {
                this.CurrentRoom = save._currentRoom;
            }
            else
            {
                this.CurrentRoom = 0;
            }

            onStateChanged.AddListener(Save);
        }

        public void Save()
        {
            SaveController.Save((GameStateSaveWrapper)this);
        }

        public const string SAVE_NAME = "GameState.json";
        public static string GetSaveLocation() => $"{Application.persistentDataPath}/{SAVE_NAME}";

        public UnityEvent onStateChanged = new UnityEvent();

        SaveController<GameStateSaveWrapper> SaveController;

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
}