namespace QuanLyPhongTro
{
    partial class Main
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.TrangChủ_Menu = new System.Windows.Forms.ToolStripMenuItem();
            this.Phòng_Menu = new System.Windows.Forms.ToolStripMenuItem();
            this.dsPhòng = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.Settingphong = new System.Windows.Forms.ToolStripMenuItem();
            this.HợpĐồng_Menu = new System.Windows.Forms.ToolStripMenuItem();
            this.DKkhachthue_Menu = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.Suahopdong_Menu = new System.Windows.Forms.ToolStripMenuItem();
            this.ChiPhí_Menu = new System.Windows.Forms.ToolStripMenuItem();
            this.DSchiphi = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator8 = new System.Windows.Forms.ToolStripSeparator();
            this.Settingchiphi = new System.Windows.Forms.ToolStripMenuItem();
            this.QuảnLý_Menu = new System.Windows.Forms.ToolStripMenuItem();
            this.QLnguoithue = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            this.QLtaikhoan = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
            this.TKdoanhthu = new System.Windows.Forms.ToolStripMenuItem();
            this.TrợGiúp = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.InfoLbl = new System.Windows.Forms.ToolStripStatusLabel();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.menuStrip2 = new System.Windows.Forms.MenuStrip();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.Dangxuat = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.qLPTDataSet3 = new QuanLyPhongTro.QLPTDataSet3();
            this.doanhThuBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.doanhThuTableAdapter = new QuanLyPhongTro.QLPTDataSet3TableAdapters.DoanhThuTableAdapter();
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.menuStrip2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.qLPTDataSet3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.doanhThuBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.AutoSize = false;
            this.menuStrip1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.menuStrip1.Dock = System.Windows.Forms.DockStyle.Left;
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.TrangChủ_Menu,
            this.Phòng_Menu,
            this.HợpĐồng_Menu,
            this.ChiPhí_Menu,
            this.QuảnLý_Menu,
            this.TrợGiúp});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(7, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(194, 525);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            this.menuStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip1_ItemClicked);
            // 
            // TrangChủ_Menu
            // 
            this.TrangChủ_Menu.AutoSize = false;
            this.TrangChủ_Menu.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.TrangChủ_Menu.CheckOnClick = true;
            this.TrangChủ_Menu.Font = new System.Drawing.Font("Candara", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TrangChủ_Menu.ForeColor = System.Drawing.Color.White;
            this.TrangChủ_Menu.Image = ((System.Drawing.Image)(resources.GetObject("TrangChủ_Menu.Image")));
            this.TrangChủ_Menu.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.TrangChủ_Menu.Name = "TrangChủ_Menu";
            this.TrangChủ_Menu.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.TrangChủ_Menu.Size = new System.Drawing.Size(190, 50);
            this.TrangChủ_Menu.Text = "Trang Chủ";
            this.TrangChủ_Menu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.TrangChủ_Menu.Click += new System.EventHandler(this.TrangChủ_Menu_Click);
            // 
            // Phòng_Menu
            // 
            this.Phòng_Menu.AutoSize = false;
            this.Phòng_Menu.CheckOnClick = true;
            this.Phòng_Menu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.dsPhòng,
            this.toolStripSeparator2,
            this.Settingphong});
            this.Phòng_Menu.Font = new System.Drawing.Font("Candara", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Phòng_Menu.ForeColor = System.Drawing.Color.White;
            this.Phòng_Menu.Image = ((System.Drawing.Image)(resources.GetObject("Phòng_Menu.Image")));
            this.Phòng_Menu.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Phòng_Menu.Name = "Phòng_Menu";
            this.Phòng_Menu.Size = new System.Drawing.Size(190, 50);
            this.Phòng_Menu.Text = "Phòng";
            this.Phòng_Menu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Phòng_Menu.Click += new System.EventHandler(this.Phòng_Menu_Click);
            // 
            // dsPhòng
            // 
            this.dsPhòng.Font = new System.Drawing.Font("Candara", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dsPhòng.Name = "dsPhòng";
            this.dsPhòng.Size = new System.Drawing.Size(263, 32);
            this.dsPhòng.Text = "Danh sách phòng";
            this.dsPhòng.Click += new System.EventHandler(this.dsPhòng_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(260, 6);
            // 
            // Settingphong
            // 
            this.Settingphong.Font = new System.Drawing.Font("Candara", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Settingphong.Name = "Settingphong";
            this.Settingphong.Size = new System.Drawing.Size(263, 32);
            this.Settingphong.Text = "Setting phòng";
            this.Settingphong.Click += new System.EventHandler(this.Settingphong_Click);
            // 
            // HợpĐồng_Menu
            // 
            this.HợpĐồng_Menu.AutoSize = false;
            this.HợpĐồng_Menu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.DKkhachthue_Menu,
            this.toolStripSeparator4,
            this.Suahopdong_Menu});
            this.HợpĐồng_Menu.Font = new System.Drawing.Font("Candara", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.HợpĐồng_Menu.ForeColor = System.Drawing.Color.White;
            this.HợpĐồng_Menu.Image = ((System.Drawing.Image)(resources.GetObject("HợpĐồng_Menu.Image")));
            this.HợpĐồng_Menu.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.HợpĐồng_Menu.Name = "HợpĐồng_Menu";
            this.HợpĐồng_Menu.Size = new System.Drawing.Size(190, 50);
            this.HợpĐồng_Menu.Text = "Hợp Đồng Thuê";
            this.HợpĐồng_Menu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.HợpĐồng_Menu.Click += new System.EventHandler(this.HợpĐồng_Menu_Click);
            // 
            // DKkhachthue_Menu
            // 
            this.DKkhachthue_Menu.Font = new System.Drawing.Font("Candara", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DKkhachthue_Menu.Name = "DKkhachthue_Menu";
            this.DKkhachthue_Menu.Size = new System.Drawing.Size(281, 32);
            this.DKkhachthue_Menu.Text = "Đăng kí người thuê";
            this.DKkhachthue_Menu.Click += new System.EventHandler(this.Login_Menu_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(278, 6);
            // 
            // Suahopdong_Menu
            // 
            this.Suahopdong_Menu.Font = new System.Drawing.Font("Candara", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Suahopdong_Menu.Name = "Suahopdong_Menu";
            this.Suahopdong_Menu.Size = new System.Drawing.Size(281, 32);
            this.Suahopdong_Menu.Text = "Sửa hợp đồng";
            this.Suahopdong_Menu.Click += new System.EventHandler(this.Logout_Menu_Click);
            // 
            // ChiPhí_Menu
            // 
            this.ChiPhí_Menu.AutoSize = false;
            this.ChiPhí_Menu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.DSchiphi,
            this.toolStripSeparator8,
            this.Settingchiphi});
            this.ChiPhí_Menu.Font = new System.Drawing.Font("Candara", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ChiPhí_Menu.ForeColor = System.Drawing.Color.White;
            this.ChiPhí_Menu.Image = ((System.Drawing.Image)(resources.GetObject("ChiPhí_Menu.Image")));
            this.ChiPhí_Menu.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ChiPhí_Menu.Name = "ChiPhí_Menu";
            this.ChiPhí_Menu.Size = new System.Drawing.Size(190, 50);
            this.ChiPhí_Menu.Text = "Chi Phí";
            this.ChiPhí_Menu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ChiPhí_Menu.Click += new System.EventHandler(this.ChiPhí_Menu_Click);
            // 
            // DSchiphi
            // 
            this.DSchiphi.Font = new System.Drawing.Font("Candara", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DSchiphi.Name = "DSchiphi";
            this.DSchiphi.Size = new System.Drawing.Size(263, 32);
            this.DSchiphi.Text = "Danh sách chi phí";
            this.DSchiphi.Click += new System.EventHandler(this.TiềnĐiện_Click);
            // 
            // toolStripSeparator8
            // 
            this.toolStripSeparator8.Name = "toolStripSeparator8";
            this.toolStripSeparator8.Size = new System.Drawing.Size(260, 6);
            // 
            // Settingchiphi
            // 
            this.Settingchiphi.Font = new System.Drawing.Font("Candara", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Settingchiphi.Name = "Settingchiphi";
            this.Settingchiphi.Size = new System.Drawing.Size(263, 32);
            this.Settingchiphi.Text = "Setting chi phí";
            this.Settingchiphi.Click += new System.EventHandler(this.TiềnNước_Click);
            // 
            // QuảnLý_Menu
            // 
            this.QuảnLý_Menu.AutoSize = false;
            this.QuảnLý_Menu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.QLnguoithue,
            this.toolStripSeparator6,
            this.QLtaikhoan,
            this.toolStripSeparator7,
            this.TKdoanhthu});
            this.QuảnLý_Menu.Font = new System.Drawing.Font("Candara", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.QuảnLý_Menu.ForeColor = System.Drawing.Color.White;
            this.QuảnLý_Menu.Image = ((System.Drawing.Image)(resources.GetObject("QuảnLý_Menu.Image")));
            this.QuảnLý_Menu.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.QuảnLý_Menu.Name = "QuảnLý_Menu";
            this.QuảnLý_Menu.Size = new System.Drawing.Size(190, 50);
            this.QuảnLý_Menu.Text = "Quản Lý";
            this.QuảnLý_Menu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.QuảnLý_Menu.Click += new System.EventHandler(this.QuảnLý_Menu_Click);
            // 
            // QLnguoithue
            // 
            this.QLnguoithue.Font = new System.Drawing.Font("Candara", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.QLnguoithue.Name = "QLnguoithue";
            this.QLnguoithue.Size = new System.Drawing.Size(290, 32);
            this.QLnguoithue.Text = "Quản lý người thuê";
            this.QLnguoithue.Click += new System.EventHandler(this.QLnguoithue_Click);
            // 
            // toolStripSeparator6
            // 
            this.toolStripSeparator6.Name = "toolStripSeparator6";
            this.toolStripSeparator6.Size = new System.Drawing.Size(287, 6);
            // 
            // QLtaikhoan
            // 
            this.QLtaikhoan.Font = new System.Drawing.Font("Candara", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.QLtaikhoan.Name = "QLtaikhoan";
            this.QLtaikhoan.Size = new System.Drawing.Size(290, 32);
            this.QLtaikhoan.Text = "Quản lý tài khoản";
            this.QLtaikhoan.Click += new System.EventHandler(this.QLtaikhoan_Click);
            // 
            // toolStripSeparator7
            // 
            this.toolStripSeparator7.Name = "toolStripSeparator7";
            this.toolStripSeparator7.Size = new System.Drawing.Size(287, 6);
            // 
            // TKdoanhthu
            // 
            this.TKdoanhthu.Font = new System.Drawing.Font("Candara", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TKdoanhthu.Name = "TKdoanhthu";
            this.TKdoanhthu.Size = new System.Drawing.Size(290, 32);
            this.TKdoanhthu.Text = "Thống kê doanh thu";
            this.TKdoanhthu.Click += new System.EventHandler(this.TKdoanhthu_Click);
            // 
            // TrợGiúp
            // 
            this.TrợGiúp.AutoSize = false;
            this.TrợGiúp.Font = new System.Drawing.Font("Candara", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TrợGiúp.ForeColor = System.Drawing.Color.White;
            this.TrợGiúp.Image = ((System.Drawing.Image)(resources.GetObject("TrợGiúp.Image")));
            this.TrợGiúp.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.TrợGiúp.ImageTransparentColor = System.Drawing.Color.SteelBlue;
            this.TrợGiúp.Name = "TrợGiúp";
            this.TrợGiúp.Size = new System.Drawing.Size(190, 50);
            this.TrợGiúp.Text = "Trợ Giúp";
            this.TrợGiúp.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.TrợGiúp.Click += new System.EventHandler(this.TrợGiúp_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this.toolStripStatusLabel2,
            this.InfoLbl});
            this.statusStrip1.Location = new System.Drawing.Point(194, 499);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(1, 0, 12, 0);
            this.statusStrip1.Size = new System.Drawing.Size(803, 26);
            this.statusStrip1.TabIndex = 2;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(0, 20);
            this.toolStripStatusLabel1.Click += new System.EventHandler(this.toolStripStatusLabel1_Click);
            // 
            // toolStripStatusLabel2
            // 
            this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            this.toolStripStatusLabel2.Size = new System.Drawing.Size(128, 20);
            this.toolStripStatusLabel2.Text = "Xem giờ ở đây <3";
            this.toolStripStatusLabel2.Click += new System.EventHandler(this.toolStripStatusLabel2_Click);
            // 
            // InfoLbl
            // 
            this.InfoLbl.Name = "InfoLbl";
            this.InfoLbl.Size = new System.Drawing.Size(35, 20);
            this.InfoLbl.Text = "role";
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // menuStrip2
            // 
            this.menuStrip2.AutoSize = false;
            this.menuStrip2.BackColor = System.Drawing.SystemColors.Window;
            this.menuStrip2.ImageScalingSize = new System.Drawing.Size(30, 30);
            this.menuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1});
            this.menuStrip2.Location = new System.Drawing.Point(194, 0);
            this.menuStrip2.Name = "menuStrip2";
            this.menuStrip2.Padding = new System.Windows.Forms.Padding(7, 2, 0, 2);
            this.menuStrip2.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.menuStrip2.Size = new System.Drawing.Size(803, 44);
            this.menuStrip2.TabIndex = 4;
            this.menuStrip2.Text = "Taikhoan";
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.toolStripMenuItem1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Dangxuat});
            this.toolStripMenuItem1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem1.Image")));
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(44, 40);
            this.toolStripMenuItem1.Text = "toolStripMenuItem1";
            // 
            // Dangxuat
            // 
            this.Dangxuat.Font = new System.Drawing.Font("Candara", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Dangxuat.Name = "Dangxuat";
            this.Dangxuat.Size = new System.Drawing.Size(193, 32);
            this.Dangxuat.Text = "Đăng xuất";
            this.Dangxuat.Click += new System.EventHandler(this.Dangxuat_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.Window;
            this.label1.Font = new System.Drawing.Font("Candara", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(434, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(412, 35);
            this.label1.TabIndex = 5;
            this.label1.Text = "HỆ THỐNG QUẢN LÝ PHÒNG TRỌ";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(889, 417);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(108, 79);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 6;
            this.pictureBox1.TabStop = false;
            // 
            // chart1
            // 
            chartArea1.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea1);
            this.chart1.DataSource = this.doanhThuBindingSource;
            legend1.Name = "Legend1";
            this.chart1.Legends.Add(legend1);
            this.chart1.Location = new System.Drawing.Point(252, 73);
            this.chart1.Name = "chart1";
            this.chart1.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Pastel;
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chart1.Series.Add(series1);
            this.chart1.Size = new System.Drawing.Size(647, 374);
            this.chart1.TabIndex = 9;
            this.chart1.Text = "chart1";
            this.chart1.Click += new System.EventHandler(this.chart1_Click);
            // 
            // qLPTDataSet3
            // 
            this.qLPTDataSet3.DataSetName = "QLPTDataSet3";
            this.qLPTDataSet3.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // doanhThuBindingSource
            // 
            this.doanhThuBindingSource.DataMember = "DoanhThu";
            this.doanhThuBindingSource.DataSource = this.qLPTDataSet3;
            // 
            // doanhThuTableAdapter
            // 
            this.doanhThuTableAdapter.ClearBeforeFill = true;
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(997, 525);
            this.Controls.Add(this.chart1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menuStrip2);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Main";
            this.Text = "Main";
            this.Load += new System.EventHandler(this.Main_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.menuStrip2.ResumeLayout(false);
            this.menuStrip2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.qLPTDataSet3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.doanhThuBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem Phòng_Menu;
        private System.Windows.Forms.ToolStripMenuItem dsPhòng;
        private System.Windows.Forms.ToolStripMenuItem Settingphong;
        private System.Windows.Forms.ToolStripMenuItem HợpĐồng_Menu;
        private System.Windows.Forms.ToolStripMenuItem DKkhachthue_Menu;
        private System.Windows.Forms.ToolStripMenuItem Suahopdong_Menu;
        private System.Windows.Forms.ToolStripMenuItem ChiPhí_Menu;
        private System.Windows.Forms.ToolStripMenuItem DSchiphi;
        private System.Windows.Forms.ToolStripMenuItem Settingchiphi;
        private System.Windows.Forms.ToolStripMenuItem QuảnLý_Menu;
        private System.Windows.Forms.ToolStripMenuItem QLnguoithue;
        private System.Windows.Forms.ToolStripMenuItem TrợGiúp;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;
        private System.Windows.Forms.ToolStripMenuItem QLtaikhoan;
        private System.Windows.Forms.ToolStripMenuItem TKdoanhthu;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator8;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator7;
        private System.Windows.Forms.MenuStrip menuStrip2;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem Dangxuat;
        private System.Windows.Forms.ToolStripMenuItem TrangChủ_Menu;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.ToolStripStatusLabel InfoLbl;
        private QLPTDataSet3 qLPTDataSet3;
        private System.Windows.Forms.BindingSource doanhThuBindingSource;
        private QLPTDataSet3TableAdapters.DoanhThuTableAdapter doanhThuTableAdapter;
    }
}