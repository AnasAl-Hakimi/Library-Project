using LibraryManagment.BLL;
using LibraryManagment.DTO;
using LibraryManagment.UI.Books;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagment.UI.Book_Copies.Forms
{
    public partial class BookCopyEditorForm : Form
    {
        public delegate void DataBackEventHandler(object sender, int BookCopyID);

        public event DataBackEventHandler DataBack;


        private int? _BookCopyID = null;
        private int? _BookID = null;
        private BookCopyDTO _BookCopy = null;


        enum enMode
        {
            AddNew = 1,
            Update = 2
        }
        enMode _Mode = enMode.AddNew;

        public BookCopyEditorForm()
        {
            InitializeComponent();

            _Mode = enMode.AddNew;
        }

        public BookCopyEditorForm(int bookCopyID)
        {
            InitializeComponent();
            _BookCopyID = bookCopyID;

            _Mode = enMode.Update;

        }


        private void _ResetDefualtValues()
        {
            _FillStatusesInComoboBox();

            if (_Mode == enMode.AddNew)
            {
                lblTitle.Text = "Add New Book Copy";
                _BookCopy = new BookCopyDTO();
              
                lblBookID.Text = "[???]"; ;
            }
            else
            {
                lblTitle.Text = "Edit Book Copy";
            }

            txtBarcode.Text = "";
            cbStatus.SelectedIndex = 0;
        }



        private void _FillStatusesInComoboBox()
        {
            cbStatus.Items.Clear();

            foreach (DTO.Enums.BookStatus Status in Enum.GetValues(typeof(DTO.Enums.BookStatus)))
            {
                cbStatus.Items.Add(Status);
            }
            if (cbStatus.Items.Count > 0)
            {
                cbStatus.SelectedIndex = 0;
            }
        }
  

        private void _LoadData()
        {

            _BookCopy = BookCopyService.GetBookCopyByID(_BookCopyID.Value);

            if (_BookCopy == null)
            {
                MessageBox.Show("No Book Copy with ID = " + _BookCopyID.Value, "Book Copy Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
                return;
            }

            lblCopyID.Text =  _BookCopy.CopyID.ToString();
            lblBookID.Text = _BookCopy.BookID.ToString();
            txtBarcode.Text = _BookCopy.Barcode;
            cbStatus.SelectedItem = _BookCopy.BookStatus;

        }

     
        private void ValidateEmptyTextBox(object sender, CancelEventArgs e)
        {

            // First: set AutoValidate property of your Form to EnableAllowFocusChange in designer 
            TextBox Temp = ((TextBox)sender);
            if (string.IsNullOrEmpty(Temp.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(Temp, "This field is required!");
            }
            else
            {
                //e.Cancel = false;
                errorProvider1.SetError(Temp, null);
            }

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _BookCopy.Barcode = string.IsNullOrWhiteSpace(txtBarcode.Text) ? null : txtBarcode.Text.Trim();
            _BookCopy.BookStatus = (DTO.Enums.BookStatus)cbStatus.SelectedItem;

          
            if (_Mode == enMode.AddNew)
            {
                _BookCopy.BookID = _BookID.Value;

                int? newBookCopyID = BookCopyService.CreateBookCopy(_BookCopy);

                if (newBookCopyID.HasValue)
                {
                    _BookCopy.CopyID = newBookCopyID.Value;
                    _BookCopyID = newBookCopyID.Value;
                    lblCopyID.Text = newBookCopyID.Value.ToString();

                    MessageBox.Show("Book Copy Added Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    _Mode = enMode.Update;
                    lblTitle.Text = "Edit Book Copy";

                    DataBack?.Invoke(this, _BookCopy.CopyID);

                }
                else
                {
                    MessageBox.Show("The Book Copy Was Not Saved.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                bool isUpdated = BookCopyService.UpdateBookCopy(_BookCopy);

                if (isUpdated)
                {
                    MessageBox.Show("Book Copy Updated Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("The Book Copy Was Not Updated.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            this.Close();

        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BookCopyEditorForm_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();

            if (_Mode == enMode.Update)
                _LoadData();
        }

        private void btnSelectBookID_Click(object sender, EventArgs e)
        {

            ListBooksForm frm = new ListBooksForm();
            frm.DataBack += Frm_DataBack;
          
            frm.ShowDialog();
           
        }

        private void Frm_DataBack(object sender, int BookID)
        {
            _BookID = BookID;
            lblBookID.Text = _BookID.ToString();

        }

       
    }
}
