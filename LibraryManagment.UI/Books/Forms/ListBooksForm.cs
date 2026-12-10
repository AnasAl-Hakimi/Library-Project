using LibraryManagment.BLL;
using LibraryManagment.DTO;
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
        public delegate void DataBackEventHandler(object sender, int BookID);

        public event DataBackEventHandler DataBack;

        private DataTable _dtListBooks;

        public ListBooksForm()
        {
            InitializeComponent();
        }


        private void frmListBooks_Load(object sender, EventArgs e)
        {
            _RefreshBooksList();
        }

        private void _RefreshBooksList()
        {
            _dtListBooks = BookService.GetAllBooks();

            dgvListBooks.DataSource = _dtListBooks;
            lblRecordsCount.Text = dgvListBooks.Rows.Count.ToString();

            if (dgvListBooks.Rows.Count > 0)
            {
                dgvListBooks.Columns[0].HeaderText = "Book ID";
                dgvListBooks.Columns[0].Width = 120;

                dgvListBooks.Columns[1].HeaderText = "Title";
                dgvListBooks.Columns[1].Width = 180;

                dgvListBooks.Columns[2].HeaderText = "ISBN";
                dgvListBooks.Columns[2].Width = 120;

                dgvListBooks.Columns[3].HeaderText = "Category";
                dgvListBooks.Columns[3].Width = 100;

                dgvListBooks.Columns[4].HeaderText = "Author Name";
                dgvListBooks.Columns[4].Width = 180;

                dgvListBooks.Columns[5].HeaderText = "Publication Year";
                dgvListBooks.Columns[5].Width = 120;

                dgvListBooks.Columns[6].HeaderText = "Publisher";
                dgvListBooks.Columns[6].Width = 150;

                dgvListBooks.Columns[7].HeaderText = "Description";
                dgvListBooks.Columns[7].Width = 200;

                dgvListBooks.Columns[8].HeaderText = "Image Path";
                dgvListBooks.Columns[8].Width = 200;
            }
        }
     
        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {

            txtFilter.Clear();

            txtFilter.Visible = cbFilter.Text != "None";

            if (txtFilter.Visible)
            {
                txtFilter.Focus();
            }
            else
            {
                _dtListBooks.DefaultView.RowFilter = string.Empty;
                UpdateRecordsCount();
            }

        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            string stringColumn = "";
            switch (cbFilter.Text)
            {
                case "Book ID":
                    stringColumn = "BookID";
                    break;

                case "ISBN":
                    stringColumn = "ISBN";
                    break;

                case "Title":
                    stringColumn = "Title";
                    break;

                case "Author Name":
                    stringColumn = "AuthorName";
                    break;

                case "Publisher":
                    stringColumn = "Publisher";
                    break;

                default:
                    stringColumn = "";
                    break;
            }

            if (stringColumn == "" || cbFilter.Text.Trim() == "None")
            {
                _dtListBooks.DefaultView.RowFilter = "";
                UpdateRecordsCount();
                return;

            }
            if (stringColumn == "BookID")
            {   
                //in this case we deal with numbers not string.
                if (long.TryParse(txtFilter.Text.Trim(), out long NumericValue))
                _dtListBooks.DefaultView.RowFilter = string.Format("[{0}] = {1}", stringColumn, txtFilter.Text.Trim());

                UpdateRecordsCount();

            }
            else
                _dtListBooks.DefaultView.RowFilter = string.Format("{0} LIKE '{1}%'", stringColumn, txtFilter.Text);
                UpdateRecordsCount();

        }
       
        private void UpdateRecordsCount()
        {
            lblRecordsCount.Text = _dtListBooks.DefaultView.Count.ToString();
        }
     
        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            //we allow number selected.
            if (cbFilter.Text == "Book ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pbAddBook_Click(object sender, EventArgs e)
        {
            BookEditorForm frm = new BookEditorForm();
            frm.ShowDialog();

            _RefreshBooksList();

        }

        private void AddTSMI_Click(object sender, EventArgs e)
        {
            BookEditorForm frm = new BookEditorForm();
            frm.ShowDialog();

            _RefreshBooksList();
        }

        private void EditTSMI_Click(object sender, EventArgs e)
        {
            int BookID = (int)dgvListBooks.CurrentRow.Cells[0].Value;
            BookEditorForm frm = new BookEditorForm(BookID);
            frm.ShowDialog();

            _RefreshBooksList();

        }

        private void DeleteTSMI_Click(object sender, EventArgs e)
        {
            int BookID = (int)dgvListBooks.CurrentRow.Cells[0].Value;

            if (MessageBox.Show("Are you sure you want to delete book [ " + BookID.ToString() + " ]", "Confirm Delete", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)

            {

                //Perform Delele and refresh
                if (BookService.DeleteBook(BookID))
                {
                    MessageBox.Show("Book Deleted Successfully.", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _RefreshBooksList();
                }
                else
                    MessageBox.Show("Book was not deleted because it has data linked to it.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            _RefreshBooksList();

        }

        private void ShowTSMI_Click(object sender, EventArgs e)
        {
            int BookID = (int)dgvListBooks.CurrentRow.Cells[0].Value;
            BookInfoForm frm = new BookInfoForm(BookID);
            frm.ShowDialog();
        }

        private void dgvListBooks_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int BookID = (int)dgvListBooks.CurrentRow.Cells[0].Value;
            BookInfoForm frm = new BookInfoForm(BookID);
            frm.ShowDialog();
        }

        private void ListBooksForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            int BookID = (int)dgvListBooks.CurrentRow.Cells[0].Value;

            DataBack?.Invoke(this, BookID);

        }
    }
}