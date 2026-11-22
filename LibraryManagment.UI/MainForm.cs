using LibraryManagment.UI.Book_Copies.Forms;
using LibraryManagment.UI.Books;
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
using LibraryManagment.UI.Loans.Forms;
namespace LibraryManagment.UI
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

 
        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }


    
        private void AddBookTSMI_Click(object sender, EventArgs e)
        {
            BookEditorForm frm = new BookEditorForm();
            frm.ShowDialog();
        }

        private void AddCopyTSMI_Click(object sender, EventArgs e)
        {
            BookCopyEditorForm frm = new BookCopyEditorForm();
            frm.ShowDialog();
        }

        private void ListCopiesTSMI_Click(object sender, EventArgs e)
        {
            ListBookCopiesForm frm = new ListBookCopiesForm();
            frm.ShowDialog();
        }



        private void ListBooksTSMI_Click(object sender, EventArgs e)
        {

            ListBooksForm frm = new ListBooksForm();
            frm.ShowDialog();
        }

        private void addToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoanEditorForm frm = new LoanEditorForm();
            frm.ShowDialog();
        }

        private void listToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ListLoansForm frm = new ListLoansForm();
            frm.ShowDialog();
        }
    }
}
