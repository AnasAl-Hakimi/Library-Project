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
    public class BookRepository
    {
        private static BookDTO MapBook(SqlDataReader reader)
        {
            return new BookDTO
            {
                BookID = (int)reader["BookID"],
                Title  = (string)reader["Title"],
                ISBN   = reader["ISBN"] == DBNull.Value ? null : (string)reader["ISBN"],
                Category   = (BookCategory)(byte)reader["Category"],
                AuthorName = (string)reader["AuthorName"],
                PublicationYear = reader["PublicationYear"] == DBNull.Value ? (short?)null : (short)reader["PublicationYear"],
                Publisher   = reader["Publisher"] == DBNull.Value ? null : (string)reader["Publisher"],
                Description = reader["Description"] == DBNull.Value ? null : (string)reader["Description"],
                ImagePath   = reader["ImagePath"] == DBNull.Value ? null : (string)reader["ImagePath"]
            };
        }

        public static BookDTO GetByID(int BookID)
        {
            BookDTO Book = null;

            using (SqlConnection Connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_Book_GetByID", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@BookID", BookID);

                    try
                    {
                        Connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Book = MapBook(reader);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
            }

            return Book;
        }

        public static BookDTO GetByTitle(string Title)
        {
            BookDTO Book = null;
            using (SqlConnection Connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_Book_GetByTitle", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Title", Title);
                    try
                    {
                        Connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Book = MapBook(reader);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw ;
                    }
                }
            }
            return Book;
        }

        public static DataTable GetAll()
        {
            DataTable dtAllBook = new DataTable();


            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_Book_GetAll", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    try
                    {
                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                dtAllBook.Load(reader);
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                        throw;
                    }

                }

            }
            return dtAllBook;
        }

        public static int? Add(BookDTO Book)
        {
            int? BookID = null;
            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_Book_Create", connection))
                {
                   
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@Title", Book.Title);
                    command.Parameters.AddWithValue("@ISBN", (object)Book.ISBN ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Category", (byte)Book.Category);
                    command.Parameters.AddWithValue("@AuthorName", Book.AuthorName);
                    command.Parameters.AddWithValue("@PublicationYear", (object)Book.PublicationYear ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Publisher", (object)Book.Publisher ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Description", (object)Book.Description ?? DBNull.Value);
                    command.Parameters.AddWithValue("@ImagePath", (object)Book.ImagePath ?? DBNull.Value);
                    command.Parameters.AddWithValue("@ImagePath", (object)Book.ImagePath ?? DBNull.Value);

                    connection.Open();
                    object result = command.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int ID))
                    {
                        BookID = ID;
                    }
                }
            }
            return BookID;
        }

        public static bool Update(BookDTO Book)
        {
            bool IsUpdated = false;
            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_Book_Update", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@Title", Book.Title);
                    command.Parameters.AddWithValue("@ISBN", (object)Book.ISBN ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Category", (byte)Book.Category);
                    command.Parameters.AddWithValue("@AuthorName", Book.AuthorName);
                    command.Parameters.AddWithValue("@PublicationYear", (object)Book.PublicationYear ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Publisher", (object)Book.Publisher ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Description", (object)Book.Description ?? DBNull.Value);
                    command.Parameters.AddWithValue("@ImagePath", (object)Book.ImagePath ?? DBNull.Value);
                    command.Parameters.AddWithValue("@BookID", Book.BookID);

                    connection.Open();
                    IsUpdated = command.ExecuteNonQuery() > 0;
                }
            }
            return IsUpdated;
        }

        public static bool Delete(int BookID)
        {
            bool IsDeleted = false;
            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_Book_Delete", connection))
                {
                    command.Parameters.AddWithValue("@BookID", BookID);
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
            return IsDeleted ;
        }

    }
}