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
using System.Data.SqlClient;
using System.Windows.Shapes;
using System.IO;


namespace tetris
{
    
    public partial class support : Window
    {
        private const string ConnectionString = "Server=DESKTOP-GA8U1F2\\SQLEXPRESS;Database=тетрис;Integrated Security=true;";

        public support()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MainWindow ma = new MainWindow();
            ma.Show();
            this.Close();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            string field1 = TextBox1.Text;
            if (string.IsNullOrEmpty(Vhod.data))
            {
                MessageBox.Show("Чтобы отправить обращение, сначала войдите в аккаунт.", "Доступ запрещён", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                try
                {
                    connection.Open();
                    string query = "INSERT INTO обращения (логин, обращение) VALUES (@логин, @обращение)";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@обращение", field1);
                        command.Parameters.AddWithValue("@логин", Vhod.data);
                        int result = command.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("Обращение успешно отправлено!");
                        }
                        else
                        {
                            MessageBox.Show("Ошибка при сохранении обращения.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Произошла ошибка: {ex.Message}");
                }
            }
        }

    }
}
