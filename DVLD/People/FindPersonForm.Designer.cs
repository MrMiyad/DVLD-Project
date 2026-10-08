namespace DVLD.People
{
    partial class FindPersonForm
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
            this.usFilterPersonInfo1 = new DVLD.People.usFilterPersonInfo();
            this.panel1 = new System.Windows.Forms.Panel();
            this.TitleFindPerson = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // usFilterPersonInfo1
            // 
            this.usFilterPersonInfo1.BackColor = System.Drawing.Color.White;
            this.usFilterPersonInfo1.FilterEnabled = true;
            this.usFilterPersonInfo1.Location = new System.Drawing.Point(13, 115);
            this.usFilterPersonInfo1.Name = "usFilterPersonInfo1";
            this.usFilterPersonInfo1.ShowAddPerson = true;
            this.usFilterPersonInfo1.Size = new System.Drawing.Size(998, 470);
            this.usFilterPersonInfo1.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Black;
            this.panel1.Controls.Add(this.TitleFindPerson);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1025, 112);
            this.panel1.TabIndex = 1;
            // 
            // TitleFindPerson
            // 
            this.TitleFindPerson.AutoSize = true;
            this.TitleFindPerson.Font = new System.Drawing.Font("Microsoft PhagsPa", 28.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TitleFindPerson.ForeColor = System.Drawing.Color.White;
            this.TitleFindPerson.Location = new System.Drawing.Point(353, 25);
            this.TitleFindPerson.Name = "TitleFindPerson";
            this.TitleFindPerson.Size = new System.Drawing.Size(285, 62);
            this.TitleFindPerson.TabIndex = 83;
            this.TitleFindPerson.Text = "Find Person";
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.White;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.Black;
            this.btnClose.Image = global::DVLD.Properties.Resources.Close_321;
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(792, 591);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(171, 52);
            this.btnClose.TabIndex = 82;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // FindPersonForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1025, 652);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.usFilterPersonInfo1);
            this.Name = "FindPersonForm";
            this.Text = "FindPersonForm";
            this.Load += new System.EventHandler(this.FindPersonForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private usFilterPersonInfo usFilterPersonInfo1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label TitleFindPerson;
        private System.Windows.Forms.Button btnClose;
    }
}