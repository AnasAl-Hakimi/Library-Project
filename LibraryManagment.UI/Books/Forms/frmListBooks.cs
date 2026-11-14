using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LibraryManagment.BLL;

namespace LibraryManagment.UI.Books
{
    public partial class frmListBooks : Form
    {
        private DataTable _dtBooks = BookService.GetAllBooks();

        public frmListBooks()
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
                dgvBooks.Columns[6].Width = 180;

                dgvBooks.Columns[7].HeaderText = "Description";
                dgvBooks.Columns[7].Width = 300;

                dgvBooks.RowTemplate.Height = 30;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}