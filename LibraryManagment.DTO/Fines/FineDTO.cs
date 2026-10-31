using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagment.DTO
{
    public class FineDTO
    {
        public int LoanID { get; set; }
        public decimal Amount { get; set; }
        public string Reason { get; set; } = string.Empty;
        public FineStatus FineStatus { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? PayDate { get; set; }
        public int? PaidUserID { get; set; }
    }
}
