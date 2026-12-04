using LibraryManagment.BLL;
using LibraryManagment.DTO.Enums;
using LibraryManagment.UI.Books.Forms;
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
    public partial class ListBookCopiesForm : Form
    {
        private DataTable _dtBookCopies = BookCopyService.GetAllBookCopies_View();

        public ListBookCopiesForm()
        {
            InitializeComponent();
        }

        private void frmListBookCopies_Load(object sender, EventArgs e)
        {
            RefreshBookList();
        }

        private void RefreshBookList()
        {
            _dtBookCopies = BookCopyService.GetAllBookCopies_View();

            dgvBookCopies.DataSource = _dtBookCopies;
            lblRecordsCount.Text = dgvBookCopies.Rows.Count.ToString();

            if (dgvBookCopies.Rows.Count > 0)
            {
                dgvBookCopies.Columns[0].HeaderText = "Copy ID";
                dgvBookCopies.Columns[0].Width = 100;

                dgvBookCopies.Columns[1].HeaderText = "Book ID";
                dgvBookCopies.Columns[1].Width = 100;
 
                dgvBookCopies.Columns[2].HeaderText = "Barcode";
                dgvBookCopies.Columns[2].Width = 150;

                dgvBookCopies.Columns[3].HeaderText = "Title";
                dgvBookCopies.Columns[3].Width = 180;

                dgvBookCopies.Columns[4].HeaderText = "ISBN";
                dgvBookCopies.Columns[4].Width = 180;

            }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pbAddBookCopy_Click(object sender, EventArgs e)
        {
            BookCopyEditorForm frm = new BookCopyEditorForm();
            frm.ShowDialog();
        }

        private void AddTSMI_Click(object sender, EventArgs e)
        {
            BookCopyEditorForm frm = new BookCopyEditorForm();
            frm.ShowDialog();
        }

        private void EditTSMI_Click(object sender, EventArgs e)
        {
            int BookCopyID = (int)dgvBookCopies.CurrentRow.Cells[0].Value;
            BookCopyEditorForm frm = new BookCopyEditorForm(BookCopyID);
            frm.ShowDialog();
        }

        private void DeleteTSMI_Click(object sender, EventArgs e)
        {

        }

        private void ShowTSMI_Click(object sender, EventArgs e)
        {
            int BookCopyID = (int)dgvBookCopies.CurrentRow.Cells[0].Value;
            BookCopyInfoForm frm = new BookCopyInfoForm(BookCopyID);
            frm.ShowDialog();
        }

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
