using DVLD.Global_Classes;
using DVLD.Properties;
using DVLD_BusinessLayer;
using DVLDBusinessLayer;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Tests.Controls
{
    public partial class usScheduledTest : UserControl
    {
        
        private int _TestAppointmentID = -1;
        public int TestAppointmentID
        {
            get { return _TestAppointmentID; }
        }
        clsTestAppointment _TestAppointment;
        private clsTestType.enTestType _TestTypeID;
        public clsTestType.enTestType TestTypeID
        {
            get
            {
                return _TestTypeID;
            }
            set
            {
                _TestTypeID = value;

                switch (_TestTypeID)
                {

                    case clsTestType.enTestType.VisionTest:
                        {
                            gbTestType.Text = "Vision Test";
                            pbTest.Image = Resources.Vision_512;
                            break;
                        }

                    case clsTestType.enTestType.WrittenTest:
                        {
                            gbTestType.Text = "Written Test";
                            pbTest.Image = Resources.Written_Test_32_Sechdule;
                            break;
                        }
                    case clsTestType.enTestType.StreetTest:
                        {
                            gbTestType.Text = "Street Test";
                            pbTest.Image = Resources.Written_Test_32_Sechdule;
                            break;


                        }
                }
            }
        }


        int _LocalDrivingLicenseApplicationID = -1;
        clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;

        int _TestID = -1;
        public int TestID
        {
            get { return _TestID; }
        }

        public usScheduledTest()
        {
            InitializeComponent();
        }

        public void LoadInfo(int TestAppointmentID)
        {
            _TestAppointmentID = TestAppointmentID;

            _TestAppointment = clsTestAppointment.Find(TestAppointmentID);

            if (_TestAppointment == null)
            {
                MessageBox.Show("Error: No  Appointment ID = " + _TestAppointmentID.ToString(),"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _TestAppointmentID = -1;
                return;
            }

            _TestID = _TestAppointment.TestID;
            _LocalDrivingLicenseApplicationID = _TestAppointment.LocalDrivingLicenseApplicationID;
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicesneApplicationID(_LocalDrivingLicenseApplicationID);

            if (_LocalDrivingLicenseApplication == null)
            {
                MessageBox.Show("Error: No Local Driving License Application with ID = " + _LocalDrivingLicenseApplicationID.ToString(),
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            labLocalDrivingLicenseAppID.Text = _LocalDrivingLicenseApplicationID.ToString();
            labDrivingClass.Text = _LocalDrivingLicenseApplication.LicenseClass.Name;
            lbName.Text = _LocalDrivingLicenseApplication.PersonFullName;
            lbTrail.Text = _LocalDrivingLicenseApplication.TotalTrailPerTest(_TestTypeID).ToString();

            lbDate.Text = clsFormat.DateTimeToString(_TestAppointment.AppointmentDate);
            lbFees.Text = _TestAppointment.PaidFees.ToString();
            lbTestID.Text = (_TestAppointment.TestID == -1) ? "Not Taken Yet" : _TestAppointment.TestID.ToString();

        }

    }
}
