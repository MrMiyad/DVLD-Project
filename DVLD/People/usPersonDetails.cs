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
        public usPersonDetails(clsPerson Person)
        {
            InitializeComponent();
        
            this.Person = Person;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void LinkLabEditPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AddEditPersonInfoForm frm = new AddEditPersonInfoForm();
            frm.Show();
        }

        private void _FillComboCountry()
        {

        }
        private void _LoadPerosnInfo()
        {
            _FillComboCountry();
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
        private void usPersonDetails_Load(object sender, EventArgs e)
        {
            _LoadPerosnInfo();

            
        
        
        
        }
    }
}
