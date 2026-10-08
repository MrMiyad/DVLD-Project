namespace DVLD.License.Controls
{
    partial class usDrivingLicenseInfoWithFilter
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.gbFilter = new System.Windows.Forms.GroupBox();
            this.usDriverLicenseInfo1 = new DVLD.License.Controls.usDriverLicenseInfo();
            this.label1 = new System.Windows.Forms.Label();
            this.txtFilter = new System.Windows.Forms.TextBox();
            this.btnFIlter = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.gbFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // gbFilter
            // 
            this.gbFilter.Controls.Add(this.btnFIlter);
            this.gbFilter.Controls.Add(this.txtFilter);
            this.gbFilter.Controls.Add(this.label1);
            this.gbFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbFilter.Location = new System.Drawing.Point(22, 17);
            this.gbFilter.Name = "gbFilter";
            this.gbFilter.Size = new System.Drawing.Size(512, 99);
            this.gbFilter.TabIndex = 0;
            this.gbFilter.TabStop = false;
            this.gbFilter.Text = "Filter";
            // 
            // usDriverLicenseInfo1
            // 
            this.usDriverLicenseInfo1.BackColor = System.Drawing.Color.White;
            this.usDriverLicenseInfo1.Location = new System.Drawing.Point(12, 122);
            this.usDriverLicenseInfo1.Name = "usDriverLicenseInfo1";
            this.usDriverLicenseInfo1.Size = new System.Drawing.Size(1013, 419);
            this.usDriverLicenseInfo1.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(99, 22);
            this.label1.TabIndex = 0;
            this.label1.Text = "License ID:";
            // 
            // txtFilter
            // 
            this.txtFilter.Location = new System.Drawing.Point(125, 44);
            this.txtFilter.Name = "txtFilter";
            this.txtFilter.Size = new System.Drawing.Size(227, 28);
            this.txtFilter.TabIndex = 1;
            this.txtFilter.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFilter_KeyPress);
            this.txtFilter.Validating += new System.ComponentModel.CancelEventHandler(this.txtFilter_Validating);
            // 
            // btnFIlter
            // 
            this.btnFIlter.BackColor = System.Drawing.Color.White;
            this.btnFIlter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFIlter.Image = global::DVLD.Properties.Resources.License_View_321;
            this.btnFIlter.Location = new System.Drawing.Point(435, 38);
            this.btnFIlter.Name = "btnFIlter";
            this.btnFIlter.Size = new System.Drawing.Size(55, 38);
            this.btnFIlter.TabIndex = 2;
            this.btnFIlter.UseVisualStyleBackColor = false;
            this.btnFIlter.Click += new System.EventHandler(this.btnFIlter_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // usDrivingLicenseInfoWithFilter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.usDriverLicenseInfo1);
            this.Controls.Add(this.gbFilter);
            this.Name = "usDrivingLicenseInfoWithFilter";
            this.Size = new System.Drawing.Size(1010, 535);
            this.gbFilter.ResumeLayout(false);
            this.gbFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbFilter;
        private usDriverLicenseInfo usDriverLicenseInfo1;
        private System.Windows.Forms.Button btnFIlter;
        private System.Windows.Forms.TextBox txtFilter;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}
