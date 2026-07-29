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
        public ManagePeopleForm()
        {
            InitializeComponent();
        }


        private void _LoadAllPeople()
        {
            dgvPeople.DataSource = clsPerson.GetAllPeople();

        }
        private void _FillComboFilter() 
        {
            DataTable dt = clsPerson.GetAllPeople();
            foreach (DataColumn col in dt.Columns)
            {
                comboFilter.Items.Add(col.ColumnName);
            }

        }
        private void ManagePeopleForm_Load(object sender, EventArgs e)
        {
            _LoadAllPeople();
            _FillComboFilter();
            comboFilter.SelectedIndex = 0;
            labCountPeople.Text = clsPerson.GetCountPeople().ToString();

        }

        private void btnAddNewPerson_Click(object sender, EventArgs e)
        {
            AddEditPersonInfoForm frm = new AddEditPersonInfoForm(-1);
            frm.ShowDialog();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PersonDetailsForm frm = new PersonDetailsForm((int)dgvPeople.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _LoadAllPeople();
        }

        private void addNewPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddEditPersonInfoForm frm = new AddEditPersonInfoForm(-1);
            frm.ShowDialog();
            _LoadAllPeople();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddEditPersonInfoForm frm = new AddEditPersonInfoForm((int)dgvPeople.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _LoadAllPeople();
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
            _LoadAllPeople();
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
            DataTable dt = clsPerson.GetAllPeople();

            DataView dv = dt.DefaultView;

            if (comboFilter.SelectedItem.ToString() == "Person ID")
            {
                dv.RowFilter = $"[Person ID] = {txtFilter.Text}";
                    
            }
            else
            {
                dv.RowFilter = $"[{comboFilter.SelectedItem}] LIKE '%{txtFilter.Text}%'";
            }
            
            dgvPeople.DataSource = dv;
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (comboFilter.SelectedIndex == 1 || comboFilter.SelectedIndex == 10)
            {
                if (char.IsLetter(e.KeyChar))
                {
                    e.Handled = true;
                }
            }   
        }

        private void comboFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboFilter.SelectedIndex == 0)
            {
                txtFilter.Visible = false;
            }
            else
            {
                txtFilter.Visible = true;
            }
        }

        private void dgvPeople_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            PersonDetailsForm frm = new PersonDetailsForm((int)dgvPeople.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _LoadAllPeople();

        }
    }
}
