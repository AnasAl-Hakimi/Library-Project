using LibraryManagment.DTO;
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
        public static CustomerDTO GetCustomerInfoByID(int CustomerID)
        {
            CustomerDTO Customers= new CustomerDTO();
            string query = "SELECT * FROM Customers WHERE CustomerID=@CustomerID";

            using (SqlConnection Connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, Connection))
                {

                    command.Parameters.AddWithValue("@CustomerID",CustomerID);
                    try
                    {
                        Connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Customers.CustomerID = Convert.ToInt32(reader["CustomerID"]);
                                Customers.FullName =Convert.ToString(reader["FullName"]);

                                if (reader["Phone"] != DBNull.Value)
                                    Customers.Phone = Convert.ToString(reader["Phone"]);
                                else
                                    Customers.Phone = "";
                                if (reader["Email"] != DBNull.Value)
                                    Customers.Email = Convert.ToString(reader["Email"]);
                                else
                                    Customers.Email = "";

                                Customers.RegistrationDate = Convert.ToDateTime(reader["RegistrationDate"]);
                                Customers.IsActive = Convert.ToBoolean(reader["IsActive"]);
                            }
                        }
                    }

                    catch (Exception)
                    {
                        throw;
                    }
                }
            }
            return Customers;

        }

        public static DataTable GetAllCustomers()
        {
            DataTable dt = new DataTable();

            string query = @"select CustomerID, FullName, Phone, Email, RegistrationDate, IsActive from Customers order by IsActive desc";

            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);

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
                catch (Exception )
                {                    
                }


                return dt;
            }



        }

        public static int? CreateCustomer(CustomerDTO Customers)
        {
            int? CustomerID = null;
            string query = @"insert into Customers (FullName, Phone, Email, RegistrationDate, IsActive) 
                             values (@FullName, @Phone, @Email, @RegistrationDate, @IsActive)
                                    select scope_Identity()";
            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@FullName", Customers.FullName);
                command.Parameters.AddWithValue("@Phone", Customers.Phone);
                command.Parameters.AddWithValue("@Email", Customers.Email);
                command.Parameters.AddWithValue("@RegistrationDate", DateTime.Now);
                command.Parameters.AddWithValue("@IsActive", Customers.IsActive);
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

        public static bool UpdateCustomer(CustomerDTO Customers)
        {
            int ISUpdated = 0;
            string query = @"update Customers set FullName=@FullName, Phone=@Phone, Email=@Email, RegistrationDate=@RegistrationDate, IsActive=@IsActive where CustomerID=@CustomerID";
            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@CustomerID", Customers.CustomerID);
                command.Parameters.AddWithValue("@FullName", Customers.FullName);
                command.Parameters.AddWithValue("@Phone", Customers.Phone);
                command.Parameters.AddWithValue("@Email", Customers.Email);
                command.Parameters.AddWithValue("@RegistrationDate", Customers.RegistrationDate);
                command.Parameters.AddWithValue("@IsActive", Customers.IsActive);

                try
                {
                    connection.Open();
                    ISUpdated = command.ExecuteNonQuery();
                }
                catch (Exception)
                {
                    return false;
                }

            }
            return ISUpdated > 0;
        }

        public static bool DeleteCustomer(int CustomerID)
        {
            int IsDeleted = 0;
            string query = @"delete from Customers where CustomerID=@CustomerID";
            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@CustomerID", CustomerID);
                try
                {
                    connection.Open();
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
