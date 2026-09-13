using DVLD.Global_Classes;
using DVLD.Properties;
using DVLDBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.People
{
    public partial class AddEditPersonInfoForm : Form
    {
        public delegate void DataBackHandler(object sender, int PersonID);

        public event DataBackHandler DataBack;

        public enum enMode { AddNew =0,Update =1 }

        public enum enGendor { Male =0,Female =1 }

        public enGendor _Gendor;

        public enMode _Mode;

        private int _PersonID = -1;
        clsPerson Person;

        public AddEditPersonInfoForm()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }
        public AddEditPersonInfoForm(int PersonID)
        {
            InitializeComponent();
            
            _PersonID = PersonID;

            _Mode = enMode.Update;

        }
        void _FillCountriesInComboBox()
        {
            DataTable dt = clsCountry.GetAllCountries();

            foreach (DataRow row in dt.Rows)
            {

                combCountry.Items.Add(row["CountryName"]);

            }

        }
        private void _ResetDefaultValues()
        {
            _FillCountriesInComboBox();

            if (_Mode == enMode.AddNew) {
                labTitle.Text = "Add New Person";
                Person = new clsPerson();
            }

            if (rdMale.Checked)
                pbPersonImage.Image = Resources.Male_512;
            else
            pbPersonImage.Image= Resources.Female_512;

            llRemoveImage.Visible = (pbPersonImage.ImageLocation != null);

            dtpDateOfBirth.MaxDate = DateTime.Now.AddYears(-18);
            
            dtpDateOfBirth.MinDate = DateTime.Now.AddYears(-100);

            dtpDateOfBirth.Value = dtpDateOfBirth.MaxDate;


            combCountry.SelectedIndex = combCountry.FindString("Yemen");

            txtFirstName.Text = "";
            txtSecondName.Text = "";
            txtThirdName.Text = "";
            txtLastName.Text = "";
            txtNationalNo.Text = "";
            txtPhone.Text = "";
            txtEmail.Text = "";
            txtAddress.Text = "";
            rdMale.Checked = true;

        }
        void _LoadData()
        {
            Person = clsPerson.Find(_PersonID);

            if (Person == null) {

                MessageBox.Show("No Person with ID = "+_PersonID,"Person Not found",MessageBoxButtons.OK,MessageBoxIcon.Warning);    
                this.Close();
                return;
            }
            labTitle.Text = "Update Person";
            labPersonID.Text = _PersonID.ToString();
            txtFirstName.Text = Person.FirstName;
            txtSecondName.Text =Person.SecondName ;
            txtThirdName.Text = Person.ThirdName;
            txtLastName.Text = Person.LastName;
            txtAddress.Text = Person.Address;
            txtNationalNo.Text= Person.NationalNo;
            txtEmail.Text = Person.Email;
            txtPhone.Text = Person.Phone;
            dtpDateOfBirth.Value = Person.DateOfBirth;
            if (Person.Gendor == 0)            
                rdMale.Checked = true;            
            else 
                rdFemale.Checked = true;

            combCountry.SelectedIndex = combCountry.FindString(Person.CountryInfo.CountryName);

            if (Person.ImagePath!="")
            {
                pbPersonImage.ImageLocation = Person.ImagePath;
            }

            llRemoveImage.Visible = (pbPersonImage.ImageLocation != null);

        }

        private void AddEditPersonInfoForm_Load(object sender, EventArgs e)
        {
            _ResetDefaultValues();

            if(_Mode == enMode.Update)
                _LoadData();
        }

        private void usAddEditPersonInfo1_Load(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool _HandlePersonImage()
        {
            if (Person.ImagePath != pbPersonImage.ImageLocation)
            {

                if (Person.ImagePath != "")
                {
                    try
                    {
                        File.Delete(Person.ImagePath);
                    }
                    catch (IOException)
                    {

                    }
                }
            }

            if(pbPersonImage.ImageLocation != null)
            {
                string SourceImageFile = pbPersonImage.ImageLocation.ToString();

                if (util.CopyImageToProjctImageFolder(ref SourceImageFile))
                {
                    pbPersonImage.ImageLocation = SourceImageFile;
                    return true;
                }
                else
                {
                    MessageBox.Show("Error Copying Image File", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

            }

            return true;
        }
                 
        private void btnSave_Click(object sender, EventArgs e)
        {

            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s)", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (! _HandlePersonImage())
                return;

            int NationalityCountryID = clsCountry.Find(combCountry.Text).CountryID;


            Person.FirstName = txtFirstName.Text.Trim();
            Person.SecondName = txtSecondName.Text.Trim();
            Person.ThirdName = txtThirdName.Text.Trim();
            Person.LastName = txtLastName.Text.Trim();
            Person.NationalNo = txtNationalNo.Text.Trim();
            Person.Address = txtAddress.Text.Trim();
            Person.Email = txtEmail.Text.Trim();
            Person.Phone = txtPhone.Text.Trim();
            Person.DateOfBirth = dtpDateOfBirth.Value;
            Person.NationalityCountryID = NationalityCountryID;

            if (rdMale.Checked)
                Person.Gendor = (short) enGendor.Male;
            else
                Person.Gendor = (short) enGendor.Female;

            if (pbPersonImage.ImageLocation != null)
                Person.ImagePath = pbPersonImage.ImageLocation;
            else
                Person.ImagePath = "";

            if (Person.Save())
            {
                labPersonID.Text = Person.PersonID.ToString();
                _Mode = enMode.Update;
                labTitle.Text = "Update Person";
                MessageBox.Show("Data saved successfully","Saved",MessageBoxButtons.OK,MessageBoxIcon.Information);
            
                DataBack?.Invoke(this,Person.PersonID);
            }
            else
                MessageBox.Show("Data is not saved successfully", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private void rdMale_CheckedChanged(object sender, EventArgs e)
        {
            if (pbPersonImage.ImageLocation == null)
                pbPersonImage.Image = Resources.Male_512;
        }

        private void rdFemale_CheckedChanged(object sender, EventArgs e)
        {
            if (pbPersonImage.ImageLocation == null)
                pbPersonImage.Image = Resources.Female_512;
        }

        private void LinkLabSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string SelectedFilePath = openFileDialog1.FileName;
                pbPersonImage.ImageLocation = SelectedFilePath;
                llRemoveImage.Visible = true;
            }
        }

        private void ValidateEmptyTextBox(object sender, CancelEventArgs e)
        {
            TextBox Temp = ((TextBox)sender);
            if (string.IsNullOrEmpty(Temp.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError (Temp,"This field is required!");

            }
            else
            {
                errorProvider1.SetError (Temp,null);

            }
        }
        private void llRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pbPersonImage.ImageLocation = null;

            if (rdMale.Checked)
                pbPersonImage.Image = Resources.Male_512;
            else
                pbPersonImage.Image = Resources.Female_512;

            llRemoveImage.Visible = false;
        }

        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {
            if (txtEmail.Text.Trim() == "")
            {
                return;
            }

            if (!clsValidation.ValidateEmail(txtEmail.Text))
            {
                e.Cancel = true;
                errorProviderEmail.SetError(txtEmail,"Invalid Email Adress Format!");
            }
            else
            {
                errorProviderEmail.SetError(txtEmail,null);
            }
        }

        private void txtNationalNo_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtNationalNo.Text.Trim()))
            {
                e.Cancel = true;
                errorProvIsNational.SetError(txtEmail, "this field is required!");
                return;
            }
            else
            {
                errorProvIsNational.SetError(txtEmail, null);
            }

            if (txtNationalNo.Text.Trim() != Person.NationalNo && clsPerson.IsPersonExist(txtNationalNo.Text.Trim()))
            {
                e.Cancel = true;
                errorProvIsNational.SetError(txtEmail, "National number is used for another person!");

            }
            else
            {
                errorProvIsNational.SetError(txtEmail, null);

            }


        }
    }
}
