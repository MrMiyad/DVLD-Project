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

namespace DVLD.People
{
    public partial class ManagePeopleForm : Form
    {
        private static DataTable _dtAllPeople = clsPerson.GetAllPeople();

        private static DataTable _dtPeople = _dtAllPeople.DefaultView.ToTable(false, "PersonID", "NationalNo",
            "FirstName", "SecondName", "ThirdName", "LastName", "Gendor", "DateOfBirth", "CountryName", "Phone",
            "Email");

        public ManagePeopleForm()
        {
            InitializeComponent();
        }


        private void _RefreashPeopleList()
        {
            dgvPeople.DataSource = clsPerson.GetAllPeople();

        }
        
        private void ManagePeopleForm_Load(object sender, EventArgs e)
        {
            dgvPeople.DataSource = _dtPeople;
            comboFilter.SelectedIndex = 0;
            labCountPeople.Text = clsPerson.GetCountPeople().ToString();

            if (dgvPeople.Rows.Count > 0)
            {
                dgvPeople.Columns[0].HeaderText = "Person ID";
                dgvPeople.Columns[0].Width = 80;

                dgvPeople.Columns[1].HeaderText = "National No";
                dgvPeople.Columns[1].Width = 100;

                dgvPeople.Columns[2].HeaderText = "First Name";
                dgvPeople.Columns[2].Width = 100;

                dgvPeople.Columns[3].HeaderText = "Second Name";
                dgvPeople.Columns[3].Width = 100;
                
                dgvPeople.Columns[4].HeaderText = "Third Name";
                dgvPeople.Columns[4].Width = 100;

                dgvPeople.Columns[5].HeaderText = "Last Name";
                dgvPeople.Columns[5].Width = 100;
                
                dgvPeople.Columns[6].HeaderText = "Gender";
                dgvPeople.Columns[6].Width = 80;

                dgvPeople.Columns[7].HeaderText = "Date Of Birth";
                dgvPeople.Columns[7].Width = 110;
                
                dgvPeople.Columns[8].HeaderText = "Nationality";
                dgvPeople.Columns[8].Width = 100;

                dgvPeople.Columns[9].HeaderText = "Phone";
                dgvPeople.Columns[9].Width = 100;

                dgvPeople.Columns[10].HeaderText = "Email";
                dgvPeople.Columns[10].Width = 120;

            }

        }

        private void btnAddNewPerson_Click(object sender, EventArgs e)
        {
            AddEditPersonInfoForm frm = new AddEditPersonInfoForm();
            frm.ShowDialog();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PersonDetailsForm frm = new PersonDetailsForm((int)dgvPeople.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _RefreashPeopleList();
        }

        private void addNewPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddEditPersonInfoForm frm = new AddEditPersonInfoForm();
            frm.ShowDialog();
            _RefreashPeopleList();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddEditPersonInfoForm frm = new AddEditPersonInfoForm((int)dgvPeople.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _RefreashPeopleList();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show($"Are you sure you want to delete theis person? [{(int)dgvPeople.CurrentRow.Cells[0].Value}]", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {

                if (clsPerson.DeletePerson((int)dgvPeople.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("Person Deleted Succesfully", "Successful", MessageBoxButtons.OK);
                }
                else
                {
                    MessageBox.Show("Person was not Deleted because it has data linked to it.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            _RefreashPeopleList();
        }

        private void sendEmailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("The feature is not implement yet", "Not ready", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void phoneCallToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("The feature is not implement yet", "Not ready", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        }



        private void txtFilter_TextChanged(object sender, KeyPressEventArgs e)
        {


        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            
            string FilterColumn = "";
            switch (comboFilter.Text.Trim())
            {
                case "Person ID":
                    FilterColumn = "PersonID";
                    break;
                case "National No":
                    FilterColumn = "NationalNo";
                    break;
                case "First Name":
                    FilterColumn = "FirstName";
                    break;
                case "Second Name":
                    FilterColumn = "SecondName";
                    break;
                case "Third Name":
                    FilterColumn = "ThirdName";
                    break;
                case "Last Name":
                    FilterColumn = "LastName";
                    break;
                case "Gender":
                    FilterColumn = "Gendor";
                    break;
                case "Date Of Birth":
                    FilterColumn = "DateOfBirth";
                    break;
                case "Phone":
                    FilterColumn = "Phone";
                    break;
                case "Email":
                    FilterColumn = "Email";
                    break;
                case "Nationality":
                    FilterColumn = "CountryName";
                    break;
                default:
                    FilterColumn = "None";
                    break;
            }

                    if (txtFilter.Text.Trim()== "" || FilterColumn == "None")
                    {
                        _dtPeople.DefaultView.RowFilter = "";
                        labCountPeople.Text = dgvPeople.Rows.Count.ToString();
                        return;
                    }

                    if (FilterColumn == "PersonID")
                        _dtPeople.DefaultView.RowFilter = string.Format("[{0}]={1}", FilterColumn, txtFilter.Text.Trim());
                    else
                        _dtPeople.DefaultView.RowFilter = string.Format("[{0}] like '{1}%'", FilterColumn, txtFilter.Text.Trim());
                    labCountPeople.Text = dgvPeople.Rows.Count.ToString();

            
        }

    

        private void comboFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilter.Visible = (comboFilter.Text.Trim() != "None");
            if (txtFilter.Visible)
            {
                txtFilter.Text = "";
                txtFilter.Focus();
            }

        }

        private void dgvPeople_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            PersonDetailsForm frm = new PersonDetailsForm((int)dgvPeople.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _RefreashPeopleList();

        }
    }
}
