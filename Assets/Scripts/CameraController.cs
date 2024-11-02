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
    }

    // Update is called once per frame
    void Update()
    {
    }

    void MoveToRoom(byte roomIndex)
    {
        
    }
}