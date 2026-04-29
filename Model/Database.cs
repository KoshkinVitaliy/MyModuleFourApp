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
            string query = $"INSERT INTO Users(Login, Password, RoleId, CustomerId) " +
                $"VALUES('{user.Login}', '{user.Password}', '{user.RoleId}', '{user.CustomerId}')";

            try
            {
                SqlCommand command = new SqlCommand(query, sqlConnection);
                sqlConnection.Open();

                if(command.ExecuteNonQuery() == 1)
                {
                    MessageBox.Show($"Пользователь успешно добавлен", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                    return true;
                }
                else
                {
                    MessageBox.Show($"Не удалось добавить нового пользователя!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);

                    return false;
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show($"{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        public static void BlockUser(string login)
        {
            string query = $"UPDATE Users SET IsBlocked = 1 WHERE Login = '{login}'";

            try
            {
                SqlCommand command = new SqlCommand(query, sqlConnection);
                sqlConnection.Open();

                if (command.ExecuteNonQuery() == 1)
                {
                    MessageBox.Show($"Пользователь заблокирован!", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show($"Не удалось заблокировать пользователя!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                }
                sqlConnection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public static void UnBlockUser(int userId)
        {
            string query = $"UPDATE Users SET IsBlocked = 0 WHERE Id = {userId}";

            try
            {
                SqlCommand command = new SqlCommand(query, sqlConnection);
                sqlConnection.Open();

                if (command.ExecuteNonQuery() == 1)
                {
                    MessageBox.Show($"Пользователь разблокирован!", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show($"Не удалось разблокировать пользователя!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                }
                sqlConnection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public static List<User> GetUsers()
        {
            string query = "SELECT * FROM Users";
            List<User> users = new List<User>();

            SqlDataAdapter adapter = new SqlDataAdapter();
            DataTable table = new DataTable();

            try
            {
                SqlCommand command = new SqlCommand(query, sqlConnection);

                adapter.SelectCommand = command;
                adapter.Fill(table);

                for (int i=0; i < table.Rows.Count; i++)
                {
                    users.Add(new User
                    {
                        Id = table.Rows[i].Field<int>("Id"),
                        Login = table.Rows[i].Field<string>("Login"),
                        Password = table.Rows[i].Field<string>("Password"),
                        RoleId = table.Rows[i].Field<int>("RoleId"),
                        IsBlocked = table.Rows[i].Field<bool>("IsBlocked"),
                        CustomerId = table.Rows[i].Field<string>("CustomerId")
                    });
                }

                return users;
                
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);

                return null;
            }
        }
    }
}
