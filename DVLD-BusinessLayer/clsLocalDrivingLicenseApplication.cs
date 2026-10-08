using DVLD_BusinessLayer;
using DVLDDataAccess;
using DVLDDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLDBusinessLayer
{
    public class clsLocalDrivingLicenseApplication : clsApplication
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode;
            
        public int LocalDrivingLicesneApplicationID { get; set; }
        public int LicenseClassID { get; set; }
        public clsLicenseClass LicenseClass { get; set; }

        public string PersonFullName
        {
            get {

                return clsPerson.Find(this.PersonID).FullName;
                
            }
        }

        public clsLocalDrivingLicenseApplication()
        {
            this.LocalDrivingLicesneApplicationID = -1;
            this.LicenseClassID = -1;

            Mode = enMode.AddNew;
        }
        private clsLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID, int ApplicationID, int ApplicantPersonID,
            DateTime ApplicationDate, int ApplicationTypeID,
             enStatus ApplicationStatus, DateTime LastStatusDate,
             float PaidFees, int CreatedByUserID, int LicenseClassID)

        {
            this.LocalDrivingLicesneApplicationID = LocalDrivingLicenseApplicationID; ;
            this.ApplicationID = ApplicationID;
            this.PersonID = ApplicantPersonID;
            this.ApplicationDate = ApplicationDate;
            this.ApplicationTypeID = (int)ApplicationTypeID;
            this.Status = ApplicationStatus;
            this.LastStatusDate = LastStatusDate;
            this.PaidFees = PaidFees;
            this.CreatedByUserID = CreatedByUserID;
            this.LicenseClassID = LicenseClassID;
            this.LicenseClass = clsLicenseClass.Find(LicenseClassID);
            Mode = enMode.Update;
        }


        public static clsLocalDrivingLicenseApplication FindByLocalDrivingLicesneApplicationID(int LocalDrivingLicesneApplicationID)
        {
            int ApplicationID = -1;
            int LicenseClassID = -1;

            bool isFound = clsLocalDrivingLicensesApplicationData.GetLocalDrivingLicenseApplicationsByID(LocalDrivingLicesneApplicationID, ref ApplicationID, ref LicenseClassID);

            if (isFound)
            {

                clsApplication Application = clsApplication.FindBaseApplication(ApplicationID);

                return new clsLocalDrivingLicenseApplication(
                    LocalDrivingLicesneApplicationID, Application.ApplicationID,
                    Application.PersonID,
                                     Application.ApplicationDate, Application.ApplicationTypeID,
                                    (enStatus)Application.Status, Application.LastStatusDate,
                                     Application.PaidFees, Application.CreatedByUserID, LicenseClassID);

            }
            else
                return null;
            

        }

        public static clsLocalDrivingLicenseApplication FindByApplicationID(int ApplicationID)
        {
            int LocalDrivingLicenseApplicationID = -1;
            int LicenseClassID = -1;

            bool isFound = clsLocalDrivingLicensesApplicationData.GetLocalDrivingLicenseApplicationsByID(ApplicationID, ref LocalDrivingLicenseApplicationID , ref LicenseClassID);

            if (isFound)
            {

                clsApplication Application = clsApplication.FindBaseApplication(ApplicationID);

                return new clsLocalDrivingLicenseApplication(
                    LocalDrivingLicenseApplicationID, Application.ApplicationID,
                    Application.PersonID,
                                     Application.ApplicationDate, Application.ApplicationTypeID,
                                    (enStatus)Application.Status, Application.LastStatusDate,
                                     Application.PaidFees, Application.CreatedByUserID, LicenseClassID);

            }
            else
                return null;


        }

        private bool _AddNewLocalDrivingLicenseApplication()
        {

            this.LocalDrivingLicesneApplicationID = clsLocalDrivingLicensesApplicationData.AddNewLocalDrivingLicenseApplication(this. ApplicationID,this.LicenseClassID);

            return (this.LocalDrivingLicesneApplicationID != -1);
        }

        private bool _UpdateLocalDrivingLicenseApplication()
        {
            return clsLocalDrivingLicensesApplicationData.UpdateLocalDrivingLicenseApplication(this.LocalDrivingLicesneApplicationID, this.ApplicationID, this.LicenseClassID);
        }
        public bool Save()
        {

            base._Mode = (clsApplication.enMode)Mode;

            if (!base.Save())
                return false;

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewLocalDrivingLicenseApplication())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateLocalDrivingLicenseApplication();

            }

            return false;
        }

       
        public bool Delete()
        {
            bool IsLocalDrivigngLicesneApplicationDeleted = false;
            bool IsBaseApplicationDeleted = false;

            IsLocalDrivigngLicesneApplicationDeleted = clsLocalDrivingLicensesApplicationData.DeleteLocalDrivingLicenseApplication(this.LocalDrivingLicesneApplicationID);

            if (!IsLocalDrivigngLicesneApplicationDeleted)
                return false;

            IsBaseApplicationDeleted = base.Delete();
            return IsBaseApplicationDeleted;

        }

        public static DataTable GetAllLocalDrivingLicenseApplications()
        {
            return clsLocalDrivingLicensesApplicationData.GetAllLocalDrivingLicenseApplications();
        }
        public static bool IsLicenseClassTakingInPerson(int LicenseClass, int PersonID)
        {
            return true;
        }
        public byte GetPassedTestCount()
        {
            return clsTest.GetPassedTestCount(this.LocalDrivingLicesneApplicationID);
        }

        public bool DoesPassTestType(clsTestType.enTestType TestTypeID)
        {
            return clsLocalDrivingLicensesApplicationData.DoesPassTestType(LocalDrivingLicesneApplicationID,(int)TestTypeID);
        }

        public byte TotalTrailPerTest(clsTestType.enTestType TestTypeID)
        {
            return clsLocalDrivingLicensesApplicationData.TotalTrialsPerTest(this.LocalDrivingLicesneApplicationID, (int)TestTypeID);
        }

        public bool DoesAttendTestType(clsTestType.enTestType TestTypeID)

        {
            return clsLocalDrivingLicensesApplicationData.DoesAttendTestType(this.LocalDrivingLicesneApplicationID, (int)TestTypeID);
        }

        public clsTest GetLastTestPerTestType(clsTestType.enTestType TestTypeID)
        {
            return clsTest.FindLastTestPerPersonAndLicenseClass(this.PersonID, this.LicenseClassID, TestTypeID);
        }

        public bool IsThereAnActiveScheduledTest(clsTestType.enTestType TestTypeID)
        {
            return clsLocalDrivingLicensesApplicationData.IsThereAnActiveScheduledTest(this.LocalDrivingLicesneApplicationID, (int)TestTypeID);
        }
        public static bool IsThereAnActiveScheduleTest(int LocalDrivingLicenseApplicationID, clsTestType.enTestType TestTypeID)
        {
            return clsLocalDrivingLicensesApplicationData.IsThereAnActiveScheduledTest(LocalDrivingLicenseApplicationID, (int)TestTypeID);
        }

        public bool IsLicenseIssued()
        {
            return (GetActiveLicenseID() != -1);
        }

        public int GetActiveLicenseID()
        {
            return clsLicense.GetActiveLicenseIDByPersonID(this.PersonID, this.LicenseClassID);
        }

        public bool PassedAllTest()
        {
            return clsTest.PassedAllTests(this.LocalDrivingLicesneApplicationID);
        }

        public int IssuLicenseForFirstTime(string Notes, int CreatedByUserID)
        {
            int DriverID = -1;

            clsDriver Driver = clsDriver.FindByPersonID(this.PersonID);

            if (Driver == null)
            {
                Driver = new clsDriver();
                Driver.PersonID = this.PersonID;
                Driver.CreatedByUserID = this.CreatedByUserID;

                if (Driver.Save())
                {
                    DriverID = Driver.DriverID;

                }
                else
                {
                    return -1;
                }
            }
            else
            {
                DriverID = Driver.DriverID;
            }

            clsLicense NewLicense = new clsLicense();
            NewLicense.ApplicationID= this.ApplicationID;
            NewLicense.LicenseClass = this.LicenseClassID;
            NewLicense.IssueDate = DateTime.Now;
            NewLicense.ExpirationDate = DateTime.Now.AddYears(this.LicenseClass.DefaultValidityLength);
            NewLicense.Notes= Notes;
            NewLicense.DriverID = DriverID;
            NewLicense.PaidFees = this.LicenseClass.Fees ;
            NewLicense.IsActive = true;
            NewLicense.IssueReason = clsLicense.enIssueReason.FirstTime;
            NewLicense.CreatedByUserID = CreatedByUserID;

            if (NewLicense.Save())
            {
                this.SetCompleted();
                return NewLicense.LicenseID;
                
            }
            else
                return -1;
        }
    }
}
