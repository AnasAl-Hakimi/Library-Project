using LibraryManagment.BLL;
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
    public partial class LoanHistoryControl : UserControl
    {
        DataTable _dtLoanHistory;
        public LoanHistoryControl()
        {
            InitializeComponent();
        }

       public void LoadLoanHistory(int? customerID)
        {
            if (customerID == null)
            {
                MessageBox.Show("Customer ID is null. Cannot load loan history.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _dtLoanHistory = LoanService.GetLoansByCustomerID(customerID);

            dgvLoansHistory.DataSource = _dtLoanHistory;

            if (dgvLoansHistory.RowCount >0)
            {

                dgvLoansHistory.Columns[0].HeaderText = "Loan ID";
                dgvLoansHistory.Columns[0].Width = 30;
                dgvLoansHistory.Columns[1].HeaderText = "Book Title";
                dgvLoansHistory.Columns[1].Width = 150;
                dgvLoansHistory.Columns[2].HeaderText = "ISBN";
                dgvLoansHistory.Columns[2].Width = 100;
                dgvLoansHistory.Columns[3].HeaderText = "Barcode";
                dgvLoansHistory.Columns[3].Width = 100;
                dgvLoansHistory.Columns[4].HeaderText = "Borrow Date";
                dgvLoansHistory.Columns[4].Width = 100;
                dgvLoansHistory.Columns[5].HeaderText = "Return Date";
                dgvLoansHistory.Columns[5].Width = 100;
                dgvLoansHistory.Columns[6].HeaderText = "Loan Fee";
                dgvLoansHistory.Columns[6].Width = 100;
                dgvLoansHistory.Columns[7].HeaderText = "Book Status";
                dgvLoansHistory.Columns[7].Width = 100;

                lblRecords.Text = $"Total Records: {dgvLoansHistory.RowCount}";

            }



        }

    }
}
