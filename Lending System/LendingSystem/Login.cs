using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lending_System
{
    public class Login
    {
        public user ValidateLogin(string role, string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                return null;

            if (username == "admin" && password == "admin" && role == "Admin")
                return new Admin(username);

            if (username == "officer" && password == "123" && role == "Loan Officer")
                return new LoanOfficer(username);

            if (username == "cashier" && password == "123" && role == "Cashier")
                return new cashier(username);

            if (username == "borrower" && password == "123" && role == "Borrower")
                return new Borrower(username);

            return null;
        }
    }
}
