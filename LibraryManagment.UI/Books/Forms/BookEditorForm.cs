using LibraryManagment.BLL;
using LibraryManagment.DTO;
using LibraryManagment.UI.Global;
using LibraryManagment.UI.Global_Classes;
using LibraryManagment.UI.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagment.UI.Books.Forms
{
    public partial class BookEditorForm : Form
    {
        public delegate void DataBackEventHandler(object sender, int BookID);

        public event DataBackEventHandler DataBack;

        enum enMode
        {
            AddNew = 1,
            Update = 2
        }
        enMode _Mode = enMode.AddNew;

        private int? _BookID = null;
        private BookDTO _Book = null;

        public BookEditorForm()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }

        public BookEditorForm(int BookID)
        {
            InitializeComponent();
            _BookID = BookID;
            _Mode = enMode.Update;

        }

        private void _ResetDefualtValues()
        {
            _FillCategoriesInComoboBox();

            if (_Mode == enMode.AddNew)
            {
                lblTitle.Text = "Add New Book";
                _Book = new BookDTO();
            }
            else
            {
                lblTitle.Text = "Edit Book";
            }

            llRemoveImage.Visible = (pbBookImage.ImageLocation != null);

            dtpPublicationYear.MaxDate = DateTime.Now;

            txtISBN.Text = "";
            txtAuthorName.Text = "";
            txtPublisher.Text = "";
            txtTitle.Text = "";
            cbCategory.SelectedIndex = 0;
            txtDescription.Text = "";


        }


        private void _FillCategoriesInComoboBox()
        {
            cbCategory.Items.Clear();

            foreach (DTO.Enums.BookCategory Category in Enum.GetValues(typeof(DTO.Enums.BookCategory)))
            {
                cbCategory.Items.Add(Category);
            }
            if (cbCategory.Items.Count > 0)
            {
                cbCategory.SelectedIndex = 0;
            }
        }



        private void frmAddUpdateBook_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();

            if (_Mode == enMode.Update)
                _LoadData();
        }


        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void llSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // Process the selected file
                string selectedFilePath = openFileDialog1.FileName;
                pbBookImage.Load(selectedFilePath);
                llRemoveImage.Visible = true;
                // ...
            }
        }

        private void _LoadData()
        {

            _Book = BookService.GetBookByID(_BookID.Value);

            if (_Book == null)
            {
                MessageBox.Show("No Person with ID = " + _BookID.Value, "Person Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
                return;
            }

            lblBookID.Text = _BookID.ToString();

            txtAuthorName.Text = _Book.AuthorName;
            txtISBN.Text = _Book.ISBN;
            txtPublisher.Text = _Book.Publisher;
            txtTitle.Text = _Book.Title;
            txtDescription.Text = _Book.Description;
            cbCategory.Text = _Book.Category.ToString();

            if (_Book.PublicationYear.HasValue)
            {
                dtpPublicationYear.Value = new DateTime(_Book.PublicationYear.Value, 1, 1);
            }
            else
            {
                dtpPublicationYear.Value = DateTime.Now;
            }

            if (_Book.ImagePath != "")
            {
                pbBookImage.ImageLocation = _Book.ImagePath;

            }

            llRemoveImage.Visible = (_Book.ImagePath != "");

        }

        private bool _HandleBookImage()
        {
            if (_Book.ImagePath != pbBookImage.ImageLocation)
            {
                if (_Book.ImagePath != "")
                {
                    //first we delete the old image from the folder in case there is any.

                    try
                    {
                        File.Delete(_Book.ImagePath);
                    }
                    catch (IOException)
                    {
                        // We could not delete the file.
                        //log it later   
                    }
                }

                if (pbBookImage.ImageLocation != null)
                {
                    //then we copy the new image to the image folder after we rename it
                    string SourceImageFile = pbBookImage.ImageLocation.ToString();

                    if (clsUtil.CopyImageToProjectImagesFolder(ref SourceImageFile))
                    {
                        pbBookImage.ImageLocation = SourceImageFile;
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Error Copying Image File", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }

            }

            return true;
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid.","Validation Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }

            _Book.AuthorName = txtAuthorName.Text.Trim();
            _Book.ISBN = string.IsNullOrWhiteSpace(txtISBN.Text)? null: txtISBN.Text.Trim();
            _Book.Publisher = string.IsNullOrWhiteSpace(txtPublisher.Text) ? null: txtPublisher.Text.Trim();
            _Book.Title = txtTitle.Text.Trim();
            _Book.Description = string.IsNullOrWhiteSpace(txtDescription.Text)? null: txtDescription.Text.Trim();
            _Book.Category =(DTO.Enums.BookCategory)cbCategory.SelectedItem;
            _Book.PublicationYear = (short)dtpPublicationYear.Value.Year;

            if (!_HandleBookImage())
            {
                return;
            }

            _Book.ImagePath = string.IsNullOrWhiteSpace(pbBookImage.ImageLocation)? null : pbBookImage.ImageLocation;

            if (_Mode == enMode.AddNew)
            {
                int? newBookID = BookService.CreateBook(_Book);

                if (newBookID.HasValue)
                {
                    _Book.BookID = newBookID.Value;
                    _BookID = newBookID.Value;
                    lblBookID.Text = newBookID.Value.ToString();

                    MessageBox.Show("Book Added Successfully.","Saved", MessageBoxButtons.OK,MessageBoxIcon.Information);

                    _Mode = enMode.Update;
                    lblTitle.Text = "Edit Book";

                    DataBack?.Invoke(this, _Book.BookID);

                }
                else
                {
                    MessageBox.Show( "The book Was Not Saved.","Error", MessageBoxButtons.OK,MessageBoxIcon.Error);
                }
            }
            else
            {
                bool isUpdated = BookService.UpdateBook(_Book);

                if (isUpdated)
                {
                    MessageBox.Show("Book Updated Successfully.","Saved",MessageBoxButtons.OK,MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show( "The Book Was Not Updated.","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                }
            }
            this.Close();
        }

        private void llRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pbBookImage.ImageLocation = null;
            llRemoveImage.Visible = false;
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
    }
}
