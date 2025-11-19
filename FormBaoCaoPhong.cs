using System;
using System.Windows.Forms;

namespace QuanLyPhongTro
{
    public partial class FormBaoCaoPhong : Form
    {
        public FormBaoCaoPhong()
        {
            InitializeComponent();
            this.Load += new System.EventHandler(this.FormBaoCaoPhong_Load);
        }

        private void FormBaoCaoPhong_Load(object sender, EventArgs e)
        {
            // Đổ dữ liệu tháng
            for (int i = 1; i <= 12; i++)
                cboThang.Items.Add(i);

            // Đổ dữ liệu năm
            int namHienTai = DateTime.Now.Year;
            for (int i = namHienTai - 5; i <= namHienTai + 1; i++)
                cboNam.Items.Add(i);

            // Chọn mặc định
            cboThang.SelectedItem = DateTime.Now.Month;
            cboNam.SelectedItem = DateTime.Now.Year;
        }

        private void cboThang_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Xử lý chọn tháng (tạm thời để trống)
        }

        private void cboNam_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Xử lý chọn năm (tạm thời để trống)
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }
    }
}
