using DVLD.License;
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

namespace DVLD.Drivers
{
    public partial class ManageDriversForm : Form
    {
        DataTable dtAllDrivers;
        public ManageDriversForm()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ManageDriversForm_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
            dtAllDrivers = clsDriver.GetAllDrivers();
            dgvListDrivers.DataSource = dtAllDrivers;
            if (dtAllDrivers.Rows.Count > 0)
            {
                dgvListDrivers.Columns[0].HeaderText = "Driver ID";
                dgvListDrivers.Columns[0].Width = 80;

                dgvListDrivers.Columns[1].HeaderText = "Person ID";
                dgvListDrivers.Columns[1].Width = 80;

                dgvListDrivers.Columns[2].HeaderText = "National No";
                dgvListDrivers.Columns[2].Width = 80;

                dgvListDrivers.Columns[3].HeaderText = "Full Name";
                dgvListDrivers.Columns[3].Width = 250;

                dgvListDrivers.Columns[4].HeaderText = "Date";
                dgvListDrivers.Columns[4].Width = 130;

                dgvListDrivers.Columns[5].HeaderText = "Active Licenses";
                dgvListDrivers.Columns[5].Width = 80;
            }
            RecordsListDrivers.Text = dgvListDrivers.RowCount.ToString();
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilter.Visible = (cbFilterBy.SelectedIndex != 0);
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            string stringColumn = "";
            switch (cbFilterBy.Text.Trim())
            {
                case "Driver ID":
                    stringColumn = "DriverID";
                    break;
                case "Person ID":
                    stringColumn = "PersonID";
                    break;
                case "National No":
                    stringColumn = "NationalNo";
                    break;
                case "Full Name":
                    stringColumn     = "FullName";
                    break;
                case "None":
                    stringColumn = "";
                    break;
                default:
                    break;
            }

            if (txtFilter.Text.Trim() == "" || cbFilterBy.Text.Trim() == "Null")
            {
                dtAllDrivers.DefaultView.RowFilter = "";
                RecordsListDrivers.Text = dgvListDrivers.RowCount.ToString();
                return;
            }
            if (cbFilterBy.Text.Trim() == "Full Name" || cbFilterBy.Text.Trim() == "National No")
            {
                dtAllDrivers.DefaultView.RowFilter = string.Format("{0} LIKE '%{1}%'", stringColumn, txtFilter.Text.Trim());
            }
            else
            {
                dtAllDrivers.DefaultView.RowFilter = string.Format("[{0}] = {1}",stringColumn, txtFilter.Text.Trim());
            }
            RecordsListDrivers.Text = dgvListDrivers.RowCount.ToString();

        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text.Trim() == "Driver ID" || cbFilterBy.Text.Trim() == "Person ID")
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
        }

        private void showPersonInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PersonDetailsForm frm = new PersonDetailsForm((int)dgvListDrivers.CurrentRow.Cells[1].Value);
            frm.Show();
        }

        private void shoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowPersonLicensesHistoryForm frm = new ShowPersonLicensesHistoryForm((int)dgvListDrivers.CurrentRow.Cells[1].Value);
            frm.Show();
        }
    }
}
