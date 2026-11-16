using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LibraryManagment.UI.Global;

namespace LibraryManagment.UI.Loans.Forms
{


    public partial class ListLoansForm : Form
    {


        public ListLoansForm()
        {
            InitializeComponent();
            HeaderMovmentHelper MovementHelper = new HeaderMovmentHelper(this);
            pnlHeader.MouseDown+= MovementHelper.pnlContent_MouseDown;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ListLoansForm_Load(object sender, EventArgs e)
        {
            dgvLoans.DataSource = BLL.LoanService.GetAllLoans();

            if (dgvLoans.Rows.Count <= 0)
            {
                dgvLoans.Visible = false;
                lblNoLoans.Visible = true;
                lblTotalRecords.Visible= false;
                lblCount.Visible= false;
            }

            lblCount.Text = dgvLoans.RowCount.ToString();

        }
    }
}
