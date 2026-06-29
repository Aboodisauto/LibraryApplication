using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace BussinessLayer
{
    public class Category
    {
        enum enMode { Add, Update };
        enMode Mode;
        public int id;
        public string Name;
        public string Description;

        public Category()
        {
            this.id = -1;
            this.Name = "";
            this.Description = "";
            Mode = enMode.Add;
        }
        private Category(int id, string Name, string Description)
        {
            this.id = id;
            this.Name = Name;
            this.Description = Description;
            Mode = enMode.Update;
        }
        private bool _InsertCategory()
        {
            this.id = CategoryDAL.InsertCategory(this.Name, this.Description);
            return this.id != -1;
        }
        private bool _UpdateCategory()
        {
            return CategoryDAL.UpdateCategory(this.id, this.Name, this.Description);
        }
        public static Category FindCategory(int ID)
        {
            string Name = "";
            string Description = "";
            if (CategoryDAL.FindCategory(ID, ref Name, ref Description))
            {
                return new Category(ID, Name, Description);
            }
            return null;
        }
        public static DataTable GetAllCategories() => CategoryDAL.GetAllCategories();
        public static bool DeleteCategory(int ID) => CategoryDAL.DeleteCategory(ID);
        public bool Save()
        {
            bool success = false;
            switch (Mode)
            {
                case enMode.Add:
                    success = _InsertCategory();
                    break;
                case enMode.Update:
                    success = _UpdateCategory();
                    break;
            }
            return success;
        }
    }
}