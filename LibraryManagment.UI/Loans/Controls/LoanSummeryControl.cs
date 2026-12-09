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

namespace LibraryManagment.UI.Loans.Controls
{
    public partial class LoanSummeryControl : UserControl
    {

        public LoanDTO LoanData { get; set; }

        public LoanSummeryControl(LoanDTO loanDTO)
        {
            InitializeComponent();
            this.LoanData = loanDTO;
        }

        public LoanSummeryControl()
        {
            InitializeComponent();
        }



        public void LoadLoanData(LoanDTO loanData)
        {
            this.LoanData=loanData;
            LoanSummeryControl_Load(this, null);
        }

        private void LoanSummeryControl_Load(object sender, EventArgs e)
        {
            if(LoanData== null)
            {
                pnlContent.Enabled=false;
                return;
            }


            lblCustomerID.Text=LoanData.CustomerID.ToString();
            lblCopyID.Text=LoanData.CopyID.ToString();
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
