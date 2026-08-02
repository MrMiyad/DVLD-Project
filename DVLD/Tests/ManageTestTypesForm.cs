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

namespace DVLD.Tests
{
    
    public partial class ManageTestTypesForm : Form
    {
        private DataTable _dtAllTestTypes;
        public ManageTestTypesForm()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ManageTestTypesForm_Load(object sender, EventArgs e)
        {
            _dtAllTestTypes = clsTestType.GetAllTestTypes();

            dgvTestTypes.DataSource = _dtAllTestTypes;

            labCountTestTypes.Text =dgvTestTypes.Rows.Count.ToString();

            if (dgvTestTypes.Rows.Count > 0)
            {
                dgvTestTypes.Columns[0].HeaderText = "ID";
                dgvTestTypes.Columns[0].Width = 50;

                dgvTestTypes.Columns[1].HeaderText = "Title";
                dgvTestTypes.Columns[1].Width = 150;

                dgvTestTypes.Columns[2].HeaderText = "Description";
                dgvTestTypes.Columns[2].Width = 300;

                dgvTestTypes.Columns[3].HeaderText = "Fees";
                dgvTestTypes.Columns[3].Width = 110;
            }
        }

        private void updateFeesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UpdateTestTypeForm updateTestTypeForm = new UpdateTestTypeForm((clsTestType.enTestType) dgvTestTypes.CurrentRow.Cells[0].Value);
            updateTestTypeForm.ShowDialog();

            ManageTestTypesForm_Load(null, null);

        }
    }
}
