using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace prilojenie_4
{

    public partial class Window1 : Window
    {
        public bool admin_m;
        public string connstr = "server=127.0.0.1;uid=root;pwd=root;database=hp";
        public Window1(bool admin)
        {
            InitializeComponent();
            admin_m = admin;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (admin_m) 
            {
                b1.Visibility = Visibility.Visible;
            }
            string sql = "SELECT * FROM users WHERE admin = false";

            using var connection = new MySqlConnection(connstr);
            connection.Close();
            connection.Open();

            using var command = new MySqlCommand(sql, connection);
            using var adapter = new MySqlDataAdapter(command);
            DataTable table = new DataTable();
            adapter.Fill(table);

            dt1.ItemsSource = table.DefaultView;
        }


        private void b1_Click(object sender, RoutedEventArgs e)
        {
            dt1.Visibility = Visibility.Visible;
        }
    }
}
