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
    public partial class AddEditPersonInfoForm : Form
    {
        public enum enMode { AddNew =0,Update =1 }

        public enMode _Mode;

        int _PersonID;
        
        public AddEditPersonInfoForm(int PersonID)
        {
            InitializeComponent();
            
            _PersonID = PersonID;

            if (_PersonID != -1)
            {
                _Mode = enMode.Update;
            }
            else
            {
                _Mode = enMode.AddNew;
            }
        }


        void _LoadData()
        { 

            if (_Mode == enMode.AddNew)
            {
                labTitleAddEditPerson.Text = "Add New Person";
                usAddEditPersonInfo._LoadDataPerson(_PersonID);
                return;     
            }
            else 
            {
                labPersonID.Text = _PersonID.ToString();
                labTitleAddEditPerson.Text = "Update Person";
            }
            usAddEditPersonInfo._LoadDataPerson(_PersonID);

            labPersonID.Text = usAddEditPersonInfo.Person.PersonID.ToString();
        
        }

        private void AddEditPersonInfoForm_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void usAddEditPersonInfo1_Load(object sender, EventArgs e)
        {

        }
    }
}
