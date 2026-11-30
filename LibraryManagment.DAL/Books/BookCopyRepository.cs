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
            const string query = "SELECT CopyID, BookID, Barcode, BookStatus FROM BookCopies WHERE CopyID = @CopyID";

            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@CopyID", copyID);
                try
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        return reader.Read() ? MapBookCopy(reader) : null;
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public static BookCopyDTO GetByBarcode(string barcode)
        {
            const string query = "SELECT CopyID, BookID, Barcode, BookStatus FROM BookCopies WHERE Barcode = @Barcode";

            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Barcode", barcode);

                try
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        return reader.Read() ? MapBookCopy(reader) : null;
                    }

                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public static DataTable GetAll()
        {
            const string query = "SELECT CopyID, BookID, Barcode, BookStatus FROM BookCopies";
            DataTable table = new DataTable();

            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        table.Load(reader);
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            return table;
        }

        public static DataTable GetAll_View()
        {
            const string query = "SELECT * FROM Book_Copies_View";
            DataTable table = new DataTable();

            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        table.Load(reader);
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            return table;
        }

        public static int? Add(BookCopyDTO bookCopy)
        {
            const string query = @"INSERT INTO BookCopies (BookID, Barcode, BookStatus)
                                   VALUES (@BookID, @Barcode, @BookStatus);
                                   SELECT SCOPE_IDENTITY();";

            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@BookID", bookCopy.BookID);
                command.Parameters.AddWithValue("@Barcode", bookCopy.Barcode);
                command.Parameters.AddWithValue("@BookStatus", (byte)bookCopy.BookStatus);

                try
                {
                    connection.Open();

                    object result = command.ExecuteScalar();
                    return result == null ? (int?)null : Convert.ToInt32(result);
                }
                catch (Exception ex)
                {
                    throw ex;

                }
            }

        }

        public static bool Update(BookCopyDTO bookCopy)
        {
            const string query = @"UPDATE BookCopies
                                   SET BookID = @BookID, Barcode = @Barcode, BookStatus = @BookStatus
                                   WHERE CopyID = @CopyID";

            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@CopyID", bookCopy.CopyID);
                command.Parameters.AddWithValue("@BookID", bookCopy.BookID);
                command.Parameters.AddWithValue("@Barcode", bookCopy.Barcode);
                command.Parameters.AddWithValue("@BookStatus", (byte)bookCopy.BookStatus);
                connection.Open();
                try
                {
                    return command.ExecuteNonQuery() > 0;


                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public static bool Delete(int copyID)
        {
            const string query = "DELETE FROM BookCopies WHERE CopyID = @CopyID";

            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@CopyID", copyID);

                try
                {
                    connection.Open();

                    return command.ExecuteNonQuery() > 0;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
    }
}
