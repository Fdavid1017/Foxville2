using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using TicTacToe;

namespace Tests.EditMode
{
    public class TicTacToeGameManagerTest
    {
        [Test]
        public void NoWinnerTest()
        {
            var go = new GameObject();
            var manager = go.AddComponent<GameManager>();
            var boardField = typeof(GameManager).GetField("board",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            Assert.IsNotNull(boardField, "Cannot find field!");

            var boardValues = new CellState[3, 3]
            {
                { CellState.X, CellState.O, CellState.X },
                { CellState.O, CellState.X, CellState.O },
                { CellState.O, CellState.X, CellState.O }
            };
            boardField.SetValue(manager, boardValues);
            var result = manager.CheckWin();
            Assert.IsTrue(result.gameFinished);
            Assert.IsFalse(result.hasWinner);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void HorizontalWinTest()
        {
            var go = new GameObject();
            var manager = go.AddComponent<GameManager>();
            var boardField = typeof(GameManager).GetField("board",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            Assert.IsNotNull(boardField, "Cannot find field!");

            var boardValues = new CellState[3, 3]
            {
                { CellState.X, CellState.X, CellState.X },
                { CellState.O, CellState.Empty, CellState.O },
                { CellState.Empty, CellState.Empty, CellState.Empty }
            };
            boardField.SetValue(manager, boardValues);
            var result = manager.CheckWin();
            Assert.IsTrue(result.gameFinished);
            Assert.IsTrue(result.hasWinner);
            Assert.AreEqual(CellState.X, result.winner);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void VerticalWinTest()
        {
            var go = new GameObject();
            var manager = go.AddComponent<GameManager>();
            var boardField = typeof(GameManager).GetField("board",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            Assert.IsNotNull(boardField, "Cannot find field!");

            var boardValues = new CellState[3, 3]
            {
                { CellState.O, CellState.X, CellState.Empty },
                { CellState.O, CellState.X, CellState.Empty },
                { CellState.O, CellState.Empty, CellState.Empty }
            };
            boardField.SetValue(manager, boardValues);
            var result = manager.CheckWin();
            Assert.IsTrue(result.gameFinished);
            Assert.IsTrue(result.hasWinner);
            Assert.AreEqual(CellState.O, result.winner);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void DiagonalWinTest()
        {
            var go = new GameObject();
            var manager = go.AddComponent<GameManager>();
            var boardField = typeof(GameManager).GetField("board",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            Assert.IsNotNull(boardField, "Cannot find field!");

            var boardValues = new CellState[3, 3]
            {
                { CellState.X, CellState.O, CellState.Empty },
                { CellState.O, CellState.X, CellState.Empty },
                { CellState.Empty, CellState.Empty, CellState.X }
            };
            boardField.SetValue(manager, boardValues);
            var result = manager.CheckWin();
            Assert.IsTrue(result.gameFinished);
            Assert.IsTrue(result.hasWinner);
            Assert.AreEqual(CellState.X, result.winner);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void GameStillInProgressTest()
        {
            var go = new GameObject();
            var manager = go.AddComponent<GameManager>();
            var boardField = typeof(GameManager).GetField("board",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            Assert.IsNotNull(boardField, "Cannot find field!");

            var boardValues = new CellState[3, 3]
            {
                { CellState.X, CellState.O, CellState.Empty },
                { CellState.O, CellState.X, CellState.O },
                { CellState.O, CellState.X, CellState.O }
            };
            boardField.SetValue(manager, boardValues);
            var result = manager.CheckWin();
            Assert.IsFalse(result.gameFinished);
            Assert.IsFalse(result.hasWinner);
            Assert.AreEqual(CellState.Empty, result.winner);
            Object.DestroyImmediate(go);
        }
    }
}