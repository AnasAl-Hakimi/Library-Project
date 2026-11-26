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

namespace LibraryManagment.UI.Users.Controls
{
    public partial class UserInfoControl : UserControl
    {
        int _UserID = -1;
        UserDTO user = null;
        public UserInfoControl()
        {
            InitializeComponent();
        }

        public void LoadUserInfo(int? userID)
        {
            _UserID = userID ?? -1;
            user = UserService.GetUserByID(_UserID);
            if(user == null)
            {
                MessageBox.Show("No User with ID = " + _UserID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            FillUserInfo();
        }

        void FillUserInfo()
        {
            lUserID.Text = user.UserID.ToString();
            lUserName.Text = user.Username;
            lName.Text = user.FullName;
            lRole.Text = user.Role;
            lIsActive.Text = user.IsActive ? "Yes" : "No";
        }
    }
}
