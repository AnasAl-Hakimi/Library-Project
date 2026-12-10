using LibraryManagment.BLL;
using LibraryManagment.DTO;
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
    public partial class AddUpdateUserForm : Form
    {
        int? userID = null;
        UserDTO User;

        enum enMode
        { AddNew = 1,Update =2 }
        enMode _Mode;
        public AddUpdateUserForm()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }
        public AddUpdateUserForm(int ? userID)
        {
            InitializeComponent();
            this.userID = userID;
            _Mode = enMode.Update;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {

            if (txtName.Text == "")
            {
                btnNext.Enabled = false;
                return;
            }
            else
            {
                btnNext.Enabled = true;
                tabControl.SelectedTab = tabPage2;

            }
            
        }

        void _LoadInfo()
        {
            User = UserService.GetUserByID(userID);
            if (User != null)
            {
                lTitle.Text = "Update User";

                txtName.Text = User.FullName;
                cbRole.Text = User.Role;
                txtUserName.Text = User.Username;
                txtPassword.Text =clsGlobal.Decrypt(User.PasswordHash);
                txtConfirmPassword.Text = txtPassword.Text.Trim();
                chkIsActive.Checked = User.IsActive;

            }
        }

        private void AddUpdateUserForm_Load(object sender, EventArgs e)
        {
            cbRole.SelectedIndex = 0;
            if(_Mode == enMode.AddNew)
            {
                btnNext.Enabled = false;
                tabPage2.Enabled = false;
                User = new UserDTO();
                lTitle.Text = "Add New User";
                return;
            }
            _LoadInfo();
            
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            tabControl.SelectedTab = tabPage1;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren())
                return;

            User.FullName = txtName.Text.Trim();
            User.Role = cbRole.Text;
            User.Username = txtUserName.Text.Trim();
            User.PasswordHash = txtPassword.Text.Trim();
            
            //confert password to HashPassword
            User.PasswordHash = clsGlobal.Encrypt(txtPassword.Text.Trim());
            
            User.IsActive = chkIsActive.Checked;

            if (_Mode == enMode.AddNew)
            {
                userID = UserService.Create(User);
                if (userID.HasValue)
                {
                    MessageBox.Show("User created successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    lUserID.Text = userID.ToString();
                    lTitle.Text = "Update User";
                    return;
                }
                else
                    MessageBox.Show("Failed to create User.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (UserService.Update(User))
                {
                    MessageBox.Show("User Updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
                else
                    MessageBox.Show("Failed to Update User.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void txtName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtName.Text))
            {
               errorProvider1.SetError(txtName, "The name is required.");
            }
            else
            {
                errorProvider1.SetError(txtName,null);

            }

        }

        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtUserName.Text))
            {
                errorProvider1.SetError(txtUserName, "The username is required.");
            }
            else
            {
                errorProvider1.SetError(txtUserName, null);
            }
        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                errorProvider1.SetError(txtPassword, "Password is required.");
            }
            else
            {
                errorProvider1.SetError(txtPassword, null);
            }
        }

        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtConfirmPassword.Text))
            {
                errorProvider1.SetError(txtConfirmPassword, "Password is required.");
            }
            else
            {
                errorProvider1.SetError(txtConfirmPassword, null);
            }

            if(txtPassword.Text.Trim() != txtConfirmPassword.Text.Trim())
            {
                errorProvider1.SetError(txtConfirmPassword, "not match");
            }
            else
            {
                errorProvider1.SetError(txtConfirmPassword, null);
            }

        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {
            if(txtName.Text != "")
            {
                btnNext.Enabled = true;
                tabPage2.Enabled = true;
            }
        }
    }
}
