using MyModuleFourApp.Model;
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

namespace MyModuleFourApp.View
{
    /// <summary>
    /// Логика взаимодействия для AuthWindow.xaml
    /// </summary>
    public partial class AuthWindow : Window
    {
        private string login;
        private string password;
        public AuthWindow()
        {
            InitializeComponent();
        }

        private void Auth_Button_Click(object sender, RoutedEventArgs e)
        {
            login = LoginTextBox.Text;
            password = PasswordTextBox.Password;

            if (login.Equals("") || password.Equals(""))
            {
                MessageBox.Show("Пожалуйста, заполните все поля!", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else
            {
                CheckData(login, password);
            }
        }

        private void CheckData(string login, string password)
        {
            if(Database.GetUser(login, password) != null)
            {
                OpenAdminWindow();
            }
            else
            {
                MessageBox.Show("Неправильный логин или пароль!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OpenAdminWindow()
        {         
            Window adminWindow = new AdminWindow();
            adminWindow.Show();
            this.Close();
        }
    }
}
