using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace BussinessLayer
{
    public class Sale
    {
        enum enMode { Add, Update };
        enMode Mode;
        public int id;
        public DateTime date;
        public int user_id;
        public User user;
        public decimal paid_price;
        public int branch_id;
        public Branch branch;
        public int payment_method;
        public PaymentMethod paymentMethod;

        public Sale()
        {
            this.id = -1;
            this.date = DateTime.MinValue;
            this.user_id = -1;
            this.paid_price = 0;
            this.branch_id = -1;
            this.payment_method = -1;
            Mode = enMode.Add;
        }
        private Sale(int id, DateTime date, int user_id, decimal paid_price, int branch_id, int payment_method)
        {
            this.id = id;
            this.date = date;
            this.user_id = user_id;
            this.paid_price = paid_price;
            this.branch_id = branch_id;
            this.payment_method = payment_method;
            this.user = User.FindUser(this.user_id);
            this.branch = Branch.FindBranch(this.branch_id);
            this.paymentMethod = PaymentMethod.FindPaymentMethod(this.payment_method);
            Mode = enMode.Update;
        }
        private bool _InsertSale()
        {
            this.id = SaleDAL.InsertSale(this.date, this.user_id, this.paid_price, this.branch_id, this.payment_method);
            return this.id != -1;
        }
        private bool _UpdateSale()
        {
            return SaleDAL.UpdateSale(this.id, this.date, this.user_id, this.paid_price, this.branch_id, this.payment_method);
        }
        public static Sale FindSale(int ID)
        {
            DateTime date = DateTime.MinValue;
            int user_id = 0;
            decimal paid_price = 0;
            int branch_id = 0;
            int payment_method = 0;
            if (SaleDAL.FindSale(ID, ref date, ref user_id, ref paid_price, ref branch_id, ref payment_method))
            {
                return new Sale(ID, date, user_id, paid_price, branch_id, payment_method);
            }
            return null;
        }
        public static DataTable GetAllSales() => SaleDAL.GetAllSales();
        public static bool DeleteSale(int ID) => SaleDAL.DeleteSale(ID);
        public bool Save()
        {
            bool success = false;
            switch (Mode)
            {
                case enMode.Add:
                    success = _InsertSale();
                    break;
                case enMode.Update:
                    success = _UpdateSale();
                    break;
            }
            return success;
        }
    }
}