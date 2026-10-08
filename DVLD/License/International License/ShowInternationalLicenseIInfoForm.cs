using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.License.International_License
{
    public partial class ShowInternationalLicenseIInfoForm : Form
    {
        int _InternationalLicenseID = -1;
        public ShowInternationalLicenseIInfoForm(int InternationalLicenseID)
        {
            _InternationalLicenseID = InternationalLicenseID;
            InitializeComponent();
        }

        private void ShowInternationalLicenseIInfoForm_Load(object sender, EventArgs e)
        {
            if (_InternationalLicenseID != -1)
            {
                usShowInternationalLicenseInfo1.LoadInfo(_InternationalLicenseID);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
