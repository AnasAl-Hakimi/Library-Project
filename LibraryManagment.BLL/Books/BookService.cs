using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagment.DTO;
using LibraryManagment.DAL;
using System.Data;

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

        public static BookDTO GetBookByISBN(string isbn)
        {
            if (string.IsNullOrWhiteSpace(isbn))
                return null;
            return BookRepository.GetByISBN(isbn);
        }

        public static DataTable GetAllBooks()
        {
            return BookRepository.GetAll();
        }


    }
}
