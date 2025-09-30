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
    /// <summary>
    /// Логика взаимодействия для profil.xaml
    /// </summary>
    public partial class profil : Window
    {
        private const string ConnectionString = "Server=DESKTOP-GA8U1F2\\SQLEXPRESS;Database=тетрис;Integrated Security=true;";

        public profil()
        {
            InitializeComponent();
            this.Loaded += Window_Loaded;

        }
        
           private void Window_Loaded(object sender, RoutedEventArgs e)
           {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT логин, пароль, ник FROM пользватели WHERE логин = @логин";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@логин", Vhod.data);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string логин = reader["логин"].ToString();
                                string пароль = reader["пароль"].ToString();
                                string ник = reader["ник"].ToString();

                                Label1.Content = $"Ник: {ник}";
                                Label2.Content = $"Логин: {логин}";
                                Label3.Content = $"Пароль: {пароль}";
                            }
                            else
                            {
                                Label1.Content = "Пользователь не найден.";
                                Label2.Content = "";
                                Label3.Content = "";
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}");
                }
            }
           }

        

        private void Button3_Click(object sender, RoutedEventArgs e)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                try
                {
                    connection.Open();
                    string deleteRequestsQuery = "DELETE FROM обращения WHERE логин = @логин";
                    using (SqlCommand deleteRequestsCommand = new SqlCommand(deleteRequestsQuery, connection))
                    {
                        deleteRequestsCommand.Parameters.AddWithValue("@логин", Vhod.data);
                        deleteRequestsCommand.ExecuteNonQuery();
                    }
                    string deleteUserQuery = "DELETE FROM пользватели WHERE логин = @логин";
                    using (SqlCommand deleteUserCommand = new SqlCommand(deleteUserQuery, connection))
                    {
                        deleteUserCommand.Parameters.AddWithValue("@логин", Vhod.data);
                        int result = deleteUserCommand.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("Пользователь и его обращения успешно удалены!");
                        }
                        else
                        {
                            MessageBox.Show("Пользователь с таким логином не найден.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Произошла ошибка: {ex.Message}");
                }
            }


        }

        private void Button7_Click(object sender, RoutedEventArgs e)
        {
            GameStart gs = new GameStart();
            gs.Show();
            this.Close();
        }

        private void Button2_Click(object sender, RoutedEventArgs e)
        {

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                try
                {
                    connection.Open();
                    string query = "DELETE FROM обращения WHERE обращение = @обращение AND логин = @логин";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@обращение", TextBox5.Text);
                        command.Parameters.AddWithValue("@логин", Vhod.data);

                        int result = command.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("Обращение успешно удалено!");
                        }
                        else
                        {
                            MessageBox.Show("Такое обращение не найдено.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Произошла ошибка: {ex.Message}");
                }
            }


        }

        private void Button1_Click(object sender, RoutedEventArgs e)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT обращение FROM обращения WHERE логин = @логин";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@логин", Vhod.data);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            StringBuilder resultBuilder = new StringBuilder();

                            while (reader.Read())
                            {
                                string обращение = reader["обращение"].ToString();
                                resultBuilder.AppendLine(обращение);
                            }

                            TextBox4.Text = resultBuilder.ToString();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Произошла ошибка: {ex.Message}");
                }
            }

        }
        private bool IsValidInput(string input)
        {
            return !string.IsNullOrWhiteSpace(input) && input.Any(char.IsLetter);
        }

        private void Button6_Click(object sender, RoutedEventArgs e)
        {
            if (!IsValidInput(TextBox3.Text))
            {
                MessageBox.Show("Введите корректный логин (не пустой, должен содержать буквы).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                try
                {
                    connection.Open();
                    string query = "UPDATE пользватели SET логин = @новыйЛогин WHERE логин = @старыйЛогин";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@новыйЛогин", TextBox3.Text);
                        command.Parameters.AddWithValue("@старыйЛогин", Vhod.data);

                        int result = command.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("Логин успешно обновлён!");
                            Vhod.data = TextBox3.Text;
                        }
                        else
                        {
                            MessageBox.Show("Пользователь с таким логином не найден.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Произошла ошибка: {ex.Message}");
                }
            }

        }

        private void Button4_Click(object sender, RoutedEventArgs e)
        {
            if (!IsValidInput(TextBox2.Text))
            {
                MessageBox.Show("Введите корректный пароль (не пустой, должен содержать буквы).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                try
                {
                    connection.Open();
                    string query = "UPDATE пользватели SET пароль = @новыйПароль WHERE логин = @логин";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@новыйПароль", TextBox2.Text);
                        command.Parameters.AddWithValue("@логин", Vhod.data);

                        int result = command.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("Пароль успешно обновлён!");
                        }
                        else
                        {
                            MessageBox.Show("Пользователь не найден.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Произошла ошибка: {ex.Message}");
                }
            }

        }

        private void Button5_Click(object sender, RoutedEventArgs e)
        {

            if (!IsValidInput(TextBox1.Text))
            {
                MessageBox.Show("Введите корректный пароль (не пустой, должен содержать буквы).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                try
                {
                    connection.Open();
                    string query = "UPDATE пользватели SET ник = @новыйНик WHERE логин = @логин";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@новыйНик", TextBox1.Text);
                        command.Parameters.AddWithValue("@логин", Vhod.data);

                        int result = command.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("Ник успешно обновлён!");
                        }
                        else
                        {
                            MessageBox.Show("Пользователь не найден.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Произошла ошибка: {ex.Message}");
                }
            }
        }

        private void Button8_Click(object sender, RoutedEventArgs e)
        {
            MainWindow ma = new MainWindow();
            ma.Show();
            this.Close();
        }
    }
}

