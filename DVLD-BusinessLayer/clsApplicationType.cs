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
    public class clsApplicationType
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode _Mode;

        public int ID { get; set; }
        public string Title { get; set; }
        public float Fees { get; set; }


        public clsApplicationType()
        {
            this.ID = -1;
            this.Title = "";
            this.Fees = -1;
            _Mode = enMode.AddNew;
        }

        private clsApplicationType(int ID, string Title, float Fees)
        {
            this.ID = ID;
            this.Title = Title;
            this.Fees = Fees;
            _Mode = enMode.Update;
        }

        public static clsApplicationType Find(int ID)
        {
            string Title = "";
            float Fees = -1;

            if (clsApplicationTypeData.GetApplicationInfoByID(ID, ref Title,ref Fees))
            {
                return new clsApplicationType(ID, Title,Fees);
            }
            else
            {
                return null;
            }

        }


        private bool _AddNewApplicationType()
        {

            this.ID = clsApplicationTypeData.AddNewApplicationType(this.ID, this.Title,
                this.Fees);

            return (this.ID != -1);
        }


        private bool _UpdateApplicationTypeInfo()
        {
            return clsApplicationTypeData.UpdateApplicationType(this.ID, this.Title,
                this.Fees);
        }
        public bool Save()
        {


            switch (_Mode)
            {
                case enMode.AddNew:
                    if (_AddNewApplicationType())
                    {

                        _Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateApplicationTypeInfo();

            }




            return false;
        }


        public static DataTable GetAllApplicationTypes()
        {
            return clsApplicationTypeData.GetAllApplicationTypes();
        }

        public static int GetCountApplicationTypes()
        {
            return clsApplicationTypeData.GetCountAllApplicationTypes();
        }
    }
}
