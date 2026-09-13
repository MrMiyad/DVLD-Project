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
using static DVLD.Applications.New_Local_Licenss.NewUpdateLocalDriverLicense;

namespace DVLD.Applications.New_Local_Licenss
{
    public partial class NewUpdateLocalDriverLicense : Form
    {
        public clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;
        public enum enMode { AddNew = 0, Update = 1 }
        public enMode _Mode;

        int _LocalDrivingLicenseApplicationID = -1;


        public NewUpdateLocalDriverLicense()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }

        public NewUpdateLocalDriverLicense(int LocalDrivingLicenseID)
        {
            InitializeComponent();
            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseID;
            _Mode = enMode.Update;
        }

        void _FillCombLicenseClasses()
        {
            DataTable td = clsLicenseClass.GetAllLicenseClasses();
            foreach (DataRow row in td.Rows)
            {
                cbLicenseClass.Items.Add(row["ClassName"]);
            }
        }
        void _ResetDefaultValue()
        {
            _FillCombLicenseClasses();
            if (_Mode == enMode.AddNew)
            {
                Title.Text = "New Local Driving License Application";
                this.Text = "New Local Driving License Application";
                _LocalDrivingLicenseApplication = new clsLocalDrivingLicenseApplication();
                lbApplicationFees.Text = clsApplicationType.Find((int)clsApplication.enApplicationType.NewInternationalLicense).Fees.ToString();
                cbLicenseClass.SelectedIndex = 2;

                tabApplicationInfo.Enabled = false;
                btnSave.Enabled = false;
                lbCreatedByUser.Text = clsGlobal.CurrentUser.UserName;
                lbApplicationDate.Text = DateTime.Now.ToShortDateString();
            }
            else
            {
                Title.Text = "Update Local Driving License Application";
                this.Text = "Update Local Driving License Application";
                tabApplicationInfo.Enabled = true;
                btnSave.Enabled = true;
            }



            lbDLApplicationID.Text = "???";
        }

        void _LoadData()
        {
            usFilterPersonInfo1.FilterEnabled = false;
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicesneApplicationID(_LocalDrivingLicenseApplicationID);

            if (_LocalDrivingLicenseApplication == null)
            {
                MessageBox.Show("No Application with ID = " + _LocalDrivingLicenseApplicationID, "Application Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();

                return;
            }

            usFilterPersonInfo1.LoadPersonData(_LocalDrivingLicenseApplication.PersonID);
            lbDLApplicationID.Text = _LocalDrivingLicenseApplication.ApplicationID.ToString();

            lbApplicationDate.Text = _LocalDrivingLicenseApplication.ApplicationDate.ToShortDateString();
            lbApplicationFees.Text = _LocalDrivingLicenseApplication.PaidFees.ToString();
            lbCreatedByUser.Text = clsUser.FindByUserID(_LocalDrivingLicenseApplication.CreatedByUserID).UserName;
            cbLicenseClass.SelectedIndex = cbLicenseClass.FindString(clsLicenseClass.Find(_LocalDrivingLicenseApplication.LicenseClassID).Name);


        }
        private void NewLocalDriverLicense_Load(object sender, EventArgs e)
        {
            _ResetDefaultValue();

            if (_Mode == enMode.Update)
                _LoadData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if(usFilterPersonInfo1.PersonID != -1)
            {
                btnSave.Enabled = true;
                tabApplicationInfo.Enabled = true;
                tabControl.SelectedTab = tabApplicationInfo;
            }
            else
            {
                MessageBox.Show("Please select a person ", "select a person", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
          
            int LicenseClassID =clsLicenseClass.Find(cbLicenseClass.Text).ID;

            int ActiveApplicationID = clsApplication.GetActiveApplicationIDForLicenseClass(usFilterPersonInfo1.PersonID, clsApplication.enApplicationType.NewInternationalLicense, LicenseClassID);

            if (ActiveApplicationID != -1)
            {
                MessageBox.Show("Choose another License Class, the selected Person Already have an active application for the selected class with id=" + ActiveApplicationID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cbLicenseClass.Focus();
                return;
            }
                       
            _LocalDrivingLicenseApplication.PersonID = usFilterPersonInfo1.PersonID;
            
            _LocalDrivingLicenseApplication.ApplicationDate = DateTime.Now;

            _LocalDrivingLicenseApplication.ApplicationTypeID = 1;

            _LocalDrivingLicenseApplication.Status = clsApplication.enStatus.New;

            _LocalDrivingLicenseApplication.LastStatusDate = DateTime.Now;

            _LocalDrivingLicenseApplication.PaidFees = Convert.ToSingle(lbApplicationFees.Text);

            _LocalDrivingLicenseApplication.CreatedByUserID = clsGlobal.CurrentUser.UserID;

            _LocalDrivingLicenseApplication.LicenseClassID = LicenseClassID;
            
            if(_LocalDrivingLicenseApplication.Save())
            {
                lbDLApplicationID.Text = _LocalDrivingLicenseApplication.LocalDrivingLicesneApplicationID.ToString();
                _Mode = enMode.Update;
                Title.Text = "Update Local Driving License Application";
                MessageBox.Show("Data Saved Successfully", "Save", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error:Data is not Saved Successfully", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void NewLocalDriverLicense_Activated(object sender, EventArgs e)
        {
            usFilterPersonInfo1.FilterFocus();
        }
    }
}
