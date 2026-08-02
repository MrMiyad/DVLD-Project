using DVLD.ApplicationTypes;
using DVLD.People;
using DVLD.Tests;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.Versioning;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void sadfasdfsdfToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        private Form frm = null;

        private void menuPeople_Click(object sender, EventArgs e)
        {
            if (frm == null || frm.IsDisposed)
                frm = new ManagePeopleForm();
            
            frm.MdiParent = this;
            frm.Show();
        }

        private void asdfsadfsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void menuApplications_Click(object sender, EventArgs e)
        {

        }

        private void asdfasdfToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void manageApplicationsTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            ManageApplicationTypesForm frm = new ManageApplicationTypesForm();
            frm.ShowDialog();
        }

        private void manageTestTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManageTestTypesForm frm = new ManageTestTypesForm();
            frm.ShowDialog();
        }

        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
