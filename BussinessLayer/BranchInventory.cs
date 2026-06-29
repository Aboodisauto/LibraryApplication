using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace BussinessLayer
{
    public class BranchInventory
    {
        enum enMode { Add, Update };
        enMode Mode;
        public int id;
        public int item_id;
        public Item item;
        public int stock;
        public int branch_id;
        public Branch branch;

        public BranchInventory()
        {
            this.id = -1;
            this.item_id = -1;
            this.stock = 0;
            this.branch_id = -1;
            Mode = enMode.Add;
        }
        private BranchInventory(int id, int item_id, int stock, int branch_id)
        {
            this.id = id;
            this.item_id = item_id;
            this.stock = stock;
            this.branch_id = branch_id;
            this.item = Item.FindItem(this.item_id);
            this.branch = Branch.FindBranch(this.branch_id);
            Mode = enMode.Update;
        }
        private bool _InsertBranchInventory()
        {
            this.id = BranchInventoryDAL.InsertBranchInventory(this.item_id, this.stock, this.branch_id);
            return this.id != -1;
        }
        private bool _UpdateBranchInventory()
        {
            return BranchInventoryDAL.UpdateBranchInventory(this.id, this.item_id, this.stock, this.branch_id);
        }
        public static BranchInventory FindBranchInventory(int ID)
        {
            int item_id = 0;
            int stock = 0;
            int branch_id = 0;
            if (BranchInventoryDAL.FindBranchInventory(ID, ref item_id, ref stock, ref branch_id))
            {
                return new BranchInventory(ID, item_id, stock, branch_id);
            }
            return null;
        }
        public static DataTable GetAllBranchInventory() => BranchInventoryDAL.GetAllBranchInventory();
        public static bool DeleteBranchInventory(int ID) => BranchInventoryDAL.DeleteBranchInventory(ID);
        public bool Save()
        {
            bool success = false;
            switch (Mode)
            {
                case enMode.Add:
                    success = _InsertBranchInventory();
                    break;
                case enMode.Update:
                    success = _UpdateBranchInventory();
                    break;
            }
            return success;
        }
        public static DataTable FetchBranchInventory(int branch_id)
        {
            return BranchInventoryDAL.GetBranchInventoryByBranchID(branch_id);
        }
    }
}