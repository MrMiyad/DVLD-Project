using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.License
{
    public partial class ShowPersonLicensesHistoryForm : Form
    {
        int _PersonID = -1;

        public ShowPersonLicensesHistoryForm()
        {
            InitializeComponent();
        }
        public ShowPersonLicensesHistoryForm(int PersonID)
        {
            InitializeComponent();
            _PersonID = PersonID;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ShowPersonLicensesHistoryForm_Load(object sender, EventArgs e)
        {
            if (_PersonID != -1)
            {
                usFilterPersonInfo1.LoadPersonData(_PersonID);
                usFilterPersonInfo1.FilterEnabled = false;
                usDriverLicense1.LoadInfoByPersonID(_PersonID);
            }
            else
            {
                usFilterPersonInfo1.FilterEnabled = true;
            }



        }

        private void usFilterPersonInfo1_OnPersonSelected(int obj)
        {
            _PersonID = obj;
            if (_PersonID == -1)
            {
                usDriverLicense1.Clear();
            }
            else
            {
                usDriverLicense1.LoadInfoByPersonID(_PersonID);
            }
        }
    }
}
