using LibraryManagment.BLL;
using LibraryManagment.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagment.UI.Book_Copies.Controls
{
    public partial class BookCopiesInfoControl : UserControl
    {
        private int? _BookCopyID = null;
        private BookCopyDTO _BookCopy = null;


        public BookCopiesInfoControl()
        {
            InitializeComponent();
        }

       public void LoadInfo(int? bookCopyID)
        {
            _BookCopyID = bookCopyID;

            _BookCopy = BookCopyService.GetBookCopyByID(_BookCopyID.Value);

            if (_BookCopy == null)
            {
                _ResetBookCopyInfo();
                MessageBox.Show("No Book with ID = " + _BookCopyID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            FillBookCopyInfo();

        }

        void FillBookCopyInfo()
        {
            lblCopyID.Text = _BookCopy.CopyID.ToString();
            lblBookID.Text = _BookCopy.BookID.ToString();
            lblBarcode.Text = _BookCopy.Barcode;
            lblStatus.Text = _BookCopy.BookStatus.ToString();
            
            _LoadBookCopyImage();
        }

        private void _LoadBookCopyImage()
        {
            if (_BookCopy?.Book == null)
                return;

            string ImagePath = _BookCopy.Book.ImagePath;

            if (!string.IsNullOrEmpty(ImagePath))
            {
                if (File.Exists(ImagePath))
                    pbBookCopyImage.ImageLocation = ImagePath;
                //else
                //    MessageBox.Show("Could not find this image: = " + ImagePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void _ResetBookCopyInfo()
        {
            lblBookID.Text = "[???]";
            lblCopyID.Text = "[???]";
            lblBarcode.Text = "[???]";
            lblStatus.Text = "[???]";
           
        }

    }
}
