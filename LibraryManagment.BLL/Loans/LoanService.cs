using LibraryManagment.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagment.BLL
{
    public class LoanService
    {

        public static int? CreateLoan(LoanDTO loan)
        {
            if(loan == null) return null;

            return DAL.LoanRepository.Add(loan);

        }

        public static bool UpdateLoan(LoanDTO loan)
        {
            if (loan == null) return false;

            return DAL.LoanRepository.Update(loan);

        }

        public static bool DeleteLoan(int loanID)
        {
            if(loanID<1) return false;

            return DAL.LoanRepository.Delete(loanID);
        }

        public static LoanDTO GetLoanByID(int loanID)
        {
            if (loanID < 1) return null;

            return DAL.LoanRepository.GetByID(loanID);

        }

        public static DataTable GetAllLoans()
        {
            return DAL.LoanRepository.GetAll();
        }

        public static DataTable GetLoansByCustomerID(int? customerID)
        {
            if (customerID < 1) return null;
            return DAL.LoanRepository.GetByCustomerID(customerID);
        }

    }
}
