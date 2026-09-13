using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Applications.New_Local_Licenss
{
    public partial class LocalDrivingLicenseApplicationInfoForm : Form
    {
        int _LocalDrivingLicenseApplicationID = -1;

        public LocalDrivingLicenseApplicationInfoForm(int LocalDrivingLicenseApplicationID)
        {
            InitializeComponent();
            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void LocalDrivingLicenseApplicationInfoForm_Load(object sender, EventArgs e)
        {
            usLocalDrivingLicenseApplicationInfo1.LoadApplicationInfoByLocalDrivingLicenseAppID(_LocalDrivingLicenseApplicationID);
        }
    }
}
