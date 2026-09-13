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
    public partial class usFilterPersonInfo : UserControl
    {

        public event Action<int> OnPersonSelected;
        protected virtual void PersonSelected(int PersonID)
        {
            Action<int> handler = OnPersonSelected;
            if(handler != null)
            {
                handler(PersonID);
            }
        }

        private bool _ShowAddPerson = true;
        public bool ShowAddPerson
        {
            get { return _ShowAddPerson; }

            set { _ShowAddPerson = value;
                btnAddPerson.Visible = _ShowAddPerson;
            }
        }

        private bool _FilterEnabled = true;

        public bool FilterEnabled
        {
            get { return _FilterEnabled; }
            set
            {
                _FilterEnabled = value;
                groupboxFilter.Enabled = _FilterEnabled;
            }
        }


        public int PersonID { get { return usPersonDetails1.PersonID; } }

        public clsPerson SelectedPersonInfo
        {
            get { return  usPersonDetails1.SelectedPersonInfo; }
        }
        public usFilterPersonInfo()
        {
            InitializeComponent();
        }

        private void usFilterPersonInfo_Load(object sender, EventArgs e)
        {
            txtFilter.Focus();
        }

        public void FilterFocus()
        {
            txtFilter.Focus();
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == (char)13)
            {
                btnFind.PerformClick();
            }

            if(combFilterPerson.Text.Trim()=="Person ID")
            {
                if(!char.IsDigit(e.KeyChar)&& !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
        }

        public void LoadPersonData(int PersonID)
        {
            txtFilter.Text = PersonID.ToString();
            combFilterPerson.SelectedIndex = 0;
            FindNow();
        }

        void FindNow()
        {
            switch (combFilterPerson.Text.Trim())
            {
                case "Person ID":
                    usPersonDetails1.LoadPerosnInfo(int.Parse(txtFilter.Text.Trim()));
                    break;
                case "National No":
                    usPersonDetails1.LoadPerosnInfo(txtFilter.Text.Trim());
                    break;

                default:
                    break;
            }
            if (OnPersonSelected != null && FilterEnabled)
                OnPersonSelected(usPersonDetails1.PersonID);
        }

        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            AddEditPersonInfoForm frm = new AddEditPersonInfoForm();
            frm.DataBack += AddEditPersonInfoForm_DataBack;

            frm.ShowDialog();
        }
        
        private void AddEditPersonInfoForm_DataBack(object sender,int PersonID)
        {
            combFilterPerson.SelectedIndex = 0;
            txtFilter.Text = PersonID.ToString();
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren())
            {
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            FindNow();
        }

        private void combFilterPerson_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilter.Focus();
        }
    }
}
