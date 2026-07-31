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
            this.usPersonDetails1 = new DVLD.People.usPersonDetails();
            this.groupboxFilter = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.groupboxFilter.SuspendLayout();
            this.SuspendLayout();
            // 
            // usPersonDetails1
            // 
            this.usPersonDetails1.Location = new System.Drawing.Point(16, 135);
            this.usPersonDetails1.Name = "usPersonDetails1";
            this.usPersonDetails1.Size = new System.Drawing.Size(987, 357);
            this.usPersonDetails1.TabIndex = 0;
            // 
            // groupboxFilter
            // 
            this.groupboxFilter.Controls.Add(this.button2);
            this.groupboxFilter.Controls.Add(this.button1);
            this.groupboxFilter.Controls.Add(this.textBox1);
            this.groupboxFilter.Controls.Add(this.comboBox1);
            this.groupboxFilter.Controls.Add(this.label1);
            this.groupboxFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.groupboxFilter.Location = new System.Drawing.Point(27, 18);
            this.groupboxFilter.Name = "groupboxFilter";
            this.groupboxFilter.Size = new System.Drawing.Size(966, 106);
            this.groupboxFilter.TabIndex = 1;
            this.groupboxFilter.TabStop = false;
            this.groupboxFilter.Text = "Filter";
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
            // comboBox1
            // 
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "Person ID",
            "National No"});
            this.comboBox1.Location = new System.Drawing.Point(129, 44);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(197, 26);
            this.comboBox1.TabIndex = 1;
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(345, 44);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(233, 27);
            this.textBox1.TabIndex = 2;
            // 
            // button1
            // 
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Image = global::DVLD.Properties.Resources.SearchPerson1;
            this.button1.Location = new System.Drawing.Point(604, 40);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(50, 35);
            this.button1.TabIndex = 3;
            this.button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button2.Image = global::DVLD.Properties.Resources.AddPerson_321;
            this.button2.Location = new System.Drawing.Point(660, 39);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(50, 35);
            this.button2.TabIndex = 4;
            this.button2.UseVisualStyleBackColor = true;
            // 
            // usFilterPersonInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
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
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Button button2;
    }
}
