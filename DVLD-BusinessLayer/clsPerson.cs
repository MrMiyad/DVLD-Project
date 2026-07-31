using DVLDDataAccessLayer;
using System;
using System.Data;
namespace DVLDBusinessLayer
{
    public class clsPerson
    {

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode _Mode = enMode.AddNew;

        public int PersonID { get; set; }
        public string NationalNo { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }
         public DateTime DateOfBirth { get; set; }
        public short Gendor { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
         public string Email { get; set; }
         public int NationalityCountryID { get; set; }

        public clsCountry CountryInfo;

        private string _ImagePath;
        public string ImagePath
        {
            get {  return _ImagePath; }
            set { _ImagePath = value; } 
        }



       public string FullName
        {
            get {  return FirstName + " "+SecondName + " " + ThirdName + " " + LastName;  } 
        }

        public clsPerson()

        {
            this.PersonID = -1;
            this.NationalNo = "";
            this.FirstName = "";
            this.SecondName = "";
            this.ThirdName = "";
            this.LastName = "";
            this.DateOfBirth = DateTime.Now;
            this.Address = "";
            this.Phone = "";
            this.Email = "";
            this.NationalityCountryID = -1;
            this.ImagePath = "";

            _Mode = enMode.AddNew;

        }

        private clsPerson(int PersonID, string NationalNo, string FirstName,
           string SecondName, string ThirdName, string LastName, DateTime DateOfBirth, short Gendor, string Address,
             string Phone, string Email, int NationalityCountryID, string ImagePath)

        {
            this.PersonID = PersonID;
            this.NationalNo = NationalNo;
            this.FirstName = FirstName;
            this.SecondName = SecondName;
            this.ThirdName = ThirdName;
            this.LastName = LastName;
            this.DateOfBirth = DateOfBirth;
            this.Gendor = Gendor;
            this.Address = Address;
            this.Phone = Phone;
            this.Email = Email;
            this.NationalityCountryID = NationalityCountryID;
            this.CountryInfo = clsCountry.Find(NationalityCountryID);
            this.ImagePath = ImagePath;
            _Mode = enMode.Update;

        }

        private bool _AddNewPerson()
        {

            this.PersonID = clsPersonData.AddNewPerson( this.NationalNo, this.FirstName,
            this.SecondName,  this.ThirdName,  this.LastName, this.DateOfBirth,  this.Gendor,  this.Address,
              this.Phone,  this.Email,  this.NationalityCountryID,  this.ImagePath);

            return (this.PersonID != -1);
        }

        private bool _UpdatePerson()
        {
            return clsPersonData.UpdatePerson(this.PersonID, this.NationalNo, this.FirstName,
            this.SecondName, this.ThirdName, this.LastName, this.DateOfBirth, this.Gendor, this.Address,
              this.Phone, this.Email, this.NationalityCountryID, this.  ImagePath);

        }

        public static clsPerson Find(int PersonID)
        {


            string NationalNo = "";
            string FirstName = "";
            string SecondName = "";
            string ThirdName = "";
            string LastName = "";
            DateTime DateOfBirth = DateTime.Now;
            short Gendor = -1;
            string Address = "";
            string Phone = "";
            string Email = "";
            int NationalityCountryID = -1;
            string ImagePath = "";


            if (clsPersonData.GetPersonInfoByID(PersonID, ref  NationalNo, ref  FirstName,
          ref  SecondName, ref  ThirdName, ref  LastName, ref  DateOfBirth, ref  Gendor, ref  Address,
            ref  Phone, ref  Email, ref  NationalityCountryID, ref  ImagePath))

                return new clsPerson(PersonID,  NationalNo,  FirstName,
          SecondName, ThirdName, LastName, DateOfBirth,  Gendor,  Address,
            Phone, Email, NationalityCountryID, ImagePath);
            else
                return null;
        }

        public static clsPerson Find(string NationalNo)
        {

            int PersonID = -1;

            string FirstName = "";
            string SecondName = "";
            string ThirdName = "";
            string LastName = "";
            DateTime DateOfBirth = DateTime.Now;
            short Gendor = 0;
            string Address = "";
            string Phone = "";
            string Email = "";
            int NationalityCountryID = -1;
            string ImagePath = "";


            if (clsPersonData.GetPersonInfoByNationalNo(NationalNo, ref PersonID, ref FirstName,
          ref SecondName, ref ThirdName, ref LastName, ref DateOfBirth, ref Gendor, ref Address,
            ref Phone, ref Email, ref NationalityCountryID, ref ImagePath))

                return new clsPerson(PersonID, NationalNo, FirstName,
          SecondName, ThirdName, LastName, DateOfBirth, Gendor, Address,
            Phone, Email, NationalityCountryID, ImagePath);
            else
                return null;
        }



        public bool Save()
        {


            switch (_Mode)
            {
                case enMode.AddNew:
                    if (_AddNewPerson())
                    {

                        _Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdatePerson();

            }




            return false;
        }

        public static bool DeletePerson(int PersonID)
        {
            return clsPersonData.DeletePerson(PersonID);
        }

        public static int GetCountPeople() {

            return clsPersonData.GetCountPeople();
        }
        public static DataTable GetAllPeople()
        { 
            return clsPersonData.GetAllPeople();
        }

        public static bool IsPersonExist(int PersonID) 
        {        
            return clsPersonData.IsPersonExist(PersonID);
        }

        public static bool IsPersonExist(string NationalNo)
        {
            return clsPersonData.IsPersonExist(NationalNo);
        }

    }
}
