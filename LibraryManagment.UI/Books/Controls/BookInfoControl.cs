using LibraryManagment.BLL;
using LibraryManagment.DTO;
using LibraryManagment.UI.Global_Classes;
using LibraryManagment.UI.Properties;
using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagment.UI.Books.Controls
{
    public partial class BookInfoControl : UserControl
    {
        private int? _BookID = null;
        private BookDTO _Book = null;
        public BookInfoControl()
        {
            InitializeComponent();
        }

        public void LoadInfo(int? bookID)
        {
            _BookID = bookID;

            _Book = BookService.GetBookByID(_BookID.Value);

            if (_Book == null)
            {
                _ResetBookInfo();
                MessageBox.Show("No Book with ID = " + _BookID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            FillBookInfo();

        }

        void FillBookInfo()
        {
            lblBookID.Text = _Book.BookID.ToString();
            lblTitle.Text = _Book.Title;
            lblAuthorName.Text = _Book.AuthorName;
            lblISBN.Text = _Book.ISBN;
            lblCategory.Text = _Book.Category.ToString();
            lblPublisher.Text = _Book.Publisher;
            lblPublicationYear.Text = clsFormat.DateToShort(_Book.PublicationYear).ToString();
            txtDescription.Text = _Book.Description;

            _LoadBookImage();
        }

        private void _LoadBookImage()
        {
            string ImagePath = _Book.ImagePath;

            if (!string.IsNullOrEmpty(ImagePath))
            {
                if (File.Exists(ImagePath))
                    pbBookImage.ImageLocation = ImagePath;
                //else
                //    MessageBox.Show("Could not find this image: = " + ImagePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void _ResetBookInfo()
        {
            lblBookID.Text = "[???]";
            lblTitle.Text = "[???]";
            lblAuthorName.Text = "[???]";
            lblISBN.Text = "[???]";
            lblCategory.Text = "[???]";
            lblPublisher.Text = "[???]";
            lblPublicationYear.Text = "[???]";
            txtDescription.Text = "[???]";

        }

       
    }
}
