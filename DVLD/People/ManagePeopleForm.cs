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

        private void ManagePeopleForm_Load(object sender, EventArgs e)
        {
            dfvPeople.DataSource = clsPerson.GetAllPeople();
            labCountPeople.Text = clsPerson.GetCountPeople().ToString();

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
            PersonDetailsForm frm = new PersonDetailsForm((int)dfvPeople.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }
    }
}
