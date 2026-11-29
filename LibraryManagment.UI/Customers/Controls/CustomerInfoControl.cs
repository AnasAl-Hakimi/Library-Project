using LibraryManagment.BLL;
using LibraryManagment.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagment.UI.Customers.Controls
{
    public partial class CustomerInfoControl : UserControl
    {
        int ? _CustomerID = null;
        CustomerDTO customer = null;
        public CustomerInfoControl()
        {
            InitializeComponent();
        }

        public void LoadInfo(int? customerID)
        {
            _CustomerID = customerID;

            customer = CustomerService.GetCustomerByID(_CustomerID.Value);

            if(customer == null)
            {
                MessageBox.Show("No Customer with ID = " + _CustomerID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            FillCustomerInfo();

        }

        void FillCustomerInfo()
        {
            lCustomerID.Text = customer.CustomerID.ToString();
            lName.Text = customer.FullName;
            lPhone.Text = customer.Phone;
            lEmail.Text = customer.Email;
            lbRegistrationDate.Text = customer.RegistrationDate.ToShortDateString();
            lIsActive.Text = customer.IsActive ? "Yes" : "No";
        }

        private void CustomerInfoControl_Load(object sender, EventArgs e)
        {

        }
    }
}
