using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagment.UI.Fines.Forms
{
    public partial class FineInformationForm : Form
    {
        private int _FineID;
        public FineInformationForm(int FineID)
        {
            _FineID= FineID;
            InitializeComponent();
            Global.HeaderMovmentHelper movmentHelper=new Global.HeaderMovmentHelper(this);
            this.pnlHeader.MouseDown += movmentHelper.pnlContent_MouseDown;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FineInformationForm_Load(object sender, EventArgs e)
        {
            var FineData = BLL.FineService.GetFineByID(_FineID);

            if (FineData == null)
            {
                MessageBox.Show("Error While Loading Fine Data","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                this.Close();
                return;
            }

            var LoanData = BLL.LoanService.GetLoanByID(FineData.LoanID);
            if (LoanData!=null)
            {
                lblCustomerID.Text =LoanData.CustomerID.ToString() ;
                lblCustomerName.Text=BLL.CustomerService.GetCustomerByID(LoanData.CustomerID).FullName;
                lblLoanID.Text =LoanData.LoanID.ToString() ;
                var BookInfo = BLL.BookService.GetBookByID(BLL.BookCopyService.GetBookCopyByID(LoanData.CopyID).BookID);
                if(BookInfo!=null&&!string.IsNullOrEmpty(BookInfo.ImagePath))
                {
                    pbBookImage.ImageLocation = BookInfo.ImagePath;
                }
            }


            lblFineDate.Text=FineData.CreatedAt.ToShortDateString();
            lblFineStatus.Text = DTO.Enums.FineStatusGetter.GetFineStatusByID((byte)FineData.FineStatus);
            lblAmount.Text = FineData.Amount.ToString();
            lblPayDate.Text = FineData.PayDate.HasValue?FineData.PayDate.Value.ToShortDateString():"Not Paid";
            lblUserID.Text = FineData.PaidUserID?.ToString() ?? "Not Paid";



        }
    }
}
