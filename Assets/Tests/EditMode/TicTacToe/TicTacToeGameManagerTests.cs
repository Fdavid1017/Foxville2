#if UNITY_EDITOR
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
            var boardValues = new CellValue[3, 3]
            {
                { CellValue.X, CellValue.O, CellValue.X },
                { CellValue.O, CellValue.X, CellValue.O },
                { CellValue.O, CellValue.X, CellValue.O }
            };
            var result = new BoardController(boardValues).CheckWin();
            Assert.IsTrue(result.GameFinished);
            Assert.AreEqual(CellValue.Empty, result.Winner);
        }

        [Test]
        public void GameStillInProgressTest()
        {
            var boardValues = new CellValue[3, 3]
            {
                { CellValue.X, CellValue.O, CellValue.Empty },
                { CellValue.O, CellValue.X, CellValue.O },
                { CellValue.O, CellValue.X, CellValue.O }
            };
            var result = new BoardController(boardValues).CheckWin();
            Assert.IsFalse(result.GameFinished);
            Assert.AreEqual(CellValue.Empty, result.Winner);
        }

        #region Horizontal tests

        [Test, Category("Horizontal Win")]
        public void HorizontalWin1Test()
        {
            var boardValues = new CellValue[3, 3]
            {
                { CellValue.X, CellValue.X, CellValue.X },
                { CellValue.O, CellValue.Empty, CellValue.O },
                { CellValue.Empty, CellValue.Empty, CellValue.Empty }
            };
            var result = new BoardController(boardValues).CheckWin();
            Assert.IsTrue(result.GameFinished);
            Assert.AreEqual(WinLinePosition.Horizontal1, result.Position);
            Assert.AreEqual(CellValue.X, result.Winner);
        }

        [Test, Category("Horizontal Win")]
        public void HorizontalWin2Test()
        {
            var boardValues = new CellValue[3, 3]
            {
                { CellValue.O, CellValue.Empty, CellValue.O },
                { CellValue.X, CellValue.X, CellValue.X },
                { CellValue.Empty, CellValue.Empty, CellValue.Empty }
            };
            var result = new BoardController(boardValues).CheckWin();
            Assert.IsTrue(result.GameFinished);
            Assert.AreEqual(WinLinePosition.Horizontal2, result.Position);
            Assert.AreEqual(CellValue.X, result.Winner);
        }

        [Test, Category("Horizontal Win")]
        public void HorizontalWin3Test()
        {
            var boardValues = new CellValue[3, 3]
            {
                { CellValue.O, CellValue.Empty, CellValue.O },
                { CellValue.Empty, CellValue.Empty, CellValue.Empty },
                { CellValue.X, CellValue.X, CellValue.X }
            };
            var result = new BoardController(boardValues).CheckWin();
            Assert.IsTrue(result.GameFinished);
            Assert.AreEqual(WinLinePosition.Horizontal3, result.Position);
            Assert.AreEqual(CellValue.X, result.Winner);
        }

        #endregion

        #region Vertical tests

        [Test, Category("Vertical win")]
        public void VerticalWin1Test()
        {
            var boardValues = new CellValue[3, 3]
            {
                { CellValue.O, CellValue.X, CellValue.Empty },
                { CellValue.O, CellValue.X, CellValue.Empty },
                { CellValue.O, CellValue.Empty, CellValue.Empty }
            };
            var result = new BoardController(boardValues).CheckWin();
            Assert.IsTrue(result.GameFinished);
            Assert.AreEqual(WinLinePosition.Vertical1, result.Position);
            Assert.AreEqual(CellValue.O, result.Winner);
        }

        [Test, Category("Vertical win")]
        public void VerticalWin2Test()
        {
            var boardValues = new CellValue[3, 3]
            {
                { CellValue.X, CellValue.O, CellValue.Empty },
                { CellValue.Empty, CellValue.O, CellValue.Empty },
                { CellValue.X, CellValue.O, CellValue.Empty }
            };
            var result = new BoardController(boardValues).CheckWin();
            Assert.IsTrue(result.GameFinished);
            Assert.AreEqual(WinLinePosition.Vertical2, result.Position);
            Assert.AreEqual(CellValue.O, result.Winner);
        }

        [Test, Category("Vertical win")]
        public void VerticalWin3Test()
        {
            var boardValues = new CellValue[3, 3]
            {
                { CellValue.X, CellValue.X, CellValue.O },
                { CellValue.Empty, CellValue.Empty, CellValue.O },
                { CellValue.X, CellValue.O, CellValue.O }
            };
            var result = new BoardController(boardValues).CheckWin();
            Assert.IsTrue(result.GameFinished);
            Assert.AreEqual(WinLinePosition.Vertical3, result.Position);
            Assert.AreEqual(CellValue.O, result.Winner);
        }

        #endregion

        #region Diagonal tests

        [Test, Category("Diagonal win")]
        public void DiagonalWinTopLeftToBottomRightTest()
        {
            var boardValues = new CellValue[3, 3]
            {
                { CellValue.X, CellValue.O, CellValue.Empty },
                { CellValue.O, CellValue.X, CellValue.Empty },
                { CellValue.Empty, CellValue.Empty, CellValue.X }
            };
            var result = new BoardController(boardValues).CheckWin();
            Assert.IsTrue(result.GameFinished);
            Assert.AreEqual(WinLinePosition.DiagonalTLBR, result.Position);
            Assert.AreEqual(CellValue.X, result.Winner);
        }

        [Test, Category("Diagonal win")]
        public void DiagonalWinBottomLeftToTopRight()
        {
            var boardValues = new CellValue[3, 3]
            {
                { CellValue.Empty, CellValue.O, CellValue.O },
                { CellValue.X, CellValue.O, CellValue.Empty },
                { CellValue.O, CellValue.Empty, CellValue.X }
            };
            var result = new BoardController(boardValues).CheckWin();
            Assert.IsTrue(result.GameFinished);
            Assert.AreEqual(WinLinePosition.DiagonalBLTR, result.Position);
            Assert.AreEqual(CellValue.O, result.Winner);
        }

        #endregion
    }
}
#endif
