using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lending_System
{
    public class user
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public string Status { get; set; }
        public DateTime LastLogin { get; set; }
        public bool Active { get; set; }

        public user(string username, string role)
        {
            Username = username;
            Role = role;
        }
    }
}
