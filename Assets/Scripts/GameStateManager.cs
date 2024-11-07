using System;
using UnityEngine;

public class GameStateManager : MonoBehaviour
{ 
    void Awake()
    {
        var init = GameState.Instance;
    }

    void Start()
    {
        GameState.Instance.onStateChanged?.Invoke();
    }

    void OnDestroy()
    {
        GameState.Instance.Save();
    }
}