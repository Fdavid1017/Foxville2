using System.Collections;
using System.Collections.Generic;
using System.Linq;
using MainGame;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using UnityEngine.UIElements;

namespace Hangman
{
    public class GameManager : MonoBehaviour
    {
        enum State { Loading, Playing, ConfirmQuit, Finished, Leaving }

        readonly VisualElement[] lights = new VisualElement[6];
        readonly Dictionary<char, Button> keys = new();
        readonly List<Label> tiles = new();
        MinigameRewardConfig config;
        WordController words;
        PetStatsHelper stats;
        StringTable table;
        VisualElement stage;
        VisualElement overlay;
        Button primary;
        State state;
        int remaining;
        [SerializeField] Shader forestShader;
        [SerializeField] Texture2D blinkFrame;
        ForestAnimation forest;

        IEnumerator Start()
        {
            config = new MinigameRewardConfig();
            config.Load();
            stats = new PetStatsHelper();
            words = new WordController();
            var main = GetComponent<UIDocument>().rootVisualElement.Q("Main");
            stage = main.Q("Stage");
            forest = new ForestAnimation(stage, lights, forestShader, blinkFrame);
            main.RegisterCallback<GeometryChangedEvent>(evt =>
            {
                var size = evt.newRect.size;
                float scale = Mathf.Min(size.x / 1672f, size.y / 941f);
                stage.style.scale = new Scale(new Vector3(scale, scale, 1));
            });

            var request = LocalizationSettings.StringDatabase.GetTableAsync("LocaleTable");
            yield return request;
            table = request.Result;
            overlay = stage.Q("Overlay");
            primary = stage.Q<Button>("Primary");
            primary.clicked += () =>
            {
                if (state == State.ConfirmQuit) Resume();
                else if (state == State.Finished) NewRound();
            };
            stage.Q<Label>("Title").text = table.GetEntry("Minigames.Hangman").Value;
            stage.Q<Label>("Hint").text = Caption("Hint");
            var quit = stage.Q<Button>("Quit");
            var exit = stage.Q<Button>("Exit");
            quit.text = exit.text = table.GetEntry("Quit").Value;
            quit.clicked += ConfirmQuit;
            exit.clicked += Leave;

            for (int i = 0; i < lights.Length; i++)
            {
                lights[i] = new VisualElement();
                lights[i].AddToClassList("lantern");
                stage.Q("Lights").Add(lights[i]);
            }

            foreach (var letters in new[] { "QWERTYUIOP", "ASDFGHJKL", "ZXCVBNM" })
            {
                var row = new VisualElement();
                row.AddToClassList("row");
                stage.Q("Keyboard").Add(row);
                foreach (char letter in letters)
                {
                    var key = new Button(() => Guess(letter)) { text = letter.ToString() };
                    key.AddToClassList("key");
                    key.AddToClassList(CursorController.InteractableUssClassName);
                    var mark = new Label { pickingMode = PickingMode.Ignore };
                    mark.AddToClassList("mark");
                    key.Add(mark);
                    keys.Add(letter, key);
                    row.Add(key);
                }
            }
            NewRound();
        }

        string Caption(string key) => table.GetEntry("Hangman." + key).Value;

        void Update()
        {
            forest?.Tick(Time.unscaledTime);
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (state == State.Playing) ConfirmQuit();
                else if (state == State.ConfirmQuit) Resume();
                else if (state == State.Finished) Leave();
                return;
            }
            if (state != State.Playing) return;
            foreach (char c in Input.inputString)
                Guess(char.ToUpperInvariant(c));
        }

        void OnDestroy() => forest?.Dispose();

        void NewRound()
        {
            if (state == State.Finished) words.SetRandomWord();
            remaining = lights.Length;
            RefreshLights();
            foreach (var key in keys.Values)
            {
                key.SetEnabled(true);
                key.RemoveFromClassList("hit");
                key.RemoveFromClassList("miss");
                key.Q<Label>().text = "";
            }

            var word = stage.Q("Word");
            word.Clear();
            tiles.Clear();
            int size = Mathf.Min(110, 750 / words.CurrentWord.Length - 8);
            foreach (char letter in words.CurrentWord)
            {
                var tile = new Label("_");
                tile.AddToClassList("tile");
                tile.style.width = tile.style.height = size;
                tile.style.fontSize = size * 0.8f;
                word.Add(tile);
                tiles.Add(tile);
            }
            Resume();
            CursorController.Instance.SetupUIElements();
        }

        void RefreshLights()
        {
            for (int i = 0; i < lights.Length; i++)
                lights[i].EnableInClassList("out", i >= remaining);
            stage.Q<Label>("Remaining").text = remaining == 1
                ? Caption("Last") : string.Format(Caption("Remaining"), remaining);
        }

        void Guess(char letter)
        {
            if (state != State.Playing || !keys.TryGetValue(letter, out var key) || !key.enabledSelf)
                return;

            bool hit = words.LetterInWord(letter);
            key.AddToClassList(hit ? "hit" : "miss");
            key.Q<Label>().text = hit ? "+" : "x";
            key.SetEnabled(false);
            if (hit)
            {
                for (int i = 0; i < tiles.Count; i++)
                {
                    if (words.CurrentWord[i] != letter) continue;
                    tiles[i].text = letter.ToString();
                    tiles[i].AddToClassList("revealed");
                }
            }
            else
            {
                remaining--;
                RefreshLights();
            }

            int revealed = tiles.Count(tile => tile.text != "_");
            bool won = revealed == tiles.Count;
            if (!won && remaining > 0) return;

            state = State.Finished;
            if (won)
                foreach (var light in lights) light.RemoveFromClassList("out");
            ShowDialog(won ? "Win" : "Loss", string.Format(Caption("Answer"), words.CurrentWord), "Again");
            var values = stats.PetStatValues;
            values.Money += config.Hangman.PerCorrectLetter * revealed;
            values.Cleanliness -= config.Cleanliness;
            values.Fatigue -= config.Fatigue;
            values.Mood += won ? config.Hangman.GuessedMood : config.Hangman.Mood;
            if (won) values.Money += config.Hangman.WordGuessedBonus;
            stats.Save();
        }

        void ConfirmQuit()
        {
            if (state != State.Playing) return;
            state = State.ConfirmQuit;
            ShowDialog("Leave", Caption("Warning"), "Resume");
        }

        void ShowDialog(string title, string detail, string action)
        {
            stage.Q<Button>("Quit").SetEnabled(false);
            stage.Q("Keyboard").SetEnabled(false);
            stage.Q<Label>("Headline").text = Caption(title);
            stage.Q<Label>("Detail").text = detail;
            primary.text = Caption(action);
            overlay.style.display = DisplayStyle.Flex;
            primary.Focus();
        }

        void Resume()
        {
            overlay.style.display = DisplayStyle.None;
            stage.Q<Button>("Quit").SetEnabled(true);
            stage.Q("Keyboard").SetEnabled(true);
            state = State.Playing;
        }

        void Leave()
        {
            if (state == State.Leaving) return;
            state = State.Leaving;
            CursorController.Instance.ResetCursor();
            stage.parent.style.display = DisplayStyle.None;
            AsyncLoader.Instance.LoadLevel(SceneNames.MainScene);
        }
    }
}
