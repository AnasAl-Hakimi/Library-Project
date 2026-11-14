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

namespace LibraryManagment.UI.Customers.Forms
{
    public partial class AddUpdateCustomerForm : Form
    {
        int ?_CustomerID = null;

        CustomerDTO customer = null;

        enum enMode
        {
            AddNew = 1,
            Update = 2
        }
        enMode _Mode = enMode.AddNew;
        public AddUpdateCustomerForm()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }

        public AddUpdateCustomerForm(int? CustomerID)
        {
            InitializeComponent();
            _Mode = enMode.Update;
            _CustomerID = CustomerID;
        }

        

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LoadInfo()
        {
            lTitle.Text = "Update Customer";

            customer = CustomerService.GetCustomerByID(_CustomerID.Value);
            
            lCustomerID.Text = customer.CustomerID.ToString();
            txtFirstName.Text = customer.FullName;
            txtPhone.Text = customer.Phone;
            txtEmail.Text = customer.Email;
            chkIsActive.Checked = customer.IsActive;

        }
        private void AddUpdateCustomerForm_Load(object sender, EventArgs e)
        {
            lTitle.Text = "Add New Customer";
            
            if (_Mode == enMode.Update) 
                LoadInfo();
            else
            {
                customer = new CustomerDTO();
            }


        }

        private void txtFirstName_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(txtFirstName.Text))
            {
                errorProvider1.SetError(txtFirstName, "First name is required.");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtFirstName, null);
                e.Cancel = false;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren())
                return;

            customer.FullName = txtFirstName.Text;
            customer.Phone = txtPhone.Text;
            customer.Email = txtEmail.Text;
            customer.IsActive = chkIsActive.Checked;

            if (_Mode == enMode.AddNew)
            {
                int? customerID = CustomerService.Create(customer);
                if (customerID.HasValue)
                {
                    MessageBox.Show("Customer created successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    lCustomerID.Text = customer.CustomerID.ToString();
                    return;
                }
                else
                    MessageBox.Show("Failed to create customer.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
            else
            {
              if  (CustomerService.Update(customer))
                {
                    MessageBox.Show("Customer updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                else
                    MessageBox.Show("Failed to update customer.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
