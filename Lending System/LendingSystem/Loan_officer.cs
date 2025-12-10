using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lending_System
{
    public class LoanOfficer : user
    {
        public LoanOfficer(string username) : base(username, "Loan Officer") { }
    }
}
