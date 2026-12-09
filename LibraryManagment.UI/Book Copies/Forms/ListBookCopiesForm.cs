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
        private DataTable _dtListBookCopies;

        public ListBookCopiesForm()
        {
            InitializeComponent();
        }

        private void frmListBookCopies_Load(object sender, EventArgs e)
        {
            _RefreshBookCopiesList();
        }

        private void _RefreshBookCopiesList()
        {
            _dtListBookCopies = BookCopyService.GetAllBookCopies_View();

            dgvListBookCopies.DataSource = _dtListBookCopies;
            lblRecordsCount.Text = dgvListBookCopies.Rows.Count.ToString();

            if (dgvListBookCopies.Rows.Count > 0)
            {
                dgvListBookCopies.Columns[0].HeaderText = "Copy ID";
                dgvListBookCopies.Columns[0].Width = 100;

                dgvListBookCopies.Columns[1].HeaderText = "Book ID";
                dgvListBookCopies.Columns[1].Width = 100;
 
                dgvListBookCopies.Columns[2].HeaderText = "Barcode";
                dgvListBookCopies.Columns[2].Width = 150;

                dgvListBookCopies.Columns[3].HeaderText = "Title";
                dgvListBookCopies.Columns[3].Width = 180;

                dgvListBookCopies.Columns[4].HeaderText = "ISBN";
                dgvListBookCopies.Columns[4].Width = 180;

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
                _dtListBookCopies.DefaultView.RowFilter = string.Empty;
                UpdateRecordsCount();
            }

        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            string stringColumn = "";
            switch (cbFilter.Text)
            {
                case "Copy ID":
                    stringColumn = "CopyID";
                    break;

                case "Book ID":
                    stringColumn = "BookID";
                    break;

                case "ISBN":
                    stringColumn = "ISBN";
                    break;

                case "Title":
                    stringColumn = "Title";
                    break;

                case "Barcode":
                    stringColumn = "Barcode";
                    break;

                default:
                    stringColumn = "";
                    break;
            }

            if (stringColumn == "" || cbFilter.Text.Trim() == "None")
            {
                _dtListBookCopies.DefaultView.RowFilter = "";
                UpdateRecordsCount();
                return;

            }
            if (stringColumn == "CopyID" || stringColumn == "BookID")
            {
                //in this case we deal with numbers not string.
                if (long.TryParse(txtFilter.Text.Trim(), out long NumericValue))
                    _dtListBookCopies.DefaultView.RowFilter = string.Format("[{0}] = {1}", stringColumn, txtFilter.Text.Trim());

                UpdateRecordsCount();

            }
            else
                _dtListBookCopies.DefaultView.RowFilter = string.Format("{0} LIKE '{1}%'", stringColumn, txtFilter.Text);
            UpdateRecordsCount();

        }

        private void UpdateRecordsCount()
        {
            lblRecordsCount.Text = _dtListBookCopies.DefaultView.Count.ToString();
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            //we allow number selected.
            if (cbFilter.Text == "Copy ID" || cbFilter.Text == "Book ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pbAddBookCopy_Click(object sender, EventArgs e)
        {
            if (dgvListBookCopies.CurrentRow == null)
            {
                MessageBox.Show("Please select a book copy first.");
                return;
            }
            else
            {
                int BookID = (int)dgvListBookCopies.CurrentRow.Cells[1].Value;

                BookCopyEditorForm frm = new BookCopyEditorForm(BookID);
                frm.ShowDialog();

                _RefreshBookCopiesList();
            }
        }

        private void AddTSMI_Click(object sender, EventArgs e)
        {
            if (dgvListBookCopies.CurrentRow == null)
            {
                MessageBox.Show("Please select a book copy first.");
                return;
            }
            else
            {
                int BookID = (int)dgvListBookCopies.CurrentRow.Cells[1].Value;

                BookCopyEditorForm frm = new BookCopyEditorForm(BookID);
                frm.ShowDialog();

                _RefreshBookCopiesList();
            }
        }

        private void EditTSMI_Click(object sender, EventArgs e)
        {
            if (dgvListBookCopies.CurrentRow == null)
            {
                MessageBox.Show("Please select a book copy first.");
                return;
            }
            else
            {
                int BookCopyID = (int)dgvListBookCopies.CurrentRow.Cells[0].Value;
                int BookID = (int)dgvListBookCopies.CurrentRow.Cells[1].Value;

                BookCopyEditorForm frm = new BookCopyEditorForm(BookCopyID, BookID);
                frm.ShowDialog();

                _RefreshBookCopiesList();
            }
        }

        private void DeleteTSMI_Click(object sender, EventArgs e)
        {
            if (dgvListBookCopies.CurrentRow == null)
            {
                MessageBox.Show("Please select a book copy first.");
                return;
            }
            else
            {
                int BookCopyID = (int)dgvListBookCopies.CurrentRow.Cells[0].Value;

                if (MessageBox.Show("Are you sure you want to delete Book Copy[ " + BookCopyID.ToString() + " ]", "Confirm Delete", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)

                {

                    //Perform Delele and refresh
                    if (BookCopyService.DeleteBookCopy(BookCopyID))
                    {
                        MessageBox.Show("Book Copy Deleted Successfully.", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        _RefreshBookCopiesList();
                    }
                    else
                        MessageBox.Show("Book Copy was not deleted because it has data linked to it.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                _RefreshBookCopiesList();
            }
        }

        private void ShowTSMI_Click(object sender, EventArgs e)
        {
            if (dgvListBookCopies.CurrentRow == null)
            {
                MessageBox.Show("Please select a book copy first.");
                return;
            }
            else
            {
                int BookCopyID = (int)dgvListBookCopies.CurrentRow.Cells[0].Value;

                BookCopyInfoForm frm = new BookCopyInfoForm(BookCopyID);
                frm.ShowDialog();
            }
        }

      

        private void dgvListBookCopies_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int BookCopyID = (int)dgvListBookCopies.CurrentRow.Cells[0].Value;
           
            BookCopyInfoForm frm = new BookCopyInfoForm(BookCopyID);
            frm.ShowDialog();
        }
    }
}
