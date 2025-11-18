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

            int backup = 0;
            // while (spawner.obstaclesParent.childCount > 0)
            // {
            //     Destroy(spawner.obstaclesParent.GetChild(0).gameObject);
            //
            //      backup++;
            //     if (backup > 1000)
            //     {
            //         Debug.LogError("MAX LOOP SIZE EXCEEDED");
            //         break;
            //     }
            // }

            for (int i = spawner.obstaclesParent.childCount - 1; i >= 0; i--)
            {
                Destroy(spawner.obstaclesParent.GetChild(i).gameObject);

                backup++;
                if (backup > 1000)
                {
                    Debug.LogError("MAX LOOP SIZE EXCEEDED");
                    break;
                }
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