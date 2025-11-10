using System;
using UnityEngine;

namespace FoxRunner
{
    public class GameManager : SingletonBehaviour<GameManager>
    {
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
            GameSpeed += Time.deltaTime * gameSpeedIncreaseRate;
        }

        void NewGame()
        {
            GameSpeed = initialGameSpeed;
            enabled = true;
            player.gameObject.SetActive(true);
            spawner.gameObject.SetActive(true);

            while (spawner.obstaclesParent.transform.childCount > 0)
            {
                Destroy(spawner.obstaclesParent.transform.GetChild(0));
            }
        }

        public void GameOver()
        {
            Debug.Log("Game Over");
            GameSpeed = 0f;
            enabled = false;
            player.gameObject.SetActive(false);
            spawner.gameObject.SetActive(false);
        }
    }
}