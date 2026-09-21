using DVLD.People;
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
using static System.Net.Mime.MediaTypeNames;

namespace DVLD.Applications.New_Local_Licenss
{
    public partial class usApplicationBasicInfo : UserControl
    {
        int _ApplicationID = -1;
        clsApplication Application;

        public int ApplicationID
        {
            get { return ApplicationID; }
        }
        public usApplicationBasicInfo()
        {
            InitializeComponent();
        }

        public void LoadApplicationInfo(int ApplicationID)
        {
            _ApplicationID = ApplicationID;
            ResetLocalDrivingLicenseApplicationInfo();
            Application = clsApplication.FindBaseApplication(_ApplicationID);

            if (Application == null)
            {
                MessageBox.Show("Error: Application with Application ID is not found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FileLocalDrivingLicenseApplicationInfo();
        }

        void _FileLocalDrivingLicenseApplicationInfo()
        {

            labApplicationID.Text = Application.ApplicationID.ToString();
            labStatus.Text = Application.StatusText;
            labFees.Text = Application.PaidFees.ToString();
            lbApplicationType.Text = Application.ApplicationType.Title;
            labApplicant.Text = Application.PersonInfo.FullName;
            labDate.Text = Application.ApplicationDate.ToShortDateString();
            labStatusDate.Text = Application.LastStatusDate.ToShortDateString();
            labCreatedByUser.Text = Application.CreatedByUser.UserName;
        }



        void ResetLocalDrivingLicenseApplicationInfo()
        {

            labApplicationID.Text = "???";
            labStatus.Text = "???";
            labFees.Text = "???";
            labApplicant.Text = "???";
            labDate.Text = "???";
            labStatusDate.Text = "???";
            labCreatedByUser.Text = "???";

        }

        private void usApplicationBasicInfo_Load(object sender, EventArgs e)
        {

        }

        private void ApplicationBasicInfo_Enter(object sender, EventArgs e)
        {

        }

        private void LinkViewPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            PersonDetailsForm frm = new PersonDetailsForm(Application.PersonID);
            frm.ShowDialog();
        }
    }
}
