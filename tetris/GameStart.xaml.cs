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
using System.Windows.Shapes;
using tetris;

namespace tetris
{
   
    public partial class GameStart : Window
    {
        public GameStart()
        {
            InitializeComponent();
        }

        private void Click2(object sender, RoutedEventArgs e)
        {
            MainWindow pl = new MainWindow();
            pl.Show();
            this.Close();
        }

        private void Click1(object sender, RoutedEventArgs e)
        {
            Play pl = new Play();
            pl.Show();
            this.Close();
        }
    }
}
