using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace BussinessLayer
{
    public class SalesItem
    {
        enum enMode { Add, Update };
        enMode Mode;
        public int id;
        public int item_id;
        public Item item;
        public int quantity;
        public decimal price;
        public int sales_id;
        public Sale sale;

        public SalesItem()
        {
            this.id = -1;
            this.item_id = -1;
            this.quantity = 0;
            this.price = 0;
            this.sales_id = -1;
            Mode = enMode.Add;
        }
        private SalesItem(int id, int item_id, int quantity, decimal price, int sales_id)
        {
            this.id = id;
            this.item_id = item_id;
            this.quantity = quantity;
            this.price = price;
            this.sales_id = sales_id;
            this.item = Item.FindItem(this.item_id);
            this.sale = Sale.FindSale(this.sales_id);
            Mode = enMode.Update;
        }
        private bool _InsertSalesItem()
        {
            this.id = SalesItemDAL.InsertSalesItem(this.item_id, this.quantity, this.price, this.sales_id);
            return this.id != -1;
        }
        private bool _UpdateSalesItem()
        {
            return SalesItemDAL.UpdateSalesItem(this.id, this.item_id, this.quantity, this.price, this.sales_id);
        }
        public static SalesItem FindSalesItem(int ID)
        {
            int item_id = 0;
            int quantity = 0;
            decimal price = 0;
            int sales_id = 0;
            if (SalesItemDAL.FindSalesItem(ID, ref item_id, ref quantity, ref price, ref sales_id))
            {
                return new SalesItem(ID, item_id, quantity, price, sales_id);
            }
            return null;
        }
        public static DataTable GetAllSalesItems() => SalesItemDAL.GetAllSalesItems();
        public static bool DeleteSalesItem(int ID) => SalesItemDAL.DeleteSalesItem(ID);
        public bool Save()
        {
            bool success = false;
            switch (Mode)
            {
                case enMode.Add:
                    success = _InsertSalesItem();
                    break;
                case enMode.Update:
                    success = _UpdateSalesItem();
                    break;
            }
            return success;
        }
    }
}