using LibraryManagment.BLL;
using LibraryManagment.DTO;
using LibraryManagment.UI.Global;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
namespace LibraryManagment.UI
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            HeaderMovmentHelper movmentHelper = new HeaderMovmentHelper(this);
            pnlContent.MouseDown += movmentHelper.pnlContent_MouseDown;
        }

        private void textBox1_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtUserName.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtUserName,"Please enter your User Name");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtUserName,null);
            }
        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPassword, "Please enter your password");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtPassword, null);
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren())
                errorProvider1.SetError(btnLogin, "Please fill in all required fields.");
            else
                errorProvider1.SetError(btnLogin, null);

           string UserName = txtUserName.Text.Trim();
           //string PasswordHash = clsGlobal.Encrypt(txtPassword.Text.Trim());
           string PasswordHash = txtPassword.Text.Trim();

            UserDTO User = UserService.GetUserByUsernameAndPassword(UserName,PasswordHash);


            if (User != null)
            {
                if (User.IsActive != true)
                {
                    txtUserName.Focus();
                    MessageBox.Show("This user in not Active","Error",MessageBoxButtons.OKCancel);
                    clsGlobal.Log($"Inactive user {UserName} attempted to log in.", EventLogEntryType.Error);
                    return;
                }
                    clsGlobal.Log($"User {UserName} logged in successfully.", EventLogEntryType.Information);
                if (chkRememberMe.Checked == true)
                    clsGlobal.WriteInRegister(UserName, PasswordHash);
                else
                    clsGlobal.DeleteInRegister(UserName);
                    
                clsGlobal.CurrentUser = User;

                MainForm frm = new MainForm();

                this.Hide();
                frm.ShowDialog();
                this.Close();
                Application.Exit();
            }
            else
            {
                txtUserName.Focus();
                MessageBox.Show("this user is not exist", "Error", MessageBoxButtons.OK);
                txtPassword.Focus();  
                clsGlobal.Log("Invalid username or password",EventLogEntryType.Error);
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
