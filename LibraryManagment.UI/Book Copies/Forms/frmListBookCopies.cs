using LibraryManagment.BLL;
using LibraryManagment.DTO.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagment.UI.Book_Copies.Forms
{
    public partial class frmListBookCopies : Form
    {
        private DataTable _dtBookCopies = BookCopyService.GetAllBookCopies();

        public frmListBookCopies()
        {
            InitializeComponent();
        }

        private void frmListBookCopies_Load(object sender, EventArgs e)
        {
            RefreshBookList();
        }

        private void RefreshBookList()
        {
            _dtBookCopies = BookCopyService.GetAllBookCopies();

            dgvBookCopies.DataSource = _dtBookCopies;
            lblRecordsCount.Text = dgvBookCopies.Rows.Count.ToString();

            if (dgvBookCopies.Rows.Count > 0)
            {
                dgvBookCopies.Columns[0].HeaderText = "Copy ID";
                dgvBookCopies.Columns[0].Width = 120;

                dgvBookCopies.Columns[1].HeaderText = "Book ID";
                dgvBookCopies.Columns[1].Width = 200;
 
                dgvBookCopies.Columns[2].HeaderText = "Barcode";
                dgvBookCopies.Columns[2].Width = 150;

                dgvBookCopies.Columns[3].HeaderText = "BookStatus";
                dgvBookCopies.Columns[3].Width = 200;

                dgvBookCopies.RowTemplate.Height = 30;
            }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
