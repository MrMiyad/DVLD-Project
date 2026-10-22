using DVLD.Global_Classes;
using DVLDBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace DVLD
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren())
            {
                errorProvider1.SetError(btnLogin, "Please fill in all required fields.");
            }
            else
            {
                errorProvider1.SetError(btnLogin, null);
            }
            string hashPassword = clsGlobal.ComputeHash(txtPassword.Text.Trim());
            clsUser User = clsUser.FindByUserNameAndPassword(txtUsername.Text.Trim(), hashPassword);

            if (User != null)
            {
                if (!User.IsActive)
                {
                    txtUsername.Focus();
                    MessageBox.Show("Your accound is not Active, Contact Admin.", "In Active Account", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (chkRemenberMe.Checked)
                {
                    // clsGlobal.RememberUserNameAndPassword(txtUsername.Text.Trim(), txtPassword.Text.Trim());
                    clsGlobal.WriteInRegister(txtUsername.Text.Trim(), hashPassword);

                }
                else
                {
                    //clsGlobal.RememberUserNameAndPassword("", "");
                    clsGlobal.DeleteInRegister(txtUsername.Text.Trim());
                }

                clsGlobal.CurrentUser = User;
                MainForm Mainfrm = new MainForm(this);
                this.Hide();
                Mainfrm.Show();
            }
            else
            {
                txtUsername.Focus();
                MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                clsGlobal.CreateEventLogForFailedLogin("Invalid username or password");
            }
            
        }

        private void txtUsername_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtUsername.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtUsername, "Please enter your username.");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtUsername, null);
            }
        }


        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtPassword.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPassword, "Please enter your Password.");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtPassword, null);
            }
        }


        private void LoginForm_Load(object sender, EventArgs e)
        {
            string UserName = "";
            string Password = "";
            if (clsGlobal.GetStoredCredential( ref UserName,ref Password))
            {
                txtUsername.Text = UserName;
                txtPassword.Text = Password;
                chkRemenberMe.Checked = true;
            }
            else
            chkRemenberMe.Checked = false;

        }


        private void pictureBox1_Click_(object sender, EventArgs e)
        {
            this.Close();

        }
    }
}
