using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace BussinessLayer
{
    public class Author
    {
        enum enMode { Add, Update };
        enMode Mode;
        public int id;
        public string FirstName;
        public string SecondName;
        public string Email;
        public string PhoneNumber;
        public string ImagePath;

        public Author()
        {
            this.id = -1;
            this.FirstName = "";
            this.SecondName = "";
            this.Email = "";
            this.PhoneNumber = "";
            this.ImagePath = "";
            Mode = enMode.Add;
        }
        private Author(int id, string FirstName, string SecondName, string Email, string PhoneNumber, string ImagePath)
        {
            this.id = id;
            this.FirstName = FirstName;
            this.SecondName = SecondName;
            this.Email = Email;
            this.PhoneNumber = PhoneNumber;
            this.ImagePath = ImagePath;
            Mode = enMode.Update;
        }
        private bool _InsertAuthor()
        {
            this.id = AuthorDAL.InsertAuthor(this.FirstName, this.SecondName, this.Email, this.PhoneNumber, this.ImagePath);
            return this.id != -1;
        }
        private bool _UpdateAuthor()
        {
            return AuthorDAL.UpdateAuthor(this.id, this.FirstName, this.SecondName, this.Email, this.PhoneNumber, this.ImagePath);
        }
        public static Author FindAuthor(int ID)
        {
            string FirstName = "";
            string SecondName = "";
            string Email = "";
            string PhoneNumber = "";
            string ImagePath = "";
            if (AuthorDAL.FindAuthor(ID, ref FirstName, ref SecondName, ref Email, ref PhoneNumber, ref ImagePath))
            {
                return new Author(ID, FirstName, SecondName, Email, PhoneNumber, ImagePath);
            }
            return null;
        }
        public static DataTable GetAllAuthors() => AuthorDAL.GetAllAuthors();
        public static bool DeleteAuthor(int ID) => AuthorDAL.DeleteAuthor(ID);
        public bool Save()
        {
            bool success = false;
            switch (Mode)
            {
                case enMode.Add:
                    success = _InsertAuthor();
                    break;
                case enMode.Update:
                    success = _UpdateAuthor();
                    break;
            }
            return success;
        }
    }
}