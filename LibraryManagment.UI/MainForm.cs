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
using LibraryManagment.UI.Customers.Forms;
using LibraryManagment.UI.Users.Forms;
using LibraryManagment.UI.Global;
using LibraryManagment.UI.settings;
using LibraryManagment.UI.Fines.Forms;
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

        private void listToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            ListCustomersForm frm = new ListCustomersForm();
            frm.ShowDialog();
        }

        private void addToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            AddUpdateCustomerForm frm = new AddUpdateCustomerForm();
            frm.ShowDialog();
        }

        private void addToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            ListUsersForm frm = new ListUsersForm();
            frm.ShowDialog();
        }

        private void listToolStripMenuItem6_Click(object sender, EventArgs e)
        {
            AddUpdateUserForm frm = new AddUpdateUserForm();
            frm.ShowDialog();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChangeUserPasswodForm frm = new ChangeUserPasswodForm(clsGlobal.CurrentUser.UserID);
            frm.ShowDialog();
        }

        private void UserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UserInfoForm frm = new UserInfoForm(clsGlobal.CurrentUser.UserID);
            frm.ShowDialog();
        }

        private void aboutToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            AboutForm frm = new AboutForm();
            frm.ShowDialog();
        }

        private void settingsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void loanFineSettingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoanFineForm frm = new LoanFineForm();
            frm.ShowDialog();
        }

        private void databaseBackupToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SettingsForm frm = new SettingsForm();
            frm.ShowDialog();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            _ApplyPermissions();
        }

        private void _ApplyPermissions()
        {
            usersToolStripMenuItem.Visible = clsGlobal.CurrentUser.IsAdmin;
            applicationToolStripMenuItem.Visible = clsGlobal.CurrentUser.IsAdmin;

        }

        private void listToolStripMenuItem5_Click(object sender, EventArgs e)
        {
            ListFinesForm frm = new ListFinesForm();
            frm.ShowDialog();
        }

        private void addToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            FineEditorForm frm = new FineEditorForm();
            frm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void AddCopiesTSMI_Click(object sender, EventArgs e)
        {

            BookCopyEditorForm frm = new BookCopyEditorForm();
            frm.ShowDialog();            
        }
    }
}
