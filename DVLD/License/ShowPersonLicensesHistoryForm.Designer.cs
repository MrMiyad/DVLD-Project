namespace DVLD.License
{
    partial class ShowPersonLicensesHistoryForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.TitleShowLicenseInfo = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.usDriverLicense1 = new DVLD.License.Controls.usDriverLicense();
            this.usFilterPersonInfo1 = new DVLD.People.usFilterPersonInfo();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Black;
            this.panel1.Controls.Add(this.TitleShowLicenseInfo);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1085, 92);
            this.panel1.TabIndex = 124;
            // 
            // TitleShowLicenseInfo
            // 
            this.TitleShowLicenseInfo.AutoSize = true;
            this.TitleShowLicenseInfo.Font = new System.Drawing.Font("Microsoft PhagsPa", 20.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.TitleShowLicenseInfo.ForeColor = System.Drawing.Color.White;
            this.TitleShowLicenseInfo.Location = new System.Drawing.Point(377, 20);
            this.TitleShowLicenseInfo.Name = "TitleShowLicenseInfo";
            this.TitleShowLicenseInfo.Size = new System.Drawing.Size(260, 44);
            this.TitleShowLicenseInfo.TabIndex = 83;
            this.TitleShowLicenseInfo.Text = "License History";
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.White;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.Black;
            this.btnClose.Image = global::DVLD.Properties.Resources.Close_321;
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(807, 867);
            this.btnClose.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(173, 47);
            this.btnClose.TabIndex = 126;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // usDriverLicense1
            // 
            this.usDriverLicense1.BackColor = System.Drawing.Color.White;
            this.usDriverLicense1.Location = new System.Drawing.Point(12, 564);
            this.usDriverLicense1.Name = "usDriverLicense1";
            this.usDriverLicense1.Size = new System.Drawing.Size(1061, 298);
            this.usDriverLicense1.TabIndex = 125;
            // 
            // usFilterPersonInfo1
            // 
            this.usFilterPersonInfo1.BackColor = System.Drawing.Color.White;
            this.usFilterPersonInfo1.FilterEnabled = true;
            this.usFilterPersonInfo1.Location = new System.Drawing.Point(0, 77);
            this.usFilterPersonInfo1.Name = "usFilterPersonInfo1";
            this.usFilterPersonInfo1.ShowAddPerson = true;
            this.usFilterPersonInfo1.Size = new System.Drawing.Size(1073, 472);
            this.usFilterPersonInfo1.TabIndex = 0;
            this.usFilterPersonInfo1.OnPersonSelected += new System.Action<int>(this.usFilterPersonInfo1_OnPersonSelected);
            // 
            // ShowPersonLicensesHistoryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1085, 925);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.usDriverLicense1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.usFilterPersonInfo1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "ShowPersonLicensesHistoryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Show PersonL icenses History";
            this.Load += new System.EventHandler(this.ShowPersonLicensesHistoryForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private People.usFilterPersonInfo usFilterPersonInfo1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label TitleShowLicenseInfo;
        private Controls.usDriverLicense usDriverLicense1;
        private System.Windows.Forms.Button btnClose;
    }
}