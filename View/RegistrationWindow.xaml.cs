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
    /// Логика взаимодействия для RegistrationWindow.xaml
    /// </summary>
    public partial class RegistrationWindow : Window
    {
        public RegistrationWindow()
        {
            InitializeComponent();
        }

        private void Registrate_User_Button_Click(object sender, RoutedEventArgs e)
        {
            var login = LoginTextBox.Text;
            var password = PasswordTextBox.Password;

            if (login.Equals("") || password.Equals(""))
            {
                MessageBox.Show("Пожалуйста, заполните все поля!", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else
            {
               Registrate(login, password);
            }
        }

        private void Registrate(string login, string password)
        {
            User newUser = new User(login, password, 2, "000000001");

            if(Database.AddUser(newUser))
            {
                this.Close();
            }
        }
    }
}
