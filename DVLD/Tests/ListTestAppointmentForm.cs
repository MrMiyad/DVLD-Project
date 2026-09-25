using DVLD.Properties;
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

namespace DVLD.Tests
{
    public partial class ListTestAppointmentForm : Form
    {
        DataTable _dtAllAppointments;
        int _LocalLicenseApplicationID = 0;
        clsTestType.enTestType _TestType;
        public ListTestAppointmentForm(int LocalLicenseApplicationID, clsTestType.enTestType TestType)
        {
            InitializeComponent();
            _LocalLicenseApplicationID = LocalLicenseApplicationID;
            _TestType = TestType;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        void _LoadTitlePictureTest()
        {
            switch (_TestType)
            {
                case clsTestType.enTestType.VisionTest:
                    pbTest.Image = Resources.Vision_512;
                    lbTitleTest.Text = "Vision Test Appointment";
                    break;
                case clsTestType.enTestType.WrittenTest:
                    pbTest.Image = Resources.Written_Test_32_Sechdule;
                    lbTitleTest.Text = "Written Test Appointment";
                    break;
                case clsTestType.enTestType.StreetTest:
                    pbTest.Image = Resources.Street_Test_32;
                    lbTitleTest.Text = "Street Test Appointment";
                    break;
            }

        }

        private void ListTestAppointmentForm_Load(object sender, EventArgs e)
        {
            _LoadTitlePictureTest();
            usLocalDrivingLicenseApplicationInfo1.LoadApplicationInfoByLocalDrivingLicenseAppID(_LocalLicenseApplicationID);

            _dtAllAppointments = clsTestAppointment.GetApplicationTestAppointmentsPerTestType(_LocalLicenseApplicationID, _TestType);

            if (_dtAllAppointments.Rows.Count > 0)
            {
                dgvListAppointments.DataSource = _dtAllAppointments;

                dgvListAppointments.Columns[0].HeaderText = "Appointment ID";
                dgvListAppointments.Columns[0].Width = 100;

                dgvListAppointments.Columns[1].HeaderText = "Appointment Date";
                dgvListAppointments.Columns[1].Width = 130;

                dgvListAppointments.Columns[2].HeaderText = "Paid Fees";
                dgvListAppointments.Columns[2].Width = 100;

                dgvListAppointments.Columns[3].HeaderText = "Is Locked";
                dgvListAppointments.Columns[3].Width = 70;
            }
            RecordsListAppointments.Text = dgvListAppointments.RowCount.ToString();
        }

        private void btnAddAppointment_Click(object sender, EventArgs e)
        {
            clsLocalDrivingLicenseApplication localDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicesneApplicationID(_LocalLicenseApplicationID);

            if (localDrivingLicenseApplication.IsThereAnActiveScheduledTest(_TestType))
            {
                MessageBox.Show("Person already has an active scheduled test for this.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            clsTest LastTest = localDrivingLicenseApplication.GetLastTestPerTestType(_TestType);

            if (LastTest == null)
            {
                SchedualTestForm scheduleTestForm = new SchedualTestForm(_LocalLicenseApplicationID, _TestType);
                scheduleTestForm.ShowDialog();
                ListTestAppointmentForm_Load(null, null);
                return;
            }

            if (LastTest.TestResult == true)
            {
                MessageBox.Show("Person has already passed this test type.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;

            }

            SchedualTestForm scheduleTestForm1 = new SchedualTestForm(_LocalLicenseApplicationID, _TestType);
            scheduleTestForm1.ShowDialog();
            ListTestAppointmentForm_Load(null, null);
            return;

        }

        private void editToolSztripMenuItem_Click(object sender, EventArgs e)
        {
            int TestAppointmentID = ((int)dgvListAppointments.CurrentRow.Cells[0].Value);

            SchedualTestForm scheduleTestForm = new SchedualTestForm(_LocalLicenseApplicationID, _TestType, TestAppointmentID);
            scheduleTestForm.ShowDialog();
            ListTestAppointmentForm_Load(null, null);
        }

        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int TestAppointmentID = ((int)dgvListAppointments.CurrentRow.Cells[0].Value);

            ScheduleTakeTestForm scheduleTestForm = new ScheduleTakeTestForm(TestAppointmentID, _TestType);
            scheduleTestForm.ShowDialog();
            ListTestAppointmentForm_Load(null, null);
        }

        private void editScheduleTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int TestAppointmentID = ((int)dgvListAppointments.CurrentRow.Cells[0].Value);

            SchedualTestForm scheduleTestForm = new SchedualTestForm(_LocalLicenseApplicationID, _TestType, TestAppointmentID);
            scheduleTestForm.ShowDialog();
            ListTestAppointmentForm_Load(null, null);
        }
    }
}
