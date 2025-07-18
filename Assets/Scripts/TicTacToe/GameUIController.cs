using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace TicTacToe
{
    public class GameUIController : MonoBehaviour
    {
        private VisualElement[,] boardCells = new VisualElement[3, 3];

        void Start()
        {
            var root = gameObject.GetComponent<UIDocument>().rootVisualElement;

            var board = root.Q<VisualElement>("Main").Q<VisualElement>("BoardBG");
            var visualElements = board.Children();
            var panels = visualElements as VisualElement[] ?? visualElements.ToArray();
            for (int i = 0; i < panels.Count(); i++)
            {
                int row = i / 3;
                int col = i % 3;
                boardCells[row, col] = panels[i];
            }
            ;
        }
    }
}