using DVLDBusinessLayer;
using DVLDDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BusinessLayer
{
    public  class clsInternationalLicense : clsApplication
    {
        public enum enMode { AddNew = 0 , Update = 1}
        public enMode  Mode = enMode.AddNew;

        public int InternationalLicenseID { get; set; }
        public int DriverID { get; set; }
        public clsDriver DriverInfo { get; set; }
        public int IssuedUsingLocalLicenseID { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool IsActive { get; set; }


        public clsInternationalLicense()
        {
            this.ApplicationTypeID = (int)clsApplication.enApplicationType.NewInternationalLicense;
            this. InternationalLicenseID = -1;
            this.DriverID = -1;
            this.IssuedUsingLocalLicenseID = -1;
            this.IssueDate = DateTime.Now;
            this.ExpirationDate = DateTime.Now;
            this.IsActive = true;

            Mode = enMode.AddNew;
        }

        private clsInternationalLicense(int ApplicationID,int ApplicationPersonID,DateTime ApplicationDate,
            enStatus ApplicationState , DateTime LastStatusDate, float PaidFee, int CreatedByUserID,
            int InternationalLicenseID, int DriverID, int IssuedUsingLocalLicenseID,
            DateTime IssueDate, DateTime ExpirationDate, bool IsActive)
        {

            base.ApplicationID = ApplicationID;
            base.PersonID = ApplicationPersonID;
            base.ApplicationDate = ApplicationDate;
            base.Status = ApplicationState;
            base.LastStatusDate = LastStatusDate;
            base.PaidFees = PaidFee;
            base.CreatedByUser = CreatedByUser;
            base.ApplicationTypeID = (int)clsApplication.enApplicationType.NewInternationalLicense;



            this.InternationalLicenseID = InternationalLicenseID;
            this.ApplicationID = ApplicationID;
            this.DriverID = DriverID;
            this.IssuedUsingLocalLicenseID = IssuedUsingLocalLicenseID;
            this.IssueDate = IssueDate;
            this.ExpirationDate = ExpirationDate;
            this.IsActive = IsActive;
            this.CreatedByUserID = CreatedByUserID;
            DriverInfo = clsDriver.FindByDriverID(DriverID);
            Mode = enMode.Update;
        }

        private bool _AddNewInternationalLicense()
        {
            this.InternationalLicenseID = clsInternationalLicenseData.AddNewInternationalLicense(this.ApplicationID, this.DriverID, this.IssuedUsingLocalLicenseID,
                this.IssueDate, this.ExpirationDate, this.IsActive, this.CreatedByUserID);
            return (this.InternationalLicenseID != -1);
        }

        private bool _UpdateInternationalLicense()
        {
            return clsInternationalLicenseData.UpdateInternationalLicense(this.InternationalLicenseID,this.ApplicationID,this.DriverID,
                this.IssuedUsingLocalLicenseID,this.IssueDate,this.ExpirationDate,this.IsActive,this.CreatedByUserID);
        }

        public static clsInternationalLicense Find(int InternationalLicenseID)
        {
            int ApplicationID = -1;
            int IssuedUsingLocalLicenseID = -1;
            int DriverID = -1;
            DateTime IssueDate = DateTime.Now, ExpirationDate = DateTime.Now ;
            bool IsActive = true;
            int CreatedByUserID = -1;
            if (clsInternationalLicenseData.GetInternationalLicenseInfoByID(InternationalLicenseID, ref ApplicationID,
                ref DriverID, ref IssuedUsingLocalLicenseID, ref IssueDate, ref ExpirationDate, ref IsActive, ref CreatedByUserID))
            {
                clsApplication application = clsApplication.FindBaseApplication(ApplicationID);

                return new clsInternationalLicense( ApplicationID, application.PersonID, application.ApplicationDate,
             (enStatus)application.Status, application.LastStatusDate, application.PaidFees,  CreatedByUserID,
             InternationalLicenseID,  DriverID,  IssuedUsingLocalLicenseID,
             IssueDate,  ExpirationDate,  IsActive);
            }
            return null;
        }
        public bool Save()
        {
            base._Mode = (clsApplication.enMode)Mode;
            if (!base.Save())
                return false; 

            switch (Mode)
            {   
                case enMode.AddNew:
                    if (_AddNewInternationalLicense())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;
                    
                    
                case enMode.Update:
                    return _UpdateInternationalLicense();
                    
            }

            return true;
        }

        public static DataTable GetAllInternationalLicense()
        {
            return clsInternationalLicenseData.GetAllInternationalLicenses();
        }
        public static DataTable GetDriverInternationalLicense(int DriverID)
        {
            return clsInternationalLicenseData.GetDriverInternationlLicense(DriverID);
        }

        public static int GetActiveInternationalLicenseIDByDriverID(int DriverID)
        {
            return clsInternationalLicenseData.GetActiveInternationalLicenseIDByDriverID(DriverID);
        }

    }
}
