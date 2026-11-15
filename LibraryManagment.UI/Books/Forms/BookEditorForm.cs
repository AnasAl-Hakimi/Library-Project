using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagment.UI.Books.Forms
{
    public partial class BookEditorForm : Form
    {
        enum enMode
        {
            AddNew = 1,
            Update = 2
        }
        enMode _Mode = enMode.AddNew;

        private int? _BookID = null;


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

        private void frmAddUpdateBook_Load(object sender, EventArgs e)
        {

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
