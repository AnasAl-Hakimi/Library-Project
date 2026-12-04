using LibraryManagment.DAL;
using LibraryManagment.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagment.BLL
{
    public class BookService
    {
        public static int? CreateBook(BookDTO book)
        {
            if (book == null)
                return null;
            return BookRepository.Add(book);
        }

        public static bool UpdateBook(BookDTO book)
        {
            if (book == null)
                return false;
            return BookRepository.Update(book);
        }

        public static bool DeleteBook(int bookID)
        {
            if (bookID < 1)
                return false;
            return BookRepository.Delete(bookID);
        }

        public static BookDTO GetBookByID(int bookID)
        {
            if (bookID < 1)
                return null;
            return BookRepository.GetByID(bookID);
        }

        public static BookDTO GetBookByTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                return null;
            return BookRepository.GetByTitle(title);
        }

        public static DataTable GetAllBooks()
        {
            return BookRepository.GetAll();
        }


    }
}
