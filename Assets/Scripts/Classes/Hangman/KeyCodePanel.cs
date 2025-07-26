using UnityEngine;
using UnityEngine.UIElements;

namespace Hangman
{
    public class KeyCodePanel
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

    public class KeyCodeOption : KeyCodePanel
    {
        public bool IsPressed { get; set; }
    }

    public class KeyCodeResult : KeyCodePanel
    {
        public bool IsRevealed { get; set; }
    }
}