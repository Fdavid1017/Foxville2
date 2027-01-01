using System;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;
using Random = System.Random;

namespace Hangman
{
    public class WordController
    {
        string[] words;

        public WordController()
        {
            SetRandomWord();
        }

        static string WordsJsonPath => $"{Application.streamingAssetsPath}/HangmanWords.json";

        public string CurrentWord { get; private set; }

        public void SetRandomWord()
        {
            CurrentWord = GetRandomWord();
        }


        void SetWordsList()
        {
            if (!File.Exists(WordsJsonPath))
                throw new Exception("Words JSON file not found at " + WordsJsonPath);

            var json = File.ReadAllText(WordsJsonPath);
            words = JsonConvert.DeserializeObject<string[]>(json);
            if (words == null || words.Length == 0)
                throw new Exception("No words found in the JSON file.");
        }

        string GetRandomWord()
        {
            if (words == null || words.Length == 0) SetWordsList();
            return words![new Random().Next(0, words.Length)].ToUpperInvariant();
        }

        public bool LetterInWord(char letter)
        {
            if (string.IsNullOrEmpty(CurrentWord))
                throw new Exception("Current word is not set.");

            return CurrentWord.Contains(char.ToUpperInvariant(letter));
        }
    }
}
