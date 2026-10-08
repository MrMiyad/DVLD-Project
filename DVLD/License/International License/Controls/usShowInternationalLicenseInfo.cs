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

namespace DVLD.License.International_License.Controls
{
    public partial class usShowInternationalLicenseInfo : UserControl
    {
        private int _InternationalLicenseID = -1;
        clsInternationalLicense internaionalLicense;
        public usShowInternationalLicenseInfo()
        {
            InitializeComponent();
        }



        public void LoadInfo(int internationalLicenseID)
        {
            _InternationalLicenseID = internationalLicenseID;

            internaionalLicense = clsInternationalLicense.Find(_InternationalLicenseID);

            if (internaionalLicense == null)
            {
                MessageBox.Show("Could not find International License ID = " + _InternationalLicenseID.ToString(),
"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _InternationalLicenseID = -1;
                return;
            }

            lblFullName.Text = internaionalLicense.DriverInfo.PersonInfo.FullName;
            lblNationalNo.Text = internaionalLicense.DriverInfo.PersonInfo.NationalNo;
            lblGender.Text = internaionalLicense.DriverInfo.PersonInfo.Gendor == 0 ? "Male" :"Female";
            lblInternationalLicenseID.Text = internaionalLicense.InternationalLicenseID.ToString();
            lblLocalLicenseID.Text = internaionalLicense.IssuedUsingLocalLicenseID.ToString();
            lblIssueDate.Text = clsFormat.DateTimeToString(internaionalLicense.IssueDate);

            lblApplicationID.Text = internaionalLicense.ApplicationID.ToString();
            lblIsActive.Text = internaionalLicense.IsActive ? "Yes" : "No";
            lblDateOfBirth.Text = clsFormat.DateTimeToString(internaionalLicense.DriverInfo.PersonInfo.DateOfBirth);
            lblExpirationDate.Text = clsFormat.DateTimeToString(internaionalLicense.ExpirationDate);
            lblDriverID.Text = internaionalLicense.DriverID.ToString();

        }
    }
}
