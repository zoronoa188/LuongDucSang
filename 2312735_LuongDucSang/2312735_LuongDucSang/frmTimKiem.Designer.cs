namespace _2312735_LuongDucSang
{
    partial class frmTimKiem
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.rdnLop = new System.Windows.Forms.RadioButton();
            this.rdnTen = new System.Windows.Forms.RadioButton();
            this.rdnMSSV = new System.Windows.Forms.RadioButton();
            this.btntimkiem = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtTimKiem);
            this.groupBox1.Controls.Add(this.rdnLop);
            this.groupBox1.Controls.Add(this.rdnTen);
            this.groupBox1.Controls.Add(this.rdnMSSV);
            this.groupBox1.Location = new System.Drawing.Point(11, 11);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(382, 98);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Tìm kiếm sinh viên";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 58);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Tìm kiếm";
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Location = new System.Drawing.Point(73, 55);
            this.txtTimKiem.Margin = new System.Windows.Forms.Padding(2);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(281, 20);
            this.txtTimKiem.TabIndex = 1;
            // 
            // rdnLop
            // 
            this.rdnLop.AutoSize = true;
            this.rdnLop.Location = new System.Drawing.Point(276, 25);
            this.rdnLop.Margin = new System.Windows.Forms.Padding(2);
            this.rdnLop.Name = "rdnLop";
            this.rdnLop.Size = new System.Drawing.Size(83, 17);
            this.rdnLop.TabIndex = 0;
            this.rdnLop.Text = "Tìm theo lớp";
            this.rdnLop.UseVisualStyleBackColor = true;
            // 
            // rdnTen
            // 
            this.rdnTen.AutoSize = true;
            this.rdnTen.Location = new System.Drawing.Point(154, 25);
            this.rdnTen.Margin = new System.Windows.Forms.Padding(2);
            this.rdnTen.Name = "rdnTen";
            this.rdnTen.Size = new System.Drawing.Size(84, 17);
            this.rdnTen.TabIndex = 0;
            this.rdnTen.Text = "Tìm theo tên";
            this.rdnTen.UseVisualStyleBackColor = true;
            // 
            // rdnMSSV
            // 
            this.rdnMSSV.AutoSize = true;
            this.rdnMSSV.Checked = true;
            this.rdnMSSV.Location = new System.Drawing.Point(25, 25);
            this.rdnMSSV.Margin = new System.Windows.Forms.Padding(2);
            this.rdnMSSV.Name = "rdnMSSV";
            this.rdnMSSV.Size = new System.Drawing.Size(97, 17);
            this.rdnMSSV.TabIndex = 0;
            this.rdnMSSV.TabStop = true;
            this.rdnMSSV.Text = "Tìm theo mã số";
            this.rdnMSSV.UseVisualStyleBackColor = true;
            // 
            // btntimkiem
            // 
            this.btntimkiem.Location = new System.Drawing.Point(165, 114);
            this.btntimkiem.Name = "btntimkiem";
            this.btntimkiem.Size = new System.Drawing.Size(75, 23);
            this.btntimkiem.TabIndex = 3;
            this.btntimkiem.Text = "Tìm Kiếm";
            this.btntimkiem.UseVisualStyleBackColor = true;
            this.btntimkiem.Click += new System.EventHandler(this.btntimkiem_Click);
            // 
            // frmTimKiem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(429, 140);
            this.Controls.Add(this.btntimkiem);
            this.Controls.Add(this.groupBox1);
            this.Name = "frmTimKiem";
            this.Text = "frmTimKiem";
            this.Load += new System.EventHandler(this.frmTimKiem_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.RadioButton rdnLop;
        private System.Windows.Forms.RadioButton rdnTen;
        private System.Windows.Forms.RadioButton rdnMSSV;
        private System.Windows.Forms.Button btntimkiem;
    }
}