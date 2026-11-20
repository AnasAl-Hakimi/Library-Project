using LibraryManagment.BLL;
using LibraryManagment.UI.Global;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagment.UI.Users.Forms
{
    public partial class ChangeUserPasswodForm : Form
    {

        public ChangeUserPasswodForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ChangeUserPasswodForm_Load(object sender, EventArgs e)
        {
            userInfoControl1.LoadUserInfo(clsGlobal.CurrentUser.UserID);
        }

        private void txtCurrentPassword_Validating(object sender, CancelEventArgs e)
        {

            if (string.IsNullOrEmpty(txtCurrentPassword.Text))
                errorProvider1.SetError(txtCurrentPassword, "Current password is required.");             
            else
                errorProvider1.SetError(txtCurrentPassword, null);

            if(clsGlobal.CurrentUser.PasswordHash != txtCurrentPassword.Text)
                errorProvider1.SetError(txtCurrentPassword, "The password is incorrect.");
            else
                errorProvider1.SetError(txtCurrentPassword, null);


        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren())
                return;
                         
            clsGlobal.CurrentUser.PasswordHash = txtNewPassword.Text;

            if(UserService.Update(clsGlobal.CurrentUser))
            {
                MessageBox.Show("Password updated successfully.");
                
                btnSave.Enabled = false;
            }
            else
            {
                MessageBox.Show("Failed to update password.");
            }

        }

        private void txtNewPassword_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(txtNewPassword.Text))
                errorProvider1.SetError(txtNewPassword, "New password is required.");
            else
                errorProvider1.SetError(txtNewPassword, null);
            
        }

        private void txtConfirmPaassword_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(txtConfirmPaassword.Text))
                errorProvider1.SetError(txtConfirmPaassword, "Confirm password is required.");
            else
                errorProvider1.SetError(txtConfirmPaassword, null);
            
            if(txtNewPassword.Text != txtConfirmPaassword.Text)
                errorProvider1.SetError(txtConfirmPaassword, "The password does not match.");
            else
                errorProvider1.SetError(txtConfirmPaassword, null);

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
