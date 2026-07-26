namespace DVLD.People
{
    partial class PersonDetailsForm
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
            this.TitlePersonDetails = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.usPersonDetails = new DVLD.People.usPersonDetails();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Black;
            this.panel1.Controls.Add(this.TitlePersonDetails);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(868, 112);
            this.panel1.TabIndex = 0;
            // 
            // TitlePersonDetails
            // 
            this.TitlePersonDetails.BackColor = System.Drawing.Color.Transparent;
            this.TitlePersonDetails.Font = new System.Drawing.Font("Microsoft YaHei", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TitlePersonDetails.ForeColor = System.Drawing.Color.White;
            this.TitlePersonDetails.Location = new System.Drawing.Point(286, 33);
            this.TitlePersonDetails.Name = "TitlePersonDetails";
            this.TitlePersonDetails.Size = new System.Drawing.Size(292, 54);
            this.TitlePersonDetails.TabIndex = 1;
            this.TitlePersonDetails.Text = "Person Details";
            // 
            // usPersonDetails
            // 
            this.usPersonDetails.Location = new System.Drawing.Point(3, 118);
            this.usPersonDetails.Name = "usPersonDetails";
            this.usPersonDetails.Size = new System.Drawing.Size(855, 351);
            this.usPersonDetails.TabIndex = 1;
            this.usPersonDetails.Load += new System.EventHandler(this.usPersonDetails1_Load);
            // 
            // PersonDetailsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(868, 500);
            this.Controls.Add(this.usPersonDetails);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "PersonDetailsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Person Details";
            this.Load += new System.EventHandler(this.PersonDetailsForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private Guna.UI2.WinForms.Guna2HtmlLabel TitlePersonDetails;
        private usPersonDetails usPersonDetails;
    }
}