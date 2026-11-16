using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LibraryManagment.DTO;
using LibraryManagment.UI.Global;
namespace LibraryManagment.UI.Loans.Forms
{
    public partial class LoanEditorForm : Form
    {

        enum enFormMode {enAddNew=1,enUpdate=2 };

        private enFormMode _Mode=enFormMode.enAddNew;

        private int? _LoanID = null;

        private int? CustomerID = null;

        private int? CopyID = null;


        public LoanEditorForm()
        {
            InitializeComponent();
            HeaderMovmentHelper movmentHelper = new HeaderMovmentHelper(this);
            pnlHeader.MouseDown +=movmentHelper.pnlContent_MouseDown;

            _Mode=enFormMode.enAddNew;

        }

        public LoanEditorForm(int LoanID)
        {
            InitializeComponent();

            _Mode = enFormMode.enUpdate;
            _LoanID = LoanID;
        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LoanEditorForm_Load(object sender, EventArgs e)
        {
            HeaderMovmentHelper movmentHelper = new HeaderMovmentHelper(this);
            pnlHeader.MouseDown +=movmentHelper.pnlContent_MouseDown;

            lblTitle.Text = "Add Loan";
            this.Text = lblTitle.Text;

            _ResetForm();

            if (_Mode == enFormMode.enAddNew)
                return;

            
            if(_LoanID==null)
            {
                this.Enabled = false;
                MessageBox.Show("Error While Loading LoanID (ID Was Null)", "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            LoanDTO LoanData = BLL.LoanService.GetLoanByID(_LoanID.Value);

            if(LoanData==null)
            {
                this.Enabled = false;
                MessageBox.Show("Error While Loading LoanData From Database", "Database Error");
                this.Close();
                return;
            }

            lblTitle.Text = "Update Loan";
            this.Text = lblTitle.Text;
            btnSave.Text = "Update";

            lblCustomerInfo.Text = $"Selected CustomerID : {LoanData.CustomerID}";
            lblBookInfo.Text = $"Selected CopyID : {LoanData.CopyID}";
            lblBookInfo.Visible = true;
            lblCustomerInfo.Visible = true;

            dtpBorrowDate.Value = LoanData.BorrowDate;
            dtpDueDate.Value = LoanData.DueDate;

            txtLoanFee.Text = LoanData.LoanFee.ToString();
        
        }

        private void _ResetForm()
        {
            dtpBorrowDate.MinDate= DateTime.Now;
            dtpDueDate.MinDate= DateTime.Now;
            lblCustomerInfo.Visible = false;
            lblBookInfo.Visible = false;



        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            LoanDTO LoanData=new LoanDTO();

            if(CustomerID==null)
            {
                MessageBox.Show("Select Customer First", "No Customer Selected",MessageBoxButtons.OK,MessageBoxIcon.Information);
                return;
            }

            if(CopyID==null)
            {
                MessageBox.Show("Select Book First", "No BookCopy Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }


            LoanData.CustomerID = CustomerID.Value;
            LoanData.CopyID= CopyID.Value;
            LoanData.LoanFee = Convert.ToDecimal(txtLoanFee.Text);
            LoanData.BorrowDate = dtpBorrowDate.Value;
            LoanData.DueDate = dtpDueDate.Value;
            LoanData.UserID = Global.clsGlobal.CurrentUser.UserID;
            

            if(_Mode==enFormMode.enAddNew)
            {
                _LoanID=BLL.LoanService.CreateLoan(LoanData);
                if (_LoanID != null)
                    MessageBox.Show($"Loan Created Successfully With ID : {_LoanID}", "Created", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show($"Error While Creating New Loan","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);

                this.Close();

            }
            else
            {
                if (BLL.LoanService.UpdateLoan(LoanData))
                    MessageBox.Show("Updated Successsfully", "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Error While Updateing", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void btnSelectCustomer_Click(object sender, EventArgs e)
        {

        }

        private void btnSelectBookCopy_Click(object sender, EventArgs e)
        {

        }
    }
}
