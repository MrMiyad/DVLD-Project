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

namespace DVLD.Applications.New_Local_Licenss.Controls
{
    public partial class usLocalDrivingLicenseApplicationInfo : UserControl
    {
        int _LocalDrivingLicenseApplicationID = -1;

        int _LicenseID;
        clsLocalDrivingLicenseApplication LocalDrivingLicenseApplication;

        public int LocalDrivingLicenseApplicationID
        {
            get { return _LocalDrivingLicenseApplicationID; }
        }
        public usLocalDrivingLicenseApplicationInfo()
        {
            InitializeComponent();
        }

        void _FileLocalDrivingLicenseApplicationInfo()
        {
            _LicenseID = LocalDrivingLicenseApplication.GetActiveLicenseID();

            llShowLicneseInfo.Enabled = (_LicenseID != -1);

            labDrivingLicenseApplicationID.Text = LocalDrivingLicenseApplication.LocalDrivingLicesneApplicationID.ToString();
            labLicenseName.Text = clsLicenseClass.Find(LocalDrivingLicenseApplication.LicenseClassID).Name ;
            labPassedTest.Text =LocalDrivingLicenseApplication.GetPassedTestCount().ToString() + "/3";
            usApplicationBasicInfo1.LoadApplicationInfo(LocalDrivingLicenseApplication.ApplicationID);
        
        }

        public void LoadApplicationInfoByLocalDrivingLicenseAppID(int LocalDrivingLicenseApplicaitonID)
        {
            ResetLocalDrivingLicenseApplicationInfo();
            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicaitonID;
            LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicesneApplicationID(_LocalDrivingLicenseApplicationID);

            if (LocalDrivingLicenseApplication == null) 
            {
                MessageBox.Show("Error: Local Driving License Application ID is not found","Error",MessageBoxButtons.OK,MessageBoxIcon.Error) ;
                return;
            }
            
            _FileLocalDrivingLicenseApplicationInfo();

        }

        public void LoadApplicationInfoByApplicatonID(int ApplicationID)
        {
            ResetLocalDrivingLicenseApplicationInfo();
            LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByApplicationID(ApplicationID);

            if (LocalDrivingLicenseApplication == null)
            {
                MessageBox.Show("Error: Local Driving License Application ID is not found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FileLocalDrivingLicenseApplicationInfo();

        }

        void ResetLocalDrivingLicenseApplicationInfo()
        {
            _LocalDrivingLicenseApplicationID = -1;
            labDrivingLicenseApplicationID.Text = "???";
            labLicenseName.Text = "???";
            labPassedTest.Text = "???";

        }

        private void usLocalDrivingLicenseApplicationInfo_Load(object sender, EventArgs e)
        {

        }
    }
}
