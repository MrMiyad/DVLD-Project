using DVLD_BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.License.Controls
{
    public partial class usDrivingLicenseInfoWithFilter : UserControl
    {

        public event Action<int> OnLicenseSelected;

        protected virtual void PersonSelected(int LicenseID)
        {
            Action<int> handler = OnLicenseSelected;
            if (handler != null)
            {
                handler(LicenseID);
            }
        }

        int _LicenseID = -1;

        public int LicenseID
        {
            get { return usDriverLicenseInfo1.LicenseID; }
        }

        bool _FilterEnabled = true;
        public bool FilterEnabled
        {
            get { return _FilterEnabled; }
            set
            {
                _FilterEnabled = value;
                gbFilter.Enabled = _FilterEnabled;
            }
        }
        public clsLicense _SelectedLicenseInfo
        {
            get { return usDriverLicenseInfo1.SelectedLicense; }
        }


        public usDrivingLicenseInfoWithFilter()
        {
            InitializeComponent();
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);

            if (e.KeyChar == (char)13)
            {
                btnFIlter.PerformClick();
            }

        }

        public void LoadInfo(int License)
        {
            txtFilter.Text = License.ToString();
            usDriverLicenseInfo1.LoadInfo(License);
            _LicenseID = usDriverLicenseInfo1.LicenseID;

            if (OnLicenseSelected != null && FilterEnabled)
                OnLicenseSelected(_LicenseID);
        }

        public void txtLicenseIDFocus()
        {
            txtFilter.Focus();
        }

        private void txtFilter_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFilter.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFilter,"This field is required!");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtFilter,null);
            }

        }

        private void btnFIlter_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren())
            {
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtFilter.Focus();
                return;
            }
            _LicenseID = int.Parse(txtFilter.Text.Trim());
            LoadInfo(_LicenseID);

        }
    }
}
