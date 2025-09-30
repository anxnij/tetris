using System.Data.SqlClient;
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
using System.IO;

namespace tetris
{
    public partial class Vhod : Window
    {
        public static string data = "";
        private const string ConnectionString = "Server=DESKTOP-GA8U1F2\\SQLEXPRESS;Database=тетрис;Integrated Security=true;";
        private StringBuilder realPassword = new StringBuilder();

        public Vhod()
        {
            InitializeComponent();
            TextBox2.PreviewTextInput += TextBox2_PreviewTextInput;
            TextBox2.PreviewKeyDown += TextBox2_PreviewKeyDown;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            data = TextBox1.Text;

            string input1 = TextBox1.Text;
            string input2 = realPassword.ToString();
            if (string.IsNullOrWhiteSpace(input1) || input1.All(char.IsDigit))
            {
                MessageBox.Show("Введите логин, содержащий буквы.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (CheckCredentials(input1, input2))
            {
                profil pro = new profil();
                pro.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Данные некорректны.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }

        }

        private bool CheckCredentials(string логин, string пароль)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                string query = "SELECT COUNT(*) FROM пользватели WHERE логин = @логин AND пароль = @пароль";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@логин", логин);
                    command.Parameters.AddWithValue("@пароль", пароль);

                    int count = (int)command.ExecuteScalar();
                    return count > 0;
                }
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow();
            main.Show();
            this.Close();
        }

        private void TextBox2_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = true;
            realPassword.Append(e.Text);
            TextBox2.Text = new string('•', realPassword.Length);
            TextBox2.SelectionStart = TextBox2.Text.Length;
        }

        private void TextBox2_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Back && realPassword.Length > 0)
            {
                realPassword.Remove(realPassword.Length - 1, 1);
                TextBox2.Text = new string('•', realPassword.Length);
                TextBox2.SelectionStart = TextBox2.Text.Length;
                e.Handled = true;
            }
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            Reg re = new Reg();
            re.Show();
            this.Close();
        }
    }

}