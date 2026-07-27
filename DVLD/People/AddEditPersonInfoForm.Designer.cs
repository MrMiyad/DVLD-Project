namespace DVLD.People
{
    partial class AddEditPersonInfoForm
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
            this.labTitleAddEditPerson = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.labPersonID = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.usAddEditPersonInfo = new DVLD.People.usAddEditPersonInfo();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Black;
            this.panel1.Controls.Add(this.labTitleAddEditPerson);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(932, 110);
            this.panel1.TabIndex = 1;
            // 
            // labTitleAddEditPerson
            // 
            this.labTitleAddEditPerson.AutoSize = true;
            this.labTitleAddEditPerson.Font = new System.Drawing.Font("Microsoft PhagsPa", 22F, System.Drawing.FontStyle.Bold);
            this.labTitleAddEditPerson.ForeColor = System.Drawing.Color.White;
            this.labTitleAddEditPerson.Location = new System.Drawing.Point(312, 28);
            this.labTitleAddEditPerson.Name = "labTitleAddEditPerson";
            this.labTitleAddEditPerson.Size = new System.Drawing.Size(307, 49);
            this.labTitleAddEditPerson.TabIndex = 2;
            this.labTitleAddEditPerson.Text = "Add/Edit Person";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.labPersonID);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.usAddEditPersonInfo);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 110);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(932, 467);
            this.panel2.TabIndex = 2;
            // 
            // labPersonID
            // 
            this.labPersonID.AutoSize = true;
            this.labPersonID.Font = new System.Drawing.Font("Microsoft PhagsPa", 12F, System.Drawing.FontStyle.Bold);
            this.labPersonID.ForeColor = System.Drawing.Color.Black;
            this.labPersonID.Location = new System.Drawing.Point(126, 4);
            this.labPersonID.Name = "labPersonID";
            this.labPersonID.Size = new System.Drawing.Size(51, 26);
            this.labPersonID.TabIndex = 56;
            this.labPersonID.Text = "N/A";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft PhagsPa", 12F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(12, 3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(108, 26);
            this.label1.TabIndex = 3;
            this.label1.Text = "Person ID:";
            // 
            // usAddEditPersonInfo
            // 
            this.usAddEditPersonInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.usAddEditPersonInfo.Location = new System.Drawing.Point(8, 33);
            this.usAddEditPersonInfo.Name = "usAddEditPersonInfo";
            this.usAddEditPersonInfo.Size = new System.Drawing.Size(910, 422);
            this.usAddEditPersonInfo.TabIndex = 55;
            this.usAddEditPersonInfo.Load += new System.EventHandler(this.usAddEditPersonInfo1_Load);
            // 
            // AddEditPersonInfoForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(932, 577);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Name = "AddEditPersonInfoForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AddEditPersonInfoForm";
            this.Load += new System.EventHandler(this.AddEditPersonInfoForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private usAddEditPersonInfo usAddEditPersonInfo;
        private System.Windows.Forms.Label labTitleAddEditPerson;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labPersonID;
    }
}