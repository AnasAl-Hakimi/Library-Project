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
    public partial class UserInfoForm : Form
    {
        int? userID = null;
        public UserInfoForm(int ? userID)
        {
            InitializeComponent();
            this.userID = userID;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void UserInfoForm_Load(object sender, EventArgs e)
        {
            userInfoControl1.LoadUserInfo(userID);
        }
    }
}
