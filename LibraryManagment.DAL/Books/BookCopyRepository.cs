using LibraryManagment.DTO;
using LibraryManagment.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagment.DAL
{
    public class BookCopyRepository
    {
        private static BookCopyDTO MapBookCopy(IDataRecord record)
        {
            return new BookCopyDTO
            {
                CopyID = (int)record["CopyID"],
                BookID = (int)record["BookID"],
                Barcode = (string)record["Barcode"],
                BookStatus = (BookStatus)(byte)record["BookStatus"]
            };
        }

        public static BookCopyDTO GetByID(int copyID)
        {
            BookCopyDTO BookCopy = null;


            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_BookCopy_GetByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@CopyID", copyID);
                    try
                    {
                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                BookCopy = MapBookCopy(reader);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
            }
            return BookCopy;
        }

        public static BookCopyDTO GetByBarcode(string barcode)
        {
            BookCopyDTO BookCopy = null;

            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_BookCopy_GetByBarcode", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@Barcode", barcode);

                try
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        
                        if (reader.Read())
                        {
                            BookCopy = MapBookCopy(reader);
                        }
                    }

                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return BookCopy;
        }

        public static DataTable GetAll()
        {
            DataTable dtAllBookCopy = new DataTable();

            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_BookCopy_GetAll", connection))
                {
                    command.CommandType = CommandType.StoredProcedure; 
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            dtAllBookCopy.Load(reader);
                        }
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
            }
            return dtAllBookCopy;
        }

        public static DataTable GetAll_View()
        {
            DataTable dtBookCopyView = new DataTable();

            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_BookCopies_View", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            dtBookCopyView.Load(reader);
                        }
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }

                return dtBookCopyView;
            }
        }

        public static int? Add(BookCopyDTO bookCopy)
        {
            int? BookCopyID = null;

            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_BookCopy_Create", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@BookID", bookCopy.BookID);
                    command.Parameters.AddWithValue("@Barcode", bookCopy.Barcode);
                    command.Parameters.AddWithValue("@BookStatus", (byte)bookCopy.BookStatus);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();

                        if (result != null && int.TryParse(result.ToString(), out int ID))
                        {
                            BookCopyID = ID;
                        }
                    }
                    catch (Exception ex)
                    {
                        throw ex;

                    }
                }
            }
            return BookCopyID;

        }

        public static bool Update(BookCopyDTO bookCopy)
        {
            bool IsUpdated = false;

            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_BookCopy_Update", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@CopyID", bookCopy.CopyID);
                    command.Parameters.AddWithValue("@BookID", bookCopy.BookID);
                    command.Parameters.AddWithValue("@Barcode", bookCopy.Barcode);
                    command.Parameters.AddWithValue("@BookStatus", (byte)bookCopy.BookStatus);
                    connection.Open();
                    try
                    {

                        IsUpdated = command.ExecuteNonQuery() > 0;

                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
            }
            return IsUpdated;
        }

        public static bool Delete(int copyID)
        {
            bool IsDeleted = false;

            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_BookCopy_Delete", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@CopyID", copyID);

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
    }
}
