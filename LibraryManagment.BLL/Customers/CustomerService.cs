using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagment.DAL;
using LibraryManagment.DTO;
namespace LibraryManagment.BLL
{
    public class CustomerService
    {

        public static CustomerDTO GetCustomerByID(int CustomerID)
        {
            if (CustomerID < 1)
                return null;
            return CustomerRepository.GetCustomerInfoByID(CustomerID);
        }

        public static bool Update(CustomerDTO Customers)
        {
            if (Customers == null)
                return false;
            return CustomerRepository.UpdateCustomer(Customers);
        }

        public static bool Delete(int CustomersID)
        {
            if (CustomersID < 1)
                return false;
            return CustomerRepository.DeleteCustomer(CustomersID);
        }

        public static DataTable GetAllCustomers()
        {
            return CustomerRepository.GetAllCustomers();
        }

        public static int ? Create(CustomerDTO Customers)
        {
            if (Customers == null)
                return null;
            return CustomerRepository.CreateCustomer(Customers);
        }


    }
}
