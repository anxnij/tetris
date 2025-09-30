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
using System.Data.SqlClient;


namespace tetris
{
   
    public partial class Reg : Window
    {
        private const string ConnectionString = "Server=DESKTOP-GA8U1F2\\SQLEXPRESS;Database=тетрис;Integrated Security=true;";
        private StringBuilder realPassword = new StringBuilder();

        public Reg()
        {
            InitializeComponent();
            TextBox3.PreviewTextInput += TextBox3_PreviewTextInput;
            TextBox3.PreviewKeyDown += TextBox3_PreviewKeyDown;
        }

        private void TextBox3_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = true;
            realPassword.Append(e.Text);
            TextBox3.Text = new string('•', realPassword.Length);
            TextBox3.SelectionStart = TextBox3.Text.Length;
        }

        private void TextBox3_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Back && realPassword.Length > 0)
            {
                realPassword.Remove(realPassword.Length - 1, 1);
                TextBox3.Text = new string('•', realPassword.Length);
                TextBox3.SelectionStart = TextBox3.Text.Length;
                e.Handled = true;
            }
        }


        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string field1 = TextBox1.Text;
            string field2 = TextBox2.Text;
            string field3 = realPassword.ToString();
            if (!ContainsLetter(field1) || !ContainsLetter(field2) || !ContainsLetter(field3))
            {
                MessageBox.Show(
                    "Во всех полях должны присутствовать буквы, нельзя использовать только цифры!",
                    "Предупреждение",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                try
                {
                    connection.Open();
                    string checkQuery = "SELECT COUNT(*) FROM пользватели WHERE ник = @ник OR логин = @логин OR пароль = @пароль";
                    using (SqlCommand checkCommand = new SqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@ник", field1);
                        checkCommand.Parameters.AddWithValue("@логин", field2);
                        checkCommand.Parameters.AddWithValue("@пароль", field3);

                        int count = (int)checkCommand.ExecuteScalar();
                        if (count > 0)
                        {
                            MessageBox.Show(
                                "Такой ник, логин или пароль уже существует. Придумайте другие данные.",
                                "Ошибка регистрации",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
                            return;
                        }
                    }

                    string insertQuery = "INSERT INTO пользватели (ник, логин, пароль) VALUES (@ник, @логин, @пароль)";
                    using (SqlCommand command = new SqlCommand(insertQuery, connection))
                    {
                        command.Parameters.AddWithValue("@ник", field1);
                        command.Parameters.AddWithValue("@логин", field2);
                        command.Parameters.AddWithValue("@пароль", field3);

                        int result = command.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("Данные успешно сохранены!");
                        }
                        else
                        {
                            MessageBox.Show("Ошибка при сохранении данных.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Произошла ошибка: {ex.Message}");
                }
            }

            Vhod reg = new Vhod();
            reg.Show();
            this.Close();

        }


        private bool ContainsLetter(string input)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(input, @"[A-Za-zА-Яа-я]");
        }


        private void Button2_Click(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow();
            main.Show();
            this.Close();
        }
    }
}