using DVLD.Global_Classes;
using DVLD.Properties;
using DVLD_BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.License.Controls
{
    public partial class usDriverLicenseInfo : UserControl
    {
        private int _LicenseID;
        clsLicense _License;

        public int LicenseID
        {
            get { return _LicenseID; }
        }

        public clsLicense SelectedLicense
        {
            get { return _License; }
        }
        public usDriverLicenseInfo()
        {
            InitializeComponent();
        }

        void _LoadPersonImage()
        {
            if (_License.DriverInfo.PersonInfo.Gendor == 0)
                pbPersonImage.Image = Resources.Male_512;
            else
                pbPersonImage.Image = Resources.Female_512;

            string ImagePath = _License.DriverInfo.PersonInfo.ImagePath;

            if (ImagePath != "")
                if (File.Exists(ImagePath))
                    pbPersonImage.Load(ImagePath);
                else
                    MessageBox.Show("Could not find this image = " + ImagePath,"Error",
                        MessageBoxButtons.OK,MessageBoxIcon.Error);
        }

        public void LoadInfo(int LicenseID)
        {
            _LicenseID = LicenseID;
            _License = clsLicense.Find(_LicenseID);

            if (_License==null)
            {
                MessageBox.Show("Could not find License ID = " + _LicenseID.ToString(),
    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _LicenseID = -1;
                return;
            }

            lbClass.Text = _License.LicenseClassIfo.Name;
            lbName.Text = _License.DriverInfo.PersonInfo.FullName;
            lbLicenseID.Text = _License.LicenseID.ToString();
            lbGender.Text = _License.DriverInfo.PersonInfo.Gendor == 0 ? "Male" : "Female";
            lbIssueDate.Text = clsFormat.DateTimeToString(_License.IssueDate);
            lbNotes.Text = _License.Notes == "" ? "No Notes" : _License.Notes;
            lbIssueReason.Text = _License.IssueReasonText;
            lbNationalNo.Text = _License.DriverInfo.PersonInfo.NationalNo;

            lbIsActive.Text = _License.IsActive ? "Yes" : "No";
            lbIsDetained.Text = _License.IsDetained ? "Yes" : "No";
            lbDateOfBirth.Text = clsFormat.DateTimeToString(_License.DriverInfo.PersonInfo.DateOfBirth);
            lbDriverID.Text = _License.DriverID.ToString();
            lbExpiration.Text = clsFormat.DateTimeToString(_License.ExpirationDate);
            _LoadPersonImage();
        }
       
    }
}
