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

        public void MoveToPreviousRoom() => MoveToAdjacentRoom(-1);

        public void MoveToNextRoom() => MoveToAdjacentRoom(1);

        void MoveToAdjacentRoom(int direction)
        {
            var currentRoom = GameState.Instance.CurrentRoom;
            var destination = GetAdjacentRoom(currentRoom, direction);
            if (destination != currentRoom) MoveToRoom(destination);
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

        Room GetAdjacentRoom(Room currentRoom, int direction)
        {
            var roomKeys = rooms.Keys.ToList();
            var currentRoomIndex = roomKeys.IndexOf(currentRoom);
            if (currentRoomIndex == -1) throw new IndexOutOfRangeException();

            return roomKeys[Mathf.Clamp(currentRoomIndex + direction, 0, roomKeys.Count - 1)];
        }
    }
}
