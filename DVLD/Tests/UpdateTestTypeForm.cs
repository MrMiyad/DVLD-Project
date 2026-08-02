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
    public partial class UpdateTestTypeForm : Form
    {
        public clsTestType.enTestType _TestTypeID = clsTestType.enTestType.VisionTest;

        public clsTestType _Test;
        public UpdateTestTypeForm(clsTestType.enTestType TestID)
        {
            InitializeComponent();
            _TestTypeID = TestID;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void UpdateTestTypeForm_Load(object sender, EventArgs e)
        {
            _Test = clsTestType.Find(_TestTypeID);
            if (_Test != null)
            {
                lbID.Text = ((int)_TestTypeID).ToString();
                txtTitle.Text = _Test.Title;
                txtDescription.Text = _Test.Description;
                txtFees.Text = _Test.Fees.ToString();
            }
            else
            {
                MessageBox.Show("Could not find test type with id =" + _TestTypeID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }

        }

        private void txtTitle_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtTitle.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtTitle, "Title connt be empty");
            }
            else
                errorProvider1.SetError(txtTitle, null);

        }

        private void txtDescription_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtDescription.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtDescription, "Description connt be empty");
            }
            else
                errorProvider1.SetError(txtDescription, null);
        }

        private void txtFees_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFees.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFees, "fees connt be empty");
            }
            else
                errorProvider1.SetError(txtFees, null);

            if (!clsValidation.IsNumber(txtFees.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFees, "Invalid number");
            }
            else
                errorProvider1.SetError(txtFees, null);

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren())
            {
                MessageBox.Show("Some fields are not valide!.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
                _Test.Title = txtTitle.Text;
                _Test.Description = txtDescription.Text;
                _Test.Fees = Convert.ToSingle(txtFees.Text);
                if (_Test.Save())
                {
                    MessageBox.Show("Test Type Updated Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Failed to Update Test Type", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }

