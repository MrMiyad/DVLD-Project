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

namespace DVLD.People
{
    public partial class usPersonDetails : UserControl
    {
        clsPerson Person;
        public usPersonDetails()
        {
            InitializeComponent();
        
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void LinkLabEditPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AddEditPersonInfoForm frm = new AddEditPersonInfoForm(Person.PersonID);
            frm.ShowDialog();
        }

        public void _LoadPerosnInfo(int PersonID)
        {
            Person = clsPerson.Find(PersonID);

            labCountry.Text = clsCountry.Find(Person.NationalityCountryID).CountryName.ToString();
            labName.Text = Person.FullName;
            labPersonID.Text = Person.PersonID.ToString();
            labNationalNo.Text = Person.NationalNo;
            labAddress.Text = Person.Address;
            labDateOfBirth.Text = Person.DateOfBirth.ToString();
            labEmail.Text = Person.Email;
            labPhone.Text = Person.Phone;
            if(Person.Gendor == 0){
                labGendor.Text = "Male";
            }
            else
            {
                labGendor.Text = "Female";
            }

        }

    }
}
