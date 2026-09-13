namespace DVLD.People
{
    partial class usFilterPersonInfo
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
            this.groupboxFilter = new System.Windows.Forms.GroupBox();
            this.btnAddPerson = new System.Windows.Forms.Button();
            this.btnFind = new System.Windows.Forms.Button();
            this.txtFilter = new System.Windows.Forms.TextBox();
            this.combFilterPerson = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.usPersonDetails1 = new DVLD.People.usPersonDetails();
            this.groupboxFilter.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupboxFilter
            // 
            this.groupboxFilter.Controls.Add(this.btnAddPerson);
            this.groupboxFilter.Controls.Add(this.btnFind);
            this.groupboxFilter.Controls.Add(this.txtFilter);
            this.groupboxFilter.Controls.Add(this.combFilterPerson);
            this.groupboxFilter.Controls.Add(this.label1);
            this.groupboxFilter.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupboxFilter.Location = new System.Drawing.Point(27, 18);
            this.groupboxFilter.Name = "groupboxFilter";
            this.groupboxFilter.Size = new System.Drawing.Size(966, 106);
            this.groupboxFilter.TabIndex = 1;
            this.groupboxFilter.TabStop = false;
            this.groupboxFilter.Text = "Filter";
            // 
            // btnAddPerson
            // 
            this.btnAddPerson.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAddPerson.Image = global::DVLD.Properties.Resources.AddPerson_321;
            this.btnAddPerson.Location = new System.Drawing.Point(660, 39);
            this.btnAddPerson.Name = "btnAddPerson";
            this.btnAddPerson.Size = new System.Drawing.Size(53, 38);
            this.btnAddPerson.TabIndex = 4;
            this.btnAddPerson.UseVisualStyleBackColor = true;
            this.btnAddPerson.Click += new System.EventHandler(this.btnAddPerson_Click);
            // 
            // btnFind
            // 
            this.btnFind.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnFind.Image = global::DVLD.Properties.Resources.SearchPerson1;
            this.btnFind.Location = new System.Drawing.Point(601, 40);
            this.btnFind.Name = "btnFind";
            this.btnFind.Size = new System.Drawing.Size(53, 37);
            this.btnFind.TabIndex = 3;
            this.btnFind.UseVisualStyleBackColor = true;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // txtFilter
            // 
            this.txtFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFilter.Location = new System.Drawing.Point(345, 44);
            this.txtFilter.Name = "txtFilter";
            this.txtFilter.Size = new System.Drawing.Size(233, 27);
            this.txtFilter.TabIndex = 2;
            this.txtFilter.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFilter_KeyPress);
            // 
            // combFilterPerson
            // 
            this.combFilterPerson.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combFilterPerson.FormattingEnabled = true;
            this.combFilterPerson.Items.AddRange(new object[] {
            "Person ID",
            "National No"});
            this.combFilterPerson.Location = new System.Drawing.Point(129, 44);
            this.combFilterPerson.Name = "combFilterPerson";
            this.combFilterPerson.Size = new System.Drawing.Size(197, 33);
            this.combFilterPerson.TabIndex = 1;
            this.combFilterPerson.SelectedIndexChanged += new System.EventHandler(this.combFilterPerson_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Tai Le", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(40, 45);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(78, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "Find By:";
            // 
            // usPersonDetails1
            // 
            this.usPersonDetails1.Location = new System.Drawing.Point(16, 135);
            this.usPersonDetails1.Name = "usPersonDetails1";
            this.usPersonDetails1.Size = new System.Drawing.Size(987, 357);
            this.usPersonDetails1.TabIndex = 0;
            // 
            // usFilterPersonInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.groupboxFilter);
            this.Controls.Add(this.usPersonDetails1);
            this.Name = "usFilterPersonInfo";
            this.Size = new System.Drawing.Size(1016, 506);
            this.Load += new System.EventHandler(this.usFilterPersonInfo_Load);
            this.groupboxFilter.ResumeLayout(false);
            this.groupboxFilter.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private usPersonDetails usPersonDetails1;
        private System.Windows.Forms.GroupBox groupboxFilter;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.TextBox txtFilter;
        private System.Windows.Forms.ComboBox combFilterPerson;
        private System.Windows.Forms.Button btnAddPerson;
    }
}
