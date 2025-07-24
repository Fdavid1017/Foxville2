using System;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

namespace Hangman
{
    public class WordController
    {
        private static string WordsJsonPath => $"{Application.streamingAssetsPath}/HangmanWords.json";

        public string CurrentWord { get; private set; }

        public WordController()
        {
            SetRandomWord();
        }

        public void SetRandomWord()
        {
            CurrentWord = GetRandomWord();
        }

        private string GetRandomWord()
        {
            if (!File.Exists(WordsJsonPath))
                throw new Exception("Words JSON file not found at " + WordsJsonPath);

            string json = File.ReadAllText(WordsJsonPath);
            string[] words = JsonConvert.DeserializeObject<string[]>(json);
            if (words == null || words.Length == 0)
                throw new Exception("No words found in the JSON file.");

            return words[new System.Random().Next(0, words.Length + 1)].ToUpper();
        }

        public bool LetterInWord(char letter)
        {
            if (string.IsNullOrEmpty(CurrentWord))
                throw new Exception("Current word is not set.");

            return CurrentWord.Contains(letter.ToString().ToUpper());
        }
    }
}