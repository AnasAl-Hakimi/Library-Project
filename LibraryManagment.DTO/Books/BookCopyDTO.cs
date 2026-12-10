using LibraryManagment.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagment.DTO
{
    public class BookCopyDTO
    {
        public int CopyID { get; set; }
        public int BookID { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public BookStatus BookStatus { get; set; }
        public BookDTO Book { set; get; }

    }
}
