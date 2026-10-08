using DVLD_DataAccess;
using DVLDDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace DVLDBusinessLayer
{
    public  class clsLicenseClass
    {

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode _Mode = enMode.AddNew;


        public int  ID { get; set; }
        public string Name { get; set; }

        public string Description { get; set; }

        public byte MinimumAllowedAge { get; set; }

        public byte DefaultValidityLength { get; set; }
        public float Fees { get; set; }

            
        private clsLicenseClass(int ID, string Name, string Description, byte MinimumAllowedAge,byte DefaultValidityLength, float Fees)
        {
            this.ID = ID;
            this.Name = Name;
            this.Description = Description;
            this.MinimumAllowedAge = MinimumAllowedAge;
            this.DefaultValidityLength = DefaultValidityLength;
            this.Fees = Fees;
            _Mode = enMode.Update;
        }
        public clsLicenseClass()
        {
            this.ID = ID;
            this.Name = "";
            this.Description = "";
            this.MinimumAllowedAge = 18;
            this.DefaultValidityLength = 10;
            this.Fees = 0;
            _Mode = enMode.AddNew;
        }

        public static clsLicenseClass Find(int ID)
        {
            string Name = "";
            string Description = "";
            byte MinimumAllowedAge = 18;
            byte DefaultValidityLength = 10;
            float Fees = 0;
            if (clsLicenseClassData.GetLiceenseClassInfoByID(ID, ref Name, ref Description, ref MinimumAllowedAge,
                                                    ref DefaultValidityLength, ref Fees))
            {
                return new clsLicenseClass( ID, Name, Description,MinimumAllowedAge,
                                            DefaultValidityLength,  Fees);
            }
            else
            {
                return null;
            }

        }

        public static clsLicenseClass Find(string ClassName)
        {
            int LicenseClassID = -1; string ClassDescription = "";
            byte MinimumAllowedAge = 18; byte DefaultValidityLength = 10; float ClassFees = 0;

            if (clsLicenseClassData.GetLicenseClassInfoByClassName(ClassName, ref LicenseClassID, ref ClassDescription,
                    ref MinimumAllowedAge, ref DefaultValidityLength, ref ClassFees))

                return new clsLicenseClass(LicenseClassID, ClassName , ClassDescription,
                    MinimumAllowedAge, DefaultValidityLength, ClassFees);
            else
                return null;

        }
        private bool _AddNewTestType()
        {

            this.ID = (clsLicenseClassData.AddNewLicenseClass(this.Name, this.Description, this.MinimumAllowedAge,
                                            this.DefaultValidityLength, this.Fees));

            return (this.Name != "");
        }


        private bool _UpdateTestTypeInfo()
        {
            return clsLicenseClassData.UpdateLicenseClass((int)this.ID, this.Name, this.Description, this.MinimumAllowedAge,
                                                     this.DefaultValidityLength, this.Fees);
        }
        public bool Save()
        {


            switch (_Mode)
            {
                case enMode.AddNew:
                    if (_AddNewTestType())
                    {

                        _Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateTestTypeInfo();

            }

            return false;
        }


        public static DataTable GetAllLicenseClasses()
        {
            return clsLicenseClassData.GetAllLicenseLicenseClasses();
        }

        public bool ReleaseDentainLicense(int ReleaseByUserID,int ReleaseApplicationID)
        {
            return clsDetainedLicenseData.ReleaseDetainedLicense(this.ID, ReleaseByUserID, ReleaseApplicationID);
        }

    }
}
