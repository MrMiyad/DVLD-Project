using DVLD.Properties;
using DVLDBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.People
{
    public partial class usAddEditPersonInfo : UserControl
    {
        public enum enMode { AddNew = 0, Update = 1 }

        public enMode _Mode;
        
        public clsPerson Person;
        public usAddEditPersonInfo()
        {
            InitializeComponent();

        }

        private void LinkLabEditPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        void _FillComboCountry()
        {
            DataTable dt = clsCountry.GetAllCountries();

            foreach (DataRow row in dt.Rows) 
            {

                combCountry.Items.Add(row["CountryName"]);
            
            }

            combCountry.SelectedItem = "Yemen";

        }

        public void _LoadDataPerson(int PersonID)
        {
            _FillComboCountry();

            dtpDateOfBirth.MinDate = new DateTime(1900, 1, 1);
            dtpDateOfBirth.MaxDate = DateTime.Today.AddYears(-18);

            if (PersonID == -1)
            {
                Person = new clsPerson();
                _Mode = enMode.AddNew;
                return;
            }

            Person = clsPerson.Find(PersonID);

            txtFirstName.Text = Person.FirstName;
            txtSecondName.Text = Person.SecondName;
            txtThirdName.Text = Person.ThirdName;
            txtLastName.Text = Person.LastName;
            txtAddress.Text = Person.Address;
            txtEmail.Text = Person.Email;
            txtNationalNo.Text = Person.NationalNo;
            txtPhone.Text = Person.Phone;
            dtpDateOfBirth.Text = Person.DateOfBirth.ToString();
            combCountry.SelectedIndex = Person.NationalityCountryID -1;
            if (Person.Gendor == 0)
            {
                rdMale.Checked = true;
            }
            if (Person.Gendor == 1)
            {
                rdFemale.Checked = true;
            }


            

        }


        private void LinkLabSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {

        }

        private void btnClose_Click_1(object sender, EventArgs e)
        {
            this.FindForm()?.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                txtFirstName.Focus();
                errorProvider1.SetError(txtFirstName, "First name is required");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSecondName.Text))
            {
                txtSecondName.Focus();
                errorProvider1.SetError(txtSecondName, "Second name is required!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtThirdName.Text))
            {
                txtThirdName.Focus();
                errorProvider1.SetError(txtThirdName, "Third name is required!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                txtLastName.Focus();
                errorProvider1.SetError(txtLastName, "Last name is required!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNationalNo.Text))
            {
                txtNationalNo.Focus();
                errorProvider1.SetError(txtNationalNo, "National No is required!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                txtPhone.Focus();
                errorProvider1.SetError(txtPhone, "Phone number is required!");
                return;
            }
            else
            {
                errorProvIsNationalExist.SetError(txtNationalNo, "");
            }
            Person.FirstName = txtFirstName.Text;
            Person.SecondName = txtSecondName.Text;
            Person.ThirdName = txtThirdName.Text;
            Person.LastName = txtLastName.Text;
            Person.Address = txtAddress.Text;
            Person.Email = txtEmail.Text;
            Person.Phone = txtPhone.Text;
            Person.DateOfBirth = dtpDateOfBirth.Value;
            Person.NationalityCountryID = combCountry.SelectedIndex + 1 ;
            if (rdMale.Checked)
            {
                Person.Gendor =Convert.ToByte( rdMale.Tag);
            }
            if (rdFemale.Checked)
            {
                Person.Gendor = Convert.ToByte(rdFemale.Tag);
            }

            if (Person.Save())
            {
                MessageBox.Show("Data Saved Successfully", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Data is not Saved", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }

        private void PictureBox_Click(object sender, EventArgs e)
        {

        }

        private void rdMale_CheckedChanged(object sender, EventArgs e)
        {
            PictureBox.Image = Resources.Male_512;
        }

        private void rdFemale_CheckedChanged(object sender, EventArgs e)
        {
            PictureBox.Image = Resources.Female_512;
        }

        private void txtNationalNo_Validating(object sender, CancelEventArgs e)
        {
            if (clsPerson.IsPersonExist(txtNationalNo.Text)) 
            {
                e.Cancel = true;
                txtNationalNo.Focus();
                errorProvIsNationalExist.SetError(txtNationalNo,"National number is used for another person");
            }
            else{
                e.Cancel= false;
                errorProvIsNationalExist.SetError(txtNationalNo,"");
            }
        }

        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {
            if (!txtEmail.Text.Contains('@') && !string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                e.Cancel = true;
                txtEmail.Focus();
                errorProviEmail.SetError(txtEmail, "invalid Email Address Format!");
            }
            else 
            {
                e.Cancel = false;
                errorProviEmail.SetError(txtEmail,"");
            }
        }

        private void usAddEditPersonInfo_Load(object sender, EventArgs e)
        {

        }
    }
}
