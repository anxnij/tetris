using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System;
using System.IO;

namespace tetris
{
   
    public partial class GameEnd : Window
    {
        public GameEnd(int s, int l)
        {

            InitializeComponent();
            Text_Block.Text = "   You Lose!\nYour score: " + s.ToString();

        }
        public void Button_Click_Close(object sender, RoutedEventArgs e)
        {
            
            if (Vhod.data=="")
            {
                Player pl = new Player();
                pl.Show();
                this.Close();
                
            }
            else
            {

                this.Close();
            }
        }
    }
}