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
        static readonly byte MaxWrongLettersCount = 9;

        public VisualTreeAsset letterAsset;
        public Color32 goodColor = new Color32(66, 143, 66, 255);
        public Color32 wrongColor = new Color32(148, 36, 26, 255);
        public Color32 deafultColor = new Color32(27, 27, 27, 255);
        public UnityEvent<byte> onWrongLetterChosen = new UnityEvent<byte>();
        public UnityEvent onGameRestarted = new UnityEvent();

        VisualElement lettersContainer;
        VisualElement wordToGuessContainer;
        readonly char[] letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();
        List<KeyCodeOption> keyCodeOptions = new List<KeyCodeOption>();
        List<KeyCodeResult> wordLetterPanels = new List<KeyCodeResult>();
        WordController wordController = new WordController();
        byte wrongLettersCount = 0;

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
                .RegisterCallback<ClickEvent>((ClickEvent evt) =>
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
            for (char c = 'A'; c <= 'Z'; c++)
            {
                KeyCode keyCode = (KeyCode)Enum.Parse(typeof(KeyCode), c.ToString());
                if (Input.GetKeyDown(keyCode))
                {
                    LetterClicked(keyCode);
                }
            }
        }

        private void InitGame()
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

        private void FillLetterOptions()
        {
            foreach (char letter in letters)
            {
                string letterValue = letter.ToString();
                var letterPanel = GenerateLetterOptionPanel(letterValue);
                keyCodeOptions.Add(letterPanel);
                lettersContainer.Add(letterPanel.Panel);
            }
        }

        private void FillWordToGuess()
        {
            wordToGuessContainer.Clear();
            wordLetterPanels.Clear();
            foreach (char letter in wordController.CurrentWord)
            {
                var letterPanel = GenerateLetterResultPanel(letter.ToString());
                wordLetterPanels.Add(letterPanel);
                wordToGuessContainer.Add(letterPanel.Panel);
            }
        }

        private KeyCodeOption GenerateLetterOptionPanel(string letterValue)
        {
            var (newLetterPanel, letterLabel) = GenerateLetterPanel(letterValue);
            var keycodePanel = new KeyCodeOption()
            {
                Panel = newLetterPanel,
                Label = letterLabel,
                KeyCode = StringToKeyCode(letterValue),
                IsPressed = false
            };

            newLetterPanel.AddToClassList(CursorController.InteractableUssClassName);
            newLetterPanel.RegisterCallback<ClickEvent>((ClickEvent evt) => LetterClicked(keycodePanel.KeyCode));
            return keycodePanel;
        }

        private KeyCodeResult GenerateLetterResultPanel(string letterValue)
        {
            var (newLetterPanel, letterLabel) = GenerateLetterPanel(letterValue, "_" /* Initially show underscores */);
            var keycodePanel = new KeyCodeResult()
            {
                Panel = newLetterPanel,
                Label = letterLabel,
                KeyCode = StringToKeyCode(letterValue),
                IsRevealed = false
            };

            return keycodePanel;
        }

        private (VisualElement newLetterPanel, Label letterLabel) GenerateLetterPanel(string letterValue,
            [CanBeNull] string initialText = null)
        {
            VisualElement newLetterPanel = letterAsset.Instantiate();
            newLetterPanel.name = letterValue;

            var letterContainer = newLetterPanel.Q<VisualElement>("LetterContainer");
            var letterLabel = letterContainer.Q<Label>("Letter");
            letterLabel.text = initialText ?? letterValue;
            return (newLetterPanel, letterLabel);
        }

        private void LetterClicked(KeyCode keyCode)
        {
            var completed = wordLetterPanels.All(x => x.IsRevealed);
            if (wrongLettersCount >= MaxWrongLettersCount || completed) return;

            var keyCodePanel = keyCodeOptions.First(x => x.KeyCode == keyCode);

            if (keyCodePanel.IsPressed) return;

            bool isCorrect = wordController.LetterInWord(keyCodePanel.Letter);

            keyCodePanel.SetColor(new StyleColor(isCorrect ? goodColor : wrongColor));
            keyCodePanel.Panel.SetEnabled(false);
            keyCodePanel.IsPressed = true;

            if (isCorrect)
            {
                var lettersInWord = wordLetterPanels.Where(x => x.KeyCode == keyCode);
                foreach (KeyCodeResult letterInWord in lettersInWord)
                {
                    letterInWord.IsRevealed = true;
                    letterInWord.Label.text = letterInWord.Letter.ToString();
                }
            }
            else
            {
                onWrongLetterChosen?.Invoke(++wrongLettersCount);
            }
        }

        private KeyCode StringToKeyCode(string letter) =>
            (KeyCode)Enum.Parse(typeof(KeyCode), letter.ToUpper());
    }
}