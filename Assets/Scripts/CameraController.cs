using System;
using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class CameraController : MonoBehaviour
{
    public List<Transform> Rooms = new List<Transform>();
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
            byte nextRoom = (byte)Mathf.Clamp(gameState.CurrentRoom - 1, 0, Rooms.Count - 1);
            if (nextRoom != gameState.CurrentRoom)
            {
                gameState.CurrentRoom = nextRoom;
                MoveToRoom(nextRoom);
            }
        }

        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            byte nextRoom = (byte)Mathf.Clamp(gameState.CurrentRoom + 1, 0, Rooms.Count - 1);
            if (nextRoom != gameState.CurrentRoom)
            {
                gameState.CurrentRoom = nextRoom;
                MoveToRoom(nextRoom);
            }
        }
    }

    void OnDestroy()
    {
        gameState.Save();
    }

    void MoveToRoom(byte roomIndex)
    {
        if (LeanTween.isTweening(gameObject))
            LeanTween.cancel(gameObject);

        LeanTween.moveX(gameObject, GetRoomXPosition(roomIndex), speed).setEase(LeanTweenType.easeOutCubic);
    }

    float GetRoomXPosition(byte roomIndex) => Rooms[roomIndex].position.x;
}