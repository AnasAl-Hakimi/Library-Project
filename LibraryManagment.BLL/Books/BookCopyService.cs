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
    public class BookCopyService
    {
        public static int? CreateBookCopy(BookCopyDTO bookCopy)
        {
            if (bookCopy == null)
                return null;
            return BookCopyRepository.Add(bookCopy);
        }

        public static bool UpdateBookCopy(BookCopyDTO bookCopy)
        {
            if (bookCopy == null || bookCopy.CopyID < 1)
                return false;
            return BookCopyRepository.Update(bookCopy);
        }

        public static bool DeleteBookCopy(int copyID)
        {
            if (copyID < 1)
                return false;
            return BookCopyRepository.Delete(copyID);
        }

        public static BookCopyDTO GetBookCopyByID(int copyID)
        {
            if (copyID < 1)
                return null;
            return BookCopyRepository.GetByID(copyID);
        }

        public static BookCopyDTO GetBookCopyByBarcode(string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode))
                return null;
            return BookCopyRepository.GetByBarcode(barcode);
        }

        public static DataTable GetAllBookCopies()
        {
            return BookCopyRepository.GetAll();
        }

        public static DataTable GetAllBookCopies_View()
        {
            return BookCopyRepository.GetAll_View();
        }
    }
}
