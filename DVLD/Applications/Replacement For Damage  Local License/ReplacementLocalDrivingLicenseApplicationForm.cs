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
namespace DVLD.Applications.Replacement___Damage__Local_License
{
    public partial class ReplacementLocalDrivingLicenseApplicationForm : Form
    {
        int _NewLicenseID = -1;
        public ReplacementLocalDrivingLicenseApplicationForm()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ShowDrivingLicenseInfo frm = new ShowDrivingLicenseInfo(_NewLicenseID);
            frm.Show();
        }

        private clsLicense.enIssueReason GetIssueReason()
        {
            if (rdDamagedLicense.Checked)
            {
                return clsLicense.enIssueReason.DamagedReplacement;
            }
            else
            {
                return clsLicense.enIssueReason.LostReplacement;
            }
        }
        private void usDrivingLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            int SelectedLicenseID = obj;
            lblOldLicenseID.Text = SelectedLicenseID.ToString();

            llShowLicenseInfo.Enabled = (SelectedLicenseID != -1);
            btnRepacedLicense.Enabled = (SelectedLicenseID != -1);
            if(SelectedLicenseID == -1)
            {
                return;
            }

            if (!usDrivingLicenseInfoWithFilter1._SelectedLicenseInfo.IsLicenseExpired())
            {
                MessageBox.Show("Selected License is not yet expiared, it will expire on: " + clsFormat.DateTimeToString(usDrivingLicenseInfoWithFilter1._SelectedLicenseInfo.ExpirationDate)
, "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRepacedLicense.Enabled = false;
                return;
            }

            if (!usDrivingLicenseInfoWithFilter1._SelectedLicenseInfo.IsActive)
            {
                MessageBox.Show("Selected License is not Not Active, choose an active license."
, "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRepacedLicense.Enabled = false;
                return;
            }

            btnRepacedLicense.Enabled = true;

        }

        private void ReplacementLocalDrivingLicenseApplicationForm_Load(object sender, EventArgs e)
        {
            usDrivingLicenseInfoWithFilter1.txtLicenseIDFocus();

            lblApplicationDate.Text = clsFormat.DateTimeToString(DateTime.Now);
            lblCreatedByUser.Text = clsGlobal.CurrentUser.UserName.ToString();
            rdDamagedLicense.Checked = true;
        }

        private void btnRepacedLicense_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Renew the license?", "Confirm",
    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
            clsLicense NewLicense = usDrivingLicenseInfoWithFilter1._SelectedLicenseInfo.ReplacementLicense( GetIssueReason(), clsGlobal.CurrentUser.UserID);
        
            if(NewLicense == null)
            {
                MessageBox.Show("Faild to Replace the License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            _NewLicenseID = NewLicense.LicenseID;

            lblApplicationID.Text = NewLicense.ApplicationID.ToString();
            
            lblReplacedApplicationID.Text = _NewLicenseID.ToString();
            MessageBox.Show("License Replaced Successfully with ID=" + _NewLicenseID.ToString(), "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnRepacedLicense.Enabled = false;
            gbReplacementFor.Enabled = false;
            usDrivingLicenseInfoWithFilter1.FilterEnabled = false;
            llShowLicenseInfo.Enabled = true;
        }

        private int GetApplicationTypeID()
        {
            if (rdDamagedLicense.Checked)
            {
                return (int)clsApplication.enApplicationType.ReplaceDamagedDrivingLicense;
            }
            else
            {
                return (int)clsApplication.enApplicationType.ReplaceLostDrivingLicense;
            }
        }

        private void rdDamagedLicense_CheckedChanged(object sender, EventArgs e)
        {
            lblTitle.Text = "Replacement for Damaged License";
            this.Text = lblTitle.Text;
            lblApplicationFees.Text = clsApplicationType.Find(GetApplicationTypeID()).Fees.ToString();
        }

        private void rdLostLicense_CheckedChanged(object sender, EventArgs e)
        {
            lblTitle.Text = "Replacement for Lost License";
            this.Text = lblTitle.Text;
            lblApplicationFees.Text = clsApplicationType.Find(GetApplicationTypeID()).Fees.ToString();
        }
    }
}
