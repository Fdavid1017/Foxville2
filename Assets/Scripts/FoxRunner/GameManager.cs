using System;
using UnityEngine;

namespace FoxRunner
{
    public class GameManager : SingletonBehaviour<GameManager>
    {
        public float initialGameSpeed = 5f;
        public float gameSpeedIncreaseRate = 0.1f;
        public float gameSpeed { get; private set; }

        void Start()
        {
            NewGame();
        }

        void Update()
        {
            gameSpeed += Time.deltaTime * gameSpeedIncreaseRate;
        }

        private void NewGame()
        {
            gameSpeed = initialGameSpeed;
        }
    }
}