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
using MySql.Data;
using MySql.Data.MySqlClient;

namespace prilojenie_4
{
    public partial class MainWindow : Window
    {

        public MainWindow()
        {
            InitializeComponent();
        }
        public bool capcha_pass = false;
        public int checks = 0;
        public string connstr = "server=127.0.0.1;uid=root;pwd=root;database=hp";
        public MySqlConnection conn = new();
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (login.Text != "" && password.Text != "")
            {

                check_capcha();
                block_user();
                openconn();


                string sql = $"SELECT login, admin, block FROM `hp`.`users` where login = \"{login.Text}\" and password = \"{password.Text}\";";
                using var command = new MySqlCommand(sql, conn);
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    MessageBox.Show("Вы успешно авторизовались!");
                    string login = reader.GetString("login");
                    bool admin = reader.GetBoolean("admin");
                    bool block = reader.GetBoolean("block");
                    if (block)
                    {
                        MessageBox.Show("Ваш аккаунт заблокирован, обратитесь к администратору!");
                        conn.Close();
                        return;
                    }
                    
                    Window1 window1 = new(admin);
                    window1.Show();


                }

                conn.Close();
                return;

            }
            MessageBox.Show("Вы ввели неверный логин или пароль.\r\nПожалуйста проверьте ещё раз введенные данные");
            
        }


        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            rt1.Angle += 90;
            rt2.Angle += 90;
            rt3.Angle += 90;
            rt4.Angle += 90;
            if (rt1.Angle ==360||rt1.Angle==0)
            {
                capcha_pass = true;
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Random random = new Random();
            int i = random.Next(1,3);
            i = i * 90;
            rt1.Angle = i;
            rt2.Angle = i;
            rt3.Angle = i;
            rt4.Angle = i;

        }
        private void check_capcha()
        {
            if (!capcha_pass)
            {
                MessageBox.Show("Капча не пройдена");
                checks++;
            }
        }
        private void block_user()
        {
            if (checks >= 3)
            {
                MessageBox.Show("Вы заблокированы!!!!");
                openconn();


                string sql = $"UPDATE users SET block = true  where login = \"{login.Text}\" and password = \"{password.Text}\";";
                using var command = new MySqlCommand(sql, conn);
                command.ExecuteNonQuery();
                return;
            }
        }
        private void openconn()
        {
            
            try {
                conn.ConnectionString = connstr;
                conn.Open();
            }
            catch (MySql.Data.MySqlClient.MySqlException ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
    }
}