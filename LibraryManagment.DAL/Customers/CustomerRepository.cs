using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagment.DAL
{
    public class CustomerRepository
    {
        public static bool GetCustomerInfoByID(int CustomerID, ref string FullName,
            ref string Phone, ref string Email, ref DateTime RegistrationDate, ref bool IsActive)
        {
            bool IsFound = false;

            string query = "SELECT * FROM Customers WHERE CustomerID=@CustomerID";

            using (SqlConnection Connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, Connection))
                {

                    command.Parameters.AddWithValue("@CustomerID", CustomerID);
                    try
                    {
                        Connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                FullName = (string)reader["FullName"];

                                if (reader["Phone"] != DBNull.Value)
                                    Phone = (string)reader["Phone"];
                                else
                                    Phone = "";
                                if (reader["Email"] != DBNull.Value)
                                    Email = (string)reader["Email"];
                                else
                                    Email = "";

                                RegistrationDate = (DateTime)reader["RegistrationDate"];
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
            }
            return IsFound;

        }

        public static bool GetUserInfoByFullname(string FullName, ref int CustomerID, 
            ref string Phone, ref string Email, ref DateTime RegistrationDate, ref bool IsActive)
        {
            bool IsFound = false;
            string query = "SELECT * FROM Customers WHERE FullName=@FullName";
            using (SqlConnection Connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.AddWithValue("@FullName", FullName);
                try
                {
                    Connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            CustomerID = (int)reader["CustomerID"];
                            FullName = (string)reader["FullName"];
                            if(reader["Phone"] != DBNull.Value)
                                Phone = (string)reader["Phone"];
                            else
                                Phone = "";
                            if(reader["Email"] != DBNull.Value)
                                Email = (string)reader["Email"];
                            else
                                Email = "";
                            RegistrationDate = (DateTime)reader["RegistrationDate"];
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


        public static DataTable GetAllCustomers()
        {
            DataTable dt = new DataTable();

            string query = @"select CustomerID, FullName, Phone, Email, RegistrationDate, IsActive from @Customers";

            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Customers", "Customers");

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

        public static int AddNewCustomer(string FullName, string Phone, string Email, DateTime RegistrationDate, bool IsActive)
        {
            int CustomerID = -1;
            string query = @"insert into Customers (FullName, Phone, Email, RegistrationDate, IsActive) 
                             values (@FullName, @Phone, @Email, @RegistrationDate, @IsActive)
                                    select scope_Identity()";
            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@FullName", FullName);
                command.Parameters.AddWithValue("@Phone", Phone);
                command.Parameters.AddWithValue("@Email", Email);
                command.Parameters.AddWithValue("@RegistrationDate", RegistrationDate);
                command.Parameters.AddWithValue("@IsActive", IsActive);
                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int insertedID))
                    {
                        CustomerID = insertedID;
                    }

                }
                catch (Exception)
                {
                    CustomerID = -1;
                    throw;
                }
            }
            return CustomerID;
        }

        public static bool UpdateCustomer(int CustomerID, string FullName, string Phone, string Email, DateTime RegistrationDate, bool IsActive)
        {
            int rowAffected = 0;
            string query = @"update Customers set FullName=@FullName, Phone=@Phone, Email=@Email, RegistrationDate=@RegistrationDate, IsActive=@IsActive where CustomerID=@CustomerID";
            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@CustomerID", CustomerID);
                command.Parameters.AddWithValue("@FullName", FullName);
                command.Parameters.AddWithValue("@Phone", Phone);
                command.Parameters.AddWithValue("@Email", Email);
                command.Parameters.AddWithValue("@RegistrationDate", RegistrationDate);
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

        public static bool DeleteCustomer(int CustomerID)
        {
            int rowAffected = 0;
            string query = @"delete from Customers where CustomerID=@CustomerID";
            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@CustomerID", CustomerID);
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

    }
}
