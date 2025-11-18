using System;
using Unity.Properties;
using UnityEditor.Localization.Plugins.XLIFF.V20;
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

        float score = 0;
        float highScore = 0;

        [CreateProperty]
        public string ScoreText =>
            string.Format(new System.Globalization.CultureInfo("hu-HU"), "{0:N0}", Mathf.RoundToInt(score));

        [CreateProperty]
        public string HighScoreText =>
            $"HS {string.Format(new System.Globalization.CultureInfo("hu-HU"), "{0:N0}", Mathf.RoundToInt(highScore))}";

        void Start()
        {
            NewGame();
            highScore = PlayerPrefs.GetFloat("HighScore", 0);
        }

        void Update()
        {
            if (GameSpeed != 0)
            {
                GameSpeed += Time.deltaTime * gameSpeedIncreaseRate;
                score += GameSpeed * Time.deltaTime;
                if (score > highScore)
                {
                    highScore = score;
                }
            }
        }

        public void NewGame()
        {
            GameSpeed = 0;
            enabled = true;
            player.gameObject.SetActive(true);
            spawner.gameObject.SetActive(false);

            int backup = 0;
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
            PlayerPrefs.SetFloat("HighScore", highScore);
            OnGameOver?.Invoke();
        }
    }
}