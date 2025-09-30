using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace tetris
{
    class Board
    {
        private int Rows;
        private int Columns;
        private int Score;
        private int Level;
        private bool gameEnd;
        private Tetrimino currTetrimino;
        private Tetrimino nextTetrimino;
        private Label[,] BlockControls;
        private Label[,] CurrentPreviewControls;
        private Label[,] NextPreviewControls;
        private Grid currentPreviewGrid;
        private Grid nextPreviewGrid;
        private static readonly Brush NoBrush = Brushes.Transparent;
        private static readonly Brush SilverBrush = Brushes.Gray;
        private static readonly int PreviewGridSize = 4;


        public Board(Grid TetrisGrid, Grid CurrentPreviewGrid, Grid NextPreviewGrid)
        {
            Rows = TetrisGrid.RowDefinitions.Count;
            Columns = TetrisGrid.ColumnDefinitions.Count;
            Score = 0;
            Level = 1;
            gameEnd = false;

            BlockControls = new Label[Columns, Rows];
            for (int columnIndex = 0; columnIndex < Columns; columnIndex++)
            {
                for (int rowIndex = 0; rowIndex < Rows; rowIndex++)
                {
                    BlockControls[columnIndex, rowIndex] = new Label();
                    BlockControls[columnIndex, rowIndex].Background = NoBrush;
                    BlockControls[columnIndex, rowIndex].BorderBrush = SilverBrush;
                    BlockControls[columnIndex, rowIndex].BorderThickness = new Thickness(1, 1, 1, 1);
                    Grid.SetRow(BlockControls[columnIndex, rowIndex], rowIndex);
                    Grid.SetColumn(BlockControls[columnIndex, rowIndex], columnIndex);
                    TetrisGrid.Children.Add(BlockControls[columnIndex, rowIndex]);
                }
            }

            currentPreviewGrid = CurrentPreviewGrid;
            nextPreviewGrid = NextPreviewGrid;
            InitializePreviewGrids();

            currTetrimino = new Tetrimino();
            nextTetrimino = new Tetrimino();
            DrawCurrentTetriminoPreview(); // Add this line
            DrawNextTetriminoPreview();
            currTetriminoDraw();
        }

        private void InitializePreviewGrids()
        {
            CurrentPreviewControls = CreatePreviewGrid(currentPreviewGrid);
            NextPreviewControls = CreatePreviewGrid(nextPreviewGrid);
        }

        private Label[,] CreatePreviewGrid(Grid grid)
        {
            grid.Children.Clear();
            grid.RowDefinitions.Clear();
            grid.ColumnDefinitions.Clear();

            for (int i = 0; i < PreviewGridSize; i++)
            {
                grid.RowDefinitions.Add(new RowDefinition());
                grid.ColumnDefinitions.Add(new ColumnDefinition());
            }

            Label[,] controls = new Label[PreviewGridSize, PreviewGridSize];
            for (int row = 0; row < PreviewGridSize; row++)
            {
                for (int col = 0; col < PreviewGridSize; col++)
                {
                    controls[col, row] = new Label();
                    controls[col, row].Background = NoBrush;
                    controls[col, row].BorderBrush = SilverBrush;
                    controls[col, row].BorderThickness = new Thickness(1);
                    Grid.SetRow(controls[col, row], row);
                    Grid.SetColumn(controls[col, row], col);
                    grid.Children.Add(controls[col, row]);
                }
            }
            return controls;
        }

        //public void DrawCurrentTetriminoPreview()
        //{
        //    ClearPreviewGrid(CurrentPreviewControls);
        //    DrawTetriminoInPreview(currTetrimino, CurrentPreviewControls);
        //}

        //public void DrawNextTetriminoPreview()
        //{
        //    ClearPreviewGrid(NextPreviewControls);
        //    DrawTetriminoInPreview(nextTetrimino, NextPreviewControls);
        //}

        private void ClearPreviewGrid(Label[,] previewControls)
        {
            for (int row = 0; row < PreviewGridSize; row++)
            {
                for (int col = 0; col < PreviewGridSize; col++)
                {
                    previewControls[col, row].Background = NoBrush;
                }
            }
        }

        private void DrawTetriminoInPreview(Tetrimino tetrimino, Label[,] previewControls)
        {
            Point[] shape = tetrimino.getCurrShape();
            Brush color = tetrimino.getCurrColor();
            Point center = GetTetriminoCenter(shape);

            foreach (Point s in shape)
            {
                int previewX = (int)Math.Round(s.X - center.X + (double)PreviewGridSize / 2 - 0.5);
                int previewY = (int)Math.Round(s.Y - center.Y + (double)PreviewGridSize / 2 - 0.5);


                if (previewX >= 0 && previewX < PreviewGridSize && previewY >= 0 && previewY < PreviewGridSize)
                {
                    previewControls[previewX, previewY].Background = color;
                }
            }
        }


        private Point GetTetriminoCenter(Point[] shape)
        {
            double sumX = 0;
            double sumY = 0;
            foreach (Point p in shape)
            {
                sumX += p.X;
                sumY += p.Y;
            }
            return new Point(sumX / shape.Length, sumY / shape.Length);
        }


        public int getScore()
        {
            return Score;
        }
        public int getLevel()
        {
            return Level;
        }
        public bool getGameEnd()
        {
            return gameEnd;
        }

        private void EndGame(string message)
        {
            gameEnd = true;
        }


        private void currTetriminoDraw()
        {
            try
            {
                Point Position = currTetrimino.getCurrPosition();
                Point[] Shape = currTetrimino.getCurrShape();
                Brush Color = currTetrimino.getCurrColor();

                foreach (Point S in Shape)
                {
                    int xIndex = (int)(S.X + Position.X) + ((Columns / 2) - 1);
                    int yIndex = (int)(S.Y + Position.Y);
                    if (xIndex >= 0 && xIndex < Columns && yIndex >= 0 && yIndex < Rows)
                    {
                        BlockControls[xIndex, yIndex].Background = Color;
                    }
                    else
                    {
                        throw new IndexOutOfRangeException("фигуры выходят за край доски");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private bool IsRowFull(int row)
        {
            for (int columnIndex = 0; columnIndex < Columns; columnIndex++)
            {
                if (BlockControls[columnIndex, row].Background == NoBrush)
                {
                    return false;
                }
            }
            return true;
        }

        private void currTetriminoErase()
        {
            Point Position = currTetrimino.getCurrPosition();
            Point[] Shape = currTetrimino.getCurrShape();
            foreach (Point S in Shape)
            {
                int xIndex = (int)(S.X + Position.X) + ((Columns / 2) - 1);
                int yIndex = (int)(S.Y + Position.Y);
                if (xIndex >= 0 && xIndex < Columns && yIndex >= 0 && yIndex < Rows)
                {
                    BlockControls[xIndex, yIndex].Background = NoBrush;
                }
            }
        }

        private void CheckRows()
        {
            bool full;

            for (int rowIndex = Rows - 1; rowIndex > 0; rowIndex--)
            {
                full = true;
                for (int columnIndex = 0; columnIndex < Columns; columnIndex++)
                {
                    if (BlockControls[columnIndex, rowIndex].Background == NoBrush)
                    {
                        full = false;
                        break;
                    }
                }
                if (full)
                {
                    RemoveRow(rowIndex);
                    Score += 100;
                    if (Score % 1000 == 0)
                    {
                        Level++;
                    }
                    CheckRows();
                }
            }
        }

        private void RemoveRow(int row)
        {
            for (int rowIndex = row; rowIndex > 0; rowIndex--)
            {
                for (int columnIndex = 0; columnIndex < Columns; columnIndex++)
                {
                    BlockControls[columnIndex, rowIndex].Background = BlockControls[columnIndex, rowIndex - 1].Background;
                }
            }
            for (int columnIndex = 0; columnIndex < Columns; columnIndex++)
            {
                BlockControls[columnIndex, 0].Background = NoBrush;
            }
        }

        private bool CanMove(Point[] shape, Point position, int deltaX, int deltaY)
        {
            foreach (Point S in shape)
            {
                int newX = (int)(S.X + position.X) + ((Columns / 2) - 1) + deltaX;
                int newY = (int)(S.Y + position.Y) + deltaY;

                if (newX < 0 || newX >= Columns || newY >= Rows)
                {
                    return false;
                }

                if (newY >= 0 && BlockControls[newX, newY].Background != NoBrush)
                {
                    return false;
                }
            }
            return true;
        }

        public void CurrTetriminoMoveLeft()
        {
            Point position = currTetrimino.getCurrPosition();
            Point[] shape = currTetrimino.getCurrShape();

            currTetriminoErase();
            if (CanMove(shape, position, -1, 0))
            {
                currTetrimino.moveLeft();
            }
            currTetriminoDraw();
        }

        public void CurrTetriminoMoveRight()
        {
            Point position = currTetrimino.getCurrPosition();
            Point[] shape = currTetrimino.getCurrShape();

            currTetriminoErase();
            if (CanMove(shape, position, 1, 0))
            {
                currTetrimino.moveRight();
            }
            currTetriminoDraw();
        }

        public bool CurrTetriminoMoveDown()
        {
            Point position = currTetrimino.getCurrPosition();
            Point[] shape = currTetrimino.getCurrShape();

            currTetriminoErase();
            if (CanMove(shape, position, 0, 1))
            {
                currTetrimino.moveDown();
                currTetriminoDraw();
                return false;
            }
            else
            {
                currTetriminoDraw();
                CheckRows();

                foreach (Point s in currTetrimino.getCurrShape())
                {
                    int xIndex = (int)((s.X + currTetrimino.getCurrPosition().X) + ((Columns / 2) - 1));
                    int yIndex = (int)(s.Y + currTetrimino.getCurrPosition().Y);
                    if (yIndex < 1)
                    {
                        gameEnd = true;
                        return true;
                    }
                }

                currTetrimino = nextTetrimino;
                DrawCurrentTetriminoPreview();
                nextTetrimino = new Tetrimino();
                DrawNextTetriminoPreview();
                return false;
            }
        }



        public void CurrTetriminoMoveRotate()
        {
            Point Position = currTetrimino.getCurrPosition();
            Point[] S = new Point[4];
            Point[] Shape = currTetrimino.getCurrShape();
            bool move = true;

            Shape.CopyTo(S, 0);
            currTetriminoErase();
            for (int columnIndex = 0; columnIndex < S.Length; columnIndex++)
            {
                double x = S[columnIndex].X;
                S[columnIndex].X = S[columnIndex].Y * -1;
                S[columnIndex].Y = x;
                int newX = (int)(S[columnIndex].X + Position.X) + ((Columns / 2) - 1);
                int newY = (int)(S[columnIndex].Y + Position.Y);

                if (newX < 0 || newX >= Columns || newY >= Rows || (newY >= 0 && BlockControls[newX, newY].Background != NoBrush))
                {
                    move = false;
                    break;
                }
            }
            if (move)
            {
                currTetrimino.moveRotate();
                currTetriminoDraw();
            }
            else
            {
                currTetriminoDraw();
            }
        }


        private void DrawTetriminoPreview(Label[,] previewGrid, Tetrimino tetrimino)
        {
            for (int x = 0; x < PreviewGridSize; x++)
            {
                for (int y = 0; y < PreviewGridSize; y++)
                {
                    previewGrid[x, y].Background = NoBrush;
                }
            }

            var shape = tetrimino.getCurrShape();
            var color = tetrimino.getCurrColor();

            int minX = (int)shape.Min(p => p.X);
            int minY = (int)shape.Min(p => p.Y);
            int maxX = (int)shape.Max(p => p.X);
            int maxY = (int)shape.Max(p => p.Y);

            // вычисляем динамические отступы
            int offsetX = Math.Max(0, (PreviewGridSize - (maxX - minX + 1)) / 2);
            int offsetY = Math.Max(0, (PreviewGridSize - (maxY - minY + 1)) / 2);

            foreach (Point p in shape)
            {
                int normX = (int)(p.X - minX);
                int normY = (int)(p.Y - minY);

                int drawX = normX + offsetX;
                int drawY = normY + offsetY;

                if (drawX < PreviewGridSize && drawY < PreviewGridSize)
                {
                    previewGrid[drawX, drawY].Background = color;
                }
            }
        }

        private void DrawCurrentTetriminoPreview()
        {
            DrawTetriminoPreview(CurrentPreviewControls, currTetrimino);
        }

        private void DrawNextTetriminoPreview()
        {
            DrawTetriminoPreview(NextPreviewControls, nextTetrimino);
        }

    }
}