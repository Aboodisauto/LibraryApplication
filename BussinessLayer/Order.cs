using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace BussinessLayer
{
    public class Order
    {
        enum enMode { Add, Update };
        enMode Mode;
        public int id;
        public DateTime book_date;
        public DateTime arrival_date;
        public decimal total_cost;
        public int branch_id;
        public Branch branch;

        public Order()
        {
            this.id = -1;
            this.book_date = DateTime.MinValue;
            this.arrival_date = DateTime.MinValue;
            this.total_cost = 0;
            this.branch_id = -1;
            Mode = enMode.Add;
        }
        private Order(int id, DateTime book_date, DateTime arrival_date, decimal total_cost, int branch_id)
        {
            this.id = id;
            this.book_date = book_date;
            this.arrival_date = arrival_date;
            this.total_cost = total_cost;
            this.branch_id = branch_id;
            this.branch = Branch.FindBranch(this.branch_id);
            Mode = enMode.Update;
        }
        private bool _InsertOrder()
        {
            this.id = OrderDAL.InsertOrder(this.book_date, this.arrival_date, this.total_cost, this.branch_id);
            return this.id != -1;
        }
        private bool _UpdateOrder()
        {
            return OrderDAL.UpdateOrder(this.id, this.book_date, this.arrival_date, this.total_cost, this.branch_id);
        }
        public static Order FindOrder(int ID)
        {
            DateTime book_date = DateTime.MinValue;
            DateTime arrival_date = DateTime.MinValue;
            decimal total_cost = 0;
            int branch_id = 0;
            if (OrderDAL.FindOrder(ID, ref book_date, ref arrival_date, ref total_cost, ref branch_id))
            {
                return new Order(ID, book_date, arrival_date, total_cost, branch_id);
            }
            return null;
        }
        public static DataTable GetAllOrders() => OrderDAL.GetAllOrders();
        public static bool DeleteOrder(int ID) => OrderDAL.DeleteOrder(ID);
        public bool Save()
        {
            bool success = false;
            switch (Mode)
            {
                case enMode.Add:
                    success = _InsertOrder();
                    break;
                case enMode.Update:
                    success = _UpdateOrder();
                    break;
            }
            return success;
        }
    }
}