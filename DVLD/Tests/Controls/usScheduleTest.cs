using DVLD.Global_Classes;
using DVLD.Properties;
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
using System.Web.Configuration;
using System.Windows.Forms;

namespace DVLD.Tests.Controls
{
    public partial class usScheduleTest : UserControl
    {
        enum enMode { AddNew = 0, Update = 1 }
        enMode _Mode = enMode.AddNew;

        enum enCreationMode { ScheduleNewTest = 0, ReTakeScheduleTest = 1 }
        enCreationMode _CreationMode = enCreationMode.ScheduleNewTest;

        private clsTestType.enTestType _TestTypeID = clsTestType.enTestType.VisionTest;
        int _LocalDrivingLicenseApplicationID = -1;
        clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;
        int _TestAppointmentID = -1;
        clsTestAppointment _TestAppointment;

        public clsTestType.enTestType TestTypeID
        {
            get { return _TestTypeID; }
            set
            {
                _TestTypeID = value;

                switch (_TestTypeID)
                {
                    case clsTestType.enTestType.VisionTest:
                        gbTestType.Text = "Vision Test";
                        pbTest.Image = Resources.Vision_512;

                        break;
                    case clsTestType.enTestType.WrittenTest:
                        gbTestType.Text = "Written Test";
                        pbTest.Image = Resources.Written_Test_32_Sechdule;

                        break;
                    case clsTestType.enTestType.StreetTest:
                        gbTestType.Text = "Street Test";
                        pbTest.Image = Resources.Street_Test_32;

                        break;
                    default:
                        break;
                }
            }
        }

        public usScheduleTest()
        {
            InitializeComponent();
        }

