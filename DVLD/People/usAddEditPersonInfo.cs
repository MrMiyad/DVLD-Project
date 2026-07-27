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
        
        clsPerson Person;
        public usAddEditPersonInfo()
        {
            InitializeComponent();

        }

        private void LinkLabEditPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        void _FillComboCountry()
        {
            DataTable dt = clsCountry.GetAllCountries ();

            foreach (DataRow row in dt.Rows) 
            {

                combCountry.Items.Add(row["CountryName"]);
            
            }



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
            combCountry.SelectedIndex = Person.NationalityCountryID;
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

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Person.FirstName = txtFirstName.Text;
            Person.SecondName = txtSecondName.Text;
            Person.ThirdName = txtThirdName.Text;
            Person.LastName = txtLastName.Text; 
            Person.Address = txtAddress.Text;
            Person.Email = txtEmail.Text;
            Person.Phone = txtPhone.Text;
            Person.DateOfBirth = dtpDateOfBirth.Value;
            Person.NationalityCountryID = combCountry.SelectedIndex;
            if (rdMale.Checked) 
            {
                Person.Gendor = (byte)rdMale.Tag;
            }
            if (rdFemale.Checked)
            {
                Person.Gendor = (byte)rdFemale.Tag;
            }


            if (Person.Save())
            {
                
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
    }
}
