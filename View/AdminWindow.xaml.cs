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
    /// Логика взаимодействия для AdminWindow.xaml
    /// </summary>
    public partial class AdminWindow : Window
    {
        public AdminWindow()
        {
            InitializeComponent();

            UsersDataGrid.ItemsSource = Database.GetUsers();
        }

        private void Add_User_Button_Click(object sender, RoutedEventArgs e)
        {
            Window regWindow = new RegistrationWindow();
            regWindow.Show();
        }

        private void Update_Data_Button_Click(object sender, RoutedEventArgs e)
        {
            UsersDataGrid.ItemsSource = Database.GetUsers();
        }

        private void Unblock_Button_Click(object sender, RoutedEventArgs e)
        {
            User user = (User)UsersDataGrid.SelectedItem;
            if (user != null) {
                Database.UnBlockUser(user.Id);
            }
        }
    }
}
