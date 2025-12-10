using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lending_System
{
    public class cashier : user
    {
        public cashier(string username) : base(username, "Cashier") { }
    }
}
