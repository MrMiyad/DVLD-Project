using DVLD.Global_Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Users
{
    public partial class UserInfoForm : Form
    {
        int _UserID;
        public UserInfoForm(int UserID)
        {
            InitializeComponent();
            _UserID = UserID;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void UserInfoForm_Load(object sender, EventArgs e)
        {
            usUserInfo1.LoadUserInfo(_UserID) ;
        }
    }
}
