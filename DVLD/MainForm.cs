using DVLD.Applications.International_license;
using DVLD.Applications.New_Local_Licenss;
using DVLD.Applications.Renew_Local_License;
using DVLD.Applications.Replacement___Damage__Local_License;
using DVLD.ApplicationTypes;
using DVLD.Drivers;
using DVLD.Global_Classes;
using DVLD.License.Detain_License;
using DVLD.People;
using DVLD.Tests;
using DVLD.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.Versioning;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD
{
    public partial class MainForm : Form
    {
        Form LoginForm;
        public MainForm(Form loginForm)
        {
            InitializeComponent();
            LoginForm = loginForm;
        }
        public MainForm()
        {
            InitializeComponent();
        }
        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void sadfasdfsdfToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        private Form frm = null;

        private void menuPeople_Click(object sender, EventArgs e)
        {
            if (frm == null || frm.IsDisposed)
                frm = new ManagePeopleForm();
            
            frm.MdiParent = this;
            frm.Show();
        }

        private void asdfsadfsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void menuApplications_Click(object sender, EventArgs e)
        {

        }

        private void asdfasdfToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void manageApplicationsTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            ManageApplicationTypesForm frm = new ManageApplicationTypesForm();
            frm.ShowDialog();
        }

        private void manageTestTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManageTestTypesForm frm = new ManageTestTypesForm();
            frm.ShowDialog();
        }

        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsGlobal.CurrentUser = null;
            LoginForm.Show();
            this.Close();
        }

        private void menuUsers_Click(object sender, EventArgs e)
        {
            ManageUserForm frm = new ManageUserForm();
            frm.ShowDialog();
        }

        private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UserInfoForm frm = new UserInfoForm(clsGlobal.CurrentUser.UserID);
            frm.ShowDialog();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChangePasswordForm frm = new ChangePasswordForm(clsGlobal.CurrentUser.UserID);
            frm.ShowDialog();
        }

        private void lToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManageLocalDrivingLicenseAppForm frm = new ManageLocalDrivingLicenseAppForm();
            frm.ShowDialog();
        }

        private void localLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NewUpdateLocalDriverLicense frm = new NewUpdateLocalDriverLicense();
            frm.ShowDialog();
        }

        private void menuDrivers_Click(object sender, EventArgs e)
        {
            ManageDriversForm frm = new ManageDriversForm();
            frm.Show();
        }

        private void renewDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RenewLocalDrivingLicenseApplicationForm frm = new RenewLocalDrivingLicenseApplicationForm();
            frm.Show();
        }

        private void replacToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ReplacementLocalDrivingLicenseApplicationForm frm = new ReplacementLocalDrivingLicenseApplicationForm();
            frm.Show();
        }

        private void internationalDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManageInternationalLicenseForm frm = new ManageInternationalLicenseForm();
            frm.Show();
        }

        private void internationalLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NewInternationalLicenseApplicationForm frm = new NewInternationalLicenseApplicationForm();
            frm.Show();
        }

        private void detainLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DetainLicenseApplicationForm frm = new DetainLicenseApplicationForm();
            frm.Show();
        }

        private void manageDetainedLicesneToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManageDetainLicenseApplicationForm frm = new ManageDetainLicenseApplicationForm();
            frm.Show();
        }

        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ReleaseLicenseApplicationForm frm = new ReleaseLicenseApplicationForm();
            frm.Show();
        }

        private void releaseDetainedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ReleaseLicenseApplicationForm frm = new ReleaseLicenseApplicationForm();
            frm.Show();
        }

        private void detakeLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManageLocalDrivingLicenseAppForm frm = new ManageLocalDrivingLicenseAppForm();
            frm.Show();
        }
    }
}
