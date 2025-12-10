
using Lending_System.borrowerdashboard;
using Lending_System.Cashierdashboard;
using Lending_System.officerdashboard;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lending_System
{
    public partial class frmLending : Form
    {
        Login login = new Login();
        public frmLending()
        {
            InitializeComponent();
            cmbrole.Items.Add("Admin");
            cmbrole.Items.Add("Loan Officer");
            cmbrole.Items.Add("Cashier");
            cmbrole.Items.Add("Borrower");
            cmbrole.SelectedIndex = 0;
            txtpass.PasswordChar = '●';
        }
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            txtpass.PasswordChar = chkpass.Checked ? '\0' : '●';
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            string role = cmbrole.Text.Trim();
            string username = txtuser.Text.Trim();
            string password = txtpass.Text.Trim();

            user user = login.ValidateLogin(role, username, password);

            if (user != null)
            {
                MessageBox.Show("Login Successful!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                // ADMIN
                if (user.Role == "Admin")
                {
                    AdminDashboard admin = new AdminDashboard();
                    admin.Show();
                }
                // LOAN OFFICER
                else if (user.Role == "Loan Officer")
                {
                    OfficerDashboard form = new OfficerDashboard();
                    form.Show();
                }
                // CASHIER
                else if (user.Role == "Cashier")
                {
                    CashierDashboard form = new CashierDashboard();
                    form.Show();
                }
                // BORROWER
                else if (user.Role == "Borrower")
                {
                    BorrowerDashboard form = new BorrowerDashboard();
                    form.Show();
                }

                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid login credentials.",
                                "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblforgot_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Please contact administrator to reset your password.",
                        "Forgot Password", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void cmbrole_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
