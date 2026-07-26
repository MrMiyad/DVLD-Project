using DVLD.People;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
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
        private ManagePeopleForm frm = new ManagePeopleForm();

        private void menuPeople_Click(object sender, EventArgs e)
        {
           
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
    }
}
