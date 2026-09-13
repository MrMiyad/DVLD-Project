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
    public class clsUser
    {

        public enum enMode { AddNew = 0, Update = 1 };
        enMode _Mode = enMode.AddNew;
        public int UserID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }

        public int PersonID { get; set; }
        public clsPerson PersonInfo;

        public clsUser()

        {
            this.PersonID = -1;
            this.UserID = -1;
            this.UserName = "";
            this.Password = "";
            this.IsActive = true;
            _Mode = enMode.AddNew;

        }

        private clsUser(int UserID, string UserName, string Password,
           int PersonID, bool IsActive)

        {
            this.PersonID = PersonID;
            this.UserID = UserID;
            this.Password = Password;
            this.UserName = UserName;
            this.IsActive = IsActive;
            this.PersonInfo = clsPerson.Find(PersonID);
            _Mode = enMode.Update;

        }

        private bool _AddNewUser()
        {

            this.UserID = clsUserData.AddNewUser(this.UserName, this.Password,
                this.PersonID,this.IsActive);

            return (this.UserID != -1);
        }

        private bool _UpdateUser()
        {
            return clsUserData.UpdateUser( this.UserID,  this.UserName,  this.Password,
                 this.PersonID,  this.IsActive);

        }

        public static clsUser FindByUserID(int UserID)
        {


            int PersonID = -1;
            string Password = "";
            string UserName = "";
            bool IsActive = false;

            if (clsUserData.GetUserInfoByID(UserID, ref UserName, ref Password,
                ref PersonID, ref IsActive))
                return new clsUser(UserID, UserName, Password, PersonID,
                IsActive);

            else
                return null;
        }

        public static clsUser FindByPersonID(int PersonID)
        {

            int UserID = -1;
            string UserName = "";
            string Password = "";

            bool IsActive = false;

            if (clsUserData.GetUserInfoByPersonID(PersonID, ref UserName, ref Password,
                ref UserID, ref IsActive))
                return new clsUser(UserID, UserName, Password, PersonID,
                IsActive);

            else
                return null;
        }


        public static clsUser FindByUserNameAndPassword(string UserName,string Password)
        {


            int PersonID = -1;
            bool IsActive = false;
            int UserID = -1;

            if (clsUserData.GetUserInfoByUserNameAndPassword( UserName, Password, ref PersonID , 
                ref UserID, ref IsActive))
                return new clsUser(UserID, UserName, Password, PersonID,
                IsActive);

            else
                return null;
        }

        public bool Save()
        {


            switch (_Mode)
            {
                case enMode.AddNew:
                    if (_AddNewUser())
                    {

                        _Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateUser();

            }

            return false;
        }

        public static bool DeleteUser(int UserID)
        {
            return clsUserData.DeleteUser(UserID);
        }

        public static int GetCountUsers()
        {
            return clsUserData.GetCountAllUsers();
        }
        public static DataTable GetAllUsers()
        {
            return clsUserData.GetAllUsers();
        }


        public static bool IsUserExist(int UserID)
        {
            return clsUserData.IsUserExist(UserID);
        }
        public static bool IsUserExist(string UserName)
        {
            return clsUserData.IsUserExist(UserName);
        }
        public static bool IsUserExistForPersonID(int PersonID)
        {
            return clsUserData.IsUserExistForPersonID(PersonID);
        }
    }
}