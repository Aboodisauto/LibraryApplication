using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace BussinessLayer
{
    public class User
    {
        enum enMode { Add, Update };
        enMode Mode;
        public int id;
        public string UserName;
        public string Password;
        public int permissions
        {
            get; set;
        }
        public Permission permission;

        public User()
        {
            this.id = -1;
            this.UserName = "";
            this.Password = "";
            this.permissions = -1;
            Mode = enMode.Add;
        }
        private User(int id, string UserName, string Password, int permissions)
        {
            this.id = id;
            this.UserName = UserName;
            this.Password = Password;
            this.permissions = permissions;
            this.permission = Permission.FindPermission(this.permissions);
            Mode = enMode.Update;
        }
        private bool _InsertUser()
        {
            this.id = UserDAL.InsertUser(this.UserName, this.Password, this.permissions);
            return this.id != -1;
        }
        private bool _UpdateUser()
        {
            return UserDAL.UpdateUser(this.id, this.UserName, this.Password, this.permissions);
        }
        public static User FindUser(int ID)
        {
            string UserName = "";
            string Password = "";
            int permissions = 0;
            if (UserDAL.FindUser(ID, ref UserName, ref Password, ref permissions))
            {
                return new User(ID, UserName, Password, permissions);
            }
            return null;
        }
        public static DataTable GetAllUsers() => UserDAL.GetAllUsers();
        public static bool DeleteUser(int ID) => UserDAL.DeleteUser(ID);
        public bool Save()
        {
            bool success = false;
            switch (Mode)
            {
                case enMode.Add:
                    success = _InsertUser();
                    break;
                case enMode.Update:
                    success = _UpdateUser();
                    break;
            }
            return success;
        }
        public static User login(string username, string password)
        {
            int ID = -1, Permissions = -1;
            if(UserDAL.Login(username, password, ref ID, ref Permissions))
            {
                return new User(ID, username, password, Permissions);
            }
            return null;
        }
    }
}