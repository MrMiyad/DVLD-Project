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
        public PersonDetailsForm(int PersonID)
        {
            InitializeComponent();
            usPersonDetails.LoadPerosnInfo(PersonID);

        }
        public PersonDetailsForm(string NationalNo)
        {
            InitializeComponent();
            usPersonDetails.LoadPerosnInfo(NationalNo);

        }

        private void PersonDetailsForm_Load(object sender, EventArgs e)
        {
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
