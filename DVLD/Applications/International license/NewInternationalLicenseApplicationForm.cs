using DVLD.Global_Classes;
using DVLD.License;
using DVLD.License.International_License;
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

namespace DVLD.Applications.International_license
{
    public partial class NewInternationalLicenseApplicationForm : Form
    {
        private int _InternationalLicenseID = -1;
        public NewInternationalLicenseApplicationForm()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void usDrivingLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            int SelectedLicenseID = obj;
            lblApplicationID.Text = SelectedLicenseID.ToString();
            llShowLicenseInfo.Enabled = (SelectedLicenseID != -1);

            if (SelectedLicenseID == -1)
            {
                MessageBox.Show("Please select a valid license to continue.", "Invalid License", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (usDrivingLicenseInfoWithFilter1._SelectedLicenseInfo.LicenseClass != 3)
            {
                MessageBox.Show("Selected License should be Class 3, select another one.", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int ActiceInternationalLiceneID =
                clsInternationalLicense.GetActiveInternationalLicenseIDByDriverID(usDrivingLicenseInfoWithFilter1._SelectedLicenseInfo.DriverID);
            if (ActiceInternationalLiceneID != -1)
            {
                MessageBox.Show("Person already have an active international license with ID = " + ActiceInternationalLiceneID.ToString(), "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnInternationalLicense.Enabled = true;
                llShowLicenseInfo.Enabled = true;

                _InternationalLicenseID = ActiceInternationalLiceneID;
                return;
                }
            btnInternationalLicense.Enabled = true;
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ShowInternationalLicenseIInfoForm frm = new ShowInternationalLicenseIInfoForm(_InternationalLicenseID);
            frm.Show();
        }

        private void NewInternationalLicenseApplicationForm_Load(object sender, EventArgs e)
        {
            lblApplicationDate.Text = clsFormat.DateTimeToString(DateTime.Now);
            lblIssueDate.Text = lblApplicationDate.Text;
            lblExpirationDate.Text = clsFormat.DateTimeToString(DateTime.Now.AddYears(1));
            lblApplicationFees.Text = clsApplicationType.Find((int)clsApplication.enApplicationType.NewInternationalLicense).Fees.ToString();
            
            lblCreatedByUser.Text = clsGlobal.CurrentUser.UserName;

        }

        private void btnInternationalLicense_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to issue the license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            clsInternationalLicense NewInternationalLicense = new clsInternationalLicense();
            NewInternationalLicense.Status = clsApplication.enStatus.Completed;

            NewInternationalLicense.PersonID = usDrivingLicenseInfoWithFilter1._SelectedLicenseInfo.DriverInfo.PersonID;

            NewInternationalLicense.LastStatusDate = DateTime.Now;
            NewInternationalLicense.ApplicationDate = DateTime.Now;
            NewInternationalLicense.PaidFees = clsApplicationType.Find((int)clsApplication.enApplicationType.NewInternationalLicense).Fees;
            NewInternationalLicense.CreatedByUserID = clsGlobal.CurrentUser.UserID;
            NewInternationalLicense.DriverID = usDrivingLicenseInfoWithFilter1._SelectedLicenseInfo.DriverID;
            NewInternationalLicense.IssuedUsingLocalLicenseID = usDrivingLicenseInfoWithFilter1._SelectedLicenseInfo.LicenseID;
            NewInternationalLicense.IssueDate = DateTime.Now;
            NewInternationalLicense.Status = clsApplication.enStatus.Completed;
            NewInternationalLicense.ExpirationDate = DateTime.Now.AddYears(1);
            NewInternationalLicense.CreatedByUserID = clsGlobal.CurrentUser.UserID;
            if (!NewInternationalLicense.Save())
            {
                MessageBox.Show("Failed to Issue International License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblApplicationID.Text = NewInternationalLicense.ApplicationID.ToString();
            _InternationalLicenseID = NewInternationalLicense.InternationalLicenseID;
            lblInternationalLicenseID.Text = _InternationalLicenseID.ToString();
            MessageBox.Show("International License Issued Successfully with ID=" + NewInternationalLicense.InternationalLicenseID.ToString(), "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);
            lblLocalLicenseID.Text = NewInternationalLicense.IssuedUsingLocalLicenseID.ToString();
            btnInternationalLicense.Enabled = false;
            usDrivingLicenseInfoWithFilter1.FilterEnabled = false;
            llShowLicenseInfo.Enabled = true;
            llShowLicenseHistory.Enabled = true;
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            int PersonID = usDrivingLicenseInfoWithFilter1._SelectedLicenseInfo.DriverInfo.PersonID;
            ShowPersonLicensesHistoryForm frm = new ShowPersonLicensesHistoryForm(PersonID);
            frm.Show();
        }
    }
}
