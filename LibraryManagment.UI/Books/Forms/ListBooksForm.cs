using LibraryManagment.BLL;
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

namespace LibraryManagment.UI.Books
{
    public partial class ListBooksForm : Form
    {
        private DataTable _dtBooks = BookService.GetAllBooks();

        public ListBooksForm()
        {
            InitializeComponent();
        }


        private void frmListBooks_Load(object sender, EventArgs e)
        {
            RefreshBookList();
        }

        private void RefreshBookList()
        {
            _dtBooks = BookService.GetAllBooks();

            dgvBooks.DataSource = _dtBooks;
            lblRecordsCount.Text = dgvBooks.Rows.Count.ToString();

            if (dgvBooks.Rows.Count > 0)
            {
                dgvBooks.Columns[0].HeaderText = "Book ID";
                dgvBooks.Columns[0].Width = 120;

                dgvBooks.Columns[1].HeaderText = "Title";
                dgvBooks.Columns[1].Width = 180;

                dgvBooks.Columns[2].HeaderText = "ISBN";
                dgvBooks.Columns[2].Width = 120;

                dgvBooks.Columns[3].HeaderText = "Category";
                dgvBooks.Columns[3].Width = 100;

                dgvBooks.Columns[4].HeaderText = "Author";
                dgvBooks.Columns[4].Width = 180;

                dgvBooks.Columns[5].HeaderText = "Publication Year";
                dgvBooks.Columns[5].Width = 120;

                dgvBooks.Columns[6].HeaderText = "Publisher";
                dgvBooks.Columns[6].Width = 150;

                dgvBooks.Columns[7].HeaderText = "Description";
                dgvBooks.Columns[7].Width = 200;

                dgvBooks.Columns[8].HeaderText = "Image Path";
                dgvBooks.Columns[8].Width = 200;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pbAddBook_Click(object sender, EventArgs e)
        {
            BookEditorForm frm = new BookEditorForm();
            frm.ShowDialog();
        }

        private void AddTSMI_Click(object sender, EventArgs e)
        {
            BookEditorForm frm = new BookEditorForm();
            frm.ShowDialog();
        }

        private void EditTSMI_Click(object sender, EventArgs e)
        {
            int BookID = (int)dgvBooks.CurrentRow.Cells[0].Value;
            BookEditorForm frm = new BookEditorForm(BookID);
            frm.ShowDialog();
        }

        private void DeleteTSMI_Click(object sender, EventArgs e)
        {

        }

        private void ShowTSMI_Click(object sender, EventArgs e)
        {
            int BookID = (int)dgvBooks.CurrentRow.Cells[0].Value;
            BookInfoForm frm = new BookInfoForm(BookID);
            frm.ShowDialog();
        }
    }
}