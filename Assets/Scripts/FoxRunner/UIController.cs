using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UIElements;

namespace FoxRunner
{
    public class UIController : MonoBehaviour
    {
        VisualElement _gameOverPanel;
        VisualElement _gameStartPanel;
        Label _score;
        Label _highScore;
        Label _result;
        VisualElement _root;
        readonly LocalizedString record = new("LocaleTable", "FoxRunner.HighScore");
        readonly LocalizedString points = new("LocaleTable", "FoxRunner.Points");
        int shownScore = -1;
        int shownRecord = -1;
        string recordLabel;

        void Start()
        {
            var document = GetComponent<UIDocument>();
            if (document == null)
                return;

            _root = document.rootVisualElement.Q<VisualElement>("Main");
            _gameOverPanel = _root.Q<VisualElement>("GameOverPanel");
            _gameStartPanel = _root.Q<VisualElement>("GameStartPanel");
            _score = _root.Q<Label>("Current");
            _highScore = _root.Q<Label>("HighScore");
            _result = _root.Q<Label>("Result");

            BindText("StartBtn", "Start");
            BindText("Controls", "Controls");
            BindText("GameOverHeading", "GreatRun");
            BindText("RestartBtn", "Retry");
            BindText("BackBtn", "Back");
            record.StringChanged += SetRecordLabel;
            points.StringChanged += SetResult;
            ApplyThemeArtwork();

            _root.Q<Button>("StartBtn").clicked += StartGame;
            _root.Q<Button>("RestartBtn").clicked += RestartGame;
            _root.Q<Button>("BackBtn").clicked += ReturnToMain;
            _root.RegisterCallback<KeyDownEvent>(OnKeyDown);
            _root.focusable = true;
            _root.Focus();
            foreach (var button in _root.Query<Button>().ToList())
            {
                button.RegisterCallback<PointerEnterEvent>(_ => button.style.scale = new Scale(Vector3.one * 1.05f));
                button.RegisterCallback<PointerLeaveEvent>(_ => button.style.scale = new Scale(Vector3.one));
            }

            _gameOverPanel.style.display = DisplayStyle.None;
            _gameStartPanel.style.display = DisplayStyle.Flex;
            RefreshScore();
        }

        void BindText(string element, string key)
        {
            _root.Q<TextElement>(element).SetBinding("text", new LocalizedString("LocaleTable", "FoxRunner." + key));
        }

        void SetRecordLabel(string value)
        {
            recordLabel = value;
            shownRecord = -1;
        }

        void SetResult(string value)
        {
            _result.text = $"{GameManager.Instance.Score:N0} {value}";
        }

        void OnDestroy()
        {
            record.StringChanged -= SetRecordLabel;
            points.StringChanged -= SetResult;
        }

        void ApplyThemeArtwork()
        {
            SetArtwork("Logo", "logo");
            SetArtwork("StartBtn", "button");
            SetArtwork("RestartBtn", "button");
            SetArtwork("ScoreCard", "record_panel");
            SetArtwork("ControlsBar", "controls_panel");
            SetArtwork("GameOverCard", "results_panel");
            SetArtwork("BackBtn", "quit_button");
        }

        void SetArtwork(string element, string textureName)
        {
            var texture = Resources.Load<Texture2D>("Orchard/" + textureName);
            _root.Q(element).style.backgroundImage = new StyleBackground(texture);
        }

        void Update()
        {
            if (_score != null)
                RefreshScore();
        }

        void OnKeyDown(KeyDownEvent evt)
        {
            if (evt.keyCode == KeyCode.Escape)
                ReturnToMain();
            if (evt.keyCode == KeyCode.Return || evt.keyCode == KeyCode.KeypadEnter)
            {
                if (_gameOverPanel != null && _gameOverPanel.resolvedStyle.display == DisplayStyle.Flex)
                    RestartGame();
                else if (GameManager.Instance != null && GameManager.Instance.GameSpeed == 0)
                    StartGame();
                evt.StopPropagation();
            }
        }

        void StartGame()
        {
            if (GameManager.Instance == null || GameManager.Instance.GameSpeed != 0)
                return;

            GameManager.Instance.StartGame();
        }

        void RestartGame()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.NewGame();
                GameManager.Instance.StartGame();
            }
        }

        void ReturnToMain()
        {
            if (AsyncLoader.Instance != null)
                AsyncLoader.Instance.LoadLevel(SceneNames.MainScene);
        }

        void RefreshScore()
        {
            if (_score == null || GameManager.Instance == null)
                return;

            var game = GameManager.Instance;
            if (shownScore != game.Score)
            {
                shownScore = game.Score;
                _score.text = shownScore.ToString("N0");
            }
            if (shownRecord != game.Record)
            {
                shownRecord = game.Record;
                _highScore.text = $"{recordLabel} {shownRecord:N0}";
            }
        }

        public void OnNewGame()
        {
            if (_gameOverPanel != null)
                _gameOverPanel.style.display = DisplayStyle.None;
            if (_gameStartPanel != null)
                _gameStartPanel.style.display = DisplayStyle.Flex;
            RefreshScore();
        }

        public void OnGameStart()
        {
            if (_gameStartPanel != null)
                _gameStartPanel.style.display = DisplayStyle.None;
            if (_gameOverPanel != null)
                _gameOverPanel.style.display = DisplayStyle.None;
            RefreshScore();
        }

        public void OnGameOver()
        {
            RefreshScore();
            if (_result != null)
                SetResult(points.GetLocalizedString());
            if (_gameOverPanel != null)
                _gameOverPanel.style.display = DisplayStyle.Flex;
        }
    }
}
