using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using TicTacToe;

namespace Tests.EditMode
{
    public class TicTacToeGameManagerTest
    {
        static GameObject GenerateTestObject(out GameManager manager, out FieldInfo boardField)
        {
            var go = new GameObject();
            manager = go.AddComponent<GameManager>();
            boardField = typeof(GameManager).GetField("board",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            Assert.IsNotNull(boardField, "Cannot find field!");
            return go;
        }

        [Test]
        public void NoWinnerTest()
        {
            var go = GenerateTestObject(out var manager, out var boardField);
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
        public void GameStillInProgressTest()
        {
            var go = GenerateTestObject(out var manager, out var boardField);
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

        #region Horizontal tests

        [Test, Category("Horizontal Win")]
        public void HorizontalWin1Test()
        {
            var go = GenerateTestObject(out var manager, out var boardField);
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
            Assert.AreEqual(WinLinePosition.Horizontal1, result.position);
            Assert.AreEqual(CellState.X, result.winner);
            Object.DestroyImmediate(go);
        }

        [Test, Category("Horizontal Win")]
        public void HorizontalWin2Test()
        {
            var go = GenerateTestObject(out var manager, out var boardField);
            var boardValues = new CellState[3, 3]
            {
                { CellState.O, CellState.Empty, CellState.O },
                { CellState.X, CellState.X, CellState.X },
                { CellState.Empty, CellState.Empty, CellState.Empty }
            };
            boardField.SetValue(manager, boardValues);
            var result = manager.CheckWin();
            Assert.IsTrue(result.gameFinished);
            Assert.IsTrue(result.hasWinner);
            Assert.AreEqual(WinLinePosition.Horizontal2, result.position);
            Assert.AreEqual(CellState.X, result.winner);
            Object.DestroyImmediate(go);
        }

        [Test, Category("Horizontal Win")]
        public void HorizontalWin3Test()
        {
            var go = GenerateTestObject(out var manager, out var boardField);
            var boardValues = new CellState[3, 3]
            {
                { CellState.O, CellState.Empty, CellState.O },
                { CellState.Empty, CellState.Empty, CellState.Empty },
                { CellState.X, CellState.X, CellState.X }
            };
            boardField.SetValue(manager, boardValues);
            var result = manager.CheckWin();
            Assert.IsTrue(result.gameFinished);
            Assert.IsTrue(result.hasWinner);
            Assert.AreEqual(WinLinePosition.Horizontal3, result.position);
            Assert.AreEqual(CellState.X, result.winner);
            Object.DestroyImmediate(go);
        }

        #endregion

        #region Vertical tests

        [Test, Category("Vertical win")]
        public void VerticalWin1Test()
        {
            var go = GenerateTestObject(out var manager, out var boardField);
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
            Assert.AreEqual(WinLinePosition.Vertical1, result.position);
            Assert.AreEqual(CellState.O, result.winner);
            Object.DestroyImmediate(go);
        }

        [Test, Category("Vertical win")]
        public void VerticalWin2Test()
        {
            var go = GenerateTestObject(out var manager, out var boardField);
            var boardValues = new CellState[3, 3]
            {
                { CellState.X, CellState.O, CellState.Empty },
                { CellState.Empty, CellState.O, CellState.Empty },
                { CellState.X, CellState.O, CellState.Empty }
            };
            boardField.SetValue(manager, boardValues);
            var result = manager.CheckWin();
            Assert.IsTrue(result.gameFinished);
            Assert.IsTrue(result.hasWinner);
            Assert.AreEqual(WinLinePosition.Vertical2, result.position);
            Assert.AreEqual(CellState.O, result.winner);
            Object.DestroyImmediate(go);
        }

        [Test, Category("Vertical win")]
        public void VerticalWin3Test()
        {
            var go = GenerateTestObject(out var manager, out var boardField);
            var boardValues = new CellState[3, 3]
            {
                { CellState.X, CellState.X, CellState.O },
                { CellState.Empty, CellState.Empty, CellState.O },
                { CellState.X, CellState.O, CellState.O }
            };
            boardField.SetValue(manager, boardValues);
            var result = manager.CheckWin();
            Assert.IsTrue(result.gameFinished);
            Assert.IsTrue(result.hasWinner);
            Assert.AreEqual(WinLinePosition.Vertical3, result.position);
            Assert.AreEqual(CellState.O, result.winner);
            Object.DestroyImmediate(go);
        }

        #endregion

        #region Diagonal tests

        [Test, Category("Diagonal win")]
        public void DiagonalWinTopLeftToBottomRightTest()
        {
            var go = GenerateTestObject(out var manager, out var boardField);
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
            Assert.AreEqual(WinLinePosition.DiagonalTLBR, result.position);
            Assert.AreEqual(CellState.X, result.winner);
            Object.DestroyImmediate(go);
        }

        [Test, Category("Diagonal win")]
        public void DiagonalWinBottomLeftToTopRight()
        {
            var go = GenerateTestObject(out var manager, out var boardField);
            var boardValues = new CellState[3, 3]
            {
                { CellState.Empty, CellState.O, CellState.O },
                { CellState.X, CellState.O, CellState.Empty },
                { CellState.O, CellState.Empty, CellState.X }
            };
            boardField.SetValue(manager, boardValues);
            var result = manager.CheckWin();
            Assert.IsTrue(result.gameFinished);
            Assert.IsTrue(result.hasWinner);
            Assert.AreEqual(WinLinePosition.DiagonalBLTR, result.position);
            Assert.AreEqual(CellState.O, result.winner);
            Object.DestroyImmediate(go);
        }

        #endregion
    }
}