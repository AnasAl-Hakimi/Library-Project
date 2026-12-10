using LibraryManagment.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagment.DAL
{
    public class LoanRepository
    {

        public static int? Add(LoanDTO Loan)
        {

            int? NewLoanID = null;

            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {

                using (SqlCommand command = new SqlCommand("SP_Loan_Create", connection))
                {

                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@CustomerID", Loan.CustomerID);
                    command.Parameters.AddWithValue("@UserID", Loan.UserID);
                    command.Parameters.AddWithValue("@CopyID", Loan.CopyID);
                    command.Parameters.AddWithValue("@BorrowDate", Loan.BorrowDate);
                    command.Parameters.AddWithValue("@DueDate", Loan.DueDate);
                    command.Parameters.AddWithValue("@LoanFee", Loan.LoanFee);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null && int.TryParse(result.ToString(), out int ID))
                            NewLoanID = ID;
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }



                }
            }

            return NewLoanID;
        }

        public static bool Update(LoanDTO Loan)
        {
            bool IsUpdated = false;

            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {

                using (SqlCommand command = new SqlCommand("SP_Loan_Update", connection))
                {

                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@LoanID", Loan.LoanID);
                    command.Parameters.AddWithValue("@CustomerID", Loan.CustomerID);
                    command.Parameters.AddWithValue("@UserID", Loan.UserID);
                    command.Parameters.AddWithValue("@CopyID", Loan.CopyID);
                    command.Parameters.AddWithValue("@BorrowDate", Loan.BorrowDate);
                    if (Loan.ReturnDate != null)
                        command.Parameters.AddWithValue("@ReturnDate", Loan.ReturnDate);
                    else
                        command.Parameters.AddWithValue("@ReturnDate", DBNull.Value);

                    command.Parameters.AddWithValue("@DueDate", Loan.DueDate);
                    command.Parameters.AddWithValue("@LoanFee", Loan.LoanFee);

                    try
                    {
                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();
                        IsUpdated = rowsAffected > 0;
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }

                }
            }

            return IsUpdated;

        }

        public static bool Delete(int LoanID)
        {
            bool IsDeleted = false;

            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {

                using (SqlCommand command = new SqlCommand("SP_Loan_Delete", connection))
                {

                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@LoanID", LoanID);

                    try
                    {
                        connection.Open();
                        IsDeleted = command.ExecuteNonQuery() > 0;
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }

                }
            }

            return IsDeleted;

        }

        public static LoanDTO GetByID(int LoanID)
        {
            LoanDTO loanDTO = null;

            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {

                using (SqlCommand command = new SqlCommand("SP_Loan_GetByID", connection))
                {

                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@LoanID", LoanID);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                loanDTO = new LoanDTO()
                                {
                                    LoanID = LoanID,
                                    CustomerID = reader.GetInt32(reader.GetOrdinal("CustomerID")),
                                    CopyID = reader.GetInt32(reader.GetOrdinal("CopyID")),
                                    UserID = reader.GetInt32(reader.GetOrdinal("UserID")),
                                    BorrowDate = reader.GetDateTime(reader.GetOrdinal("BorrowDate")),
                                    DueDate = reader.GetDateTime(reader.GetOrdinal("DueDate")),
                                    LoanFee = reader.GetDecimal(reader.GetOrdinal("LoanFee"))
                                };

                                if (reader.IsDBNull(reader.GetOrdinal("ReturnDate")))
                                    loanDTO.ReturnDate = null;
                                else
                                    loanDTO.ReturnDate = reader.GetDateTime(reader.GetOrdinal("ReturnDate"));


                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }

                }
            }

            return loanDTO;
        }

        public static DataTable GetAll()
        {

            DataTable dtAllLoans= new DataTable();
            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {

                using (SqlCommand command = new SqlCommand("SP_Loan_GetAll", connection))
                {

                    command.CommandType = CommandType.StoredProcedure;

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                dtAllLoans.Load(reader);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }

                }
            }

            return dtAllLoans;
        }

        public static DataTable GetByCustomerID(int?    CustomerID)
        {
            DataTable dtCustomerLoans = new DataTable();
            string query = @"SELECT Loans.LoanID, Books.Title,
 BookCopies.Barcode, Loans.BorrowDate, Loans.ReturnDate, Loans.LoanFee, 
CASE BookCopies.BookStatus
        WHEN 1 THEN N'Available'
        WHEN 2 THEN N'Borrowed'
        WHEN 3 THEN N'Maintenance'
        ELSE N'Unknown'
    END AS StatusText
FROM     Books INNER JOIN
                  BookCopies ON Books.BookID = BookCopies.BookID INNER JOIN
                  Loans ON BookCopies.CopyID = Loans.CopyID
                  where CustomerID =  @CustomerID";
            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CustomerID", CustomerID);
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                dtCustomerLoans.Load(reader);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
            }
            return dtCustomerLoans;
        }

    }
}
