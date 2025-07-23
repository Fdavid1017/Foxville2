using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hangman
{
    public class LetterOptionsController : MonoBehaviour
    {
        public VisualTreeAsset letterAsset;
        public StyleColor goodColor = new StyleColor(new Color32(66, 143, 66, 255));
        public StyleColor wrongColor = new StyleColor(new Color32(148, 36, 26, 255));
        //  public UnityEvent<KeyCode> onLetterPressed = new UnityEvent<KeyCode>();

        private VisualElement lettersContainer;
        private char[] letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();
        private List<KeyCodePanel> keyCodePanels = new List<KeyCodePanel>();
        WordController WordController = new WordController();

        void Start()
        {
            var root = gameObject.GetComponent<UIDocument>().rootVisualElement;
            lettersContainer = root.Q<VisualElement>("Main")
                .Q<VisualElement>("RightSide")
                .Q<VisualElement>("LettersContainer");

            FillLetterOptions();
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
                var letterPanel = GenerateLetterPanel(letterValue);
                keyCodePanels.Add(letterPanel);
                lettersContainer.Add(letterPanel.Panel);
            }
        }

        KeyCodePanel GenerateLetterPanel(string letterValue)
        {
            VisualElement newLetterPanel = letterAsset.Instantiate();
            newLetterPanel.name = letterValue;

            var letterContainer = newLetterPanel.Q<VisualElement>("LetterContainer");
            var letterLabel = letterContainer.Q<Label>("Letter");
            letterLabel.text = letterValue;

            var keycodePanel = new KeyCodePanel()
            {
                Panel = newLetterPanel,
                Label = letterLabel,
                KeyCode = StringToKeyCode(letterValue),
                IsPressed = false
            };

            newLetterPanel.RegisterCallback<ClickEvent>((ClickEvent evt) => LetterClicked(keycodePanel.KeyCode));
            return keycodePanel;
        }

        private void LetterClicked(KeyCode keyCode)
        {
            var keyCodePanel = keyCodePanels.First(x => x.KeyCode == keyCode);

            if (keyCodePanel.IsPressed) return;

            bool isCorrect = WordController.LetterInWord(keyCodePanel.Letter);

            keyCodePanel.Label.style.color = isCorrect ? goodColor : wrongColor;
            keyCodePanel.Panel.SetEnabled(false);
            keyCodePanel.IsPressed = true;
        }

        private KeyCode StringToKeyCode(string letter) =>
            (KeyCode)Enum.Parse(typeof(KeyCode), letter.ToUpper());

        private class KeyCodePanel
        {
            public VisualElement Panel { get; set; }
            public Label Label { get; set; }
            public KeyCode KeyCode { get; set; }
            public bool IsPressed { get; set; }

            public char Letter => KeyCode.ToString()[0];
        }
    }
}