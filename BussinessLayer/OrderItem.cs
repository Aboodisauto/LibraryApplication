using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace BussinessLayer
{
    public class OrderItem
    {
        enum enMode { Add, Update };
        enMode Mode;
        public int id;
        public int item_id;
        public Item item;
        public int quantity;
        public int order_id;
        public Order order;

        public OrderItem()
        {
            this.id = -1;
            this.item_id = -1;
            this.quantity = 0;
            this.order_id = -1;
            Mode = enMode.Add;
        }
        private OrderItem(int id, int item_id, int quantity, int order_id)
        {
            this.id = id;
            this.item_id = item_id;
            this.quantity = quantity;
            this.order_id = order_id;
            this.item = Item.FindItem(this.item_id);
            this.order = Order.FindOrder(this.order_id);
            Mode = enMode.Update;
        }
        private bool _InsertOrderItem()
        {
            this.id = OrderItemDAL.InsertOrderItem(this.item_id, this.quantity, this.order_id);
            return this.id != -1;
        }
        private bool _UpdateOrderItem()
        {
            return OrderItemDAL.UpdateOrderItem(this.id, this.item_id, this.quantity, this.order_id);
        }
        public static OrderItem FindOrderItem(int ID)
        {
            int item_id = 0;
            int quantity = 0;
            int order_id = 0;
            if (OrderItemDAL.FindOrderItem(ID, ref item_id, ref quantity, ref order_id))
            {
                return new OrderItem(ID, item_id, quantity, order_id);
            }
            return null;
        }
        public static DataTable GetAllOrderItems() => OrderItemDAL.GetAllOrderItems();
        public static bool DeleteOrderItem(int ID) => OrderItemDAL.DeleteOrderItem(ID);
        public bool Save()
        {
            bool success = false;
            switch (Mode)
            {
                case enMode.Add:
                    success = _InsertOrderItem();
                    break;
                case enMode.Update:
                    success = _UpdateOrderItem();
                    break;
            }
            return success;
        }
    }
}