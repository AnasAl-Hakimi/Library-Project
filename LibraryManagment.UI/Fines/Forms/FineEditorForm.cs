using LibraryManagment.DTO;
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

namespace LibraryManagment.UI.Fines.Forms
{
    public partial class FineEditorForm : Form
    {
        private int? _fineID;
        private int _SelectedLoanID;
        enum enMode { eAddNew,eUpdate}

        private enMode _mode;
        public FineEditorForm()
        {
            InitializeComponent();
            var headerMovementHelper = new HeaderMovmentHelper(this);
            this.pnlHeader.MouseDown += headerMovementHelper.pnlContent_MouseDown;
            _mode = enMode.eAddNew;
        }
        public FineEditorForm(int LoanID,bool IsLoan)
        {
            InitializeComponent();
            if(IsLoan)
            {
                _SelectedLoanID = LoanID;
                btnSelectLoan.Enabled = false;
            }
            var headerMovementHelper = new HeaderMovmentHelper(this);
            this.pnlHeader.MouseDown += headerMovementHelper.pnlContent_MouseDown;
            _mode = enMode.eAddNew;
        }
        public FineEditorForm(int FineID)
        {
            InitializeComponent();
            _fineID = FineID;
            var headerMovementHelper = new HeaderMovmentHelper(this);
            this.pnlHeader.MouseDown += headerMovementHelper.pnlContent_MouseDown;
            _mode = enMode.eUpdate;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FineEditorForm_Load(object sender, EventArgs e)
        {
            dtpFineDate.Value = DateTime.Now;
            dtpPayDate.Value = DateTime.Now;
            cmbStatus.DataSource =new BindingSource(DTO.Enums.FineStatusGetter.GetAllFineStatus(),null);
            cmbStatus.DisplayMember = "Value";
            cmbStatus.ValueMember= "Key";


            if(_mode==enMode.eUpdate)
            {
                if (_fineID == null) return;


                var FineData = BLL.FineService.GetFineByID(_fineID.Value);


                if (FineData == null) return;

                btnSelectLoan.Enabled = false;
                dtpFineDate.Enabled = false;
                _SelectedLoanID = FineData.LoanID;
                dtpFineDate.Value = FineData.CreatedAt;
                cmbStatus.SelectedValue = (int)FineData.FineStatus;
                txtAmount.Text = FineData.Amount.ToString();
                txtReason.Text = FineData.Reason.ToString();

                if(FineData.PayDate!=null)
                {
                    cmbStatus.Enabled = false;
                    cbIsPaid.Enabled = false;
                    dtpPayDate.Value = FineData.PayDate.Value;
                }

                lblTitle.Text = "Update";


            }

        }

        private void cbIsPaid_CheckedChanged(object sender, EventArgs e)
        {
            dtpPayDate.Visible= cbIsPaid.Checked;
            lblPayDateTitle.Visible= cbIsPaid.Checked;
            cmbStatus.Enabled= !cbIsPaid.Checked;
            cmbStatus.SelectedValue=cbIsPaid.Checked?2:1;
        }

        private void txtAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = char.IsLetter(e.KeyChar);
        }

        private void txtAmount_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(txtAmount.Text))
            {
                errorProvider.SetError(txtAmount, "Enter Amount");
                e.Cancel = true;
            }
            else
            {
                if (Convert.ToDecimal(txtAmount.Text) < 1)
                {
                    errorProvider.SetError(txtAmount, "Amount Must Be Greater Than 0");
                    e.Cancel = true;
                }
                else
                {
                    errorProvider.SetError(txtAmount, null);
                    e.Cancel = false;
                }
            }

          
        }

        private void txtReason_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtReason.Text))
            {
                errorProvider.SetError(txtReason, "Enter Reason");
                e.Cancel = true;
            }
            else
            {
                errorProvider.SetError(txtReason, null);
                e.Cancel = false;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren()) return;

            if(_SelectedLoanID<=0)
            { MessageBox.Show("Select Loan First", "Select", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }

            FineDTO fineData= new FineDTO();
            if (_mode == enMode.eAddNew)
            {
                fineData.LoanID = _SelectedLoanID;
                fineData.CreatedAt = dtpFineDate.Value;
            }
            fineData.Amount=Convert.ToDecimal(txtAmount.Text);
            fineData.Reason=txtReason.Text;
            fineData.FineStatus = (DTO.Enums.FineStatus)(Convert.ToByte(cmbStatus.SelectedValue));
            if(cbIsPaid.Checked)
            {
                fineData.PayDate = dtpPayDate.Value;
                fineData.PaidUserID = Global.clsGlobal.CurrentUser.UserID;
            }

            if (_mode==enMode.eAddNew)
            {
               _fineID=BLL.FineService.CreateFine(fineData);
                if( _fineID>0)
                {
                    MessageBox.Show("Fine Created Successfully", "Created", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                    return;
                }
                else
                {
                    MessageBox.Show("Error While Saving Fine Data", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            else
            {
                fineData.LoanID = _SelectedLoanID;
                fineData.FineID = _fineID??-1;
                if(BLL.FineService.UpdateFine(fineData))
                {
                    MessageBox.Show("Fine Updated Successfully", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                    return;
                }
                else
                {
                    MessageBox.Show("Error While Saving Fine Data", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbStatus.SelectedIndex==1)
            {
                cbIsPaid.Checked = true;
            }
            else 
            {
                cbIsPaid.Checked = false;
            }
        }

        private void btnSelectLoan_Click(object sender, EventArgs e)
        {
            using(SelectLoanForm frm=new SelectLoanForm())
            {
                frm.ShowDialog();
                _SelectedLoanID = frm.SelectedLoanID;
                if(_SelectedLoanID>0)
                lblLoanInfo.Visible= true;
                lblLoanInfo.Text = "Selected^";
            }
        }
    }
}
