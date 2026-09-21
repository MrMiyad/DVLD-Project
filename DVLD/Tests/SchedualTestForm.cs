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
    public partial class SchedualTestForm : Form
    {
        int _LocalDrivingLicenseApplicationID = -1;
        clsTestType.enTestType _TestType = clsTestType.enTestType.VisionTest;

        int _AppointmentID = -1;
        public SchedualTestForm(int LocalDrivingLicenseApplicationID, clsTestType.enTestType TestType, int AppointmentID = -1)
        {
            InitializeComponent();
            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            _TestType = TestType;
            _AppointmentID = AppointmentID;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SchedualTestForm_Load(object sender, EventArgs e)
        {
         usScheduleTest1.TestTypeID = _TestType;
         usScheduleTest1.LoadInfo(_LocalDrivingLicenseApplicationID, _AppointmentID);
        }
    }
}
