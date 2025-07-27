using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace TicTacToe
{
    public class GameUIController : MonoBehaviour
    {
        public GameManager gameManager;
        public MenuController menuController;
        public Sprite xSprite;
        public Sprite oSprite;

        private VisualElement[,] boardCells = new VisualElement[3, 3];
        private Dictionary<WinLinePosition, VisualElement> winLines = new();
        private VisualElement wonText;
        private VisualElement lostText;
        private VisualElement tieText;
        private UIDocument uiDocument;

        void OnEnable()
        {
            uiDocument = gameObject.GetComponent<UIDocument>();
            var root = uiDocument.rootVisualElement;

            #region Result texts initialize

            var resultTextsContainer = root.Q<VisualElement>("Results");
            wonText = resultTextsContainer.Q("Won");
            lostText = resultTextsContainer.Q("Lost");
            tieText = resultTextsContainer.Q("Tie");

            foreach (var text in new[] { wonText, lostText, tieText })
            {
                text.style.display = DisplayStyle.None;
            }

            #endregion

            #region Board cells initialize

            var board = root.Q<VisualElement>("Main").Q<VisualElement>("BoardBg");
            var visualElements = board.Children();
            var panels = (visualElements as VisualElement[] ?? visualElements.ToArray())
                .Select(x => x.Q<VisualElement>("CellInside")).ToArray();
            for (byte i = 0; i < panels.Count(); i++)
            {
                byte row = (byte)(i / 3);
                byte col = (byte)(i % 3);
                var cell = panels[i];
                cell.RegisterCallback<ClickEvent>((ClickEvent evt) => { PlayerPlace(row, col); });
                boardCells[row, col] = cell;
            }

            gameManager.onCellChange.AddListener(OnCellChange);

            #endregion

            #region Win lines initialize

            var winLinesContainer = root.Q<VisualElement>("WinLinesContainer");
            winLines = new()
            {
                { WinLinePosition.Horizontal1, winLinesContainer.Q<VisualElement>("Horizontal1") },
                { WinLinePosition.Horizontal2, winLinesContainer.Q<VisualElement>("Horizontal2") },
                { WinLinePosition.Horizontal3, winLinesContainer.Q<VisualElement>("Horizontal3") },
                { WinLinePosition.Vertical1, winLinesContainer.Q<VisualElement>("Vertical1") },
                { WinLinePosition.Vertical2, winLinesContainer.Q<VisualElement>("Vertical2") },
                { WinLinePosition.Vertical3, winLinesContainer.Q<VisualElement>("Vertical3") },
                { WinLinePosition.DiagonalTLBR, winLinesContainer.Q<VisualElement>("DiagonalTL_BR") },
                { WinLinePosition.DiagonalBLTR, winLinesContainer.Q<VisualElement>("DiagonalBL_TR") },
            };

            // Hide all win lines initially
            foreach (VisualElement line in winLines.Values)
            {
                line.style.display = DisplayStyle.None;
            }

            #endregion

            #region Control buttons

            var controlButtons = root.Q<VisualElement>("ControlButtons");
            controlButtons.Q<VisualElement>("MenuBtn").RegisterCallback<ClickEvent>((ClickEvent evt) =>
            {
                // Open back menu
                menuController.gameObject.SetActive(true);
                gameObject.SetActive(false);
            });
            controlButtons.Q<VisualElement>("ExitBtn").RegisterCallback<ClickEvent>((ClickEvent evt) =>
            {
                // TODO
                throw new NotImplementedException();
            });

            #endregion

            gameManager.onGameEnded.AddListener(OnGameEnded);
        }

        void PlayerPlace(byte x, byte y)
        {
            if (gameManager.IsPlayersTurn)
            {
                gameManager.MakeMove(x, y);
                CursorController.Instance.ResetCursor();
            }
        }

        void OnGameEnded(GameState state)
        {
            if (state.Position.HasValue)
            {
                // Someone won
                winLines[state.Position.Value].style.display = DisplayStyle.Flex;

                if (state.Winner == gameManager.PlayerValue)
                {
                    // Player
                    wonText.style.display = DisplayStyle.Flex;
                }
                else
                {
                    // AI
                    lostText.style.display = DisplayStyle.Flex;
                }
            }
            else
            {
                // Tie
                tieText.style.display = DisplayStyle.Flex;
            }

            // TODO: add money based on result
        }

        void OnCellChange((int x, int y, CellValue state) arg0)
        {
            // Set the background image of the cell based on the state
            switch (arg0.state)
            {
                case CellValue.X:
                    boardCells[arg0.x, arg0.y].style.backgroundImage = new StyleBackground(xSprite);
                    break;
                case CellValue.O:
                    boardCells[arg0.x, arg0.y].style.backgroundImage = new StyleBackground(oSprite);
                    break;
                case CellValue.Empty:
                    throw new ArgumentException("Invalid cell state");
            }

            boardCells[arg0.x, arg0.y].AddToClassList("board-cell-filled");
            boardCells[arg0.x, arg0.y].SetEnabled(false);
            CursorController.Instance.SetupUIElements(uiDocument);
        }
    }
}