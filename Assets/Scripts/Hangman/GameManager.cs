using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hangman
{
    public class GameManager : MonoBehaviour
    {
        public VisualTreeAsset letterAsset;
        public StyleColor goodColor = new StyleColor(new Color32(66, 143, 66, 255));
        public StyleColor wrongColor = new StyleColor(new Color32(148, 36, 26, 255));

        private VisualElement lettersContainer;
        private VisualElement wordToGuessContainer;
        private char[] letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();
        private List<KeyCodeOption> keyCodeOptions = new List<KeyCodeOption>();
        private List<KeyCodeResult> wordLetterPanels = new List<KeyCodeResult>();
        WordController WordController = new WordController();

        void Start()
        {
            var root = gameObject.GetComponent<UIDocument>().rootVisualElement;
            var mainElement = root.Q<VisualElement>("Main");
            lettersContainer = mainElement
                .Q<VisualElement>("RightSide")
                .Q<VisualElement>("LettersContainer");
            wordToGuessContainer = mainElement
                .Q<VisualElement>("LeftSide")
                .Q<VisualElement>("WordToGuess");

            FillLetterOptions();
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
            foreach (char letter in WordController.CurrentWord)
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
            var keyCodePanel = keyCodeOptions.First(x => x.KeyCode == keyCode);

            if (keyCodePanel.IsPressed) return;

            bool isCorrect = WordController.LetterInWord(keyCodePanel.Letter);

            keyCodePanel.SetColor(isCorrect ? goodColor : wrongColor);
            keyCodePanel.Panel.SetEnabled(false);
            keyCodePanel.IsPressed = true;

            if (isCorrect)
            {
                var lettersInWord = wordLetterPanels.Where(x => x.KeyCode == keyCode);
                foreach (KeyCodePanel letterInWord in lettersInWord)
                {
                    letterInWord.Label.text = letterInWord.Letter.ToString();
                }
            }
        }

        private KeyCode StringToKeyCode(string letter) =>
            (KeyCode)Enum.Parse(typeof(KeyCode), letter.ToUpper());

        private class KeyCodePanel
        {
            public VisualElement Panel { get; set; }
            public Label Label { get; set; }
            public KeyCode KeyCode { get; set; }

            public char Letter => KeyCode.ToString()[0];

            public void SetColor(StyleColor color)
            {
                Label.style.color = color;
            }
        }

        private class KeyCodeOption : KeyCodePanel
        {
            public bool IsPressed { get; set; }
        }

        private class KeyCodeResult : KeyCodePanel
        {
            public bool IsRevealed { get; set; }
        }
    }
}