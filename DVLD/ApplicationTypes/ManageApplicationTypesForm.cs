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

namespace DVLD.ApplicationTypes
{
    public partial class ManageApplicationTypesForm : Form
    {
        
        private DataTable _dtvAllApplicationTypes;
        public ManageApplicationTypesForm()
        {
            InitializeComponent();
        }

        void _RefreashApplicationTypesList()
        {
            _dtvAllApplicationTypes = clsApplicationType.GetAllApplicationTypes();
            dgvApplicationTypes.DataSource = _dtvAllApplicationTypes;

            dgvApplicationTypes.Columns[0].HeaderText = "ID";
            dgvApplicationTypes.Columns[0].Width = 50;
            dgvApplicationTypes.Columns[1].HeaderText = "Title";
            dgvApplicationTypes.Columns[1].Width = 300;
            dgvApplicationTypes.Columns[2].HeaderText = "Fees";
            dgvApplicationTypes.Columns[2].Width = 100;
        }
        private void ManageApplicationTypesForm_Load(object sender, EventArgs e)
        {
            _RefreashApplicationTypesList();
            labCountApplicationTypes.Text = clsApplicationType.GetCountApplicationTypes().ToString();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void updateFeesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EditApplicationType frm = new EditApplicationType((int)dgvApplicationTypes.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            ManageApplicationTypesForm_Load(null, null);  
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }
    }
}
