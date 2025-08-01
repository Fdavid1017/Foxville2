using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace Hangman
{
    public class GameManager : MonoBehaviour
    {
        const byte MaxWrongLettersCount = 9;

        public VisualTreeAsset letterAsset;
        public Color32 goodColor = new(66, 143, 66, 255);
        public Color32 wrongColor = new(148, 36, 26, 255);
        public Color32 deafultColor = new(27, 27, 27, 255);
        public UnityEvent<byte> onWrongLetterChosen = new();
        public UnityEvent onGameRestarted = new();
        readonly List<KeyCodeOption> keyCodeOptions = new();
        readonly char[] letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();
        readonly WordController wordController = new();
        readonly List<KeyCodeResult> wordLetterPanels = new();
        MinigameRewardConfig config;

        VisualElement lettersContainer;
        PetStatsHelper petStatsHelper;
        VisualElement wordToGuessContainer;
        byte wrongLettersCount;

        void Awake()
        {
            config = new MinigameRewardConfig();
            config.Load();
            petStatsHelper = new PetStatsHelper();
        }

        void Start()
        {
            var root = gameObject.GetComponent<UIDocument>().rootVisualElement;
            var mainElement = root.Q<VisualElement>("Main");
            var rightSide = mainElement.Q<VisualElement>("RightSide");

            lettersContainer = rightSide.Q<VisualElement>("LettersContainer");
            wordToGuessContainer = mainElement
                .Q<VisualElement>("LeftSide")
                .Q<VisualElement>("WordToGuess");

            rightSide.Q<VisualElement>("Footer")
                .Q<VisualElement>("RestartText")
                .RegisterCallback((ClickEvent _) =>
                {
                    InitGame();
                    onGameRestarted?.Invoke();
                });

            FillLetterOptions();

            CursorController.Instance.SetupUIElements();

            FillWordToGuess();
        }

        void Update()
        {
            for (var c = 'A'; c <= 'Z'; c++)
            {
                var keyCode = (KeyCode)Enum.Parse(typeof(KeyCode), c.ToString());
                if (Input.GetKeyDown(keyCode)) LetterClicked(keyCode);
            }
        }

        void InitGame()
        {
            wordController.SetRandomWord();
            wrongLettersCount = 0;

            // Reset letters
            foreach (var keyCodeOption in keyCodeOptions)
            {
                keyCodeOption.SetColor(new StyleColor(deafultColor));
                keyCodeOption.Panel.SetEnabled(true);
                keyCodeOption.IsPressed = false;
            }

            FillWordToGuess();
        }

        void FillLetterOptions()
        {
            foreach (var letter in letters)
            {
                var letterValue = letter.ToString();
                var letterPanel = GenerateLetterOptionPanel(letterValue);
                keyCodeOptions.Add(letterPanel);
                lettersContainer.Add(letterPanel.Panel);
            }
        }

        void FillWordToGuess()
        {
            wordToGuessContainer.Clear();
            wordLetterPanels.Clear();
            foreach (var letter in wordController.CurrentWord)
            {
                var letterPanel = GenerateLetterResultPanel(letter.ToString());
                wordLetterPanels.Add(letterPanel);
                wordToGuessContainer.Add(letterPanel.Panel);
            }
        }

        KeyCodeOption GenerateLetterOptionPanel(string letterValue)
        {
            var (newLetterPanel, letterLabel) = GenerateLetterPanel(letterValue);
            var keycodePanel = new KeyCodeOption
            {
                Panel = newLetterPanel,
                Label = letterLabel,
                KeyCode = letterValue.ToKeyCode(),
                IsPressed = false
            };

            newLetterPanel.AddToClassList(CursorController.InteractableUssClassName);
            newLetterPanel.RegisterCallback((ClickEvent _) => LetterClicked(keycodePanel.KeyCode));
            return keycodePanel;
        }

        KeyCodeResult GenerateLetterResultPanel(string letterValue)
        {
            var (newLetterPanel, letterLabel) = GenerateLetterPanel(letterValue, "_" /* Initially show underscores */);
            var keycodePanel = new KeyCodeResult
            {
                Panel = newLetterPanel,
                Label = letterLabel,
                KeyCode = letterValue.ToKeyCode(),
                IsRevealed = false
            };

            return keycodePanel;
        }

        (VisualElement newLetterPanel, Label letterLabel) GenerateLetterPanel(string letterValue,
            [CanBeNull] string initialText = null)
        {
            VisualElement newLetterPanel = letterAsset.Instantiate();
            newLetterPanel.name = letterValue;

            var letterContainer = newLetterPanel.Q<VisualElement>("LetterContainer");
            var letterLabel = letterContainer.Q<Label>("Letter");
            letterLabel.text = initialText ?? letterValue;
            return (newLetterPanel, letterLabel);
        }

        void LetterClicked(KeyCode keyCode)
        {
            var completed = wordLetterPanels.All(x => x.IsRevealed);
            if (wrongLettersCount >= MaxWrongLettersCount || completed) return;

            var keyCodePanel = keyCodeOptions.First(x => x.KeyCode == keyCode);

            if (keyCodePanel.IsPressed) return;

            var isCorrect = wordController.LetterInWord(keyCodePanel.Letter);

            keyCodePanel.SetColor(new StyleColor(isCorrect ? goodColor : wrongColor));
            keyCodePanel.Panel.SetEnabled(false);
            keyCodePanel.IsPressed = true;

            if (isCorrect)
            {
                var lettersInWord = wordLetterPanels.Where(x => x.KeyCode == keyCode);
                foreach (var letterInWord in lettersInWord)
                {
                    letterInWord.IsRevealed = true;
                    letterInWord.Label.text = letterInWord.Letter.ToString();
                }
            }
            else
            {
                onWrongLetterChosen?.Invoke(++wrongLettersCount);
            }


            completed = wordLetterPanels.All(x => x.IsRevealed);
            if (wrongLettersCount >= MaxWrongLettersCount || completed) GameEnded(completed);
        }

        void GameEnded(bool wordGuessed)
        {
            petStatsHelper.PetStatValues.Money +=
                config.Hangman.PerCorrectLetter * wordLetterPanels.Count(x => x.IsRevealed);
            petStatsHelper.PetStatValues.Cleanliness -= config.Cleanliness;
            petStatsHelper.PetStatValues.Fatigue -= config.Fatigue;

            if (wordGuessed)
            {
                petStatsHelper.PetStatValues.Mood += config.Hangman.GuessedMood;
                petStatsHelper.PetStatValues.Money += config.Hangman.WordGuessedBonus;
            }
            else
            {
                petStatsHelper.PetStatValues.Mood += config.Hangman.Mood;
            }

            petStatsHelper.Save();
        }
    }
}