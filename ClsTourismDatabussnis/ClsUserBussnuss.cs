using ClsLayerData;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web.Security;

namespace ClsTourismDatabussnis
{
  public  class ClsUserBussnuss
    {

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;
        public UserDTO UserDTOs
        {
            get
            {
                return new UserDTO(
                    this.UserID,
                    this.FullName,
                    this.Email,
                    this.UserName,
                    this.Password,
                    this.IsActive
                );
            }
        }
        public int UserID { set; get; }
     public string FullName { set; get; }
        public string UserName { set; get; }
        public string Password { set; get; }
        public bool IsActive { set; get; }
     
        public string Email { set; get; }
        public ClsUserBussnuss()

        {
            this.UserID = -1;
            this.UserName = "";
            this.Password = "";
            this.FullName = "";
            this.IsActive = true;
            this.Email = "";

        }

        public ClsUserBussnuss(UserDTO UserDTOs, enMode cMode = enMode.AddNew)

        {
            this.UserID = UserDTOs.UserID;
            this.UserName = UserDTOs.UserName;
            this.FullName = UserDTOs.FullName;
            this.Email = UserDTOs.Email;
            this.Password = UserDTOs.PasswordHash;
            this.IsActive = UserDTOs.IsActive;

            this.Mode = cMode;

        }

        public bool _AddNewUser()
        {
            //call DataAccess Layer 

            this.UserID = ClsUserData.AddNewUser(UserDTOs);

            return (this.UserID != -1);
        }
        private bool _UpdateUser()
        {
            //call DataAccess Layer 

            return ClsUserData.UpdateUser(UserDTOs);
        }
        private bool _UpdateUserPassword()
        {
            //call DataAccess Layer 

            return ClsUserData.UpdatePassword(this.UserID,UserDTOs.UserName,UserDTOs.PasswordHash);
        }

        public static ClsUserBussnuss FindByUserID(int UserID)
        {
            UserDTO SDTO = ClsUserData.GetUserByID(UserID);

            if (SDTO != null)
            //we return new object of that student with the right data
            {

                return new ClsUserBussnuss(SDTO, enMode.Update);
            }
            else
                return null;
        }

        public static ClsUserBussnuss FindbyName(string UserName)
        {
            UserDTO SDTO = ClsUserData.GetUserByUserName(UserName);

            if (SDTO != null)
            //we return new object of that student with the right data
            {

                return new ClsUserBussnuss(SDTO, enMode.Update);
            }
            else
                return null;
        }
        public static ClsUserBussnuss FindByUsernameAndPassword(string UserName, string Password)
        {
            UserDTO SDTO = ClsUserData.FindUserByUserNameAndPassword(UserName,Password);

            if (SDTO != null)
            //we return new object of that student with the right data
            {

                return new ClsUserBussnuss(SDTO, enMode.Update);
            }
            else
                return null;
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewUser())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;

                case enMode.Update:
                    // هنا نستدعي الدالة التي تستخدم الـ Stored Procedure لتحديث الاسم والباسورد
                    return _UpdateUserPassword();
            }

            return false;
        }

        public static DataTable GetAllUsers()
        {
            return ClsUserData.GetAllUsers();
        }
       
        public static bool DeleteUser(int UserID)
        {
            return ClsUserData.DeleteUser(UserID);
        }

        public static bool isUserExist(int UserID)
        {
            return ClsUserData.IsUserExist(UserID);
        }

        public static bool isUserExist(string UserName)
        {
            return ClsUserData.IsUserNameExist(UserName);
        }

    
    }
}

