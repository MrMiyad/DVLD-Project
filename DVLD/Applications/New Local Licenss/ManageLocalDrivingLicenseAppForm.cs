using DVLD.License;
using DVLD.License.Local_License;
using DVLD.Tests;
using DVLD_BusinessLayer;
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

namespace DVLD.Applications.New_Local_Licenss
{
    public partial class ManageLocalDrivingLicenseAppForm : Form
    {
        DataTable _dtAllLocalDrivingLicenseApplication;
        public ManageLocalDrivingLicenseAppForm()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ManageLocalDrivingLicenseAppForm_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
            _dtAllLocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.GetAllLocalDrivingLicenseApplications();
            dgvListLocalDrivingLicenseApplication.DataSource = _dtAllLocalDrivingLicenseApplication;

            dgvListLocalDrivingLicenseApplication.Columns[0].HeaderText = "L.D.L AppID";
            dgvListLocalDrivingLicenseApplication.Columns[0].Width = 50;

            dgvListLocalDrivingLicenseApplication.Columns[1].HeaderText = "Driving License";
            dgvListLocalDrivingLicenseApplication.Columns[1].Width = 200;

            dgvListLocalDrivingLicenseApplication.Columns[2].HeaderText = "National No";
            dgvListLocalDrivingLicenseApplication.Columns[2].Width = 60;

            dgvListLocalDrivingLicenseApplication.Columns[3].HeaderText = "Full Name";
            dgvListLocalDrivingLicenseApplication.Columns[3].Width = 250;

            dgvListLocalDrivingLicenseApplication.Columns[4].HeaderText = "Application Date";
            dgvListLocalDrivingLicenseApplication.Columns[4].Width = 120;

            dgvListLocalDrivingLicenseApplication.Columns[5].HeaderText = "Passed Test";
            dgvListLocalDrivingLicenseApplication.Columns[5].Width = 50;

            dgvListLocalDrivingLicenseApplication.Columns[6].HeaderText = "Status";
            dgvListLocalDrivingLicenseApplication.Columns[6].Width = 90;

            RecordsListApp.Text = dgvListLocalDrivingLicenseApplication.RowCount.ToString();
        }

        private void btnAddApplication_Click(object sender, EventArgs e)
        {
            NewUpdateLocalDriverLicense frm = new NewUpdateLocalDriverLicense();
            frm.ShowDialog();
            ManageLocalDrivingLicenseAppForm_Load(null, null);

        }

