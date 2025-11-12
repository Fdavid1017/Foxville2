using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace FoxRunner
{
    public class UIController : MonoBehaviour
    {
        VisualElement _gameOverPanel;

        void Start()
        {
            var root = gameObject.GetComponent<UIDocument>().rootVisualElement;
            root.Q<VisualElement>("RestartBtn")
                .RegisterCallback((ClickEvent _) => { GameManager.Instance.NewGame(); });
            _gameOverPanel = root.Q<VisualElement>("GameOverPanel");
            _gameOverPanel.visible = false;
        }

        public void OnNewGame()
        {
            _gameOverPanel.visible = false;
        }

        public void OnGameStart()
        {
        }

        public void OnGameOver()
        {
            _gameOverPanel.visible = true;
        }
    }
}