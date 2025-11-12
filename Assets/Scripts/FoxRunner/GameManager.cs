using System;
using UnityEngine;
using UnityEngine.Events;

namespace FoxRunner
{
    public class GameManager : SingletonBehaviour<GameManager>
    {
        public UnityEvent OnNewGame;
        public UnityEvent OnGameStarted;
        public UnityEvent OnGameOver;

        public float initialGameSpeed = 5f;
        public float gameSpeedIncreaseRate = 0.1f;
        public float GameSpeed { get; private set; }
        public PlayerController player;
        public Spawner spawner;

        void Start()
        {
            NewGame();
        }

        void Update()
        {
            if (GameSpeed != 0)
                GameSpeed += Time.deltaTime * gameSpeedIncreaseRate;
        }

        public void NewGame()
        {
            GameSpeed = 0;
            enabled = true;
            player.gameObject.SetActive(true);
            spawner.gameObject.SetActive(false);

            while (spawner.obstaclesParent.transform.childCount > 0)
            {
                Destroy(spawner.obstaclesParent.transform.GetChild(0));
            }

            OnNewGame?.Invoke();
        }

        public void StartGame()
        {
            GameSpeed = initialGameSpeed;
            spawner.gameObject.SetActive(true);
            OnGameStarted?.Invoke();
        }

        public void GameOver()
        {
            GameSpeed = 0f;
            player.gameObject.SetActive(false);
            spawner.gameObject.SetActive(false);
            OnGameOver?.Invoke();
        }
    }
}