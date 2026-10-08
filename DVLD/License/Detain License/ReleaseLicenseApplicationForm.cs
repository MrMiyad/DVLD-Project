using DVLD.Global_Classes;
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

namespace DVLD.License.Detain_License
{
    public partial class ReleaseLicenseApplicationForm : Form
    {
        public int SelectedLicenseID { get; set; }

        public ReleaseLicenseApplicationForm()
        {
            InitializeComponent();
        }

        public ReleaseLicenseApplicationForm(int LicenseID)
        {
            InitializeComponent();
            SelectedLicenseID = LicenseID;
            usDrivingLicenseInfoWithFilter1.LoadInfo(SelectedLicenseID);
            usDrivingLicenseInfoWithFilter1.FilterEnabled = false;

        }
        private void usDrivingLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            SelectedLicenseID = obj;

            lblLicenseID.Text = SelectedLicenseID.ToString();
            llShowLicenseHistory.Enabled = (SelectedLicenseID != -1);

            llShowLicenseInfo.Enabled = (SelectedLicenseID != -1);

            if (SelectedLicenseID == -1)
            {
                return;
            }

            if (!usDrivingLicenseInfoWithFilter1._SelectedLicenseInfo.IsDetained)
            {
                MessageBox.Show("Selected License is not detained, choose another one.", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblApplicationFees.Text = clsApplicationType.Find((int)clsApplication.enApplicationType.ReleaseDetainedDrivingLicsense).Fees.ToString();
            lblCreatedByUser.Text = clsGlobal.CurrentUser.UserName;

            lblDetainDate.Text =clsFormat.DateTimeToString( usDrivingLicenseInfoWithFilter1._SelectedLicenseInfo.DetainedInfo.DetainDate);
            lblDetainID.Text = usDrivingLicenseInfoWithFilter1._SelectedLicenseInfo.DetainedInfo.DetainID.ToString();
            lblCreatedByUser.Text = usDrivingLicenseInfoWithFilter1._SelectedLicenseInfo.DetainedInfo.CreatedByUserInfo.UserName;
            lblLicenseID.Text = usDrivingLicenseInfoWithFilter1._SelectedLicenseInfo.DetainedInfo.LicenseID.ToString();

            lblFineFees.Text = usDrivingLicenseInfoWithFilter1._SelectedLicenseInfo.DetainedInfo.FineFees.ToString();

            lblTotalFees.Text = (Convert.ToSingle(lblFineFees.Text) + Convert.ToSingle(lblApplicationFees.Text)).ToString();

            btnRelease.Enabled = true;
        }

        private void btnRelease_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to release this detained  license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
            int ApplicationID = -1;

            bool IsRelease = usDrivingLicenseInfoWithFilter1._SelectedLicenseInfo.ReleaseDetainedLicense(clsGlobal.CurrentUser.UserID,ref ApplicationID);

            lblApplicationID.Text = ApplicationID.ToString();

            if (!IsRelease)
            {
                MessageBox.Show("Faild to to release the Detain License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            MessageBox.Show("Detained License released Successfully ", "Detained License Released", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnRelease.Enabled = false;
            usDrivingLicenseInfoWithFilter1.FilterEnabled = false;
            llShowLicenseHistory.Enabled = true;
            llShowLicenseInfo.Enabled = true;

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            int LicenseID = usDrivingLicenseInfoWithFilter1._SelectedLicenseInfo.LicenseID;
            ShowDrivingLicenseInfo frm = new ShowDrivingLicenseInfo(LicenseID);
            frm.Show();
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            int PersonID = usDrivingLicenseInfoWithFilter1._SelectedLicenseInfo.DriverInfo.PersonID;
            ShowPersonLicensesHistoryForm frm = new ShowPersonLicensesHistoryForm(PersonID);
            frm.Show();
        }
    }
}
