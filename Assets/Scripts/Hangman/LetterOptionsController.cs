using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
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

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            var root = gameObject.GetComponent<UIDocument>().rootVisualElement;
            lettersContainer = root.Q<VisualElement>("Main")
                .Q<VisualElement>("RightSide")
                .Q<VisualElement>("LettersContainer");

            FillLetterOptions();
        }

        private void FillLetterOptions()
        {
            foreach (char letter in letters)
            {
                string letterValue = letter.ToString();
                ;
                lettersContainer.Add(GenerateLetterPanel(letterValue));
            }
        }

        VisualElement GenerateLetterPanel(string letterValue)
        {
            VisualElement newLetterPanel = letterAsset.Instantiate();
            newLetterPanel.name = letterValue;

            var letterContainer = newLetterPanel.Q<VisualElement>("LetterContainer");
            var letterLabel = letterContainer.Q<Label>("Letter");
            letterLabel.text = letterValue;

            newLetterPanel.RegisterCallback<ClickEvent>((ClickEvent evt) =>
                LetterClicked(StringToKeyCode(letterValue), letterContainer, letterLabel));
            return newLetterPanel;
        }

        private void LetterClicked(KeyCode letterCode, VisualElement letterPanel, Label label)
        {
            label.style.color = wrongColor;
            letterPanel.SetEnabled(false);
        }

        private KeyCode StringToKeyCode(string letter) =>
            (KeyCode)Enum.Parse(typeof(KeyCode), letter.ToUpper());
    }
}