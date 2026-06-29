using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace BussinessLayer
{
    public class PaymentMethod
    {
        enum enMode { Add, Update };
        enMode Mode;
        public int id;
        public string name;

        public PaymentMethod()
        {
            this.id = -1;
            this.name = "";
            Mode = enMode.Add;
        }
        private PaymentMethod(int id, string name)
        {
            this.id = id;
            this.name = name;
            Mode = enMode.Update;
        }
        private bool _InsertPaymentMethod()
        {
            this.id = PaymentMethodDAL.InsertPaymentMethod(this.name);
            return this.id != -1;
        }
        private bool _UpdatePaymentMethod()
        {
            return PaymentMethodDAL.UpdatePaymentMethod(this.id, this.name);
        }
        public static PaymentMethod FindPaymentMethod(int ID)
        {
            string name = "";
            if (PaymentMethodDAL.FindPaymentMethod(ID, ref name))
            {
                return new PaymentMethod(ID, name);
            }
            return null;
        }
        public static DataTable GetAllPaymentMethods() => PaymentMethodDAL.GetAllPaymentMethods();
        public static bool DeletePaymentMethod(int ID) => PaymentMethodDAL.DeletePaymentMethod(ID);
        public bool Save()
        {
            bool success = false;
            switch (Mode)
            {
                case enMode.Add:
                    success = _InsertPaymentMethod();
                    break;
                case enMode.Update:
                    success = _UpdatePaymentMethod();
                    break;
            }
            return success;
        }
    }
}