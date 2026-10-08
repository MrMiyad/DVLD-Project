namespace DVLD
{
    partial class MainForm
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
            this.menuMain = new System.Windows.Forms.MenuStrip();
            this.menuApplications = new System.Windows.Forms.ToolStripMenuItem();
            this.asdfsadfsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.newDrivingLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.localLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.internationalLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.renewDrivingLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.replacToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.releaseDetainedToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.detakeLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.asdfasdfToolStripMenuItem = new System.Windows.Forms.ToolStripSeparator();
            this.vehicleLicenseServicesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.internationalDrivingLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.manageApplicatonToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.manageDetainedLicesneToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.detainLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.releaseDetainedLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.manageApplicationsTypesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.manageTestTypesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuPeople = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDrivers = new System.Windows.Forms.ToolStripMenuItem();
            this.menuUsers = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAccountSettings = new System.Windows.Forms.ToolStripMenuItem();
            this.currentUserInfoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.changePasswordToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.signOutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuMain
            // 
            this.menuMain.BackColor = System.Drawing.Color.Black;
            this.menuMain.Font = new System.Drawing.Font("Segoe UI Black", 15.2F, System.Drawing.FontStyle.Bold);
            this.menuMain.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuApplications,
            this.menuPeople,
            this.menuDrivers,
            this.menuUsers,
            this.menuAccountSettings});
            this.menuMain.Location = new System.Drawing.Point(0, 0);
            this.menuMain.Name = "menuMain";
            this.menuMain.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
            this.menuMain.Size = new System.Drawing.Size(1146, 72);
            this.menuMain.TabIndex = 0;
            this.menuMain.Text = "menuMain";
            // 
            // menuApplications
            // 
            this.menuApplications.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.asdfsadfsToolStripMenuItem,
            this.asdfasdfToolStripMenuItem,
            this.vehicleLicenseServicesToolStripMenuItem,
            this.toolStripSeparator3,
            this.manageApplicatonToolStripMenuItem,
            this.manageApplicationsTypesToolStripMenuItem,
            this.manageTestTypesToolStripMenuItem});
            this.menuApplications.Font = new System.Drawing.Font("Segoe UI Black", 15.2F, System.Drawing.FontStyle.Bold);
            this.menuApplications.ForeColor = System.Drawing.Color.White;
            this.menuApplications.Image = global::DVLD.Properties.Resources.Applications;
            this.menuApplications.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.menuApplications.Name = "menuApplications";
            this.menuApplications.Size = new System.Drawing.Size(255, 68);
            this.menuApplications.Text = "Applications";
            this.menuApplications.Click += new System.EventHandler(this.menuApplications_Click);
            // 
            // asdfsadfsToolStripMenuItem
            // 
            this.asdfsadfsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newDrivingLicenseToolStripMenuItem,
            this.toolStripSeparator1,
            this.renewDrivingLicenseToolStripMenuItem,
            this.toolStripSeparator2,
            this.replacToolStripMenuItem,
            this.releaseDetainedToolStripMenuItem,
            this.detakeLicenseToolStripMenuItem});
            this.asdfsadfsToolStripMenuItem.Image = global::DVLD.Properties.Resources.List_32;
            this.asdfsadfsToolStripMenuItem.Name = "asdfsadfsToolStripMenuItem";
            this.asdfsadfsToolStripMenuItem.Size = new System.Drawing.Size(461, 40);
            this.asdfsadfsToolStripMenuItem.Text = "Driving License Services";
            this.asdfsadfsToolStripMenuItem.Click += new System.EventHandler(this.asdfsadfsToolStripMenuItem_Click);
            // 
            // newDrivingLicenseToolStripMenuItem
            // 
            this.newDrivingLicenseToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.localLicenseToolStripMenuItem,
            this.internationalLicenseToolStripMenuItem});
            this.newDrivingLicenseToolStripMenuItem.Name = "newDrivingLicenseToolStripMenuItem";
            this.newDrivingLicenseToolStripMenuItem.Size = new System.Drawing.Size(651, 40);
            this.newDrivingLicenseToolStripMenuItem.Text = "New Driving License";
            // 
            // localLicenseToolStripMenuItem
            // 
            this.localLicenseToolStripMenuItem.Name = "localLicenseToolStripMenuItem";
            this.localLicenseToolStripMenuItem.Size = new System.Drawing.Size(372, 40);
            this.localLicenseToolStripMenuItem.Text = "Local License";
            this.localLicenseToolStripMenuItem.Click += new System.EventHandler(this.localLicenseToolStripMenuItem_Click);
            // 
            // internationalLicenseToolStripMenuItem
            // 
            this.internationalLicenseToolStripMenuItem.Name = "internationalLicenseToolStripMenuItem";
            this.internationalLicenseToolStripMenuItem.Size = new System.Drawing.Size(372, 40);
            this.internationalLicenseToolStripMenuItem.Text = "International License";
            this.internationalLicenseToolStripMenuItem.Click += new System.EventHandler(this.internationalLicenseToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(648, 6);
            // 
            // renewDrivingLicenseToolStripMenuItem
            // 
            this.renewDrivingLicenseToolStripMenuItem.Name = "renewDrivingLicenseToolStripMenuItem";
            this.renewDrivingLicenseToolStripMenuItem.Size = new System.Drawing.Size(651, 40);
            this.renewDrivingLicenseToolStripMenuItem.Text = "Renew Driving License";
            this.renewDrivingLicenseToolStripMenuItem.Click += new System.EventHandler(this.renewDrivingLicenseToolStripMenuItem_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(648, 6);
            // 
            // replacToolStripMenuItem
            // 
            this.replacToolStripMenuItem.Name = "replacToolStripMenuItem";
            this.replacToolStripMenuItem.Size = new System.Drawing.Size(651, 40);
            this.replacToolStripMenuItem.Text = "Replacement  for Lost or Damaged License";
            this.replacToolStripMenuItem.Click += new System.EventHandler(this.replacToolStripMenuItem_Click);
            // 
            // releaseDetainedToolStripMenuItem
            // 
            this.releaseDetainedToolStripMenuItem.Name = "releaseDetainedToolStripMenuItem";
            this.releaseDetainedToolStripMenuItem.Size = new System.Drawing.Size(651, 40);
            this.releaseDetainedToolStripMenuItem.Text = "Release Detained Driving License";
            this.releaseDetainedToolStripMenuItem.Click += new System.EventHandler(this.releaseDetainedToolStripMenuItem_Click);
            // 
            // detakeLicenseToolStripMenuItem
            // 
            this.detakeLicenseToolStripMenuItem.Name = "detakeLicenseToolStripMenuItem";
            this.detakeLicenseToolStripMenuItem.Size = new System.Drawing.Size(651, 40);
            this.detakeLicenseToolStripMenuItem.Text = "Detake License";
            this.detakeLicenseToolStripMenuItem.Click += new System.EventHandler(this.detakeLicenseToolStripMenuItem_Click);
            // 
            // asdfasdfToolStripMenuItem
            // 
            this.asdfasdfToolStripMenuItem.Name = "asdfasdfToolStripMenuItem";
            this.asdfasdfToolStripMenuItem.Size = new System.Drawing.Size(458, 6);
            this.asdfasdfToolStripMenuItem.Click += new System.EventHandler(this.asdfasdfToolStripMenuItem_Click);
            // 
            // vehicleLicenseServicesToolStripMenuItem
            // 
            this.vehicleLicenseServicesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lToolStripMenuItem,
            this.internationalDrivingLicenseToolStripMenuItem});
            this.vehicleLicenseServicesToolStripMenuItem.Image = global::DVLD.Properties.Resources.Driver_License_48;
            this.vehicleLicenseServicesToolStripMenuItem.Name = "vehicleLicenseServicesToolStripMenuItem";
            this.vehicleLicenseServicesToolStripMenuItem.Size = new System.Drawing.Size(461, 40);
            this.vehicleLicenseServicesToolStripMenuItem.Text = "Manage Applications";
            // 
            // lToolStripMenuItem
            // 
            this.lToolStripMenuItem.Image = global::DVLD.Properties.Resources.Local_Driving_License_512;
            this.lToolStripMenuItem.Name = "lToolStripMenuItem";
            this.lToolStripMenuItem.Size = new System.Drawing.Size(542, 40);
            this.lToolStripMenuItem.Text = "Local Driving License Applications";
            this.lToolStripMenuItem.Click += new System.EventHandler(this.lToolStripMenuItem_Click);
            // 
            // internationalDrivingLicenseToolStripMenuItem
            // 
            this.internationalDrivingLicenseToolStripMenuItem.Image = global::DVLD.Properties.Resources.International_32;
            this.internationalDrivingLicenseToolStripMenuItem.Name = "internationalDrivingLicenseToolStripMenuItem";
            this.internationalDrivingLicenseToolStripMenuItem.Size = new System.Drawing.Size(542, 40);
            this.internationalDrivingLicenseToolStripMenuItem.Text = "International Driving License";
            this.internationalDrivingLicenseToolStripMenuItem.Click += new System.EventHandler(this.internationalDrivingLicenseToolStripMenuItem_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(458, 6);
            // 
            // manageApplicatonToolStripMenuItem
            // 
            this.manageApplicatonToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.manageDetainedLicesneToolStripMenuItem,
            this.detainLicenseToolStripMenuItem,
            this.releaseDetainedLicenseToolStripMenuItem});
            this.manageApplicatonToolStripMenuItem.Image = global::DVLD.Properties.Resources.Manage_Applications_32;
            this.manageApplicatonToolStripMenuItem.Name = "manageApplicatonToolStripMenuItem";
            this.manageApplicatonToolStripMenuItem.Size = new System.Drawing.Size(461, 40);
            this.manageApplicatonToolStripMenuItem.Text = "Detain Licenses";
            // 
            // manageDetainedLicesneToolStripMenuItem
            // 
            this.manageDetainedLicesneToolStripMenuItem.Name = "manageDetainedLicesneToolStripMenuItem";
            this.manageDetainedLicesneToolStripMenuItem.Size = new System.Drawing.Size(433, 40);
            this.manageDetainedLicesneToolStripMenuItem.Text = "Manage Detained Licesne";
            this.manageDetainedLicesneToolStripMenuItem.Click += new System.EventHandler(this.manageDetainedLicesneToolStripMenuItem_Click);
            // 
            // detainLicenseToolStripMenuItem
            // 
            this.detainLicenseToolStripMenuItem.Name = "detainLicenseToolStripMenuItem";
            this.detainLicenseToolStripMenuItem.Size = new System.Drawing.Size(433, 40);
            this.detainLicenseToolStripMenuItem.Text = "Detain License";
            this.detainLicenseToolStripMenuItem.Click += new System.EventHandler(this.detainLicenseToolStripMenuItem_Click);
            // 
            // releaseDetainedLicenseToolStripMenuItem
            // 
            this.releaseDetainedLicenseToolStripMenuItem.Name = "releaseDetainedLicenseToolStripMenuItem";
            this.releaseDetainedLicenseToolStripMenuItem.Size = new System.Drawing.Size(433, 40);
            this.releaseDetainedLicenseToolStripMenuItem.Text = "Release Detained License";
            this.releaseDetainedLicenseToolStripMenuItem.Click += new System.EventHandler(this.releaseDetainedLicenseToolStripMenuItem_Click);
            // 
            // manageApplicationsTypesToolStripMenuItem
            // 
            this.manageApplicationsTypesToolStripMenuItem.Image = global::DVLD.Properties.Resources.Manage_Applications_321;
            this.manageApplicationsTypesToolStripMenuItem.Name = "manageApplicationsTypesToolStripMenuItem";
            this.manageApplicationsTypesToolStripMenuItem.Size = new System.Drawing.Size(461, 40);
            this.manageApplicationsTypesToolStripMenuItem.Text = "Manage Applications Types";
            this.manageApplicationsTypesToolStripMenuItem.Click += new System.EventHandler(this.manageApplicationsTypesToolStripMenuItem_Click);
            // 
            // manageTestTypesToolStripMenuItem
            // 
            this.manageTestTypesToolStripMenuItem.Image = global::DVLD.Properties.Resources.Manage_Applications_322;
            this.manageTestTypesToolStripMenuItem.Name = "manageTestTypesToolStripMenuItem";
            this.manageTestTypesToolStripMenuItem.Size = new System.Drawing.Size(461, 40);
            this.manageTestTypesToolStripMenuItem.Text = "Manage Test Types";
            this.manageTestTypesToolStripMenuItem.Click += new System.EventHandler(this.manageTestTypesToolStripMenuItem_Click);
            // 
            // menuPeople
            // 
            this.menuPeople.Font = new System.Drawing.Font("Segoe UI Black", 15.2F, System.Drawing.FontStyle.Bold);
            this.menuPeople.ForeColor = System.Drawing.Color.White;
            this.menuPeople.Image = global::DVLD.Properties.Resources.People_64;
            this.menuPeople.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.menuPeople.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.menuPeople.Name = "menuPeople";
            this.menuPeople.Size = new System.Drawing.Size(181, 68);
            this.menuPeople.Text = "People";
            this.menuPeople.Click += new System.EventHandler(this.menuPeople_Click);
            // 
            // menuDrivers
            // 
            this.menuDrivers.Font = new System.Drawing.Font("Segoe UI Black", 15.2F, System.Drawing.FontStyle.Bold);
            this.menuDrivers.ForeColor = System.Drawing.Color.White;
            this.menuDrivers.Image = global::DVLD.Properties.Resources.People_64;
            this.menuDrivers.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.menuDrivers.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.menuDrivers.Name = "menuDrivers";
            this.menuDrivers.Size = new System.Drawing.Size(186, 68);
            this.menuDrivers.Text = "Drivers";
            this.menuDrivers.Click += new System.EventHandler(this.menuDrivers_Click);
            // 
            // menuUsers
            // 
            this.menuUsers.Font = new System.Drawing.Font("Segoe UI Black", 15.2F, System.Drawing.FontStyle.Bold);
            this.menuUsers.ForeColor = System.Drawing.Color.White;
            this.menuUsers.Image = global::DVLD.Properties.Resources.People_64;
            this.menuUsers.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.menuUsers.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.menuUsers.Name = "menuUsers";
            this.menuUsers.Size = new System.Drawing.Size(164, 68);
            this.menuUsers.Text = "Users";
            this.menuUsers.Click += new System.EventHandler(this.menuUsers_Click);
            // 
            // menuAccountSettings
            // 
            this.menuAccountSettings.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.menuAccountSettings.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.currentUserInfoToolStripMenuItem,
            this.changePasswordToolStripMenuItem,
            this.signOutToolStripMenuItem});
            this.menuAccountSettings.Font = new System.Drawing.Font("Segoe UI Black", 15.2F, System.Drawing.FontStyle.Bold);
            this.menuAccountSettings.ForeColor = System.Drawing.Color.White;
            this.menuAccountSettings.Image = global::DVLD.Properties.Resources.account_settings_642;
            this.menuAccountSettings.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.menuAccountSettings.Name = "menuAccountSettings";
            this.menuAccountSettings.Size = new System.Drawing.Size(280, 68);
            this.menuAccountSettings.Text = "Acccount Settings";
            // 
            // currentUserInfoToolStripMenuItem
            // 
            this.currentUserInfoToolStripMenuItem.Image = global::DVLD.Properties.Resources.User_32__2;
            this.currentUserInfoToolStripMenuItem.Name = "currentUserInfoToolStripMenuItem";
            this.currentUserInfoToolStripMenuItem.Size = new System.Drawing.Size(330, 40);
            this.currentUserInfoToolStripMenuItem.Text = "Current User Info";
            this.currentUserInfoToolStripMenuItem.Click += new System.EventHandler(this.currentUserInfoToolStripMenuItem_Click);
            // 
            // changePasswordToolStripMenuItem
            // 
            this.changePasswordToolStripMenuItem.Image = global::DVLD.Properties.Resources.Password_32;
            this.changePasswordToolStripMenuItem.Name = "changePasswordToolStripMenuItem";
            this.changePasswordToolStripMenuItem.Size = new System.Drawing.Size(330, 40);
            this.changePasswordToolStripMenuItem.Text = "Change Password";
            this.changePasswordToolStripMenuItem.Click += new System.EventHandler(this.changePasswordToolStripMenuItem_Click);
            // 
            // signOutToolStripMenuItem
            // 
            this.signOutToolStripMenuItem.Image = global::DVLD.Properties.Resources.Sign_Out_32;
            this.signOutToolStripMenuItem.Name = "signOutToolStripMenuItem";
            this.signOutToolStripMenuItem.Size = new System.Drawing.Size(330, 40);
            this.signOutToolStripMenuItem.Text = "Sign Out";
            this.signOutToolStripMenuItem.Click += new System.EventHandler(this.signOutToolStripMenuItem_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImage = global::DVLD.Properties.Resources.DVLD_Logo2;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(1146, 613);
            this.Controls.Add(this.menuMain);
            this.DoubleBuffered = true;
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuMain;
            this.Name = "MainForm";
            this.Text = "DVLD";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.menuMain.ResumeLayout(false);
            this.menuMain.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.MenuStrip menuMain;
        private System.Windows.Forms.ToolStripMenuItem menuPeople;
        private System.Windows.Forms.ToolStripMenuItem menuDrivers;
        private System.Windows.Forms.ToolStripMenuItem menuUsers;
        private System.Windows.Forms.ToolStripMenuItem menuAccountSettings;
        private System.Windows.Forms.ToolStripMenuItem menuApplications;
        private System.Windows.Forms.ToolStripMenuItem asdfsadfsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem newDrivingLicenseToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem renewDrivingLicenseToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem replacToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem releaseDetainedToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem detakeLicenseToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator asdfasdfToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem vehicleLicenseServicesToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem manageApplicatonToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem localLicenseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem internationalLicenseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem manageApplicationsTypesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem manageTestTypesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem lToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem internationalDrivingLicenseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem currentUserInfoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem changePasswordToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem signOutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem manageDetainedLicesneToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem detainLicenseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem releaseDetainedLicenseToolStripMenuItem;
    }
}