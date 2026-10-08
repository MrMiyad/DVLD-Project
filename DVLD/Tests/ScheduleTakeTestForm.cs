using DVLD.Global_Classes;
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
    public partial class ScheduleTakeTestForm : Form
    {
        private int _TestAppointmentID = -1;
        private clsTestType.enTestType _TestTypeID;
        private int _TestID = -1;
        private clsTest _Test;

        public ScheduleTakeTestForm(int TestAppointmentID, clsTestType.enTestType TestTypeID)
        {
            InitializeComponent();
            _TestAppointmentID = TestAppointmentID;
            _TestTypeID = TestTypeID;
        }

        private void ScheduleTakeTestForm_Load(object sender, EventArgs e)
        {
            usScheduledTest1.TestTypeID = _TestTypeID;
            usScheduledTest1.LoadInfo(_TestAppointmentID);

            if (usScheduledTest1.TestAppointmentID == -1)
                btnSave.Enabled = false;
            else
                btnSave.Enabled = true;

            _TestID = usScheduledTest1.TestID;

            if (_TestID != -1)
            {
                _Test = clsTest.Find(_TestID);
                if (_Test.TestResult)
                    rdPass.Checked = true;
                else
                    rdFail.Checked = true;

                txtNote.Text = _Test.Notes;

                lbMessage.Visible = true;
                rdFail.Enabled = false;
                rdPass.Enabled = false;

            }
            else
            {
                _Test = new clsTest();
            }


        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are you sure you want to save the test result?", "Confirm Save", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _Test.TestAppointmentID = _TestAppointmentID;
                _Test.TestResult = rdPass.Checked;
                _Test.Notes = txtNote.Text;
                _Test.CreatedByUserID = clsGlobal.CurrentUser.UserID;

                if (_Test.Save())
                {
                    MessageBox.Show("Test result saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnSave.Enabled = false;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Failed to save test result.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
