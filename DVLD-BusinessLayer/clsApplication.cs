using DVLDDataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLDBusinessLayer
{
    public class clsApplication
    {
        public enum enMode { AddNew = 0, Update = 1};
        public enMode _Mode;
        public enum enStatus { New = 1, Cancelled = 2, Completed= 3};

        public enum enApplicationType
        {
            NewDrivingLicense = 1, RenewDrivingLicense = 2, ReplaceLostDrivingLicense = 3,
            ReplaceDamagedDrivingLicense = 4, ReleaseDetainedDrivingLicsense = 5, NewInternationalLicense = 6, RetakeTest = 7
        };
        public int ApplicationID { get; set; }

        public int PersonID { get; set; }
        public clsPerson PersonInfo { get; set; }

        public DateTime ApplicationDate { get; set; }

        public int ApplicationTypeID { get; set; }

        public clsApplicationType ApplicationType { get; set; }

        public enStatus Status {  get; set; }

        public string StatusText
        {
            get
            {
                switch (Status)
                {
                    case enStatus.New:
                        return "New";
                        
                    case enStatus.Cancelled:
                        return "Canceled";
                        
                    case enStatus.Completed:
                        return "Completed";
                        
                    default:
                        return "UnKnown";
                }
            }
        }

        public DateTime LastStatusDate { get; set; }

        public float PaidFees { get; set; }

        public int CreatedByUserID { get; set; }
        public clsUser CreatedByUser { get; set; }

        public clsApplication()
        {
            this.ApplicationID = -1;
            this.PersonID = -1;
            this.ApplicationTypeID = -1;
            this.ApplicationDate = DateTime.Now;
            this.Status = enStatus.New;
            this.PaidFees = 0;
            this.CreatedByUserID = -1;
            this.LastStatusDate = DateTime.Now;

            _Mode = enMode.AddNew;
        }

        private clsApplication(int ApplicationID, int PersonID, DateTime ApplicationDate,
            int ApplicationTypeID, enStatus Status, DateTime LastStatusDate,
            float PaidFees, int CreatedByUserID)
        {
            this.ApplicationID = ApplicationID;
            this.PersonID = PersonID;
            this.ApplicationDate = ApplicationDate;
            this.ApplicationType = ApplicationType;
            this.Status = Status;
            this.LastStatusDate = LastStatusDate;
            this.PaidFees = PaidFees;
            this.CreatedByUserID = CreatedByUserID;
            this.PersonInfo = clsPerson.Find(PersonID);
            this.ApplicationType = clsApplicationType.Find(ApplicationTypeID);
            this.CreatedByUser = clsUser.FindByUserID(CreatedByUserID);
            _Mode = enMode.Update;
        }


        private bool _AddNewApplication()
        {
            this.ApplicationID = clsApplicationData.AddNewApplication(this.PersonID, this.ApplicationDate, this.ApplicationTypeID,
                (short)this.Status, this.LastStatusDate, this.PaidFees, this.CreatedByUserID);
            return (this.ApplicationID != -1);
        }

        private bool _UpdateApplication()
        {
            return clsApplicationData.UpdateApplication(this.ApplicationID, this.PersonID, this.ApplicationDate, this.ApplicationTypeID,
                (short)this.Status, this.LastStatusDate, this.PaidFees, this.CreatedByUserID);
        }

        public static clsApplication FindBaseApplication(int ApplicationID)
        {
            int PersonID = -1;
            int ApplicationTypeID = -1;
            DateTime ApplicationDate = DateTime.Now;
            DateTime LastStatusDate = DateTime.Now;
            short Status = -1;
            float PaidFees = -1;
            int CreatedByUserID = -1;
            if (clsApplicationData.GetApplicationInfoByID(ApplicationID, ref PersonID, ref ApplicationDate, ref ApplicationTypeID,
                ref Status, ref LastStatusDate, ref PaidFees, ref CreatedByUserID))
                return new clsApplication(ApplicationID, PersonID, ApplicationDate, ApplicationTypeID,
                    (enStatus)Status, LastStatusDate, PaidFees, CreatedByUserID);
            else
                return null;
                    
        }
        
        public bool Cancel()
        {
            return clsApplicationData.UpdateStatus(ApplicationID,2);
        }

        public bool SetCompleted()
        {
            return clsApplicationData.UpdateStatus(ApplicationID, 3);
        }

        public bool Save()
        {

            switch (_Mode)

            {
                case enMode.AddNew:
                    if (_AddNewApplication())
                    {
                        return true;
                    }
                    else
                        return false;
                case enMode.Update:
                    if (_UpdateApplication())
                    {
                        return true;
                    }
                    else
                        return false;
            }
            return false;
        }

        public bool Delete() {
            return clsApplicationData.DeleteApplication(this.ApplicationID);        
        }

        public static bool IsApplicationExist(int ApplicationID)
        {
            return clsApplicationData.IsApplicationExist(ApplicationID);
        }

        public static bool DoesPersonHaveActiveApplication(int PersonID,int ApplicationTypeID)
        {
            return clsApplicationData.DoesPersonHaveActiveApplication(PersonID, ApplicationTypeID);
        }
        public bool DoesPersonHaveActiveApplication(int ApplicationTypeID)
        {
            return clsApplicationData.DoesPersonHaveActiveApplication(PersonID, ApplicationTypeID);
        }

        public static int GetActiveApplicationID(int PersonID, clsApplication.enApplicationType ApplicationTypeID)
        {
            return clsApplicationData.GetActiveApplicationID(PersonID, (int)ApplicationTypeID);
        }

        public static int GetActiveApplicationIDForLicenseClass(int PersonID, clsApplication.enApplicationType ApplicationTypeID, int LicenseClassID)
        {
            return clsApplicationData.GetActiveApplicationIDForLicenseClass(PersonID, (int)ApplicationTypeID, LicenseClassID);
        }

        public int GetActiveApplicationID(clsApplication.enApplicationType ApplicationTypeID)
        {
            return GetActiveApplicationID(this.PersonID, ApplicationTypeID);
        }
    }
}
