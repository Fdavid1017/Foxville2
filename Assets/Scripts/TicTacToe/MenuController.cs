using System;
using System.Collections.Generic;
using MainGame;
using UnityEngine;
using UnityEngine.UIElements;

namespace TicTacToe
{
    public class MenuController : MonoBehaviour
    {
        public GameManager gameManager;
        public GameObject gameUI;

        private VisualElement xMark;
        private VisualElement oMark;
        private Dictionary<Difficulties, VisualElement> difficultyButtons = new();

        void Start()
        {
            gameUI.SetActive(false);

            #region UI Setup

            var root = gameObject.GetComponent<UIDocument>().rootVisualElement.Q<VisualElement>("Main");

            xMark = root.Q<VisualElement>("MarkSelect").Q<VisualElement>("xMark");
            oMark = root.Q<VisualElement>("MarkSelect").Q<VisualElement>("OMark");

            var difficultyContainer = root.Q<VisualElement>("DifficultyContainer");
            difficultyButtons = new()
            {
                { Difficulties.Easy, difficultyContainer.Q<VisualElement>("Easy") },
                { Difficulties.Medium, difficultyContainer.Q<VisualElement>("Medium") },
                { Difficulties.Hard, difficultyContainer.Q<VisualElement>("Hard") },
                { Difficulties.Impossible, difficultyContainer.Q<VisualElement>("Impossible") },
            };

            xMark.RegisterCallback<ClickEvent>((ClickEvent evt) => { SetMark(CellValue.X); });
            oMark.RegisterCallback<ClickEvent>((ClickEvent evt) => { SetMark(CellValue.O); });

            foreach (var button in difficultyButtons)
            {
                button.Value.RegisterCallback<ClickEvent>((ClickEvent evt) => { SetDifficulty(button.Key); });
            }

            var controlButtons = root.Q<VisualElement>("ControlButtons");
            controlButtons.Q<VisualElement>("PlayBtn")
                .RegisterCallback<ClickEvent>((ClickEvent evt) => { StartGame(); });
            controlButtons.Q<VisualElement>("ExitBtn")
                .RegisterCallback<ClickEvent>((ClickEvent evt) => { QuitGame(); });

            #endregion

            InitializeValues();
        }

        public void InitializeValues()
        {
            SetMark(gameManager.PlayerValue);
            SetDifficulty(gameManager.Difficulty);
        }

        private void SetMark(CellValue mark)
        {
            gameManager.PlayerValue = mark;

            if (mark == CellValue.X)
            {
                xMark.AddToClassList("mark-selected");
                oMark.RemoveFromClassList("mark-selected");
            }
            else
            {
                oMark.AddToClassList("mark-selected");
                xMark.RemoveFromClassList("mark-selected");
            }
        }

        private void SetDifficulty(Difficulties difficulty)
        {
            gameManager.Difficulty = difficulty;

            foreach (VisualElement element in difficultyButtons.Values)
            {
                element.RemoveFromClassList("button-selected");
            }

            difficultyButtons[difficulty].AddToClassList("button-selected");
        }

        private void StartGame()
        {
            gameManager.StartGame();
            gameUI.SetActive(true);
            gameObject.SetActive(false);
        }

        private void QuitGame()
        {
            // TODO
            throw new NotImplementedException();
        }
    }
}