        public void LoadInfo(int LocalDrivingLicenseApplicationID, int TestAppointmentID = -1)
        {
            if (TestAppointmentID == -1)
                _Mode = enMode.AddNew;
            else
                _Mode = enMode.Update;

            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            _TestAppointmentID = TestAppointmentID;
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicesneApplicationID(_LocalDrivingLicenseApplicationID);

            if (_LocalDrivingLicenseApplication == null)
            {
                MessageBox.Show("Local Driving License Application not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnSave.Enabled = false;
                return;
            }

            if (_LocalDrivingLicenseApplication.DoesAttendTestType(_TestTypeID))
                _CreationMode = enCreationMode.ReTakeScheduleTest;
            else
                _CreationMode = enCreationMode.ScheduleNewTest;

            if (_CreationMode == enCreationMode.ReTakeScheduleTest)
            {
                labRetakAppFees.Text = clsApplicationType.Find((int)clsApplication.enApplicationType.RetakeTest).Fees.ToString();
                labTitle.Text = "Schedule Retake Test";
                gbRetakeTestInfo.Enabled = true;
                labRetakeTestAppID.Text = "0";
            }
            else
            {
                gbRetakeTestInfo.Enabled = false;
                labTitle.Text = "Schedule Test";
                labRetakeTestAppID.Text = "N/A";
                labRetakeAppFees.Text = "0";
            }
            labLocalDrivingLicenseAppID.Text = _LocalDrivingLicenseApplicationID.ToString();
            labDrivingClass.Text = _LocalDrivingLicenseApplication.LicenseClass.Name;
            lbName.Text = _LocalDrivingLicenseApplication.PersonFullName;

            lbTrail.Text = _LocalDrivingLicenseApplication.TotalTrailPerTest(_TestTypeID).ToString();

            if (_Mode == enMode.AddNew)
            {
                lbFees.Text = clsTestType.Find(_TestTypeID).Fees.ToString();
                dtpDate.MinDate = DateTime.Now;
                labRetakeTestAppID.Text = "N/A";

                _TestAppointment = new clsTestAppointment();
            }
            else
            {
                if (!_LoadTestAppointmentInfo())
                    return;
            }

            labRetakeAppFees.Text = Convert.ToSingle(lbFees.Text) + Convert.ToSingle(labRetakeAppFees.Text).ToString();

            if (!_HandleActiveTestAppointmentConstraint())
                return;

            if (!_HandleAppointmentLockedConstraint())
                return;

            if (!_HandlePreviousTestConstraint())
                return;


        }

        bool _HandleActiveTestAppointmentConstraint()
        {
            if (_Mode == enMode.AddNew && clsLocalDrivingLicenseApplication.IsThereAnActiveScheduleTest(_LocalDrivingLicenseApplicationID, _TestTypeID))
            {
                MessageBox.Show("Error: This application has an active appointment for this test type. Please cancel the active appointment before scheduling a new one.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnSave.Enabled = false;
                dtpDate.Enabled = false;
                return false;
            }
            return true;
        }

        bool _HandleAppointmentLockedConstraint()
        {
            if (_TestAppointment.IsLocked)
            {
                labMessageUser.Text = "Person already sat for the test, Appointment locked!";
                labMessageUser.Visible = true;
                btnSave.Enabled = false;
                dtpDate.Enabled = false;
                return false;
            }
            else
                labMessageUser.Visible = false;
                
            
            return true;
        }

        bool _HandlePreviousTestConstraint()
        {
            switch (_TestTypeID)      
            {
                case clsTestType.enTestType.VisionTest:
                    labMessageUser.Enabled = false ;
                    return true;
                   
                case clsTestType.enTestType.WrittenTest:
                    if (!_LocalDrivingLicenseApplication.DoesPassTestType(clsTestType.enTestType.WrittenTest))
                    {
                        labMessageUser.Text = "Person has not passed the Written Test, cannot schedule Street Test!";
                        labMessageUser.Enabled = true;
                        btnSave.Enabled = false;
                        dtpDate.Enabled = false;
                        return false;
                    }
                    else
                    {
                        labMessageUser.Visible = false;
                        btnSave.Enabled = true;
                        dtpDate.Enabled = true;
                    }
                    
                    break;


                case clsTestType.enTestType.StreetTest:
                    if (!_LocalDrivingLicenseApplication.DoesPassTestType(clsTestType.enTestType.StreetTest))
                    {
                        labMessageUser.Text = "Person has not passed the Street Test, cannot schedule Street Test!";
                        labMessageUser.Enabled = true;
                        btnSave.Enabled = false;
                        dtpDate.Enabled = false;
                        return false;
                    }
                    else
                    {
                        labMessageUser.Visible = false;
                        btnSave.Enabled = true;
                        dtpDate.Enabled = true;
                    }
                    break;

            }




            return true;
        }
        bool _LoadTestAppointmentInfo()
        {
            _TestAppointment = clsTestAppointment.Find(_TestAppointmentID);

            if (_TestAppointment == null)
            {
                MessageBox.Show("Error: No Appointment with ID = " + _TestAppointmentID.ToString(),
   "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnSave.Enabled = false;
                return false;
            }
            lbFees.Text = _TestAppointment.PaidFees.ToString();

            if (DateTime.Compare(DateTime.Now, _TestAppointment.AppointmentDate) < 0)
            {
                dtpDate.MinDate = DateTime.Now;
            }
            else
            {
                dtpDate.MinDate = _TestAppointment.AppointmentDate;
            }

            if (_TestAppointment.RetakeTestApplicationID == -1)
            {
                labRetakAppFees.Text = "0";
                labRetakeTestAppID.Text = "N/A";
            }
            else
            {
                labRetakAppFees.Text = _TestAppointment.RetakeTestAppInfo.PaidFees.ToString();
                gbRetakeTestInfo.Enabled = true;
                labTitle.Text = "Schedul Retake Test";
                labRetakeTestAppID.Text = _TestAppointment.RetakeTestApplicationID.ToString();
            }

            return true;
        }

        bool _HandelRetakeApplication()
        {
            if(_Mode == enMode.AddNew &&_CreationMode ==enCreationMode.ReTakeScheduleTest)
            {
                clsApplication Application = new clsApplication();

                Application.PersonID = _LocalDrivingLicenseApplication.PersonID;
                Application.ApplicationDate = DateTime.Now;
                Application.ApplicationTypeID = (int)clsApplication.enApplicationType.RetakeTest;
                Application.Status = clsApplication.enStatus.Completed;
                Application.LastStatusDate = DateTime.Now;
                Application.PaidFees = clsApplicationType.Find((int)clsApplication.enApplicationType.RetakeTest).Fees;
                Application.CreatedByUserID = clsGlobal.CurrentUser.UserID;

                if (!Application.Save())
                {
                    _TestAppointment.RetakeTestApplicationID = -1;
                    MessageBox.Show("Faild to create application","Faild" ,MessageBoxButtons.OK ,MessageBoxIcon.Error);
                    return false;
                }
                _TestAppointment.RetakeTestApplicationID = Application.ApplicationID;
            }
            return true;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_HandelRetakeApplication())
                return;

            _TestAppointment.TestTypeID = _TestTypeID;
            _TestAppointment.LocalDrivingLicenseApplicationID = _LocalDrivingLicenseApplicationID;
            _TestAppointment.AppointmentDate = dtpDate.Value;
            _TestAppointment.PaidFees = Convert.ToSingle( lbFees.Text);
            _TestAppointment.CreatedByUserID = clsGlobal.CurrentUser.UserID;

            if (_TestAppointment.Save())
            {
                _Mode = enMode.Update;
                MessageBox.Show("Data saved successfully","Saved",MessageBoxButtons.OK,MessageBoxIcon.Information); 
                
            }
            else
            {
                MessageBox.Show("Error: Data is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void usScheduleTest_Load(object sender, EventArgs e)
        {

        }


    }
}