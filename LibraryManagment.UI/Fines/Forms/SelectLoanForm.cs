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
    public partial class SelectLoanForm : Form
    {
        private DataTable _dtLoans;
        public int SelectedLoanID { get; set; }
        public SelectLoanForm()
        {
            InitializeComponent();
            var headerMovementHelper = new HeaderMovmentHelper(this);
            this.pnlHeader.MouseDown += headerMovementHelper.pnlContent_MouseDown;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SelectLoanForm_Load(object sender, EventArgs e)
        {
            cmbSearch.SelectedIndex = 0;
            _dtLoans = BLL.LoanService.GetAllLoans();
            dgvLoans.DataSource = _dtLoans;

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string column = cmbSearch.Text;
            string value = txtSearch.Text.Trim();

            if (column.Contains("ID"))
            {
                if (int.TryParse(value, out int id))
                    _dtLoans.DefaultView.RowFilter = $"{column} = {id}";
                else
                    _dtLoans.DefaultView.RowFilter = "";

            }
            else
            {
                _dtLoans.DefaultView.RowFilter = $"[{column}] LIKE '%{value}%'";
            }
        }

        private void cmbSearch_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtSearch.Clear();
        }

        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = char.IsLetter(e.KeyChar);
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            this.SelectedLoanID =(int)dgvLoans.SelectedRows[0].Cells[0].Value;
            this.Close();
        }
    }
}
