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
    public partial class EditorBookCopyForm : Form
    {
        private int? _BookCopyID = null;
        enum enMode
        {
            AddNew = 1,
            Update = 2
        }
        enMode _Mode = enMode.AddNew;

        public EditorBookCopyForm()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }

        public EditorBookCopyForm(int BookCopyID)
        {
            InitializeComponent();
            _BookCopyID = BookCopyID;
            _Mode = enMode.Update;

        }
    }
}
