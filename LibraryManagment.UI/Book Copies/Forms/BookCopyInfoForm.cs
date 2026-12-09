using LibraryManagment.UI.Books.Controls;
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
    public partial class BookCopyInfoForm : Form
    {
        private int? _BookCopyID = null;
        public BookCopyInfoForm(int BookCopyID)
        {
            InitializeComponent();
            _BookCopyID = BookCopyID;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BookCopyInfoForm_Load(object sender, EventArgs e)
        {
            bookCopiesInfoControl1.LoadInfo(_BookCopyID);

        }
    }
}
