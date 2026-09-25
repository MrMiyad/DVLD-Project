namespace DVLD.Tests
{
    partial class ListTestAppointmentForm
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
            this.components = new System.ComponentModel.Container();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lbTitleTest = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvListAppointments = new System.Windows.Forms.DataGridView();
            this.RecordsListAppointments = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.usLocalDrivingLicenseApplicationInfo1 = new DVLD.Applications.New_Local_Licenss.Controls.usLocalDrivingLicenseApplicationInfo();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.btnAddAppointment = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.pbTest = new System.Windows.Forms.PictureBox();
            this.editScheduleTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.takeTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListAppointments)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbTest)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Black;
            this.panel1.Controls.Add(this.pbTest);
            this.panel1.Controls.Add(this.lbTitleTest);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(876, 165);
            this.panel1.TabIndex = 122;
            // 
            // lbTitleTest
            // 
            this.lbTitleTest.AutoSize = true;
            this.lbTitleTest.Font = new System.Drawing.Font("Microsoft PhagsPa", 20.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.lbTitleTest.ForeColor = System.Drawing.Color.White;
            this.lbTitleTest.Location = new System.Drawing.Point(284, 118);
            this.lbTitleTest.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbTitleTest.Name = "lbTitleTest";
            this.lbTitleTest.Size = new System.Drawing.Size(346, 36);
            this.lbTitleTest.TabIndex = 83;
            this.lbTitleTest.Text = "Vision Test Appointments";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft PhagsPa", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(14, 505);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(144, 25);
            this.label1.TabIndex = 86;
            this.label1.Text = "Appointments:";
            // 
            // dgvListAppointments
            // 
            this.dgvListAppointments.AllowUserToAddRows = false;
            this.dgvListAppointments.AllowUserToDeleteRows = false;
            this.dgvListAppointments.BackgroundColor = System.Drawing.Color.White;
            this.dgvListAppointments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvListAppointments.ContextMenuStrip = this.contextMenuStrip1;
            this.dgvListAppointments.Location = new System.Drawing.Point(19, 541);
            this.dgvListAppointments.Margin = new System.Windows.Forms.Padding(2);
            this.dgvListAppointments.Name = "dgvListAppointments";
            this.dgvListAppointments.ReadOnly = true;
            this.dgvListAppointments.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvListAppointments.RowHeadersWidth = 51;
            this.dgvListAppointments.RowTemplate.Height = 24;
            this.dgvListAppointments.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.dgvListAppointments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvListAppointments.Size = new System.Drawing.Size(834, 152);
            this.dgvListAppointments.TabIndex = 126;
            // 
            // RecordsListAppointments
            // 
            this.RecordsListAppointments.AutoSize = true;
            this.RecordsListAppointments.Font = new System.Drawing.Font("Microsoft PhagsPa", 12F, System.Drawing.FontStyle.Bold);
            this.RecordsListAppointments.ForeColor = System.Drawing.Color.Black;
            this.RecordsListAppointments.Location = new System.Drawing.Point(118, 706);
            this.RecordsListAppointments.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.RecordsListAppointments.Name = "RecordsListAppointments";
            this.RecordsListAppointments.Size = new System.Drawing.Size(19, 21);
            this.RecordsListAppointments.TabIndex = 129;
            this.RecordsListAppointments.Text = "0";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft PhagsPa", 12F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(19, 706);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(91, 21);
            this.label2.TabIndex = 128;
            this.label2.Text = "#  Records:";
            // 
            // usLocalDrivingLicenseApplicationInfo1
            // 
            this.usLocalDrivingLicenseApplicationInfo1.BackColor = System.Drawing.Color.White;
            this.usLocalDrivingLicenseApplicationInfo1.Location = new System.Drawing.Point(-5, 170);
            this.usLocalDrivingLicenseApplicationInfo1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.usLocalDrivingLicenseApplicationInfo1.Name = "usLocalDrivingLicenseApplicationInfo1";
            this.usLocalDrivingLicenseApplicationInfo1.Size = new System.Drawing.Size(878, 323);
            this.usLocalDrivingLicenseApplicationInfo1.TabIndex = 0;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.editScheduleTestToolStripMenuItem,
            this.takeTestToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(181, 70);
            // 
            // btnAddAppointment
            // 
            this.btnAddAppointment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddAppointment.Image = global::DVLD.Properties.Resources.AddAppointment_32;
            this.btnAddAppointment.Location = new System.Drawing.Point(806, 506);
            this.btnAddAppointment.Margin = new System.Windows.Forms.Padding(2);
            this.btnAddAppointment.Name = "btnAddAppointment";
            this.btnAddAppointment.Size = new System.Drawing.Size(47, 31);
            this.btnAddAppointment.TabIndex = 130;
            this.btnAddAppointment.UseVisualStyleBackColor = true;
            this.btnAddAppointment.Click += new System.EventHandler(this.btnAddAppointment_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.White;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.Black;
            this.btnClose.Image = global::DVLD.Properties.Resources.Close_321;
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(725, 706);
            this.btnClose.Margin = new System.Windows.Forms.Padding(2);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(128, 42);
            this.btnClose.TabIndex = 123;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // pbTest
            // 
            this.pbTest.Image = global::DVLD.Properties.Resources.Vision_5122;
            this.pbTest.Location = new System.Drawing.Point(381, 4);
            this.pbTest.Margin = new System.Windows.Forms.Padding(2);
            this.pbTest.Name = "pbTest";
            this.pbTest.Size = new System.Drawing.Size(128, 111);
            this.pbTest.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbTest.TabIndex = 85;
            this.pbTest.TabStop = false;
            // 
            // editScheduleTestToolStripMenuItem
            // 
            this.editScheduleTestToolStripMenuItem.Image = global::DVLD.Properties.Resources.edit_323;
            this.editScheduleTestToolStripMenuItem.Name = "editScheduleTestToolStripMenuItem";
            this.editScheduleTestToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.editScheduleTestToolStripMenuItem.Text = "Edit ";
            this.editScheduleTestToolStripMenuItem.Click += new System.EventHandler(this.editScheduleTestToolStripMenuItem_Click);
            // 
            // takeTestToolStripMenuItem
            // 
            this.takeTestToolStripMenuItem.Image = global::DVLD.Properties.Resources.Test_32;
            this.takeTestToolStripMenuItem.Name = "takeTestToolStripMenuItem";
            this.takeTestToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.takeTestToolStripMenuItem.Text = "Take Test";
            this.takeTestToolStripMenuItem.Click += new System.EventHandler(this.takeTestToolStripMenuItem_Click);
            // 
            // ListTestAppointmentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(876, 758);
            this.Controls.Add(this.btnAddAppointment);
            this.Controls.Add(this.RecordsListAppointments);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dgvListAppointments);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.usLocalDrivingLicenseApplicationInfo1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "ListTestAppointmentForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "List Test AppointmentForm";
            this.Load += new System.EventHandler(this.ListTestAppointmentForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListAppointments)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbTest)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Applications.New_Local_Licenss.Controls.usLocalDrivingLicenseApplicationInfo usLocalDrivingLicenseApplicationInfo1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pbTest;
        private System.Windows.Forms.Label lbTitleTest;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvListAppointments;
        private System.Windows.Forms.Label RecordsListAppointments;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnAddAppointment;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem editScheduleTestToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem takeTestToolStripMenuItem;
    }
}