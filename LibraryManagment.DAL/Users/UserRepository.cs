using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace LibraryManagment.DAL
{
    internal class UserRepository
    {

        public static bool GetUserInfoByID(int UserID, ref string FullName,
             ref string Username, ref string PasswordHash, ref string Roll, ref bool IsActive)
        {
            bool IsFound = false;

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
                            FullName = Convert.ToString(reader["FullName"]);
                            Username = Convert.ToString(reader["Username"]);
                            PasswordHash = Convert.ToString(reader["PasswordHash"]);
                            Roll = Convert.ToString(reader["Roll"]);
                            IsActive = Convert.ToBoolean(reader["IsActive"]);
                            IsFound = true;
                        }
                    }
                }
                catch (Exception)
                {
                    IsFound = false;
                    throw;
                }

            }

            return IsFound;
        }

        public static bool GetUserInfoByUsername(string Username, ref int UserID, ref string FullName,
             ref string PasswordHash, ref string Roll, ref bool IsActive)
        {
            bool IsFound = false;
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
                            UserID = (int)reader["UserID"];
                            FullName = (string)reader["FullName"];
                            PasswordHash = (string)reader["PasswordHash"];
                            Roll = (string)reader["Roll"];
                            IsActive = (bool)reader["IsActive"];
                            IsFound = true;
                        }
                    }
                }
                catch (Exception)
                {
                    IsFound = false;
                    throw;
                }
            }
            return IsFound;
        }

        public static bool GetUserInfoByUsernameAndPassword(string Username, string PasswordHash, ref int UserID, ref string FullName,
             ref string Roll, ref bool IsActive)
        {
            bool IsFound = false;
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
                            UserID = (int)reader["UserID"];
                            FullName = (string)reader["FullName"];
                            PasswordHash = (string)reader["PasswordHash"];
                            Roll = (string)reader["Roll"];
                            IsActive = (bool)reader["IsActive"];
                            IsFound = true;
                        }
                    }
                }
                catch (Exception)
                {
                    IsFound = false;
                    throw;
                }
            }
            return IsFound;
        }

        public static DataTable GetAllUsers()
        {
            DataTable dt = new DataTable();

            string query = @"select UserID, FullName, Username,Role,
            case when  IsActive = 1 then 'Active' else 'UnActive' end as Status from @Users";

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

                }


                return dt;
            }



        }

        public static int AddNewUser(string FullName, string Username, string PasswordHash, string Roll, bool IsActive)
        {
            int UserID = -1;
            string query = @"insert into Users (FullName, Username, PasswordHash, Roll, IsActive) 
                             values (@FullName, @Username, @PasswordHash, @Roll, @IsActive)
                                    select scope_Identity()";
            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@FullName", FullName);
                command.Parameters.AddWithValue("@Username", Username);
                command.Parameters.AddWithValue("@PasswordHash", PasswordHash);
                command.Parameters.AddWithValue("@Roll", Roll);
                command.Parameters.AddWithValue("@IsActive", IsActive);
                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int insertedID))
                    {
                        UserID = insertedID;
                    }

                }
                catch (Exception)
                {
                    UserID = -1;
                    throw;
                }
            }
            return UserID;
        }

        public static bool UpdateUser(int UserID, string FullName, string Username, string PasswordHash, string Roll, bool IsActive)
        {
            int rowAffected = 0;
            string query = @"update Users set FullName=@FullName, Username=@Username, PasswordHash=@PasswordHash,
                             Roll=@Roll, IsActive=@IsActive where UserID=@UserID";
            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@UserID", UserID);
                command.Parameters.AddWithValue("@FullName", FullName);
                command.Parameters.AddWithValue("@Username", Username);
                command.Parameters.AddWithValue("@PasswordHash", PasswordHash);
                command.Parameters.AddWithValue("@Roll", Roll);
                command.Parameters.AddWithValue("@IsActive", IsActive);

                try
                {
                    connection.Open();
                    rowAffected = command.ExecuteNonQuery();
                }
                catch (Exception)
                {
                    return false;
                }

            }
            return rowAffected > 0;
        }

        public static bool DeleteUser(int UserID)
        {
            int rowAffected = 0;
            string query = @"delete from Users where UserID=@UserID";
            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@UserID", UserID);
                try
                {
                    connection.Open();
                    rowAffected = command.ExecuteNonQuery();
                }
                catch (Exception)
                {
                    return false;
                }
            }
            return rowAffected > 0;
        }

        public static bool ChangePassword(int UserID, string NewPasswordHash)
        {
            int rowAffected = 0;

            string quary = @"Update Users set PasswordHash = @PasswordHash where UserID = @UserID";

            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                SqlCommand command = new SqlCommand(quary, connection);
                command.Parameters.AddWithValue("@PasswordHash", NewPasswordHash);
                command.Parameters.AddWithValue("@UserID", UserID);
                try
                {
                    connection.Open();
                    rowAffected = command.ExecuteNonQuery();
                }
                catch
                {
                    return false;
                }
            }
            return rowAffected > 0;
        }

    }
}
