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

        public static int? Create(LoanDTO loan)
        {
            if(loan == null) return null;

            return DAL.LoanRepository.CreateLoan(loan);

        }

        public static bool Update(LoanDTO loan)
        {
            if (loan == null) return false;

            return DAL.LoanRepository.UpdateLoan(loan);

        }

        public static bool Delete(int loanID)
        {
            if(loanID<1) return false;

            return DAL.LoanRepository.DeleteLoan(loanID);
        }

        public static LoanDTO Get(int loanID)
        {
            if (loanID < 1) return null;

            return DAL.LoanRepository.GetLoanByID(loanID);

        }

        public static DataTable GetAll()
        {
            return DAL.LoanRepository.GetAllLoans();
        }



    }
}
