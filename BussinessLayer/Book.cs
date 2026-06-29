using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace BussinessLayer
{
    public class Book
    {
        enum enMode { Add, Update };
        enMode Mode;
        public int id;
        public int author_id;
        public Author author;
        public int pagesNo;
        public int item_id;
        public Item item;
        public string description;

        public Book()
        {
            this.id = -1;
            this.author_id = -1;
            this.pagesNo = 0;
            this.item_id = -1;
            this.description = "";
            Mode = enMode.Add;
        }
        private Book(int id, int author_id, int pagesNo, int item_id, string description)
        {
            this.id = id;
            this.author_id = author_id;
            this.pagesNo = pagesNo;
            this.item_id = item_id;
            this.description = description;
            this.author = Author.FindAuthor(this.author_id);
            this.item = Item.FindItem(this.item_id);
            Mode = enMode.Update;
        }
        private bool _InsertBook()
        {
            this.id = BookDAL.InsertBook(this.author_id, this.pagesNo, this.item_id, this.description);
            return this.id != -1;
        }
        private bool _UpdateBook()
        {
            return BookDAL.UpdateBook(this.id, this.author_id, this.pagesNo, this.item_id, this.description);
        }
        public static Book FindBook(int ID)
        {
            int author_id = 0;
            int pagesNo = 0;
            int item_id = 0;
            string description = "";
            if (BookDAL.FindBook(ID, ref author_id, ref pagesNo, ref item_id, ref description))
            {
                return new Book(ID, author_id, pagesNo, item_id, description);
            }
            return null;
        }
        public static DataTable GetAllBooks() => BookDAL.GetAllBooks();
        public static bool DeleteBook(int ID) => BookDAL.DeleteBook(ID);
        public bool Save()
        {
            bool success = false;
            switch (Mode)
            {
                case enMode.Add:
                    success = _InsertBook();
                    break;
                case enMode.Update:
                    success = _UpdateBook();
                    break;
            }
            return success;
        }
    }
}