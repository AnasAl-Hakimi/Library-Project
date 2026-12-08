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
    public partial class LoanInformationForm : Form
    {
        private int _loadID;
        public LoanInformationForm(int LoanID)
        {
            InitializeComponent();
            _loadID= LoanID;
            var headerMovmentHelper = new HeaderMovmentHelper(this);
            this.pnlHeader.MouseDown += headerMovmentHelper.pnlContent_MouseDown;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LoanInformationForm_Load(object sender, EventArgs e)
        {
            if (_loadID <= 0)
            {
                this.Close();
                return;
            }

            var LoanData = BLL.LoanService.GetLoanByID(_loadID);

            if(LoanData == null)
            {
                MessageBox.Show("Error While Loading Loan Data","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                pnlMainContent.Enabled = false;
                return;
            }

            lblCustomerID.Text = LoanData.CustomerID.ToString();
            lblCopyID.Text = LoanData.CopyID.ToString();
            lblCustomerName.Text = BLL.CustomerService.GetCustomerByID(LoanData.CustomerID).FullName;
            var BookData = BLL.BookService.GetBookByID((BLL.BookCopyService.GetBookCopyByID(LoanData.CopyID).BookID));
            if (BookData != null)
            {
                lblBookTitle.Text = BookData.Title;
                pbBookImage.ImageLocation = BookData.ImagePath;
            }

            lblBorrowDate.Text = LoanData.BorrowDate.ToShortDateString();
            lblDueDate.Text = LoanData.DueDate.ToShortDateString();
            lblFee.Text = LoanData.LoanFee.ToString();




        }
    }
}
