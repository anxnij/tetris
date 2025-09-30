using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using System.Data.SqlClient;
using static System.Formats.Asn1.AsnWriter;
using System.Windows.Media.Animation;
using static System.Formats.Asn1.AsnWriter;

namespace tetris
{
    public partial class Play : Window
    {
        DispatcherTimer Timer;
        Board myBoard; 
        Random random = new Random();
        int previousScore = 0; 

        private SolidColorBrush[] coinColors = new SolidColorBrush[]
        {
            Brushes.Red,
            Brushes.Green,
            Brushes.Blue,
            Brushes.Purple,
            Brushes.Orange,
            Brushes.Yellow,
            Brushes.Cyan
        };

        public Play()
        {
            InitializeComponent();
        }

        void play_Initialized(object sender, EventArgs e)
        {
            Timer = new DispatcherTimer();
            Timer.Tick += new EventHandler(GameTick);
            Timer.Interval = new TimeSpan(0, 0, 0, 0, 400);
            GameStart();
        }

        private void GameStart()
        {
            MainGrid.Children.Clear();
            myBoard = new Board(MainGrid, CurrentTetriminoGrid, NextTetriminoGrid); 
            Timer.Start();
            previousScore = myBoard.getScore(); 
        }


        void GameTick(object sender, EventArgs e)
        {
            if (myBoard.getGameEnd())
            {
                Timer.Stop();
                GameEnd gameEndWindow = new GameEnd(myBoard.getScore(), myBoard.getLevel());
                gameEndWindow.Show();
                this.Close();
                return;
            }

            int s, l, n;
            s = myBoard.getScore();
            l = myBoard.getLevel();
            n = 410 - (l * 90);
            Timer.Interval = new TimeSpan(0, 0, 0, 0, n);
            Score.Content = "Score=" + myBoard.getScore().ToString("0000");
            Lines.Content = "Level=" + myBoard.getLevel().ToString("0000");
            myBoard.CurrTetriminoMoveDown();

            using (SqlConnection connection = new SqlConnection("Server=DESKTOP-GA8U1F2\\SQLEXPRESS;Database=тетрис;Integrated Security=true;"))
            {
                connection.Open();
                string query = "UPDATE пользватели SET рекорд = @рекорд WHERE логин=@login AND (рекорд IS NULL OR @рекорд > рекорд)";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@рекорд", s);
                    command.Parameters.AddWithValue("@login", Vhod.data);
                    command.ExecuteNonQuery();
                }
            }


            if (myBoard.getScore() > previousScore)
            {
                CreateCoins(5);
                previousScore = myBoard.getScore();
            }

        }


        private void CreateCoins(int count)
        {
            for (int i = 0; i < count; i++)
            {
                CreateCoin(); 
            }
        }

        private void CreateCoin()
        {
            Ellipse coin = new Ellipse
            {
                Width = 20,
                Height = 20,
                Fill = GetRandomCoinColor()
            };

            double startX = random.Next(0, (int)coinCanvas.ActualWidth - 20);
            Canvas.SetLeft(coin, startX);
            Canvas.SetTop(coin, 0);

            coinCanvas.Children.Add(coin);

            DoubleAnimation fallAnimation = new DoubleAnimation
            {
                To = coinCanvas.ActualHeight,
                Duration = TimeSpan.FromSeconds(random.Next(2, 5)),
                FillBehavior = FillBehavior.HoldEnd
            };

            fallAnimation.Completed += (s, e) => coinCanvas.Children.Remove(coin);
            coin.BeginAnimation(Canvas.TopProperty, fallAnimation);
        }

        private SolidColorBrush GetRandomCoinColor()
        {
            int index = random.Next(coinColors.Length);
            return coinColors[index];
        }


        private void GamePause()
        {
            if (Timer.IsEnabled) Timer.Stop();
            else Timer.Start();
        }

        private void HandleKeyDown(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Left:
                    if (Timer.IsEnabled) myBoard.CurrTetriminoMoveLeft();
                    break;
                case Key.Right:
                    if (Timer.IsEnabled) myBoard.CurrTetriminoMoveRight();
                    break;
                case Key.Down:
                    if (Timer.IsEnabled) myBoard.CurrTetriminoMoveDown();
                    break;
                case Key.Up:
                    if (Timer.IsEnabled) myBoard.CurrTetriminoMoveRotate();
                    break;
                case Key.Space:
                    GameStart();
                    break;
                case Key.P:
                    GamePause();
                    break;
                default:
                    break;
            }
        }
    }
}