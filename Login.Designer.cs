namespace QuanLyPhongTro
{
    partial class Login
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
            this.TenDangNhapDNTxb = new System.Windows.Forms.TextBox();
            this.MatKhauDNTxb = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.DangNhapBtn = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.DangKyLbl = new System.Windows.Forms.LinkLabel();
            this.ThoatBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // TenDangNhapDNTxb
            // 
            this.TenDangNhapDNTxb.Font = new System.Drawing.Font("Candara", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TenDangNhapDNTxb.Location = new System.Drawing.Point(106, 109);
            this.TenDangNhapDNTxb.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.TenDangNhapDNTxb.Name = "TenDangNhapDNTxb";
            this.TenDangNhapDNTxb.Size = new System.Drawing.Size(353, 36);
            this.TenDangNhapDNTxb.TabIndex = 0;
            // 
            // MatKhauDNTxb
            // 
            this.MatKhauDNTxb.Font = new System.Drawing.Font("Candara", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MatKhauDNTxb.Location = new System.Drawing.Point(106, 177);
            this.MatKhauDNTxb.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MatKhauDNTxb.Name = "MatKhauDNTxb";
            this.MatKhauDNTxb.PasswordChar = '*';
            this.MatKhauDNTxb.Size = new System.Drawing.Size(353, 36);
            this.MatKhauDNTxb.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Candara", 13.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(101, 79);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(154, 27);
            this.label1.TabIndex = 2;
            this.label1.Text = "Tên Đăng Nhập";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Candara", 13.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label2.Location = new System.Drawing.Point(101, 147);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(103, 27);
            this.label2.TabIndex = 3;
            this.label2.Text = "Mật Khẩu";
            // 
            // DangNhapBtn
            // 
            this.DangNhapBtn.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.DangNhapBtn.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DangNhapBtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.DangNhapBtn.Location = new System.Drawing.Point(106, 253);
            this.DangNhapBtn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.DangNhapBtn.Name = "DangNhapBtn";
            this.DangNhapBtn.Size = new System.Drawing.Size(142, 44);
            this.DangNhapBtn.TabIndex = 2;
            this.DangNhapBtn.Text = "Đăng Nhập";
            this.DangNhapBtn.UseVisualStyleBackColor = false;
            this.DangNhapBtn.Click += new System.EventHandler(this.DangNhapBtn_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Candara", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label3.Location = new System.Drawing.Point(221, 38);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(147, 35);
            this.label3.TabIndex = 6;
            this.label3.Text = "Đăng Nhập";
            // 
            // DangKyLbl
            // 
            this.DangKyLbl.AutoSize = true;
            this.DangKyLbl.Font = new System.Drawing.Font("Candara", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DangKyLbl.LinkColor = System.Drawing.Color.Gray;
            this.DangKyLbl.Location = new System.Drawing.Point(387, 215);
            this.DangKyLbl.Name = "DangKyLbl";
            this.DangKyLbl.Size = new System.Drawing.Size(72, 22);
            this.DangKyLbl.TabIndex = 7;
            this.DangKyLbl.TabStop = true;
            this.DangKyLbl.Text = "Đăng ký";
            this.DangKyLbl.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.DangKyLbl_LinkClicked);
            // 
            // ThoatBtn
            // 
            this.ThoatBtn.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ThoatBtn.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ThoatBtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ThoatBtn.Location = new System.Drawing.Point(317, 253);
            this.ThoatBtn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ThoatBtn.Name = "ThoatBtn";
            this.ThoatBtn.Size = new System.Drawing.Size(142, 44);
            this.ThoatBtn.TabIndex = 3;
            this.ThoatBtn.Text = "Thoát";
            this.ThoatBtn.UseVisualStyleBackColor = false;
            this.ThoatBtn.Click += new System.EventHandler(this.ThoatBtn_Click);
            // 
            // Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(585, 362);
            this.ControlBox = false;
            this.Controls.Add(this.ThoatBtn);
            this.Controls.Add(this.DangKyLbl);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.DangNhapBtn);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.MatKhauDNTxb);
            this.Controls.Add(this.TenDangNhapDNTxb);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Login";
            this.Text = "Login";
            this.Load += new System.EventHandler(this.Login_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox TenDangNhapDNTxb;
        private System.Windows.Forms.TextBox MatKhauDNTxb;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button DangNhapBtn;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.LinkLabel DangKyLbl;
        private System.Windows.Forms.Button ThoatBtn;
    }
}