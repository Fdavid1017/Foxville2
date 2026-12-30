using MainGame;
using UnityEngine;
using UnityEngine.UIElements;

namespace TicTacToe
{
    public class MenuController : MonoBehaviour
    {
        public GameManager gameManager;
        public GameObject gameUI;
        VisualElement root;

        internal static VisualElement Setup(UIDocument document)
        {
            var main = document.rootVisualElement.Q("Main");
            var stage = main.Q("Stage");
            BackgroundMotion.Attach(main);
            main.RegisterCallback<GeometryChangedEvent>(evt =>
            {
                var size = evt.newRect.size;
                float scale = Mathf.Min(size.x / 1700f, size.y / 1010f);
                stage.style.scale = new Scale(new Vector3(scale, scale, 1));
            });
            main.Q<Label>("Title").text = LocalizationHelper.GetLocalizedString("TicTacToe", "Minigames.TicTacToe");
            main.Q<Button>("Quit").text = LocalizationHelper.GetLocalizedString("TicTacToe", "Quit");
            main.Q<Button>("Quit").clicked += () => AsyncLoader.Instance.LoadLevel(SceneNames.MainScene);
            return main;
        }

        void OnEnable()
        {
            gameUI.SetActive(false);
            root = Setup(GetComponent<UIDocument>());
            root.Q<TextElement>("Mark").text = LocalizationHelper.GetLocalizedString("TicTacToe", "TicTacToe.Yourmark");
            root.Q<TextElement>("Difficulty").text = LocalizationHelper.GetLocalizedString("TicTacToe", "TicTacToe.Difficulty");
            root.Q<TextElement>("Easy").text = LocalizationHelper.GetLocalizedString("TicTacToe", "Difficulty.Easy");
            root.Q<TextElement>("Medium").text = LocalizationHelper.GetLocalizedString("TicTacToe", "Difficulty.Medium");
            root.Q<TextElement>("Hard").text = LocalizationHelper.GetLocalizedString("TicTacToe", "Difficulty.Hard");
            root.Q<TextElement>("Impossible").text = LocalizationHelper.GetLocalizedString("TicTacToe", "Difficulty.Impossible");
            root.Q<TextElement>("Play").text = LocalizationHelper.GetLocalizedString("TicTacToe", "Play");
            root.Q<Button>("X").clicked += () => SetMark(CellValue.X);
            root.Q<Button>("O").clicked += () => SetMark(CellValue.O);
            foreach (Difficulties level in System.Enum.GetValues(typeof(Difficulties)))
                root.Q<Button>(level.ToString()).clicked += () => SetDifficulty(level);

            root.Q<Button>("Play").clicked += StartGame;
            SetMark(gameManager.PlayerValue);
            SetDifficulty(gameManager.Difficulty);
        }

        void SetMark(CellValue mark)
        {
            gameManager.PlayerValue = mark;
            root.Q("X").EnableInClassList("selected", mark == CellValue.X);
            root.Q("O").EnableInClassList("selected", mark == CellValue.O);
        }

        void SetDifficulty(Difficulties difficulty)
        {
            gameManager.Difficulty = difficulty;
            foreach (var choice in root.Query<Button>(className: "choice").ToList())
                choice.EnableInClassList("selected", choice.name == difficulty.ToString());
        }

        void StartGame()
        {
            gameManager.StartGame();
            gameUI.SetActive(true);
            gameObject.SetActive(false);
        }
    }
}
