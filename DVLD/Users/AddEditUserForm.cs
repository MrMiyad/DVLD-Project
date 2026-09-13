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

namespace DVLD.Users
{
    public partial class AddEditUserForm : Form
    {
        int _UserID = -1;
        clsUser _User;

        public enum enMode { AddNew = 0, Update = 1  }


        public enMode _Mode;
        public AddEditUserForm()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }
        public AddEditUserForm(int UserID)
        {
            InitializeComponent();
            _UserID = UserID;
            _Mode = enMode.Update;
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if(_Mode == enMode.Update)
            {
                btnSave.Enabled = true;
                tabLoginInfo.Enabled = true;
                tabControl.SelectedTab = tabLoginInfo;
                return;
            }
            if(usFilterPersonInfo1.PersonID != -1)
            {
                if (clsUser.IsUserExistForPersonID(usFilterPersonInfo1.PersonID))
                {
                    MessageBox.Show("Selected user already has a user, Choose another perosn","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    btnSave.Enabled=true;
                    tabLoginInfo.Enabled=true;
                    tabControl.SelectedTab = tabLoginInfo;
                }
            }
            else
            {
                MessageBox.Show("Please select a person ", "select a person", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtUserName.Text)) 
            {
                e.Cancel = true;
                errorProvider1.SetError(txtUserName,"Please enter the userName");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtUserName, null);
            }
        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPassword, "Please enter the passaword");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtPassword, null);
            }
        }

        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtConfirmPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtConfirmPassword, "Please enter the passaword");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtConfirmPassword, null);
            }

            if (txtConfirmPassword.Text != txtPassword.Text) {
                e.Cancel = true;
                errorProvider1.SetError(txtConfirmPassword, "not match");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtConfirmPassword, null);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            tabControl.SelectedTab = tabPersonalInfo;
        }

        void _ResetDefaultValue()
        {
            if (_Mode == enMode.AddNew)
            {
                labTitlePersonDetails.Text = "Add New User";
                this.Text = "Add New User";
                _User = new clsUser();
                tabLoginInfo.Enabled = false;
            }
            if (_Mode == enMode.Update)
            {
                labTitlePersonDetails.Text = "Update User";
                this.Text = "Update User";
                tabLoginInfo.Enabled = true;
                btnSave.Enabled = true;
            }
            
            labUserID.Text = "???";
            txtUserName.Text = "";
            txtPassword.Text = "";
            txtConfirmPassword.Text = "";
        }

        void _LoadData()
        {
            usFilterPersonInfo1.FilterEnabled = false;
            
            _User = clsUser.FindByUserID(_UserID);
            
            if (_User == null)
            {
                MessageBox.Show("No User with UserID = " + _UserID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }
            
            labUserID.Text = _User.UserID.ToString();
            txtUserName.Text = _User.UserName;
            txtPassword.Text = _User.Password;
            txtConfirmPassword.Text = _User.Password;
            chBoxIsActive.Checked = _User.IsActive;
            usFilterPersonInfo1.LoadPersonData(_User.PersonID);

        }
        private void AddEditUserForm_Load(object sender, EventArgs e)
        {
            _ResetDefaultValue();

            if (_Mode == enMode.Update)
                _LoadData();


        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren())
            {
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s)", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;
            }
            _User.PersonID = usFilterPersonInfo1.PersonID;
            _User.UserName = txtUserName.Text;
            _User.Password = txtPassword.Text;
            _User.IsActive = chBoxIsActive.Checked;
            if (_User.Save())
            {
                labTitlePersonDetails.Text = "Update User";
                MessageBox.Show("Data saved successfully", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                labUserID.Text = _User.UserID.ToString();
                
                if (clsGlobal.CurrentUser.UserID == _User.UserID)
                {
                    clsGlobal.CurrentUser = _User;
                }

            }
            else
                MessageBox.Show("Data is not saved successfully", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);


        }
    }
}
