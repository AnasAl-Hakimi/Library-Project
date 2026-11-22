using LibraryManagment.UI.Global;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagment.UI.Loans.Forms
{
    public partial class SelectCustomerForm : Form
    {
        public SelectCustomerForm()
        {
            InitializeComponent();
            HeaderMovmentHelper movmentHelper = new HeaderMovmentHelper(this);
            pnlHeader.MouseDown += movmentHelper.pnlContent_MouseDown;
        }

        public int? SelectedCustomerID { get; set; }


        private void SelectCustomerForm_Load(object sender, EventArgs e)
        {
               dgvCustomers.DataSource = BLL.CustomerService.GetAllCustomers();

            cmbSearch.SelectedIndex = 0;

            if (dgvCustomers.Rows.Count == 0)
            {
                btnSelect.Enabled = false;
                return;

            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            Form frm = new UI.Customers.Forms.AddUpdateCustomerForm();
            frm.ShowDialog();
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            SelectedCustomerID=(int)dgvCustomers.SelectedRows[0].Cells[0].Value;
            this.Close();
        }
    }
}
