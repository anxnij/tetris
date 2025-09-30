using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Data.SqlClient;
using System.Runtime.Caching;

namespace tetris
{
    public partial class wins : Window
    {
        private const string ConnectionString = "Server=DESKTOP-GA8U1F2\\SQLEXPRESS;Database=тетрис;Integrated Security=true;";

        public wins()
        {
            InitializeComponent();
        }

        private List<Tuple<string, string>> GetLeaderboardFromCache()
        {
            string cacheKey = "leaderboard";
            MemoryCache cache = MemoryCache.Default;
            if (cache.Contains(cacheKey))
                return cache.Get(cacheKey) as List<Tuple<string, string>>;

            List<Tuple<string, string>> result = new List<Tuple<string, string>>();

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                string query = "SELECT ник, рекорд FROM пользватели ORDER BY рекорд DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string ник = reader["ник"].ToString();
                            string рекорд = reader["рекорд"].ToString();
                            result.Add(Tuple.Create(ник, рекорд));
                        }
                    }
                }
            }

            cache.Set(cacheKey, result, DateTimeOffset.Now.AddMinutes(10));
            return result;
        }

        private void Button1_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var leaders = GetLeaderboardFromCache();
                StringBuilder resultBuilder = new StringBuilder();

                foreach (var entry in leaders)
                {
                    resultBuilder.AppendLine($"{entry.Item1}: {entry.Item2}");
                }

                TextBox1.Text = resultBuilder.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}");
            }
        }

        private void Button2_Click(object sender, RoutedEventArgs e)
        {
            MainWindow ma = new MainWindow();
            ma.Show();
            this.Close();
        }
    }
}
