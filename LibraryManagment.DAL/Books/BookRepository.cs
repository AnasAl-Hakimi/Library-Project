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
                Title = (string)reader["Title"],
                ISBN = reader["ISBN"] == DBNull.Value ? null : (string)reader["ISBN"],
                Category = (BookCategory)(byte)reader["Category"],
                AuthorName = (string)reader["AuthorName"],
                PublicationYear = reader["PublicationYear"] == DBNull.Value ? (short?)null : (short)reader["PublicationYear"],
                Publisher = reader["Publisher"] == DBNull.Value ? null : (string)reader["Publisher"],
                Description = reader["Description"] == DBNull.Value ? null : (string)reader["Description"],
                ImagePath = reader["ImagePath"] == DBNull.Value ? null : (string)reader["ImagePath"]
            };
        }

        public static BookDTO GetByID(int BookID)
        {
            BookDTO Book = null;
            string query = "SELECT BookID, Title, ISBN, Category, AuthorName, PublicationYear, Publisher, Description, ImagePath FROM Books WHERE BookID=@BookID";

            using (SqlConnection Connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, Connection))
                {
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
                        throw;
                    }
                }
            }

            return Book;
        }

        public static BookDTO GetByISBN(string ISBN)
        {
            BookDTO Book = null;
            string query = "SELECT BookID, Title, ISBN, Category, AuthorName, PublicationYear, Publisher, Description,ImagePath FROM Books WHERE ISBN=@ISBN";
            using (SqlConnection Connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, Connection))
                {
                    command.Parameters.AddWithValue("@ISBN", ISBN);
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
            DataTable dt = new DataTable();

            string query = @"SELECT BookID, Title, ISBN, Category, AuthorName,
            PublicationYear, Publisher, Description , ImagePath FROM Books";

            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    try
                    {
                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                dt.Load(reader);
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                         throw ;
                    }

                }
                return dt;
            }



        }

        public static int? Add(BookDTO Book)
        {
            int? BookID = null;
            string query = @"INSERT INTO Books (Title, ISBN, Category, AuthorName, PublicationYear, Publisher, Description, ImagePath) 
                             VALUES (@Title, @ISBN, @Category, @AuthorName, @PublicationYear, @Publisher, @Description, @ImagePath)
                                    select scope_Identity()";
            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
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

                    if (result != null && int.TryParse(result.ToString(), out int insertedID))
                    {
                        BookID = insertedID;
                    }
                }
            }
            return BookID;
        }

        public static bool Update(BookDTO Book)
        {
            int IsUpdated = 0;
            string query = @"UPDATE Books SET Title=@Title, ISBN=@ISBN, Category=@Category,
                             AuthorName=@AuthorName, PublicationYear=@PublicationYear,
                             Publisher=@Publisher, Description=@Description, ImagePath=@ImagePath WHERE BookID=@BookID";
            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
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
                    IsUpdated = command.ExecuteNonQuery();
                }
            }
            return IsUpdated > 0;
        }

        public static bool Delete(int BookID)
        {
            int IsDeleted = 0;
            string query = @"delete from Books where BookID=@BookID";
            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@BookID", BookID);
                    try
                    {
                        connection.Open();
                        IsDeleted = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        return false;
                    }
                }
            }
            return IsDeleted > 0;
        }

    }
}