using LibraryManagment.BLL;
using LibraryManagment.DTO;
using LibraryManagment.UI.Loans.Forms;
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
    public partial class ListCustomersForm : Form
    {
        DataTable _dtListCustomer;
        public ListCustomersForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ListCustomersForm_Load(object sender, EventArgs e)
        {
            cbFilter.SelectedIndex = 0;
            _dtListCustomer = CustomerService.GetAllCustomers();
            dgvListCustomers.DataSource = _dtListCustomer;
            if (dgvListCustomers.Rows.Count > 0)
            {
                dgvListCustomers.Columns[0].HeaderText = "Customer ID";
                dgvListCustomers.Columns[0].Width = 80;

                dgvListCustomers.Columns[1].HeaderText = "Customer Name";
                dgvListCustomers.Columns[1].Width = 200;

                dgvListCustomers.Columns[2].HeaderText = "Phone";
                dgvListCustomers.Columns[2].Width = 100;

                dgvListCustomers.Columns[3].HeaderText = "Email";
                dgvListCustomers.Columns[3].Width = 150;

                dgvListCustomers.Columns[4].HeaderText = "Registration Date";
                dgvListCustomers.Columns[4].Width = 150;

                dgvListCustomers.Columns[5].HeaderText = "Is Active";
                dgvListCustomers.Columns[5].Width = 80;
            }

            lRecordCustomers.Text = dgvListCustomers.Rows.Count.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddUpdateCustomerForm addCustomerForm = new AddUpdateCustomerForm();
            addCustomerForm.ShowDialog();
            ListCustomersForm_Load(null, null);
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cbFilter.Text == "None")
            {
                txtFilter.Visible = false;
                cbIsActive.Visible = false;
                txtFilter.Text = "";
            }


            if (cbFilter.Text == "Full Name")
            {
                txtFilter.Visible = true;
                cbIsActive.Visible = false;
                txtFilter.Text = "";
            }
                
            if(cbFilter.Text == "Is Active")
            {
                txtFilter.Visible = false;
                cbIsActive.Visible = true;
                cbIsActive.SelectedIndex = 0;
            }

        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            string stringColumn = "";
            switch (cbFilter.Text)
            {   
                case "Full Name":
                    stringColumn = "FullName";
                    break;
                default:
                    stringColumn = "";
                    break;
            }

            if(stringColumn == "" || cbFilter.Text.Trim() == "None")
            {
                _dtListCustomer.DefaultView.RowFilter = "";
                lRecordCustomers.Text = dgvListCustomers.Rows.Count.ToString();
                return;
            }

            _dtListCustomer.DefaultView.RowFilter = string.Format("{0} LIKE '{1}%'", stringColumn, txtFilter.Text);
            lRecordCustomers.Text = dgvListCustomers.Rows.Count.ToString();
        }

        private void addCustomerToolStripMenuItem_Click(object sender, EventArgs e)
        {

            AddUpdateCustomerForm addCustomerForm = new AddUpdateCustomerForm();
            addCustomerForm.ShowDialog();
            ListCustomersForm_Load(null, null);

        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvListCustomers.CurrentRow == null) return;

            int? CustomerID = (int)dgvListCustomers.CurrentRow.Cells[0].Value;
            CustomerInfoForm customerInfoForm = new CustomerInfoForm(CustomerID);
            customerInfoForm.ShowDialog();
        }

        private void editCustomerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvListCustomers.CurrentRow == null) return;

            int? CustomerID = (int)dgvListCustomers.CurrentRow.Cells[0].Value;
            AddUpdateCustomerForm addCustomerForm = new AddUpdateCustomerForm(CustomerID);
            addCustomerForm.ShowDialog();
            ListCustomersForm_Load(null, null);

        }

        private void sendEmailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("The feature is not implement yet", "Not ready", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        }

        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            string stringCulomn = "IsActive";
            string stringValue = "";

            switch (cbIsActive.Text)
            {
                case "All":
                    stringValue = "All";
                    break;
                case "Yes":
                    stringValue = "1";
                    break;
                case "No":
                    stringValue = "0";
                    break;
            }

            if (stringValue == "All")
                _dtListCustomer.DefaultView.RowFilter = "";
            else
                _dtListCustomer.DefaultView.RowFilter = string.Format("[{0}]={1}", stringCulomn, stringValue);

            lRecordCustomers.Text = dgvListCustomers.Rows.Count.ToString();

        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            if (dgvListCustomers.CurrentRow == null) return;

            bool IsActive = Convert.ToBoolean(dgvListCustomers.CurrentRow.Cells[5].Value);

            ActiveCustomerToolStripMenuItem.Text = IsActive == true ? "DeActive Customer" : "Active Customer";
            
            bookToolStripMenuItem.Enabled = IsActive == true ? true : false;

        }

        private void ActiveCustomerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(dgvListCustomers.CurrentRow == null) return;

            if (MessageBox.Show("Are you sure you want to change the status of this customer?", "Confirm Status Change",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            int customerID = (int)dgvListCustomers.CurrentRow.Cells[0].Value;
            CustomerDTO user = CustomerService.GetCustomerByID(customerID);
            if (user != null) {
                user.IsActive = !user.IsActive;
                CustomerService.Update(user);
                ListCustomersForm_Load(null, null);

            }
        }

        private void LoanToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvListCustomers.CurrentRow == null) return;

            int? CustomerID = (int)dgvListCustomers.CurrentRow.Cells[0].Value;
            LoanEditorForm frm = new LoanEditorForm(customerID: CustomerID);
            frm.ShowDialog();
        }

        private void dgvListCustomers_DoubleClick(object sender, EventArgs e)
        {
            if (dgvListCustomers.CurrentRow == null) return;

            int? CustomerID = (int)dgvListCustomers.CurrentRow.Cells[0].Value;
            CustomerInfoForm customerInfoForm = new CustomerInfoForm(CustomerID);
            customerInfoForm.ShowDialog();
        }
    }
}
