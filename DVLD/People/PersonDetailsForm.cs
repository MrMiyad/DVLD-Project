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
    public partial class PersonDetailsForm : Form
    {
        int PersonID;
        clsPerson Person1;
        public PersonDetailsForm(int PersonID)
        {
            this.PersonID = PersonID;
            InitializeComponent();
        }

        private void PersonDetailsForm_Load(object sender, EventArgs e)
        {
            Person1 = clsPerson.Find(PersonID);
            usPersonDetails us = new usPersonDetails(Person1);
            
        }

        private void usPersonDetails1_Load(object sender, EventArgs e)
        {

        }
    }
}
