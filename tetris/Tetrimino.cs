using System;
using System.Windows;
using System.Windows.Media;

namespace tetris
{
    public class Tetrimino
    {
        private Point currPosition;
        private Point[] currShape;
        private Brush currColor;
        private Random random = new Random();
        public enum ShapeType
        {
            I,
            J,
            L,
            O,
            S,
            T,
            Z
        }
        public ShapeType CurrShapeType { get; private set; }

        public Tetrimino()
        {
            currPosition = new Point(0, 0);
            int shapeIndex = random.Next(7);
            CurrShapeType = (ShapeType)shapeIndex;
            InitializeShape(shapeIndex);
        }

        private void InitializeShape(int shapeIndex)
        {
            switch (shapeIndex)
            {
                case 0: // I
                    currShape = new Point[] { new Point(0, 0), new Point(1, 0), new Point(2, 0), new Point(3, 0) };
                    currColor = Brushes.Cyan;
                    break;
                case 1: // J
                    currShape = new Point[] { new Point(0, 0), new Point(0, 1), new Point(1, 1), new Point(2, 1) };
                    currColor = Brushes.Blue;
                    break;
                case 2: // L
                    currShape = new Point[] { new Point(2, 0), new Point(2, 1), new Point(1, 1), new Point(0, 1) };
                    currColor = Brushes.Orange;
                    break;
                case 3: // O
                    currShape = new Point[] { new Point(0, 0), new Point(1, 0), new Point(0, 1), new Point(1, 1) };
                    currColor = Brushes.Yellow;
                    break;
                case 4: // S
                    currShape = new Point[] { new Point(1, 0), new Point(2, 0), new Point(0, 1), new Point(1, 1) };
                    currColor = Brushes.Green;
                    break;
                case 5: // T
                    currShape = new Point[] { new Point(1, 0), new Point(0, 1), new Point(1, 1), new Point(2, 1) };
                    currColor = Brushes.Purple;
                    break;
                case 6: // Z
                    currShape = new Point[] { new Point(0, 0), new Point(1, 0), new Point(1, 1), new Point(2, 1) };
                    currColor = Brushes.Red;
                    break;
            }
        }

        public Point getCurrPosition()
        {
            return currPosition;
        }

        public Point[] getCurrShape()
        {
            return currShape;
        }

        public Brush getCurrColor()
        {
            return currColor;
        }

        public void moveLeft()
        {
            currPosition.X--;
        }

        public void moveRight()
        {
            currPosition.X++;
        }

        public void moveDown()
        {
            currPosition.Y++;
        }


        public void moveRotate()
        {
            for (int i = 0; i < currShape.Length; i++)
            {
                double x = currShape[i].X;
                currShape[i].X = currShape[i].Y * -1;
                currShape[i].Y = x;
            }
        }
    }
}