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

        public enum enActive { NotActive = 0, Active = 1 };
        public int UserID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public clsUser.enActive IsActive { get; set; }

        public int PersonID { get; set; }
        public clsPerson PersonInfo { get; set; }

        public clsUser()

        {
            this.PersonID = -1;
            this.UserID = -1;
            this.UserName = "";
            this.Password = "";
            this.IsActive = enActive.Active;
            _Mode = enMode.AddNew;

        }

        private clsUser(int UserID, string UserName, string Password,
           int PersonID, enActive IsActive)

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
                this.PersonID,this.IsActive==enActive.Active ? true:false);

            return (this.UserID != -1);
        }

        private bool _UpdateUser()
        {
            return clsUserData.UpdateUser( this.UserID,  this.UserName,  this.Password,
                 this.PersonID,  this.IsActive == enActive.Active?true:false);

        }

        public static clsUser Find(int UserID)
        {


            int PersonID = -1;
            string Password = "";
            string UserName = "";
            bool IsActive = false;

            if (clsUserData.GetUserInfoByID(UserID, ref UserName, ref Password,
                ref PersonID, ref IsActive))
                return new clsUser(UserID, UserName, Password, PersonID,
                IsActive ? enActive.Active : enActive.NotActive);

            else
                return null;
        }

        public static clsUser Find(string UserName)
        {

            int UserID = -1;
            int PersonID = -1;
            string Password = "";

            bool IsActive = false;

            if (clsUserData.GetUserInfoByName(ref UserID, UserName, ref Password,
                ref PersonID, ref IsActive))
                return new clsUser(UserID, UserName, Password, PersonID,
                IsActive ? enActive.Active : enActive.NotActive);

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

        public static bool DeleteUser(int PersonID)
        {
            return clsUserData.DeleteUser(PersonID);
        }

        public static int GetCountUsers()
        {
            return clsUserData.GetCountAllUsers();
        }
        public static DataTable GetAllUsers()
        {
            return clsUserData.GetAllUsers();
        }

        public static bool Login(string Username,string Password,ref clsUser _User)
        {
            if(IsUserExist(Username, Password))
            {
                _User = clsUser.Find(Username);

                if (_User.IsActive == clsUser.enActive.Active)
                    return true;
                else
                    return false;
            }
            return false;
        }
        public static bool IsUserExist(string username, string password)
        {
            return clsUserData.IsUserExist(username, password);
        }
    }
}