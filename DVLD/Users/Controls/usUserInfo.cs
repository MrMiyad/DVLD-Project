using DVLD.Global_Classes;
using DVLDBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Users.Controls
{
    public partial class usUserInfo : UserControl
    {
        int _UserID = -1;
        clsUser _User;
        public int UserID
        {
            get { return _UserID; }
        }
        public usUserInfo()
        {
            InitializeComponent();
        }

        private void usUserInfo_Load(object sender, EventArgs e)
        {

        }
        public void LoadUserInfo(int UserID)
        {
            _UserID = UserID;
            _User = clsUser.FindByUserID(UserID);
            if (_User == null)
            {
                _ResetUserInfo();
                MessageBox.Show("No User with UserID = " + UserID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            FillUserInfo(UserID);

        }
        private void FillUserInfo(int UserID)
        {

            usPersonDetails1.LoadPerosnInfo(_User.PersonID);
            lbUserID.Text = _User.UserID.ToString();
            lbUserName.Text = _User.UserName;
            lbIsActive.Text = _User.IsActive ? "Active" : "Not Active";

        }

        public void _ResetUserInfo()
        {
            lbUserID.Text = "[???]";
            lbUserName.Text = "[???]";
            lbIsActive.Text = "[???]";
        }
    }
}
