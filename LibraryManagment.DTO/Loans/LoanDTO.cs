using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagment.DTO
{
    public class LoanDTO
    {
        public int LoanID { get; set; }
        public int CustomerID { get; set; }
        public int CopyID { get; set; }
        public int UserID { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public decimal LoanFee { get; set; }
    }
}
