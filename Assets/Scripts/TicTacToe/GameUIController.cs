using UnityEngine;
using UnityEngine.UIElements;

namespace TicTacToe
{
    public class GameUIController : MonoBehaviour
    {
        public GameManager gameManager;
        public MenuController menuController;
        readonly Button[] cells = new Button[9];
        VisualElement root;
        Button again;

        void OnEnable()
        {
            root = MenuController.Setup(GetComponent<UIDocument>());
            root.Q<TextElement>("You").text = LocalizationHelper.GetLocalizedString("TicTacToe", "TicTacToe.You");
            root.Q<TextElement>("CPU").text = LocalizationHelper.GetLocalizedString("TicTacToe", "TicTacToe.CPU");
            root.Q<TextElement>("Turn").text = LocalizationHelper.GetLocalizedString("TicTacToe", "TicTacToe.Yourturn");
            root.Q<TextElement>("Thinking").text = LocalizationHelper.GetLocalizedString("TicTacToe", "TicTacToe.Thinking");
            root.Q<TextElement>("Won").text = LocalizationHelper.GetLocalizedString("TicTacToe", "TicTacToe.Youwin");
            root.Q<TextElement>("Lost").text = LocalizationHelper.GetLocalizedString("TicTacToe", "TicTacToe.Youlose");
            root.Q<TextElement>("Draw").text = LocalizationHelper.GetLocalizedString("TicTacToe", "TicTacToe.Draw");
            root.Q<TextElement>("Again").text = LocalizationHelper.GetLocalizedString("TicTacToe", "TicTacToe.Playagain");
            root.Q<TextElement>("Menu").text = LocalizationHelper.GetLocalizedString("TicTacToe", "Menu");
            again = root.Q<Button>("Again");
            again.clicked += Restart;
            root.Q<Button>("Menu").clicked += () =>
            {
                menuController.gameObject.SetActive(true);
            };
            for (int i = 0; i < cells.Length; i++)
            {
                int index = i;
                cells[i] = root.Q<Button>("Cell" + i);
                var frame = new VisualElement { pickingMode = PickingMode.Ignore };
                frame.AddToClassList("winner-frame");
                frame.generateVisualContent += DrawWinnerFrame;
                cells[i].Add(frame);
                cells[i].clicked += () =>
                {
                    if (gameManager.IsPlayersTurn)
                        gameManager.MakeMove((byte)(index / 3), (byte)(index % 3));
                };
            }

            gameManager.onCellChange.AddListener(Place);
            gameManager.onMoveEnded.AddListener(UpdateTurn);
            gameManager.onGameEnded.AddListener(Finish);
            ResetBoard();
        }

        static void DrawWinnerFrame(MeshGenerationContext context)
        {
            var size = context.visualElement.contentRect.size;
            const float pixel = 6f;
            Color color = new Color32(255, 202, 65, 255);
            var mesh = context.Allocate(48, 72);
            ushort first = 0;

            void DrawBlock(float left, float top, float width, float height)
            {
                mesh.SetNextVertex(new Vertex { position = new Vector3(left, top, Vertex.nearZ), tint = color });
                mesh.SetNextVertex(new Vertex { position = new Vector3(left + width, top, Vertex.nearZ), tint = color });
                mesh.SetNextVertex(new Vertex { position = new Vector3(left + width, top + height, Vertex.nearZ), tint = color });
                mesh.SetNextVertex(new Vertex { position = new Vector3(left, top + height, Vertex.nearZ), tint = color });
                mesh.SetNextIndex(first);
                mesh.SetNextIndex((ushort)(first + 1));
                mesh.SetNextIndex((ushort)(first + 2));
                mesh.SetNextIndex((ushort)(first + 2));
                mesh.SetNextIndex((ushort)(first + 3));
                mesh.SetNextIndex(first);
                first += 4;
            }

            for (int corner = 0; corner < 4; corner++)
            {
                bool right = (corner & 1) != 0;
                bool bottom = corner >= 2;
                void Block(float x, float y, float w, float h) => DrawBlock(
                    right ? size.x - (x + w) * pixel : x * pixel,
                    bottom ? size.y - (y + h) * pixel : y * pixel, w * pixel, h * pixel);

                Block(3, 1, 5, 1);
                Block(2, 2, 1, 1);
                Block(1, 3, 1, 5);
            }
        }

        void OnDisable()
        {
            gameManager.CancelInvoke();
            gameManager.onCellChange.RemoveListener(Place);
            gameManager.onMoveEnded.RemoveListener(UpdateTurn);
            gameManager.onGameEnded.RemoveListener(Finish);
        }

        void Restart()
        {
            gameManager.StartGame();
            ResetBoard();
        }

        static void SetPiece(VisualElement piece, CellValue value)
        {
            piece.EnableInClassList("X", value == CellValue.X);
            piece.EnableInClassList("O", value == CellValue.O);
        }

        void ResetBoard()
        {
            again.style.display = DisplayStyle.None;
            var mark = gameManager.PlayerValue;
            SetPiece(root.Q("YouPanel").Q(className: "token"), mark);
            SetPiece(root.Q("CPUPanel").Q(className: "token"), mark == CellValue.X ? CellValue.O : CellValue.X);
            foreach (var cell in cells)
            {
                cell.SetEnabled(true);
                cell.RemoveFromClassList("filled");
                cell.RemoveFromClassList("winner");
                cell.RemoveFromClassList("dim");
                SetPiece(cell[0], mark);
            }
            UpdateTurn();
        }

        void ShowStatus(string name)
        {
            foreach (var label in root.Q("Status").Children())
                label.style.display = label.name == name ? DisplayStyle.Flex : DisplayStyle.None;
        }

        void UpdateTurn()
        {
            if (gameManager.CurrentPlayer == CellValue.Empty) return;
            bool human = gameManager.IsPlayersTurn;
            root.EnableInClassList("playable", human);
            foreach (var cell in cells)
                cell.SetEnabled(human && !cell.ClassListContains("filled"));
            root.Q("YouPanel").EnableInClassList("current", human);
            root.Q("CPUPanel").EnableInClassList("current", !human);
            ShowStatus(human ? "Turn" : "Thinking");
        }

        void Place((int x, int y, CellValue state) move)
        {
            var cell = cells[move.x * 3 + move.y];
            SetPiece(cell[0], move.state);
            cell.AddToClassList("filled");
            cell.SetEnabled(false);
        }

        void Finish(GameState result)
        {
            root.RemoveFromClassList("playable");
            again.style.display = DisplayStyle.Flex;
            ShowStatus(!result.Position.HasValue ? "Draw" : result.Winner == gameManager.PlayerValue ? "Won" : "Lost");
            root.Q("YouPanel").EnableInClassList("current", result.Winner == gameManager.PlayerValue);
            root.Q("CPUPanel").EnableInClassList("current", result.Position.HasValue && result.Winner != gameManager.PlayerValue);
            for (int i = 0; i < cells.Length; i++)
            {
                cells[i].SetEnabled(false);
                if (!result.Position.HasValue) continue;
                int line = (int)result.Position.Value;
                bool won = line switch
                {
                    < 3 => i / 3 == line,
                    < 6 => i % 3 == line - 3,
                    6 => i / 3 == i % 3,
                    _ => i / 3 + i % 3 == 2
                };
                cells[i].AddToClassList(won ? "winner" : "dim");
            }
        }
    }
}
