using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lending_System
{
    public class AuthService
    {
        private readonly List<UserAccount> users = new List<UserAccount>
        {
            new UserAccount("admin", "admin123", "Admin"),
            new UserAccount("loan1", "loan123", "Loan Officer"),
            new UserAccount("cash1", "cash123", "Cashier"),
            new UserAccount("borrow1", "borrow123", "Borrower")
        };

        public UserAccount ValidateLogin(string role, string username, string password)
        {
            return users.FirstOrDefault(u =>
                u.Role == role &&
                u.Username == username &&
                u.Password == password);
        }
    }
}
