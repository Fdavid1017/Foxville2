using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Hangman
{
    [CustomEditor(typeof(GameManager))]
    public class GameManagerEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            GameManager letterOptions = (GameManager)target;

            // WordController mező reflectionnel
            var wordControllerField = typeof(GameManager)
                .GetField("wordController", BindingFlags.Instance | BindingFlags.NonPublic);

            var wordControllerInstance = wordControllerField?.GetValue(letterOptions);

            // CurrentWord property lekérése
            var currentWordProperty = wordControllerInstance?.GetType()
                .GetProperty("CurrentWord", BindingFlags.Instance | BindingFlags.Public);
            
            var currentWord = currentWordProperty?.GetValue(wordControllerInstance) as string;
            
            GUILayout.Label($"Current word: {(Application.isPlaying ? currentWord : "-")}");
        }
    }
}