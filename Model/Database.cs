using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MyModuleFourApp.Model
{
    public class Database
    {
        //TODO() прописать строку подключения
        private static SqlConnection sqlConnection = new SqlConnection(
            "Data Source=510ECMAIN\\SQLEXPRESS;Initial Catalog=OrderProductsDB;Integrated Security=True;"
            );

        public static User GetUser(string login, string password)
        {
            SqlDataAdapter adapter = new SqlDataAdapter();
            DataTable table = new DataTable();

            string query = $"SELECT RoleId, IsBlocked, CustomerId  FROM Users WHERE Login = '{login}' AND Password = '{password}'";

            try
            {
                SqlCommand command = new SqlCommand(query, sqlConnection);

                adapter.SelectCommand = command;
                adapter.Fill(table);

                if (table.Rows.Count == 1)
                {
                    var roleId = table.Rows[0].Field<int>("RoleId");
                    var isBlocked = table.Rows[0].Field<bool>("IsBlocked");
                    var customerId = table.Rows[0].Field<string>("CustomerId");

                    return new User(login, password, roleId, isBlocked, customerId);
                }
                else return null;
            }
            catch (Exception ex) 
            {
                MessageBox.Show($"{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);

                return null;
            }

        }

        public static bool AddUser(User user)
        {
            return false;
        }

        public static void UnBlockUser(int userId)
        {

        }

        public static List<User> GetUsers()
        {
            return null;
        }
    }
}
