using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyModuleFourApp.Model
{
    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; }
        
        public string Password { get; set; }
        public int RoleId { get; set; }
        public bool IsBlocked { get; set; }

        public string CustomerId { get; set; }

        public User(string login, string password, 
            int roleId, string customerId)
        {
            Login = login;
            Password = password;
            RoleId = roleId;
            CustomerId = customerId;
        }

        public User() { }
        public User(string login, string password,
            int roleId, bool isBlocked, string customerId)
        {
            Login = login;
            Password = password;
            RoleId = roleId;
            IsBlocked = isBlocked;
            CustomerId = customerId;
        }
    }
}
