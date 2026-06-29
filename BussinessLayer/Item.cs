using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace BussinessLayer
{
    public class Item
    {
        enum enMode { Add, Update };
        enMode Mode;
        public int id;
        public string item_name;
        public decimal item_price;
        public string item_description;
        public int category_id { set; get; }
        public Category category { set; get; }
        public decimal item_cost { set; get; }
        public string item_image { set; get; }


        public Item()
        {
            this.id = -1;
            this.item_name = "";
            this.item_price = 0;
            this.item_description = "";
            this.category_id = -1;
            this.item_cost = 0;
            this.item_image = "";
            Mode = enMode.Add;
        }
        private Item(int id, string item_name, decimal item_price, string item_description, int category_id, decimal item_cost, string item_image)
        {
            this.id = id;
            this.item_name = item_name;
            this.item_price = item_price;
            this.item_description = item_description;
            this.category_id = category_id;
            this.item_cost = item_cost;
            this.item_image = item_image;
            this.category = Category.FindCategory(category_id);
            Mode = enMode.Update;
        }
        private bool _InsertItem()
        {
            this.id = ItemDAL.InsertItem(this.item_name, this.item_price, this.item_description, this.category_id, this.item_cost, this.item_image);
            return this.id != -1;
        }
        private bool _UpdateItem()
        {
            return ItemDAL.UpdateItem(this.id, this.item_name, this.item_price, this.item_description, this.category_id, this.item_cost, this.item_image);
        }
        public static Item FindItem(int ID)
        {
            string item_name = "";
            decimal item_price = 0;
            string item_description = "";
            int category_id = 0;
            decimal item_cost = 0;
            string item_image = "";
            if (ItemDAL.FindItem(ID, ref item_name, ref item_price, ref item_description, ref category_id, ref item_cost, ref item_image))
            {
                return new Item(ID, item_name, item_price, item_description, category_id, item_cost, item_image);
            }
            return null;
        }
        public static DataTable GetAllItems() => ItemDAL.GetAllItems();
        public static bool DeleteItem(int ID) => ItemDAL.DeleteItem(ID);
        public bool Save() 
        {
            bool success = false;
            switch(Mode)
            {
                case enMode.Add:
                    success = _InsertItem();
                    break;
                case enMode.Update:
                    success = _UpdateItem();
                    break;
            }
            return success;
        }
    }
}
