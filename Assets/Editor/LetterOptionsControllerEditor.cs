using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Hangman
{
    [CustomEditor(typeof(LetterOptionsController))]
    public class LetterOptionsControllerEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            LetterOptionsController letterOptions = (LetterOptionsController)target;

            // WordController mező reflectionnel
            var wordControllerField = typeof(LetterOptionsController)
                .GetField("WordController", BindingFlags.Instance | BindingFlags.NonPublic);

            var wordControllerInstance = wordControllerField?.GetValue(letterOptions);

            // CurrentWord property lekérése
            var currentWordProperty = wordControllerInstance?.GetType()
                .GetProperty("CurrentWord", BindingFlags.Instance | BindingFlags.Public);

            var currentWord = (currentWordProperty?.GetValue(wordControllerInstance) as string) ?? "-";

            GUILayout.Label($"Current word: {(Application.isPlaying ? currentWord : "-")}");
        }
    }
}