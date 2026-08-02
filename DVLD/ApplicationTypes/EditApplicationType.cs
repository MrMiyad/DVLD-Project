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

namespace DVLD.ApplicationTypes
{
    public partial class EditApplicationType : Form
    {
        private int _ApplicationTypeID;

        private clsApplicationType _ApplicationType;
        public EditApplicationType(int ApplicationTypeID)
        {
            InitializeComponent();
            _ApplicationTypeID = ApplicationTypeID;
        }

        private void _ResetDefaultValue()
        {
            lbApplicationID.Text = "[???]";
            txtApplicationTypeTitle.Text = "";
            txtApplicaationTypeFees.Text = "";
        }

        private void _LoadApplocationTypeInfo()
        {
            lbApplicationID.Text = _ApplicationType.ID.ToString();
            txtApplicationTypeTitle.Text = _ApplicationType.Title;
            txtApplicaationTypeFees.Text = _ApplicationType.Fees.ToString();
        }

        private void EditApplicationType_Load(object sender, EventArgs e)
        {
            _ResetDefaultValue();

            _ApplicationType = clsApplicationType.Find(_ApplicationTypeID);

            if (_ApplicationType == null)
            {
                this.Close();
            }

            _LoadApplocationTypeInfo();

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valide!.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            _ApplicationType.Title = txtApplicationTypeTitle.Text;
            _ApplicationType.Fees = Convert.ToSingle(txtApplicaationTypeFees.Text);

            if (_ApplicationType.Save())
            {
                MessageBox.Show("Application Type updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Failed to update Application Type.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtApplicationTypeTitle_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtApplicationTypeTitle.Text.Trim()))
            {
                errorProvider1.SetError(txtApplicationTypeTitle, "Title cannot be empty.");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtApplicationTypeTitle, null);

            }
        }

        private void txtApplicaationTypeFees_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtApplicaationTypeFees.Text.Trim()))
            {
                errorProvider1.SetError(txtApplicaationTypeFees, "Fees connot by empty!");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtApplicaationTypeFees, null);
            }

            if (!clsValidation.IsNumber(txtApplicaationTypeFees.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtApplicaationTypeFees, "Invalid Number");
            }
            else
            {
                errorProvider1.SetError(txtApplicaationTypeFees, null);
            }
        }
    }
}
