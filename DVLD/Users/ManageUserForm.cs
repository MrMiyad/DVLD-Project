using DVLD.People;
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
    public partial class ManageUserForm : Form
    {
        private static DataTable _dtAllUsers;

        public ManageUserForm()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }



        private void ManageUserForm_Load(object sender, EventArgs e)
        {
            _dtAllUsers = clsUser.GetAllUsers();
            dgvUsers.DataSource = _dtAllUsers;
            combFilterUsers.SelectedIndex = 0;

            if (dgvUsers.Rows.Count > 0)
            {
                dgvUsers.Columns[0].HeaderText = "User ID";
                dgvUsers.Columns[0].Width = 80;

                dgvUsers.Columns[1].HeaderText = "Person ID";
                dgvUsers.Columns[1].Width = 80;

                dgvUsers.Columns[2].HeaderText = "Full Name";
                dgvUsers.Columns[2].Width = 300;

                dgvUsers.Columns[3].HeaderText = "User Name";
                dgvUsers.Columns[3].Width = 90;

                dgvUsers.Columns[4].HeaderText = "Is Active";
                dgvUsers.Columns[4].Width = 80;

            }

            labCountUsers.Text = dgvUsers.Rows.Count.ToString();

        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null || dgvUsers.Rows.Count < 0)
                return;

            UserInfoForm frm = new UserInfoForm((int)dgvUsers.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            ManageUserForm_Load(null, null);

        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null || dgvUsers.Rows.Count < 0)
                return;

            ChangePasswordForm frm = new ChangePasswordForm((int)dgvUsers.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            ManageUserForm_Load(null, null);

        }

        private void callToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null || dgvUsers.Rows.Count < 0)
                return;

            MessageBox.Show("The feature is not implement yet", "Not ready", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        }

        private void phoneCallToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null || dgvUsers.Rows.Count < 0)
                return;

            MessageBox.Show("The feature is not implement yet", "Not ready", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null || dgvUsers.Rows.Count < 0)
                return;


            if (MessageBox.Show($"Are you sure you want to delete theis User? [{(int)dgvUsers.CurrentRow.Cells[0].Value}]", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {

                if (clsPerson.DeletePerson((int)dgvUsers.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("User Deleted Succesfully", "Successful", MessageBoxButtons.OK);
                }
                else
                {
                    MessageBox.Show("User was not Deleted because it has data linked to it.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void combFilterUsers_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (combFilterUsers.Text == "Is Active")
            {
                txtFilter.Visible = false;
                combFilterIsActive.Visible = true;
                combFilterIsActive.Focus();
                combFilterIsActive.SelectedIndex = 0;
            }
            else
            {
                txtFilter.Visible = combFilterUsers.Text != "None" ? true : false;
                combFilterIsActive.Visible = false;
                txtFilter.Text = "";
                txtFilter.Focus();
                
            }


        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {

            string stringColumn = "";
            switch (combFilterUsers.Text.Trim())
            {
                case "User ID":
                    stringColumn = "UserID";
                    break;
                case "Person ID":
                    stringColumn = "PersonID";
                    break;
                case "Full Name":
                    stringColumn = "FullName";
                    break;
                case "User Name":
                    stringColumn = "UserName";
                    break;
                case "Is Active":
                    stringColumn = "IsActive";
                    break;
                default:
                    stringColumn = "None";
                    break;

            }
            if (txtFilter.Text.Trim() == "" || txtFilter.Text == "None")
            {
                _dtAllUsers.DefaultView.RowFilter = "";
                labCountUsers.Text = dgvUsers.Rows.Count.ToString();
                return;
            }

            if (stringColumn == "PersonID" || stringColumn == "UserID")
            {
                _dtAllUsers.DefaultView.RowFilter = string.Format("[{0}] = {1}", stringColumn, txtFilter.Text.Trim());
            }
            else
                _dtAllUsers.DefaultView.RowFilter = string.Format("[{0}] like '{1}%'", stringColumn, txtFilter.Text.Trim());
            labCountUsers.Text = dgvUsers.Rows.Count.ToString();

        }

        private void combFilterIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            string stringCulomn = "IsActive";
            string stringValue = "";

            switch (combFilterIsActive.Text)
            {
                case "All":
                    break;
                case "Yes":
                    stringValue = "1";
                    break;
                case "No":
                    stringValue = "0";
                    break;
            }

            if (stringValue == "All")
                _dtAllUsers.DefaultView.RowFilter = "";
            else
                _dtAllUsers.DefaultView.RowFilter = string.Format("[{0}]={1}", stringCulomn, stringValue);

            labCountUsers.Text = dgvUsers.Rows.Count.ToString();


        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(combFilterUsers.Text == "User ID" || combFilterUsers.Text == "Person ID")
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
        }

        private void btnAddNewPerson_Click(object sender, EventArgs e)
        {
            AddEditUserForm frm = new AddEditUserForm();
            frm.ShowDialog();
            ManageUserForm_Load(null, null);

        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null || dgvUsers.Rows.Count < 0)
                return;

            AddEditUserForm form = new AddEditUserForm((int)dgvUsers.CurrentRow.Cells[0].Value);
            form.ShowDialog();
            ManageUserForm_Load(null, null);

        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void addNewPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddEditUserForm frm = new AddEditUserForm();
            frm.ShowDialog();
            ManageUserForm_Load(null, null);
        }
    }
}
