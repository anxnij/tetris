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

namespace tetris
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }



        private void Click1(object sender, RoutedEventArgs e)
        {
            Vhod reg = new Vhod();
            reg.Show();
            this.Close();
        }

     

        private void Click3(object sender, RoutedEventArgs e)
        {
            GameStart st = new GameStart();
            st.Show();
            this.Close();
        }

        private void Click4(object sender, RoutedEventArgs e)
        {
            rools ro = new rools();
            ro.Show();
            this.Close();
        }

        private void Button5_Click(object sender, RoutedEventArgs e)
        {
            wins wi = new wins();
            wi.Show();
            this.Close();
        }
    }
}
