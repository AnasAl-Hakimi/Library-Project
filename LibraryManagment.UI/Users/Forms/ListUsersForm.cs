using LibraryManagment.BLL;
using LibraryManagment.DTO;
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
    public partial class ListUsersForm : Form
    {
        DataTable _ListUsers;
        public ListUsersForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            AddUpdateUserForm frm = new AddUpdateUserForm();
            frm.ShowDialog();
            ListUsersForm_Load(null, null);
        }

        private void ListUsersForm_Load(object sender, EventArgs e)
        {
            cbFilter.SelectedIndex = 0;
            _ListUsers = UserService.GetAllUsers();
            dgvListUsers.DataSource = _ListUsers;

            if (dgvListUsers.Rows.Count > 0)
            {
                dgvListUsers.Columns[0].HeaderText = "User ID";
                dgvListUsers.Columns[0].Width = 80;

                dgvListUsers.Columns[1].HeaderText = "User Name";
                dgvListUsers.Columns[1].Width = 120;

                dgvListUsers.Columns[2].HeaderText = "Full Name";
                dgvListUsers.Columns[2].Width = 180;

                dgvListUsers.Columns[3].HeaderText = "Role";
                dgvListUsers.Columns[3].Width = 100;

                dgvListUsers.Columns[4].HeaderText = "Status";
                dgvListUsers.Columns[4].Width = 90;

            }

            lRecordUsers.Text = dgvListUsers.Rows.Count.ToString();

        }

        private void addCustomerToolStripMenuItem_Click(object sender, EventArgs e)
        {

            AddUpdateUserForm frm = new AddUpdateUserForm();
            frm.ShowDialog();
            ListUsersForm_Load(null, null);

        }

        private void editCustomerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvListUsers.CurrentRow == null) return;

            int UserID =(int) dgvListUsers.CurrentRow.Cells[0].Value;
            AddUpdateUserForm frm = new AddUpdateUserForm(UserID);
            frm.ShowDialog();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            if (dgvListUsers.CurrentRow == null) return;
            string IsActive = dgvListUsers.CurrentRow.Cells["Status"].Value.ToString();

            IsActiveToolStripMenuItem.Text = IsActive == "Active"    ? "DeActivate User" : "Activate User";

        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbFilter.Text == "None")
            {
                txtFilter.Visible = false;
                cbIsActive.Visible = false;
                txtFilter.Text = "";
            }
            if (cbFilter.Text == "Full Name" || cbFilter.Text == "User Name")
            {
                txtFilter.Visible = true;
                cbIsActive.Visible = false;
                txtFilter.Text = "";
            }
            if (cbFilter.Text == "Is Active")
            {
                txtFilter.Visible = false;
                cbIsActive.Visible = true;
                cbIsActive.SelectedIndex = 0;
            }
        }

        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            string stringCulomn = "IsActive";
            string stringValue = "";

            switch (cbIsActive.Text)
            {
                case "All":
                    stringValue = "All";
                    break;
                case "Yes":
                    stringValue = "1";
                    break;
                case "No":
                    stringValue = "0";
                    break;
            }

            if (stringValue == "All")
                _ListUsers.DefaultView.RowFilter = "";
            else
                _ListUsers.DefaultView.RowFilter = string.Format("[{0}]={1}", stringCulomn, stringValue);

            lRecordUsers.Text = dgvListUsers.Rows.Count.ToString();
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            string stringColumn = "";
            switch (cbFilter.Text)
            {
                case "Full Name":
                    stringColumn = "FullName";
                    break;
                case "User Name":
                    stringColumn = "UserName";
                    break;
                default:
                    stringColumn = "";
                    break;
            }

            if (stringColumn == "" || cbFilter.Text.Trim() == "None")
            {
                _ListUsers.DefaultView.RowFilter = "";
                lRecordUsers.Text = dgvListUsers.Rows.Count.ToString();
                return;
            }

            _ListUsers.DefaultView.RowFilter = string.Format("{0} LIKE '{1}%'", stringColumn, txtFilter.Text);
            lRecordUsers.Text = dgvListUsers.Rows.Count.ToString();
        }

        private void IsActiveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvListUsers.CurrentRow == null) return;

            if(MessageBox.Show("Are you sure you want to change the status of this user?", "Confirm Status Change",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return; 

            int UserID = (int)dgvListUsers.CurrentRow.Cells[0].Value;
            UserDTO user = UserService.GetUserByID(UserID);
            if (user != null)
            {
                user.IsActive = !user.IsActive;
                UserService.Update(user);
                ListUsersForm_Load(null, null);
            }
            
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(dgvListUsers.CurrentRow == null) return;

            int UserID = (int)dgvListUsers.CurrentRow.Cells[0].Value;
            UserInfoForm frm = new UserInfoForm(UserID);
            frm.ShowDialog();
        }
    }
}