        private void shawApplicationDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LocalDrivingLicenseApplicationInfoForm frm = new LocalDrivingLicenseApplicationInfoForm((int)dgvListLocalDrivingLicenseApplication.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NewUpdateLocalDriverLicense frm = new NewUpdateLocalDriverLicense((int)dgvListLocalDrivingLicenseApplication.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            ManageLocalDrivingLicenseAppForm_Load(null, null);
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {

            txtFilter.Visible = (cbFilterBy.Text != "None");

            if (cbFilterBy.Visible)
            {
                txtFilter.Text = "";
                txtFilter.Focus();
            }

        }

        private void cbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {

            string stringColumn = "";
            switch (cbFilterBy.Text.Trim())
            {
                case "L.D.L.AppID":
                    stringColumn = "LocalDrivingLicenseApplicationID";
                    break;
                case "National No":
                    stringColumn = "NationalNo";
                    break;
                case "Full Name":
                    stringColumn = "FullName";
                    break;
                case "Status":
                    stringColumn = "ApplicationStatus";
                    break;
                default:
                    stringColumn = "None";
                    break;

            }

            if (txtFilter.Text.Trim() == "" || cbFilterBy.Text == "None")
            {
                _dtAllLocalDrivingLicenseApplication.DefaultView.RowFilter = "";
                RecordsListApp.Text = dgvListLocalDrivingLicenseApplication.Rows.Count.ToString();
                return;
            }

            if (stringColumn == "LocalDrivingLicenseApplicationID")
            {
                _dtAllLocalDrivingLicenseApplication.DefaultView.RowFilter = string.Format("[{0}] = {1}", stringColumn, txtFilter.Text.Trim());
            }
            else
                _dtAllLocalDrivingLicenseApplication.DefaultView.RowFilter = string.Format("[{0}] like '{1}%'", stringColumn, txtFilter.Text.Trim());
            RecordsListApp.Text = dgvListLocalDrivingLicenseApplication.Rows.Count.ToString();
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "L.D.L.AppID")
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }

            }
        }

        private void deleteApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete this application?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Cancel)
                return;

            int LocalDrivingLicenseApplicationID = (int)dgvListLocalDrivingLicenseApplication.CurrentRow.Cells[0].Value;

            clsLocalDrivingLicenseApplication localDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicesneApplicationID(LocalDrivingLicenseApplicationID);

            if (localDrivingLicenseApplication != null)
            {
                if (localDrivingLicenseApplication.Delete())
                {
                    MessageBox.Show("Application deleted successfully.", "Confirm Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ManageLocalDrivingLicenseAppForm_Load(null, null);
                }
                else
                {
                    MessageBox.Show("Failed to delete application.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        private void cancelApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to cancel this application?", "Confirm Cancel", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Cancel)
                return;

            int LocalDrivingLicenseApplicationID = (int)dgvListLocalDrivingLicenseApplication.CurrentRow.Cells[0].Value;

            clsLocalDrivingLicenseApplication localDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicesneApplicationID(LocalDrivingLicenseApplicationID);

            if (localDrivingLicenseApplication != null)
            {
                if (localDrivingLicenseApplication.Cancel())
                {
                    MessageBox.Show("Application canceled successfully.", "Confirm Cancel", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ManageLocalDrivingLicenseAppForm_Load(null, null);
                }
                else
                {
                    MessageBox.Show("Failed to cancel application.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvListLocalDrivingLicenseApplication.CurrentRow.Cells[0].Value;
            clsLocalDrivingLicenseApplication LocalDrivingLicenseApplication =
                    clsLocalDrivingLicenseApplication.FindByLocalDrivingLicesneApplicationID
                                                    (LocalDrivingLicenseApplicationID);

            int TotalPassedTests = (int)dgvListLocalDrivingLicenseApplication.CurrentRow.Cells[5].Value;

            bool LicenseExists = LocalDrivingLicenseApplication.IsLicenseIssued();

            issueDrivingLicenseToolStripMenuItem.Enabled = (TotalPassedTests == 3) && !LicenseExists;

            showLicenseToolStripMenuItem.Enabled = LicenseExists;
            editToolStripMenuItem.Enabled = !LicenseExists && (LocalDrivingLicenseApplication.Status == clsLocalDrivingLicenseApplication.enStatus.New);
            ScheduleTestsMenue.Enabled = !LicenseExists;

            cancelApplicationsToolStripMenuItem.Enabled = LocalDrivingLicenseApplication.Status == clsLocalDrivingLicenseApplication.enStatus.New;

            deleteApplicationToolStripMenuItem.Enabled = LocalDrivingLicenseApplication.Status == clsLocalDrivingLicenseApplication.enStatus.New;


            bool PassedVisionTest = LocalDrivingLicenseApplication.DoesPassTestType(clsTestType.enTestType.VisionTest);
            bool PassedWrittingTest = LocalDrivingLicenseApplication.DoesPassTestType(clsTestType.enTestType.WrittenTest);
            bool PassedStreetTest = LocalDrivingLicenseApplication.DoesPassTestType(clsTestType.enTestType.StreetTest);

            ScheduleTestsMenue.Enabled = (!PassedVisionTest || !PassedWrittingTest || !PassedStreetTest) && LocalDrivingLicenseApplication.Status == clsLocalDrivingLicenseApplication.enStatus.New;

            if (ScheduleTestsMenue.Enabled)
            {
                schedulvisiontestToolStripMenuItem.Enabled = !PassedVisionTest;

                scheduleWrittenTestToolStripMenuItem.Enabled = PassedVisionTest && !PassedWrittingTest;

                scheduleStreetTestToolStripMenuItem.Enabled = PassedVisionTest && PassedWrittingTest && !PassedStreetTest;
            }


        }

        private void schedulvisiontestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalLicenseApplicationID = (int)dgvListLocalDrivingLicenseApplication.CurrentRow.Cells[0].Value;
            ListTestAppointmentForm frm = new ListTestAppointmentForm(LocalLicenseApplicationID,clsTestType.enTestType.VisionTest);
            frm.Show();
            ManageLocalDrivingLicenseAppForm_Load(null, null);

        }

        private void scheduleWrittenTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalLicenseApplicationID = (int)dgvListLocalDrivingLicenseApplication.CurrentRow.Cells[0].Value;
            ListTestAppointmentForm frm = new ListTestAppointmentForm(LocalLicenseApplicationID, clsTestType.enTestType.WrittenTest);
            frm.Show();
            ManageLocalDrivingLicenseAppForm_Load(null, null);

        }

        private void scheduleStreetTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalLicenseApplicationID = (int)dgvListLocalDrivingLicenseApplication.CurrentRow.Cells[0].Value;
            ListTestAppointmentForm frm = new ListTestAppointmentForm(LocalLicenseApplicationID, clsTestType.enTestType.StreetTest);
            frm.Show();
            ManageLocalDrivingLicenseAppForm_Load(null, null);

        }

        private void issueDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalLicenseApplicationID = (int)dgvListLocalDrivingLicenseApplication.CurrentRow.Cells[0].Value;
            IssueDriverLicenseFirstTimeForm frm = new IssueDriverLicenseFirstTimeForm(LocalLicenseApplicationID);
            frm.Show();
            ManageLocalDrivingLicenseAppForm_Load(null, null);
        }

        private void showLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvListLocalDrivingLicenseApplication.CurrentRow.Cells[0].Value;

            int LicenseID = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicesneApplicationID(LocalDrivingLicenseApplicationID).GetActiveLicenseID();


            ShowDrivingLicenseInfo frm = new ShowDrivingLicenseInfo(LicenseID);
            frm.Show();
        }

        private void showPersonLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicesneApplicationID( (int)dgvListLocalDrivingLicenseApplication.CurrentRow.Cells[0].Value).PersonID;
            
            ShowPersonLicensesHistoryForm frm = new ShowPersonLicensesHistoryForm(PersonID);
            frm.Show();

        }
    }
}
