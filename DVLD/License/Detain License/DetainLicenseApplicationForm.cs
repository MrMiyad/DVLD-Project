using DVLD.Global_Classes;
using DVLD_BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.License.Detain_License
{
    public partial class DetainLicenseApplicationForm : Form
    {
        int _SelectedLicenseID = -1;
        int _DetainID = -1;
        public DetainLicenseApplicationForm()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            int LicenseID = usDrivingLicenseInfoWithFilter1._SelectedLicenseInfo.LicenseID ;
            ShowDrivingLicenseInfo frm = new ShowDrivingLicenseInfo(LicenseID);
            frm.Show();
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            int PersonID = usDrivingLicenseInfoWithFilter1._SelectedLicenseInfo.DriverInfo.PersonID;
            ShowPersonLicensesHistoryForm frm = new ShowPersonLicensesHistoryForm(PersonID);
            frm.Show();
        }

        private void txtFineFees_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }


        private void btnInternationalLicense_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure to want to detain this license","Confirm",MessageBoxButtons.YesNo,MessageBoxIcon.Information)==DialogResult.No)
            {
                return;
            }
             _DetainID = usDrivingLicenseInfoWithFilter1._SelectedLicenseInfo.Detain(Convert.ToSingle(txtFineFees.Text),clsGlobal.CurrentUser.UserID);

            if (_DetainID == -1)
            {
                MessageBox.Show("Failed to detain license.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("License detained successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            
            btnDetain.Enabled = false;
            lblDetainID.Text = _DetainID.ToString();
            usDrivingLicenseInfoWithFilter1.FilterEnabled = false;
        }

        private void DetainLicenseApplicationForm_Load(object sender, EventArgs e)
        {
            lblDetainDate.Text = clsFormat.DateTimeToString(DateTime.Now);
            lblCreatedByUser.Text = clsGlobal.CurrentUser.UserName;
        }

        private void usDrivingLicenseInfoWithFilter1_OnLicenseSelected_1(int obj)
        {
            _SelectedLicenseID = obj;
            lblLicenseID.Text = _SelectedLicenseID.ToString();
            llShowLicenseInfo.Enabled = (_SelectedLicenseID != -1);
            llShowLicenseHistory.Enabled = (_SelectedLicenseID != -1);

            if (_SelectedLicenseID == -1)
            {
                MessageBox.Show("Please select a valid license to continue.", "Invalid License", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnDetain.Enabled = false;
                return;
            }

            if (usDrivingLicenseInfoWithFilter1._SelectedLicenseInfo.IsDetained)
            {
                MessageBox.Show("Selected License Already detained, choose another one.", "Invalid License", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnDetain.Enabled = false;
                return;
            }
            txtFineFees.Focus();
            btnDetain.Enabled = true;
        }
    }
}
