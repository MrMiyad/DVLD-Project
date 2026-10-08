using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.License
{
    public partial class ShowDrivingLicenseInfo : Form
    {
        int _LicenseID = -1;
        public ShowDrivingLicenseInfo(int LicenseID)
        {
            _LicenseID = LicenseID;
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ShowDrivingLicenseInfo_Load(object sender, EventArgs e)
        {
            usDriverLicenseInfo1.LoadInfo(_LicenseID);
        }
    }
}
