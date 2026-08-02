using DVLDDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLDBusinessLayer
{
    public class clsTestType
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode _Mode = enMode.AddNew;

        public enum enTestType { VisionTest = 1, WrittenTest = 2, StreetTest = 3};

        public clsTestType.enTestType ID { get; set; }
        public string Title { get; set; }

        public string Description { get; set; }
        public float Fees { get; set; }


        private clsTestType(clsTestType.enTestType ID, string Title, string Description, float Fees)
        {
            this.ID = ID;
            this.Title = Title;
            this.Fees = Fees;
            this.Description = Description;
            _Mode = enMode.Update;
        }
        public clsTestType()
        {
            this.ID = clsTestType.enTestType.VisionTest;
            this.Title = "";
            this.Fees = -1;
            this.Description = "";
            _Mode = enMode.AddNew;
        }

        public static clsTestType Find(clsTestType.enTestType ID)
        {
            string Title = "";
            float Fees = -1;
            string Description = "";
            if (clsTestTypeData.GetTestInfoByID((int)ID, ref Title,ref Description ,ref Fees))
            {
                return new clsTestType(ID, Title, Description, Fees);
            }
            else
            {
                return null;
            }

        }


        private bool _AddNewTestType()
        {

            this.ID =(clsTestType.enTestType) clsTestTypeData.AddNewTestType(this.Title,this.Description,
                this.Fees);

            return (this.Title != "");
        }


        private bool _UpdateTestTypeInfo()
        {
            return clsTestTypeData.UpdateTestType((int)this.ID, this.Title,this.Description,
                this.Fees);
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


        public static DataTable GetAllTestTypes()
        {
            return clsTestTypeData.GetAllTestTypes();
        }

        public static int GetCountTestTypes()
        {
            return clsTestTypeData.GetCountAllApplicationTypes();
        }
    }
}
