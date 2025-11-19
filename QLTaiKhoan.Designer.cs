namespace QuanLyPhongTro
{
    partial class QLTaiKhoan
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
            this.QuanLyTaiKhoanDgv = new System.Windows.Forms.DataGridView();
            this.Username = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Email = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Active = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DateActive = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HuyKichHoatTKBtn = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.XoaTKBtn = new System.Windows.Forms.Button();
            this.ThoatBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.QuanLyTaiKhoanDgv)).BeginInit();
            this.SuspendLayout();
            // 
            // QuanLyTaiKhoanDgv
            // 
            this.QuanLyTaiKhoanDgv.AllowUserToAddRows = false;
            this.QuanLyTaiKhoanDgv.AllowUserToDeleteRows = false;
            this.QuanLyTaiKhoanDgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.QuanLyTaiKhoanDgv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Username,
            this.Email,
            this.Active,
            this.DateActive});
            this.QuanLyTaiKhoanDgv.Location = new System.Drawing.Point(33, 50);
            this.QuanLyTaiKhoanDgv.Name = "QuanLyTaiKhoanDgv";
            this.QuanLyTaiKhoanDgv.ReadOnly = true;
            this.QuanLyTaiKhoanDgv.Size = new System.Drawing.Size(581, 256);
            this.QuanLyTaiKhoanDgv.TabIndex = 0;
            // 
            // Username
            // 
            this.Username.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Username.DataPropertyName = "Username";
            this.Username.HeaderText = "Tên đăng nhập";
            this.Username.Name = "Username";
            this.Username.ReadOnly = true;
            // 
            // Email
            // 
            this.Email.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Email.DataPropertyName = "Email";
            this.Email.HeaderText = "Email";
            this.Email.Name = "Email";
            this.Email.ReadOnly = true;
            // 
            // Active
            // 
            this.Active.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Active.DataPropertyName = "Active";
            this.Active.HeaderText = "Kích hoạt";
            this.Active.Name = "Active";
            this.Active.ReadOnly = true;
            this.Active.Width = 73;
            // 
            // DateActive
            // 
            this.DateActive.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.DateActive.DataPropertyName = "DateActive";
            this.DateActive.HeaderText = "Ngày kích hoạt";
            this.DateActive.Name = "DateActive";
            this.DateActive.ReadOnly = true;
            // 
            // HuyKichHoatTKBtn
            // 
            this.HuyKichHoatTKBtn.AutoSize = true;
            this.HuyKichHoatTKBtn.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.HuyKichHoatTKBtn.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.HuyKichHoatTKBtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.HuyKichHoatTKBtn.Location = new System.Drawing.Point(33, 312);
            this.HuyKichHoatTKBtn.Name = "HuyKichHoatTKBtn";
            this.HuyKichHoatTKBtn.Size = new System.Drawing.Size(176, 43);
            this.HuyKichHoatTKBtn.TabIndex = 1;
            this.HuyKichHoatTKBtn.Text = "Hủy kích hoạt tài khoản";
            this.HuyKichHoatTKBtn.UseVisualStyleBackColor = false;
            this.HuyKichHoatTKBtn.Click += new System.EventHandler(this.HuyKichHoatTKBtn_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Candara", 16.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(142, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(356, 28);
            this.label1.TabIndex = 2;
            this.label1.Text = "QUẢN LÝ TÀI KHOẢN NGƯỜI DÙNG";
            // 
            // XoaTKBtn
            // 
            this.XoaTKBtn.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.XoaTKBtn.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.XoaTKBtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.XoaTKBtn.Location = new System.Drawing.Point(235, 312);
            this.XoaTKBtn.Name = "XoaTKBtn";
            this.XoaTKBtn.Size = new System.Drawing.Size(176, 43);
            this.XoaTKBtn.TabIndex = 3;
            this.XoaTKBtn.Text = "Xóa tài khoản";
            this.XoaTKBtn.UseVisualStyleBackColor = false;
            this.XoaTKBtn.Click += new System.EventHandler(this.XoaTKBtn_Click);
            // 
            // ThoatBtn
            // 
            this.ThoatBtn.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ThoatBtn.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ThoatBtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ThoatBtn.Location = new System.Drawing.Point(437, 312);
            this.ThoatBtn.Name = "ThoatBtn";
            this.ThoatBtn.Size = new System.Drawing.Size(176, 43);
            this.ThoatBtn.TabIndex = 4;
            this.ThoatBtn.Text = "Thoát";
            this.ThoatBtn.UseVisualStyleBackColor = false;
            this.ThoatBtn.Click += new System.EventHandler(this.ThoatBtn_Click);
            // 
            // QLTaiKhoan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(650, 376);
            this.Controls.Add(this.ThoatBtn);
            this.Controls.Add(this.XoaTKBtn);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.HuyKichHoatTKBtn);
            this.Controls.Add(this.QuanLyTaiKhoanDgv);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "QLTaiKhoan";
            this.Text = "Quản Lý Tài Khoản";
            this.Load += new System.EventHandler(this.QLTaiKhoan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.QuanLyTaiKhoanDgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView QuanLyTaiKhoanDgv;
        private System.Windows.Forms.Button HuyKichHoatTKBtn;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button XoaTKBtn;
        private System.Windows.Forms.DataGridViewTextBoxColumn Username;
        private System.Windows.Forms.DataGridViewTextBoxColumn Email;
        private System.Windows.Forms.DataGridViewTextBoxColumn Active;
        private System.Windows.Forms.DataGridViewTextBoxColumn DateActive;
        private System.Windows.Forms.Button ThoatBtn;
    }
}