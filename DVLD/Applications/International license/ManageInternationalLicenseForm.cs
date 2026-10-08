using DVLD.License;
using DVLD.License.International_License;
using DVLD.People;
using DVLD_BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Applications.International_license
{
    public partial class ManageInternationalLicenseForm : Form
    {
        DataTable _dtInternationalLicenseApplications;
        public ManageInternationalLicenseForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAddApplication_Click(object sender, EventArgs e)
        {
            NewInternationalLicenseApplicationForm frm = new NewInternationalLicenseApplicationForm();
            frm.Show();
             ManageInternationalLicenseForm_Load(null, null);
        }

        private void ManageInternationalLicenseForm_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
            _dtInternationalLicenseApplications = clsInternationalLicense.GetAllInternationalLicense();
            dgvListInternationalLicenseApplication.DataSource = _dtInternationalLicenseApplications;

            if (dgvListInternationalLicenseApplication.RowCount >0)
            {
                dgvListInternationalLicenseApplication.Columns[0].HeaderText = "Int.License ID";
                dgvListInternationalLicenseApplication.Columns[0].Width = 100;
                dgvListInternationalLicenseApplication.Columns[1].HeaderText = "Application ID";
                dgvListInternationalLicenseApplication.Columns[1].Width = 100;
                dgvListInternationalLicenseApplication.Columns[2].HeaderText = "Driver ID";
                dgvListInternationalLicenseApplication.Columns[2].Width = 100;
                dgvListInternationalLicenseApplication.Columns[3].HeaderText = "L.License ID";
                dgvListInternationalLicenseApplication.Columns[3].Width = 100;
                dgvListInternationalLicenseApplication.Columns[4].HeaderText = "Issue Date ID";
                dgvListInternationalLicenseApplication.Columns[4].Width = 120;
                dgvListInternationalLicenseApplication.Columns[5].HeaderText = "Expiration Date";
                dgvListInternationalLicenseApplication.Columns[5].Width = 120;
                dgvListInternationalLicenseApplication.Columns[6].HeaderText = "Is Active";
                dgvListInternationalLicenseApplication.Columns[6].Width = 80;
            }
            lblRecordList.Text = dgvListInternationalLicenseApplication.RowCount.ToString();
        }

        private void showPersonInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = clsDriver.FindByDriverID((int)dgvListInternationalLicenseApplication.CurrentRow.Cells[2].Value).PersonID;
            PersonDetailsForm frm = new PersonDetailsForm(PersonID);
            frm.Show();
        }

        private void showLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowInternationalLicenseIInfoForm frm = new ShowInternationalLicenseIInfoForm((int)dgvListInternationalLicenseApplication.CurrentRow.Cells[0].Value);
            frm.Show();
        }

        private void showPersonLiceseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = clsDriver.FindByDriverID((int)dgvListInternationalLicenseApplication.CurrentRow.Cells[2].Value).PersonID;

            ShowPersonLicensesHistoryForm frm = new
                ShowPersonLicensesHistoryForm(PersonID);
            frm.Show();
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.Text == "Is Active")
            {
                cbIsActive.Visible = true;
                txtFilter.Visible = false;
                cbIsActive.Focus();
                cbIsActive.SelectedIndex = 0;
            }
            else
            {
                txtFilter.Visible = (cbFilterBy.Text != "None");
                cbIsActive.Visible = false;

                if (cbFilterBy.Text == "None")
                {
                    txtFilter.Enabled = false;
                }
                else
                {
                    txtFilter.Enabled = true;
                    txtFilter.Text = "";
                    txtFilter.Focus();
                }
            }
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            switch (cbFilterBy.Text)
            {
                case "International Licese ID":
                    FilterColumn = "InternationalLicenseID";
                    break;
                case "Application ID":
                        FilterColumn = "ApplicationID";
                        break;

                case "Driver ID":
                    FilterColumn = "DriverID";
                    break;

                case "Local License ID":
                    FilterColumn = "IssuedUsingLocalLicenseID";
                    break;
                case "Is Active":
                    FilterColumn = "IsActive";
                    break;
                default:
                    FilterColumn = "None";
                    break;
            }

            if(txtFilter.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtInternationalLicenseApplications.DefaultView.RowFilter = "";
                lblRecordList.Text = dgvListInternationalLicenseApplication.Rows.Count.ToString();
            }

            _dtInternationalLicenseApplications.DefaultView.RowFilter = string.Format("[{0}]={1}",FilterColumn,txtFilter.Text.Trim());
            lblRecordList.Text = dgvListInternationalLicenseApplication.Rows.Count.ToString();

        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            string FilterColumn = "IsActive";
            string FilterValue = cbIsActive.Text;
            switch (cbIsActive.Text)
            {
                case "Yes":
                    FilterValue = "0";
                    break;
                case "No":
                    FilterValue = "1";
                    break;
                case "All":
                    break;
            }
            if (cbIsActive.Text == "All")
                _dtInternationalLicenseApplications.DefaultView.RowFilter = "";
            else
                _dtInternationalLicenseApplications.DefaultView.RowFilter = string.Format("{[0]}={1}",FilterColumn,FilterValue);
           lblRecordList.Text= _dtInternationalLicenseApplications.Rows.Count.ToString();
        }
    }
}
