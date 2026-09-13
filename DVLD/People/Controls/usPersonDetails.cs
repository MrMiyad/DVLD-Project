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
    public partial class usPersonDetails : UserControl
    {
        private int _PersonID =-1;
        public int PersonID
        {
            get { return _PersonID; }
        }

        private clsPerson _Person;

        public clsPerson SelectedPersonInfo { get { return _Person; } }
        public usPersonDetails()
        {
            InitializeComponent();
        
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void LinkLabEditPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AddEditPersonInfoForm frm = new AddEditPersonInfoForm(_Person.PersonID);
            frm.ShowDialog();

            LoadPerosnInfo(_Person.PersonID);

        }

        private void ResetPersonInfo()
        {
            _PersonID = -1;
            labCountry.Text ="[???]";
            labName.Text = "[???]";
            labPersonID.Text = "[???]";
            labNationalNo.Text = "[???]";
            labAddress.Text = "[???]";
            labDateOfBirth.Text = "[???]";
            labEmail.Text = "[???]";
            labPhone.Text = "[???]";
            pbPersonImage.Image = Resources.Male_512;
            labGendor.Text = "[???]";
        }
        
        private void _LoadPersonImage()
        {
            if (_Person.Gendor == 0)
                pbPersonImage.Image = Resources.Male_512;
            else
                pbPersonImage.Image= Resources.Female_512;  

            string ImagePath = _Person.ImagePath;
            if (ImagePath != "")
                if (File.Exists(ImagePath))
                    pbPersonImage.ImageLocation = ImagePath;
                else
                    MessageBox.Show("Could not find this image = " + ImagePath,"Error",MessageBoxButtons.OK,MessageBoxIcon.Error);

            
        }
        private void _FillPersonInfo()
        {
            llEditPersonInfo.Visible = true;
            _PersonID = _Person.PersonID;
            labPersonID.Text = _Person.PersonID.ToString(); 
            labCountry.Text = clsCountry.Find( _Person.CountryInfo.CountryID).CountryName;
            labName.Text = _Person.FullName;
            labPersonID.Text = _Person.PersonID.ToString();
            labNationalNo.Text = _Person.NationalNo;
            labAddress.Text = _Person.Address;
            labDateOfBirth.Text = _Person.DateOfBirth.ToShortDateString();
            labEmail.Text = _Person.Email;
            labPhone.Text = _Person.Phone;
            labGendor.Text = _Person.Gendor == 0 ? "Male" : "Female";

            _LoadPersonImage();

        }
        public void LoadPerosnInfo(int PersonID)
        {
            ResetPersonInfo();
            _Person = clsPerson.Find(PersonID);
            if(_Person == null)
            {

                MessageBox.Show("No Person with PersonID = " + PersonID.ToString(),"Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }
            
            _FillPersonInfo();


        }

        public void LoadPerosnInfo(string NationalNo)
        {

            _Person = clsPerson.Find(NationalNo);
            if (_Person == null)
            {
                ResetPersonInfo();
                MessageBox.Show("No Person with National No = " + NationalNo, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillPersonInfo();


        }

        private void pbPersonImage_Click(object sender, EventArgs e)
        {

        }
    }
}
