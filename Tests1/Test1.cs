
using Microsoft.VisualStudio.TestTools.UnitTesting;
using tetris;
using System.Windows;

namespace tetris.Test1
{
    [TestClass]
    public class Test1
    {
        [TestMethod]
        public void Tetrimino_Constructor_CreatesShape()
        {
            var tetrimino = new Tetrimino();
            Assert.IsNotNull(tetrimino.getCurrShape());
            Assert.AreEqual(4, tetrimino.getCurrShape().Length);
        }

        [TestMethod]
        public void Tetrimino_MoveLeft_DecreasesX()
        {
            var tetrimino = new Tetrimino();
            double xBefore = tetrimino.getCurrPosition().X;
            tetrimino.moveLeft();
            double xAfter = tetrimino.getCurrPosition().X;
            Assert.AreEqual(xBefore - 1, xAfter);
        }

        [TestMethod]
        public void Tetrimino_MoveRight_IncreasesX()
        {
            var tetrimino = new Tetrimino();
            double xBefore = tetrimino.getCurrPosition().X;
            tetrimino.moveRight();
            double xAfter = tetrimino.getCurrPosition().X;
            Assert.AreEqual(xBefore + 1, xAfter);
        }

        [TestMethod]
        public void Tetrimino_MoveDown_IncreasesY()
        {
            var tetrimino = new Tetrimino();
            double yBefore = tetrimino.getCurrPosition().Y;
            tetrimino.moveDown();
            double yAfter = tetrimino.getCurrPosition().Y;
            Assert.AreEqual(yBefore + 1, yAfter);
        }
    }
}
