using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace FoxRunner
{
    public class UIController : MonoBehaviour
    {
        VisualElement _gameOverPanel;
        VisualElement _gameStartPanel;

        void Start()
        {
            var root = gameObject.GetComponent<UIDocument>().rootVisualElement.Q<VisualElement>("Main");
            root.Q<VisualElement>("RestartBtn")
                .RegisterCallback((ClickEvent _) => { GameManager.Instance.NewGame(); });
            _gameOverPanel = root.Q<VisualElement>("GameOverPanel");
            _gameStartPanel = root.Q<VisualElement>("GameStartPanel");

            root.Q<VisualElement>("PointsPanel").Q<Label>("Current").dataSource = GameManager.Instance;
            root.Q<VisualElement>("PointsPanel").Q<Label>("HS").dataSource = GameManager.Instance;

            _gameOverPanel.visible = false;
            _gameStartPanel.visible = true;
        }

        public void OnNewGame()
        {
            if (_gameOverPanel != null)
                _gameOverPanel.visible = false;

            if (_gameStartPanel != null)
                _gameStartPanel.visible = true;
        }

        public void OnGameStart()
        {
            _gameStartPanel.visible = false;
        }

        public void OnGameOver()
        {
            _gameOverPanel.visible = true;
        }
    }
}