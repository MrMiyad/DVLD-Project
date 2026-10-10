using DVLD.People;
using DVLD_BusinessLayer;
using DVLDBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Lifetime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace DVLD.License.Detain_License
{
    public partial class ManageDetainLicenseApplicationForm : Form
    {
        DataTable _dtDetainReleaseLicense;
        public ManageDetainLicenseApplicationForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ManageDetainLicenseApplicationForm_Load(object sender, EventArgs e)
        {
            _dtDetainReleaseLicense = clsDetainedLicense.GetAllDetainedLicenses();
            dgvListDetainReleaseLicense.DataSource = _dtDetainReleaseLicense;
            
            cbFilterBy.SelectedIndex = 0;

            lblRecordList.Text = dgvListDetainReleaseLicense.Rows.Count.ToString();

            if (dgvListDetainReleaseLicense.Rows.Count > 0)
            {
                dgvListDetainReleaseLicense.Columns[0].HeaderText = "Detain ID";
                dgvListDetainReleaseLicense.Columns[0].Width = 80;
                dgvListDetainReleaseLicense.Columns[1].HeaderText = "License ID";
                dgvListDetainReleaseLicense.Columns[1].Width = 80;
                dgvListDetainReleaseLicense.Columns[2].HeaderText = "Detain Date";
                dgvListDetainReleaseLicense.Columns[2].Width = 80;
                dgvListDetainReleaseLicense.Columns[3].HeaderText = "Is Released";
                dgvListDetainReleaseLicense.Columns[3].Width = 80;
                dgvListDetainReleaseLicense.Columns[4].HeaderText = "Fine Fees";
                dgvListDetainReleaseLicense.Columns[4].Width = 80;
                dgvListDetainReleaseLicense.Columns[5].HeaderText = "Release Date";
                dgvListDetainReleaseLicense.Columns[5].Width = 80;
                dgvListDetainReleaseLicense.Columns[6].HeaderText = "National Number";
                dgvListDetainReleaseLicense.Columns[6].Width = 80;
                dgvListDetainReleaseLicense.Columns[7].HeaderText = "Full Name";
                dgvListDetainReleaseLicense.Columns[7].Width = 140;
                dgvListDetainReleaseLicense.Columns[8].HeaderText = "Release App ID";
                dgvListDetainReleaseLicense.Columns[8].Width = 80;
            }


        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbFilterBy.Text == "Is Released")
            {
                txtFilter.Visible = false;
                cbIsRelease.Visible = true;
                cbIsRelease.Focus();
                cbIsRelease.SelectedIndex = 0;
            }
            else
            {
                txtFilter.Visible = (cbFilterBy.Text != "None");
                cbIsRelease.Visible = false;

            }

            txtFilter.Text = "";
            txtFilter.Focus();
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "Release Applicaation ID"|| cbFilterBy.Text == "Detain ID")
            {
                e.Handled = !char.IsDigit(e.KeyChar) &&!char.IsControl(e.KeyChar);
            }
        }
        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            switch (cbFilterBy.Text)
            {
                case "Detain ID":
                    FilterColumn = "DetainID";
                    break;
                case "Is Released":
                    FilterColumn = "IsReleased";
                    break;
                case "National No":
                    FilterColumn = "NationalNo";
                    break;
                case "Full Name":
                    FilterColumn = "FullName";
                    break;
                case "Release Applicaation ID":
                    FilterColumn = "ReleaseApplicationID";
                    break;

                default:
                    break;
            }

            if (cbFilterBy.Text == "None" || txtFilter.Text == "")
            {
                _dtDetainReleaseLicense.DefaultView.RowFilter = "";
                lblRecordList.Text = dgvListDetainReleaseLicense.Rows.Count.ToString();
                return;
            }
            else
            {
                if (FilterColumn == "DetainID" || FilterColumn == "ReleaseApplicationID")
                {
                    _dtDetainReleaseLicense.DefaultView.RowFilter = string.Format("[{0}] = {1}",FilterColumn,txtFilter.Text.Trim());
                }
                else
                {
                    _dtDetainReleaseLicense.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn,txtFilter.Text.Trim()); 
                }
            }
            lblRecordList.Text = dgvListDetainReleaseLicense.Rows.Count.ToString();

        }

        private void cbIsRelease_SelectedIndexChanged(object sender, EventArgs e)
        {
            string FilterColumn = "IsReleased";
            string FilterValue = cbIsRelease.Text;

            switch (cbIsRelease.Text)
            {
                case "All":
                    break;
                case "Yes":
                    FilterValue = "1";
                    break;
                case "No":
                    FilterValue = "0";
                    break;

                default:
                    break;
            }

            if (cbIsRelease.Text == "All")
                _dtDetainReleaseLicense.DefaultView.RowFilter = "";
            else
                _dtDetainReleaseLicense.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, FilterValue);

            lblRecordList.Text = _dtDetainReleaseLicense.Rows.Count.ToString();
        
        }

        private void btnDetain_Click(object sender, EventArgs e)
        {
            DetainLicenseApplicationForm frm =new DetainLicenseApplicationForm();
            frm.Show();
        }

        private void showPersonInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID = (int)dgvListDetainReleaseLicense.CurrentRow.Cells[1].Value;
            int PersonID = clsLicense.Find(LicenseID).DriverInfo.PersonID;

            PersonDetailsForm frm = new PersonDetailsForm(PersonID);
            frm.ShowDialog();
        }

        private void showLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicneseID = clsLicense.Find((int)dgvListDetainReleaseLicense.CurrentRow.Cells[1].Value).LicenseID;
            ShowDrivingLicenseInfo frm = new ShowDrivingLicenseInfo(LicneseID);
            frm.ShowDialog();
        }

        private void showPersonLiceseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID = (int)dgvListDetainReleaseLicense.CurrentRow.Cells[1].Value;
            int PersonID = clsLicense.Find(LicenseID).DriverInfo.PersonID;
            ShowPersonLicensesHistoryForm frm = new ShowPersonLicensesHistoryForm(PersonID);
            frm.ShowDialog();
        }

        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicneseID = clsLicense.Find((int)dgvListDetainReleaseLicense.CurrentRow.Cells[1].Value).LicenseID;
            ReleaseLicenseApplicationForm frm = new ReleaseLicenseApplicationForm(LicneseID);
            frm.ShowDialog();
            ManageDetainLicenseApplicationForm_Load(null, null);
        }

        private void btnRelease_Click(object sender, EventArgs e)
        {
            ReleaseLicenseApplicationForm frm = new ReleaseLicenseApplicationForm();
            frm.ShowDialog();
            ManageDetainLicenseApplicationForm_Load(null, null);
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            releaseDetainedLicenseToolStripMenuItem.Enabled = (bool)dgvListDetainReleaseLicense.CurrentRow.Cells[3].Value;

        }
    }
}
