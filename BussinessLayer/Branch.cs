using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace BussinessLayer
{
    public class Branch
    {
        enum enMode { Add, Update };
        enMode Mode;
        public int id;
        public string BranchName;
        public string Address;
        public string PhoneNo1;
        public string PhoneNo2;
        public string Email;

        public Branch()
        {
            this.id = -1;
            this.BranchName = "";
            this.Address = "";
            this.PhoneNo1 = "";
            this.PhoneNo2 = "";
            this.Email = "";
            Mode = enMode.Add;
        }
        private Branch(int id, string BranchName, string Address, string PhoneNo1, string PhoneNo2, string Email)
        {
            this.id = id;
            this.BranchName = BranchName;
            this.Address = Address;
            this.PhoneNo1 = PhoneNo1;
            this.PhoneNo2 = PhoneNo2;
            this.Email = Email;
            Mode = enMode.Update;
        }
        private bool _InsertBranch()
        {
            this.id = BranchDAL.InsertBranch(this.BranchName, this.Address, this.PhoneNo1, this.PhoneNo2, this.Email);
            return this.id != -1;
        }
        private bool _UpdateBranch()
        {
            return BranchDAL.UpdateBranch(this.id, this.BranchName, this.Address, this.PhoneNo1, this.PhoneNo2, this.Email);
        }
        public static Branch FindBranch(int ID)
        {
            string BranchName = "";
            string Address = "";
            string PhoneNo1 = "";
            string PhoneNo2 = "";
            string Email = "";
            if (BranchDAL.FindBranch(ID, ref BranchName, ref Address, ref PhoneNo1, ref PhoneNo2, ref Email))
            {
                return new Branch(ID, BranchName, Address, PhoneNo1, PhoneNo2, Email);
            }
            return null;
        }
        public static DataTable GetAllBranches() => BranchDAL.GetAllBranches();
        public static bool DeleteBranch(int ID) => BranchDAL.DeleteBranch(ID);
        public bool Save()
        {
            bool success = false;
            switch (Mode)
            {
                case enMode.Add:
                    success = _InsertBranch();
                    break;
                case enMode.Update:
                    success = _UpdateBranch();
                    break;
            }
            return success;
        }
    }
}