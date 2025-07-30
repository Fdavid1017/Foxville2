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

        VisualElement xMark;
        VisualElement oMark;
        Dictionary<Difficulties, VisualElement> difficultyButtons = new();

        void OnEnable()
        {
            gameUI.SetActive(false);

            #region UI Setup

            var root = gameObject.GetComponent<UIDocument>().rootVisualElement.Q<VisualElement>("Main");

            xMark = root.Q<VisualElement>("MarkSelect").Q<VisualElement>("xMark");
            oMark = root.Q<VisualElement>("MarkSelect").Q<VisualElement>("OMark");

            var difficultyContainer = root.Q<VisualElement>("DifficultyContainer");
            difficultyButtons = new Dictionary<Difficulties, VisualElement>
            {
                { Difficulties.Easy, difficultyContainer.Q<VisualElement>("Easy") },
                { Difficulties.Medium, difficultyContainer.Q<VisualElement>("Medium") },
                { Difficulties.Hard, difficultyContainer.Q<VisualElement>("Hard") },
                { Difficulties.Impossible, difficultyContainer.Q<VisualElement>("Impossible") }
            };

            xMark.RegisterCallback<ClickEvent>((ClickEvent evt) => { SetMark(CellValue.X); });
            oMark.RegisterCallback<ClickEvent>((ClickEvent evt) => { SetMark(CellValue.O); });

            foreach (var button in difficultyButtons)
                button.Value.RegisterCallback<ClickEvent>((ClickEvent evt) => { SetDifficulty(button.Key); });

            var controlButtons = root.Q<VisualElement>("ControlButtons");
            controlButtons.Q<VisualElement>("PlayBtn")
                .RegisterCallback<ClickEvent>((ClickEvent evt) => { StartGame(); });
            controlButtons.Q<VisualElement>("ExitBtn")
                .RegisterCallback<ClickEvent>((ClickEvent evt) => { QuitGame(); });

            #endregion

            SetMark(gameManager.PlayerValue);
            SetDifficulty(gameManager.Difficulty);
        }

        void SetMark(CellValue mark)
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

        void SetDifficulty(Difficulties difficulty)
        {
            gameManager.Difficulty = difficulty;

            foreach (var element in difficultyButtons.Values) element.RemoveFromClassList("button-selected");

            difficultyButtons[difficulty].AddToClassList("button-selected");
        }

        void StartGame()
        {
            gameManager.StartGame();
            gameUI.SetActive(true);
            gameObject.SetActive(false);

            CursorController.Instance.SetupUIElements();
        }

        void QuitGame()
        {
            // TODO
            throw new NotImplementedException();
        }
    }
}