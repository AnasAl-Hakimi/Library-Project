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
    public partial class SelectBookCopyForm : Form
    {

        DataTable dtbooks;

        public int? SelectedBookCopyID { get; set; }

        public SelectBookCopyForm()
        {
            InitializeComponent();
            HeaderMovmentHelper movmentHelper = new HeaderMovmentHelper(this);
            pnlHeader.MouseDown += movmentHelper.pnlContent_MouseDown;
        }

        private void SelectBookCopyForm_Load(object sender, EventArgs e)
        {
            cmbSearch.SelectedIndex= 0;
            dtbooks =  BLL.BookCopyService.GetAllBookCopies_View();
            dgvCopies.DataSource = dtbooks;


            if (dgvCopies.RowCount == 0) return;


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            SelectedBookCopyID = (int)dgvCopies.SelectedRows[0].Cells[0].Value;
            this.Close();
        }

        private void cmbSearch_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtSearch.Clear();
        }

        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(cmbSearch.SelectedIndex<2)
              e.Handled = char.IsLetter(e.KeyChar);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
           string column=cmbSearch.Text;
           string value=txtSearch.Text.Trim();
            
            if(column.Contains("ID"))
            {
                if (int.TryParse(value, out int id))
                    dtbooks.DefaultView.RowFilter = $"{column} = {id}";
                else
                    dtbooks.DefaultView.RowFilter = "";

            }
            else
            {
                dtbooks.DefaultView.RowFilter = $"[{column}] LIKE '%{value}%'";
            }

        }
    }
}
