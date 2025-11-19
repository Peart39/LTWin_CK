using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace QuanLyPhongTro
{
    public partial class FormBaoCaoHopDongSapHetHan : Form
    {
        private string connectionString = "Server=localhost;Database=QLPT;Integrated Security=true;";

        public FormBaoCaoHopDongSapHetHan()
        {
                InitializeComponent();
            }

        private void FormBaoCaoHopDongSapHetHan_Load(object sender, EventArgs e)
        {
            // Mặc định chọn 30 ngày khi mở form
            radioButton2.Checked = true; // 30 ngày
            LoadHopDongSapHetHan(30);
        }

        // Hàm tải dữ liệu theo số ngày
        private void LoadHopDongSapHetHan(int soNgay)
        {
            DateTime tuNgay = DateTime.Today;
            DateTime denNgay = DateTime.Today.AddDays(soNgay);

            string query = @"
                SELECT 
                    hd.MaHopDong,
                    kh.HoTen AS TenKhach,
                    p.TenPhong,
                    hd.NgayBatDau,
                    hd.NgayKetThuc,
                    DATEDIFF(day, GETDATE(), hd.NgayKetThuc) AS ConLaiNgay
                FROM HopDong hd
                INNER JOIN KhachThue kh ON hd.MaKhach = kh.MaKhach
                INNER JOIN Phong p ON hd.MaPhong = p.MaPhong
                WHERE hd.NgayKetThuc BETWEEN @TuNgay AND @DenNgay
                  AND hd.TrangThai = N'Đang hiệu lực'
                ORDER BY hd.NgayKetThuc ASC";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@TuNgay", tuNgay);
                        cmd.Parameters.AddWithValue("@DenNgay", denNgay);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dataGridView1.DataSource = dt;

                        // Làm đẹp cột
                        dataGridView1.Columns["MaHopDong"].HeaderText = "Mã Hợp Đồng";
                        dataGridView1.Columns["TenKhach"].HeaderText = "Tên Khách Thuê";
                        dataGridView1.Columns["TenPhong"].HeaderText = "Phòng";
                        dataGridView1.Columns["NgayBatDau"].HeaderText = "Ngày Bắt Đầu";
                        dataGridView1.Columns["NgayKetThuc"].HeaderText = "Ngày Kết Thúc";
                        dataGridView1.Columns["ConLaiNgay"].HeaderText = "Còn Lại (ngày)";

                        // Định dạng ngày
                        dataGridView1.Columns["NgayBatDau"].DefaultCellStyle.Format = "dd/MM/yyyy";
                        dataGridView1.Columns["NgayKetThuc"].DefaultCellStyle.Format = "dd/MM/yyyy";

                        // Tô màu cảnh báo theo số ngày còn lại
                        foreach (DataGridViewRow row in dataGridView1.Rows)
                        {
                            if (!row.IsNewRow)
                            {
                                int conLai = Convert.ToInt32(row.Cells["ConLaiNgay"].Value);
                                if (conLai <= 7)
                                    row.DefaultCellStyle.BackColor = Color.Red;
                                else if (conLai <= 15)
                                    row.DefaultCellStyle.BackColor = Color.Orange;
                                else if (conLai <= 30)
                                    row.DefaultCellStyle.BackColor = Color.Yellow;
                            }
                        }

                        // Cập nhật tiêu đề form
                        this.Text = $"Hợp Đồng Sắp Hết Hạn - Còn trong {soNgay} ngày tới (Tổng: {dt.Rows.Count} hợp đồng)";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nút XEM BÁO CÁO
        private void button1_Click(object sender, EventArgs e)
        {
            int soNgay = 30; // mặc định

            if (radioButton1.Checked) soNgay = 15;
            else if (radioButton2.Checked) soNgay = 30;
            else if (radioButton3.Checked) soNgay = 45;
            else if (radioButton4.Checked) soNgay = 60;

            LoadHopDongSapHetHan(soNgay);
        }

        // Nút IN KẾT QUẢ
        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để in!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PrintPreviewDialog printPreview = new PrintPreviewDialog();
            PrintDocument printDoc = new PrintDocument();

            printDoc.PrintPage += (s, ev) =>
            {
                string tieuDe = "BÁO CÁO HỢP ĐỒNG SẮP HẾT HẠN";
                string ngayIn = "Ngày in: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm");
                string thongTin = this.Text;

                Font fontTieuDe = new Font("Arial", 16, FontStyle.Bold);
                Font fontNoiDung = new Font("Arial", 10);

                float y = 50;

                ev.Graphics.DrawString(tieuDe, fontTieuDe, Brushes.Blue, 200, y);
                y += 40;
                ev.Graphics.DrawString(thongTin, fontNoiDung, Brushes.Black, 50, y);
                y += 25;
                ev.Graphics.DrawString(ngayIn, fontNoiDung, Brushes.Black, 50, y);
                y += 40;

                // Vẽ bảng dữ liệu (giới hạn 20 dòng đầu để in đẹp)
                int maxRows = Math.Min(dataGridView1.Rows.Count, 20);
                float x = 50;
                float cellWidth = 100;
                float cellHeight = 25;

                string[] headers = { "Mã HD", "Khách Thuê", "Phòng", "Bắt đầu", "Kết thúc", "Còn lại" };
                for (int i = 0; i < headers.Length; i++)
                {
                    ev.Graphics.FillRectangle(Brushes.LightGray, x + i * cellWidth, y, cellWidth, cellHeight);
                    ev.Graphics.DrawString(headers[i], fontNoiDung, Brushes.Black, x + i * cellWidth + 5, y + 5);
                }
                y += cellHeight;

                for (int i = 0; i < maxRows; i++)
                {
                    ev.Graphics.DrawRectangle(Pens.Black, x, y, cellWidth * 6, cellHeight);
                    ev.Graphics.DrawString(dataGridView1.Rows[i].Cells["MaHopDong"].Value?.ToString(), fontNoiDung, Brushes.Black, x + 5, y + 5);
                    ev.Graphics.DrawString(dataGridView1.Rows[i].Cells["TenKhach"].Value?.ToString(), fontNoiDung, Brushes.Black, x + cellWidth + 5, y + 5);
                    ev.Graphics.DrawString(dataGridView1.Rows[i].Cells["TenPhong"].Value?.ToString(), fontNoiDung, Brushes.Black, x + cellWidth * 2 + 5, y + 5);
                    ev.Graphics.DrawString(Convert.ToDateTime(dataGridView1.Rows[i].Cells["NgayBatDau"].Value).ToString("dd/MM/yy"), fontNoiDung, Brushes.Black, x + cellWidth * 3 + 5, y + 5);
                    ev.Graphics.DrawString(Convert.ToDateTime(dataGridView1.Rows[i].Cells["NgayKetThuc"].Value).ToString("dd/MM/yy"), fontNoiDung, Brushes.Black, x + cellWidth * 4 + 5, y + 5);
                    ev.Graphics.DrawString(dataGridView1.Rows[i].Cells["ConLaiNgay"].Value?.ToString() + " ngày", fontNoiDung, Brushes.Black, x + cellWidth * 5 + 5, y + 5);
                    y += cellHeight;
                }

                ev.HasMorePages = false;
            };

            printPreview.Document = printDoc;
            printPreview.ShowDialog();
        }

        // Các RadioButton thay đổi → tự động load lại (tùy chọn)
        private void radioButton1_CheckedChanged(object sender, EventArgs e) { if (radioButton1.Checked) LoadHopDongSapHetHan(15); }
        private void radioButton2_CheckedChanged(object sender, EventArgs e) { if (radioButton2.Checked) LoadHopDongSapHetHan(30); }
        private void radioButton3_CheckedChanged(object sender, EventArgs e) { if (radioButton3.Checked) LoadHopDongSapHetHan(45); }
        private void radioButton4_CheckedChanged(object sender, EventArgs e) { if (radioButton4.Checked) LoadHopDongSapHetHan(60); }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}