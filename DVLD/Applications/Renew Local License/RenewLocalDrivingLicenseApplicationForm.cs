using DVLD.Global_Classes;
using DVLD.License;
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

namespace DVLD.Applications.Renew_Local_License
{
    public partial class RenewLocalDrivingLicenseApplicationForm : Form
    {
        int _NewLicenseID = -1;
        public RenewLocalDrivingLicenseApplicationForm()
        {
            InitializeComponent();
        }

        private void RenewLocalDrivingLicenseApplicationForm_Load(object sender, EventArgs e)
        {
            usDrivingLicenseInfoWithFilter1.txtLicenseIDFocus();
            lblApplicationDate.Text =clsFormat.DateTimeToString( DateTime.Now);
            lblIssueDate.Text = lblApplicationDate.Text;


            lblApplicationFees.Text = clsApplicationType.Find(((int)clsApplication.enApplicationType.NewDrivingLicense)).Fees.ToString();
            lblCreatedByUser.Text = clsGlobal.CurrentUser.UserName;
        }

        private void usDrivingLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            int SelectedLicenseID = obj;
            lblOldLicenseID.Text = SelectedLicenseID.ToString();

            llShowLicenseHistory.Enabled = (SelectedLicenseID != -1);

            if (SelectedLicenseID == -1)
            {
                return;
            }

            int DefaultValidityLength = usDrivingLicenseInfoWithFilter1._SelectedLicenseInfo.LicenseClassIfo.DefaultValidityLength;
            lblExpirationDate.Text = clsFormat.DateTimeToString(DateTime.Now.AddYears(DefaultValidityLength));
            lblLicenseFees.Text = usDrivingLicenseInfoWithFilter1._SelectedLicenseInfo.LicenseClassIfo.Fees.ToString();

            lblTotalFees.Text = (Convert.ToSingle(lblLicenseFees.Text) + Convert.ToSingle (lblApplicationFees.Text).ToString());
            txtNotes.Text = usDrivingLicenseInfoWithFilter1._SelectedLicenseInfo.Notes;

            if (!usDrivingLicenseInfoWithFilter1._SelectedLicenseInfo.IsLicenseExpired())
            {
                MessageBox.Show("Selected License is not yet expiared, it will expire on: " + clsFormat.DateTimeToString(usDrivingLicenseInfoWithFilter1._SelectedLicenseInfo.ExpirationDate)
    , "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRenewLicense.Enabled = false;
                return;
            }

            if (!usDrivingLicenseInfoWithFilter1._SelectedLicenseInfo.IsActive)
            {
                MessageBox.Show("Selected License is not Not Active, choose an active license."
    , "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRenewLicense.Enabled = false;
                return;
            }
            btnRenewLicense.Enabled = true;
        
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ShowDrivingLicenseInfo frm = new ShowDrivingLicenseInfo(_NewLicenseID);
            frm.Show();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRenewLicense_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Renew the license?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            clsLicense NewLicense = usDrivingLicenseInfoWithFilter1._SelectedLicenseInfo.RenewLicense(txtNotes.Text.Trim(), clsGlobal.CurrentUser.UserID);

            if(NewLicense == null)
            {
                MessageBox.Show("Faild to Renew the License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            lblApplicationID.Text = NewLicense.ApplicationID.ToString();

            _NewLicenseID = NewLicense.LicenseID;

            lblRenewedLicenseID.Text = _NewLicenseID.ToString();
            MessageBox.Show("Licensed Renewed Successfully with ID=" + _NewLicenseID.ToString(), "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnRenewLicense.Enabled = false;
            usDrivingLicenseInfoWithFilter1.FilterEnabled = false;
            llShowLicenseInfo.Enabled = true;
        }
    }
}
