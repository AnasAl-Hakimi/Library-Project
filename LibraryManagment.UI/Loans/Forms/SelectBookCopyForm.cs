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


        public int? SelectedBookCopyID { get; set; }

        public SelectBookCopyForm()
        {
            InitializeComponent();
            HeaderMovmentHelper movmentHelper = new HeaderMovmentHelper(this);
            pnlHeader.MouseDown += movmentHelper.pnlContent_MouseDown;
        }

        private void SelectBookCopyForm_Load(object sender, EventArgs e)
        {
            dgvCopies.DataSource = BLL.BookCopyService.GetAllBookCopies();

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
    }
}
