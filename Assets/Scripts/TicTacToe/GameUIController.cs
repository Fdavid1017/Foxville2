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
        public Sprite xSprite;
        public Sprite oSprite;

        private VisualElement[,] boardCells = new VisualElement[3, 3];

        private Dictionary<WinLinePosition, VisualElement> winLines = new Dictionary<WinLinePosition, VisualElement>();

        void Start()
        {
            var root = gameObject.GetComponent<UIDocument>().rootVisualElement;

            #region Board cells initialize

            var board = root.Q<VisualElement>("Main").Q<VisualElement>("BoardBg");
            var visualElements = board.Children();
            var panels = visualElements as VisualElement[] ?? visualElements.ToArray();
            for (int i = 0; i < panels.Count(); i++)
            {
                int row = i / 3;
                int col = i % 3;
                var cell = panels[i];
                cell.RegisterCallback<ClickEvent>((ClickEvent evt) => { gameManager.MakeMove(row, col); });
                boardCells[row, col] = cell;
            }

            gameManager.onCellChange.AddListener(OnCellChange);

            #endregion

            #region Win lines initialize

            var winLinesContainer = root.Q<VisualElement>("WinLinesContainer");
            winLines.Add(WinLinePosition.Horizontal1, winLinesContainer.Q<VisualElement>("Horizontal1"));
            winLines.Add(WinLinePosition.Horizontal2, winLinesContainer.Q<VisualElement>("Horizontal2"));
            winLines.Add(WinLinePosition.Horizontal3, winLinesContainer.Q<VisualElement>("Horizontal3"));
            winLines.Add(WinLinePosition.Vertical1, winLinesContainer.Q<VisualElement>("Vertical1"));
            winLines.Add(WinLinePosition.Vertical2, winLinesContainer.Q<VisualElement>("Vertical2"));
            winLines.Add(WinLinePosition.Vertical3, winLinesContainer.Q<VisualElement>("Vertical3"));
            winLines.Add(WinLinePosition.DiagonalTLBR, winLinesContainer.Q<VisualElement>("DiagonalTL_BR"));
            winLines.Add(WinLinePosition.DiagonalBLTR, winLinesContainer.Q<VisualElement>("DiagonalBL_TR"));

            // Hide all win lines initially
            foreach (VisualElement line in winLines.Values)
            {
                line.style.display = DisplayStyle.None;
            }

            #endregion

            gameManager.onWin.AddListener(OnWin);
        }

        void OnWin(WinLinePosition position)
        {
            winLines[position].style.display = DisplayStyle.Flex;
        }

        void OnCellChange((int x, int y, CellState state) arg0)
        {
            // Set the background image of the cell based on the state
            switch (arg0.state)
            {
                case CellState.X:
                    boardCells[arg0.x, arg0.y].style.backgroundImage = new StyleBackground(xSprite);
                    break;
                case CellState.O:
                    boardCells[arg0.x, arg0.y].style.backgroundImage = new StyleBackground(oSprite);
                    break;
                case CellState.Empty:
                    throw new ArgumentException("Invalid cell state");
            }

            boardCells[arg0.x, arg0.y].SetEnabled(false);
        }
    }
}