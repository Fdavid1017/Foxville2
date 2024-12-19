using System;
using UnityEngine;

namespace MainGame
{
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
}