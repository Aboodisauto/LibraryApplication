using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace BussinessLayer
{
    public class Permission
    {
        enum enMode { Add, Update };
        enMode Mode;
        public int id;
        public string permission_name;

        public Permission()
        {
            this.id = -1;
            this.permission_name = "";
            Mode = enMode.Add;
        }
        private Permission(int id, string permission_name)
        {
            this.id = id;
            this.permission_name = permission_name;
            Mode = enMode.Update;
        }
        private bool _InsertPermission()
        {
            this.id = PermissionDAL.InsertPermission(this.permission_name);
            return this.id != -1;
        }
        private bool _UpdatePermission()
        {
            return PermissionDAL.UpdatePermission(this.id, this.permission_name);
        }
        public static Permission FindPermission(int ID)
        {
            string permission_name = "";
            if (PermissionDAL.FindPermission(ID, ref permission_name))
            {
                return new Permission(ID, permission_name);
            }
            return null;
        }
        public static DataTable GetAllPermissions() => PermissionDAL.GetAllPermissions();
        public static bool DeletePermission(int ID) => PermissionDAL.DeletePermission(ID);
        public bool Save()
        {
            bool success = false;
            switch (Mode)
            {
                case enMode.Add:
                    success = _InsertPermission();
                    break;
                case enMode.Update:
                    success = _UpdatePermission();
                    break;
            }
            return success;
        }
    }
}