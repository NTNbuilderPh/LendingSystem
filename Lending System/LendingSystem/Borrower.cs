using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lending_System
{
    public class Borrower : user
    {
        public Borrower(string username) : base(username, "Borrower") { }
    }
}
