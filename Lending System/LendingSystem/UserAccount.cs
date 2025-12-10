using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lending_System
{
    public class UserAccount
    {
        public string Username { get; }
        public string Password { get; }
        public string Role { get; }

        public UserAccount(string username, string password, string role)
        {
            Username = username;
            Password = password;
            Role = role;
        }
    }
}
