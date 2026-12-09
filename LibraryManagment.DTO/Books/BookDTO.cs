using LibraryManagment.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace LibraryManagment.DTO
{
    public class BookDTO
    {
       
        public int BookID { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ISBN { get; set; }
        public BookCategory Category { get; set; }
        public string AuthorName { get; set; } = string.Empty;
        public short? PublicationYear { get; set; }
        public string Publisher { get; set; }
        public string Description { get; set; }
        public string ImagePath { get; set; }


    }
}

