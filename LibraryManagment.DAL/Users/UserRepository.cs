using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagment.DTO;
namespace LibraryManagment.DAL
{
    public class UserRepository
    {

        public static UserDTO GetUserInfoByID(int ?UserID)
        {
            UserDTO User = null;
            string query = "SELECT * FROM Users WHERE UserID=@UserID";

            using (SqlConnection Connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                SqlCommand command = new SqlCommand(query, Connection);
                
                command.Parameters.AddWithValue("@UserID", UserID);
                try
                {
                    Connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            User = new UserDTO();
                            User.FullName = Convert.ToString( reader["FullName"]);
                            User.Username = Convert.ToString(reader["Username"]);
                            User.PasswordHash = Convert.ToString(reader["PasswordHash"]);
                            User.Role = Convert.ToString(reader["Role"]);
                            User.IsActive = Convert.ToBoolean(reader["IsActive"]);
                            User.UserID = Convert.ToInt32(reader["UserID"]);

                        }
                    }
                }
                catch (Exception)
                {
                    return null;
                }

            }

            return User;
        }

        public static UserDTO GetUserInfoByUsername(string Username)
        {
            UserDTO User = null;
            string query = "SELECT * FROM Users WHERE Username=@Username";
            using (SqlConnection Connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.AddWithValue("@Username", Username);
                try
                {
                    Connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            User = new UserDTO();
                            User.UserID = Convert.ToInt32(reader["UserID"]);
                            User.FullName = reader["FullName"].ToString();
                            User.Username = reader["Username"].ToString();
                            User.PasswordHash = reader["PasswordHash"].ToString();
                            User.Role = reader["Role"].ToString();
                            User.IsActive = Convert.ToBoolean(reader["IsActive"]);
                        }
                    }
                }
                catch (Exception)
                {
                    throw;
                }
            }
            return User;
        }

        public static UserDTO GetUserInfoByUsernameAndPassword(string Username, string PasswordHash)
        {
            UserDTO User = null;
            string query = "select * from Users where Username=@Username and PasswordHash=@PasswordHash";
            using (SqlConnection Connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.AddWithValue("@Username", Username);
                command.Parameters.AddWithValue("@PasswordHash", PasswordHash);
                try
                {
                    Connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            User = new UserDTO();
                            User.UserID = Convert.ToInt32(reader["UserID"]);
                            User.FullName = reader["FullName"].ToString();
                            User.Username = reader["Username"].ToString();
                            User.PasswordHash = reader["PasswordHash"].ToString();
                            User.Role = reader["Role"].ToString();
                            User.IsActive = Convert.ToBoolean(reader["IsActive"]);
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw;
                }

            }
            return User;
        }

        public static DataTable GetAllUsers()
        {
            DataTable dt = new DataTable();

            string query = @"select UserID, FullName, Username,Role,
            case when  IsActive = 1 then 'Active' else 'UnActive' end as Status from Users order by IsActive desc";

            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Users", "Users");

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
                catch (Exception x)
                {
                    throw x;
                }

                return dt;
            }



        }

        public static int? CreatedUser(UserDTO User)
        {
            int ?UserID =null;
            string query = @"insert into Users (FullName, Username, PasswordHash, Role, IsActive) 
                             values (@FullName, @Username, @PasswordHash, @Role, @IsActive)
                                    select scope_Identity()";
            using (SqlConnection Connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.AddWithValue("@FullName", User.FullName);
                command.Parameters.AddWithValue("@Username", User.Username);
                command.Parameters.AddWithValue("@PasswordHash", User.PasswordHash);
                command.Parameters.AddWithValue("@Role", User.Role);
                command.Parameters.AddWithValue("@IsActive", User.IsActive);
                try
                {
                    Connection.Open();
                    object result = command.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int insertedID))
                    {
                        UserID = insertedID;
                    }

                }
                catch (Exception ex)
                {
                    throw ex;
                }

            }
            return UserID;
        }

        public static bool UpdateUser(UserDTO User)
        {
            int IsUpdated = 0;
            string query = @"update Users set FullName=@FullName, Username=@Username, PasswordHash=@PasswordHash,
                             Role=@Role, IsActive=@IsActive where UserID=@UserID";
            using (SqlConnection Connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.AddWithValue("@UserID", User.UserID);
                command.Parameters.AddWithValue("@FullName", User.FullName);
                command.Parameters.AddWithValue("@Username", User.Username);
                command.Parameters.AddWithValue("@PasswordHash", User.PasswordHash);
                command.Parameters.AddWithValue("@Role", User.Role);
                command.Parameters.AddWithValue("@IsActive", User.IsActive);

                try
                {
                    Connection.Open();
                    IsUpdated = command.ExecuteNonQuery();
                }
                catch (Exception)
                {
                    return false;
                }

            }
            return IsUpdated > 0;
        }

        public static bool DeleteUser(int UserID)
        {
            int IsDeleted = 0;
            string query = @"delete from Users where UserID=@UserID";
            using (SqlConnection Connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.AddWithValue("@UserID", UserID);
                try
                {
                    Connection.Open();
                    IsDeleted = command.ExecuteNonQuery();
                }
                catch (Exception)
                {
                    return false;
                }

            }
            return IsDeleted > 0;
        }

    }
}
