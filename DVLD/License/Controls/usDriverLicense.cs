using DVLD_BusinessLayer;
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

namespace DVLD.License.Controls
{
    public partial class usDriverLicense : UserControl
    {
        int _DriverID = -1;
        clsDriver _Driver;
        DataTable _dtInternationalLicenseInfo;
        DataTable _dtLocalLicensesInfo;
        public usDriverLicense()
        {
            InitializeComponent();
        }

        private void _LoadLocalLicenseInfo()
        {
            _dtLocalLicensesInfo = clsDriver.GetLicenses(_Driver.DriverID);
            dgvLocalLicenses.DataSource = _dtLocalLicensesInfo;
            lblRecords.Text = dgvLocalLicenses.Rows.Count.ToString();
            
            if (dgvLocalLicenses.Rows.Count > 0)
            {
                dgvLocalLicenses.Columns[0].HeaderText = "License ID";
                dgvLocalLicenses.Columns[0].Width = 100;
                dgvLocalLicenses.Columns[1].HeaderText = "App.ID";
                dgvLocalLicenses.Columns[1].Width = 100;
                dgvLocalLicenses.Columns[2].HeaderText = "Class Name";
                dgvLocalLicenses.Columns[2].Width = 180;
                dgvLocalLicenses.Columns[3].HeaderText = "Issue Date";
                dgvLocalLicenses.Columns[3].Width = 150;
                dgvLocalLicenses.Columns[4].HeaderText = "Expiration Date";
                dgvLocalLicenses.Columns[4].Width = 150;
                dgvLocalLicenses.Columns[5].HeaderText = "Is Active";
                dgvLocalLicenses.Columns[5].Width = 100;
            }

        }
        private void _LoadInterNationalInfo()
        {
            _dtInternationalLicenseInfo = clsInternationalLicense.GetDriverInternationalLicense(_Driver.DriverID);
            dgvInternationalLicenses.DataSource = _dtInternationalLicenseInfo;
            lblRecords.Text = dgvInternationalLicenses.Rows.Count.ToString();

            if (dgvInternationalLicenses.Rows.Count > 0)
            {
                dgvInternationalLicenses.Columns[0].HeaderText = "License ID";
                dgvInternationalLicenses.Columns[0].Width = 100;
                dgvInternationalLicenses.Columns[1].HeaderText = "App.ID";
                dgvInternationalLicenses.Columns[1].Width = 100;
                dgvInternationalLicenses.Columns[2].HeaderText = "Class Name";
                dgvInternationalLicenses.Columns[2].Width = 180;
                dgvInternationalLicenses.Columns[3].HeaderText = "Issue Date";
                dgvInternationalLicenses.Columns[3].Width = 150;
                dgvInternationalLicenses.Columns[4].HeaderText = "Expiration Date";
                dgvInternationalLicenses.Columns[4].Width = 150;
                dgvInternationalLicenses.Columns[5].HeaderText = "Is Active";
                dgvInternationalLicenses.Columns[5].Width = 100;
            }
        }
        public void LoadInfo(int DriverID)
        {
             _DriverID = DriverID;
             _Driver = clsDriver.FindByDriverID(DriverID);
            
            if(_Driver == null)
            {
                MessageBox.Show("Driver information not found for the given PersonID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            
            _LoadLocalLicenseInfo();
            _LoadInterNationalInfo();
        }

        public void LoadInfoByPersonID(int PersonID)
        {
            _Driver = clsDriver.FindByPersonID(PersonID);

            if (_Driver == null)
            {
                MessageBox.Show("Driver information not found for the given PersonID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _DriverID = _Driver.DriverID;

            _LoadLocalLicenseInfo();
             _LoadInterNationalInfo();
        }

        public void Clear()
        {
            _dtLocalLicensesInfo.Clear();
            _dtInternationalLicenseInfo.Clear();
        }

        private void cmsLocalLicenseHistory_Opening(object sender, CancelEventArgs e)
        {
            int LicenseId = (int)dgvLocalLicenses.CurrentRow.Cells[0].Value;
            ShowDrivingLicenseInfo frm = new ShowDrivingLicenseInfo(LicenseId);
            frm.Show();
        }

        private void showLicenseInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {

            ShowDrivingLicenseInfo frm = new ShowDrivingLicenseInfo((int)dgvLocalLicenses.CurrentRow.Cells[0].Value);
            frm.Show(); 
        }
    }
}
