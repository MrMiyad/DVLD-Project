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
            this.panel1 = new System.Windows.Forms.Panel();
            this.menuMain = new System.Windows.Forms.MenuStrip();
            this.menuApplications = new System.Windows.Forms.ToolStripMenuItem();
            this.asdfsadfsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.asdfasdfToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuPeople = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDrivers = new System.Windows.Forms.ToolStripMenuItem();
            this.menuUsers = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAccountSettings = new System.Windows.Forms.ToolStripMenuItem();
            this.panel1.SuspendLayout();
            this.menuMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.menuMain);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1073, 613);
            this.panel1.TabIndex = 4;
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
            this.menuMain.Size = new System.Drawing.Size(1073, 72);
            this.menuMain.TabIndex = 0;
            this.menuMain.Text = "menuMain";
            // 
            // menuApplications
            // 
            this.menuApplications.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.asdfsadfsToolStripMenuItem,
            this.asdfasdfToolStripMenuItem});
            this.menuApplications.Font = new System.Drawing.Font("Segoe UI Black", 15.2F, System.Drawing.FontStyle.Bold);
            this.menuApplications.ForeColor = System.Drawing.Color.White;
            this.menuApplications.Image = global::DVLD.Properties.Resources.Applications;
            this.menuApplications.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.menuApplications.Name = "menuApplications";
            this.menuApplications.Size = new System.Drawing.Size(255, 68);
            this.menuApplications.Text = "Applications";
            // 
            // asdfsadfsToolStripMenuItem
            // 
            this.asdfsadfsToolStripMenuItem.Name = "asdfsadfsToolStripMenuItem";
            this.asdfsadfsToolStripMenuItem.Size = new System.Drawing.Size(229, 40);
            this.asdfsadfsToolStripMenuItem.Text = "asdfsadfs";
            // 
            // asdfasdfToolStripMenuItem
            // 
            this.asdfasdfToolStripMenuItem.Name = "asdfasdfToolStripMenuItem";
            this.asdfasdfToolStripMenuItem.Size = new System.Drawing.Size(229, 40);
            this.asdfasdfToolStripMenuItem.Text = "asdfasdf";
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
            // 
            // menuAccountSettings
            // 
            this.menuAccountSettings.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.menuAccountSettings.Font = new System.Drawing.Font("Segoe UI Black", 15.2F, System.Drawing.FontStyle.Bold);
            this.menuAccountSettings.ForeColor = System.Drawing.Color.White;
            this.menuAccountSettings.Image = global::DVLD.Properties.Resources.account_settings_642;
            this.menuAccountSettings.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.menuAccountSettings.Name = "menuAccountSettings";
            this.menuAccountSettings.Size = new System.Drawing.Size(280, 68);
            this.menuAccountSettings.Text = "Acccount Settings";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1073, 613);
            this.Controls.Add(this.panel1);
            this.DoubleBuffered = true;
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuMain;
            this.Name = "MainForm";
            this.Text = "DVLD";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.menuMain.ResumeLayout(false);
            this.menuMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.MenuStrip menuMain;
        private System.Windows.Forms.ToolStripMenuItem menuApplications;
        private System.Windows.Forms.ToolStripMenuItem asdfsadfsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem asdfasdfToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem menuPeople;
        private System.Windows.Forms.ToolStripMenuItem menuDrivers;
        private System.Windows.Forms.ToolStripMenuItem menuUsers;
        private System.Windows.Forms.ToolStripMenuItem menuAccountSettings;
    }
}