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

        public int Score => Mathf.RoundToInt(score);
        public int Record => Mathf.RoundToInt(highScore);

        void Start()
        {
            highScore = PlayerPrefs.GetFloat("HighScore", 0);
            NewGame();
        }

        void Update()
        {
            if (GameSpeed != 0)
            {
                GameSpeed = Mathf.Min(12f, GameSpeed + Time.deltaTime * gameSpeedIncreaseRate);
                score += GameSpeed * Time.deltaTime;
                if (score > highScore)
                {
                    highScore = score;
                }
            }
        }

        public void NewGame()
        {
            score = 0f;
            GameSpeed = 0;
            enabled = true;
            player.gameObject.SetActive(true);
            spawner.gameObject.SetActive(false);

            ClearObstacles();
            spawner.Preview();

            OnNewGame?.Invoke();
        }

        void ClearObstacles()
        {
            foreach (Transform obstacle in spawner.obstaclesParent)
            {
                obstacle.gameObject.SetActive(false);
                Destroy(obstacle.gameObject);
            }
        }

        public void StartGame()
        {
            ClearObstacles();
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
            PlayerPrefs.Save();
            OnGameOver?.Invoke();
        }
    }
}
