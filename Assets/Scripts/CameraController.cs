using System;
using System.Linq;
using AYellowpaper.SerializedCollections;
using UnityEngine;

namespace MainGame
{
    public class CameraController : MonoBehaviour
    {
        [SerializedDictionary("Room type", "Transform")]
        public SerializedDictionary<Room, Transform> rooms = new();

        public float speed = 5f;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            var current = transform.position;
            current.x = GetRoomXPosition(GameState.Instance.CurrentRoom);
            transform.position = current;
        }

        // Update is called once per frame
        void Update()
        {
            if (PauseMenu.Blocked) return;
            if (Input.GetKeyDown(KeyCode.LeftArrow)) MoveToPreviousRoom();

            if (Input.GetKeyDown(KeyCode.RightArrow)) MoveToNextRoom();
        }

        public void MoveToPreviousRoom()
        {
            var previousRoom = GetPreviousRoom();
            if (previousRoom == GameState.Instance.CurrentRoom) return;
            GameState.Instance.CurrentRoom = previousRoom;
            MoveToRoom(previousRoom);
        }

        public void MoveToNextRoom()
        {
            var nextRoom = GetNextRoom();
            if (nextRoom != GameState.Instance.CurrentRoom) MoveToRoom(nextRoom);
        }

        void MoveToRoom(byte roomIndex)
        {
            MoveToRoom((Room)Enum.ToObject(typeof(Room), roomIndex));
        }

        public void MoveToRoom(Room roomType)
        {
            FoxAudio.Play(FoxAudio.Cue.Whoosh, .32f);
            GameState.Instance.CurrentRoom = roomType;
            if (LeanTween.isTweening(gameObject))
                LeanTween.cancel(gameObject);

            LeanTween.moveX(gameObject, GetRoomXPosition(roomType), speed).setEase(LeanTweenType.easeOutCubic);
        }

        float GetRoomXPosition(Room roomType)
        {
            return rooms[roomType].position.x;
        }

        Room GetPreviousRoom()
        {
            var roomKeys = rooms.Keys.ToList();
            var currentRoomIndex = roomKeys.IndexOf(GameState.Instance.CurrentRoom);

            if (currentRoomIndex == -1) throw new IndexOutOfRangeException();

            return currentRoomIndex == 0 ? roomKeys[currentRoomIndex] : roomKeys[currentRoomIndex - 1];
        }

        Room GetNextRoom()
        {
            var roomKeys = rooms.Keys.ToList();
            var currentRoomIndex = roomKeys.IndexOf(GameState.Instance.CurrentRoom);

            if (currentRoomIndex == -1) throw new IndexOutOfRangeException();

            return currentRoomIndex == roomKeys.Count - 1 ? roomKeys[currentRoomIndex] : roomKeys[currentRoomIndex + 1];
        }
    }
}