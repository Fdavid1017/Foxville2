using System;
using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using AYellowpaper.SerializedCollections;

public enum Room
{
    GamingRoom = 0,
    Kitchen = 1,
    Bathroom = 2,
    Bedroom = 3
}


public class CameraController : MonoBehaviour
{
    [SerializedDictionary("Room type", "Transform")]
    public SerializedDictionary<Room, Transform> rooms =
        new SerializedDictionary<Room, Transform>();

    public GameState gameState = new GameState();
    public float speed = 5f;

    private void Awake()
    {
        gameState.Load();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var current = transform.position;
        current.x = GetRoomXPosition(gameState.CurrentRoom);
        transform.position = current;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            MoveToPreviousRoom();
        }

        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            MoveToNextRoom();
        }
    }

    void OnDestroy()
    {
        gameState.Save();
    }

    public void MoveToPreviousRoom()
    {
        Room previousRoom = GetPreviousRoom();
        if (previousRoom != gameState.CurrentRoom)
        {
            gameState.CurrentRoom = previousRoom;
            MoveToRoom(previousRoom);
        }
    }

    public void MoveToNextRoom()
    {
        Room nextRoom = GetNextRoom();
        if (nextRoom != gameState.CurrentRoom)
        {
            MoveToRoom(nextRoom);
        }
    }

    private void MoveToRoom(byte roomIndex)
    {
        MoveToRoom((Room)Enum.ToObject(typeof(Room), roomIndex));
    }

    public void MoveToRoom(Room roomType)
    {
        gameState.CurrentRoom = roomType;
        if (LeanTween.isTweening(gameObject))
            LeanTween.cancel(gameObject);

        LeanTween.moveX(gameObject, GetRoomXPosition(roomType), speed).setEase(LeanTweenType.easeOutCubic);
    }

    private float GetRoomXPosition(Room roomType)
    {
        return this.rooms[roomType].position.x;
    }

    private Room GetPreviousRoom()
    {
        var roomKeys = rooms.Keys.ToList();
        int currentRoomIndex = roomKeys.IndexOf(gameState.CurrentRoom);

        if (currentRoomIndex == -1) throw new IndexOutOfRangeException();

        return currentRoomIndex == 0 ? roomKeys[currentRoomIndex] : roomKeys[currentRoomIndex - 1];
    }

    private Room GetNextRoom()
    {
        var roomKeys = rooms.Keys.ToList();
        int currentRoomIndex = roomKeys.IndexOf(gameState.CurrentRoom);

        if (currentRoomIndex == -1) throw new IndexOutOfRangeException();

        return currentRoomIndex == roomKeys.Count - 1 ? roomKeys[currentRoomIndex] : roomKeys[currentRoomIndex + 1];
    }
}