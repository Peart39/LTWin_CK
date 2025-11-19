using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyPhongTro
{
    public partial class FormBaoCaoChiPhiThang : Form
    {
        private string connectionString = "Server=localhost;Database=QuanLyPhongTroDB;Integrated Security=true;";

        public FormBaoCaoChiPhiThang()
        {
            InitializeComponent();
            this.Load += new System.EventHandler(this.FormBaoCaoChiPhiThang_Load);
        }

        private void FormBaoCaoChiPhiThang_Load(object sender, EventArgs e)
        {
            // Nạp tháng (1–12)
            for (int i = 1; i <= 12; i++)
                comboBox1.Items.Add(i);

            // Nạp năm (2020–2025, hoặc tự điều chỉnh)
            for (int i = 2020; i <= DateTime.Now.Year; i++)
                comboBox2.Items.Add(i);

            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = comboBox2.Items.Count - 1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Kiểm tra chọn kiểu lọc
            if (!radioButton1.Checked && !radioButton2.Checked)
            {
                MessageBox.Show("Vui lòng chọn kiểu lọc (tháng hoặc năm).", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int thang = comboBox1.SelectedIndex + 1;
            int nam = Convert.ToInt32(comboBox2.SelectedItem);
            string query = "";

            if (radioButton1.Checked)
            {
                query = @"SELECT MaChiPhi, TenChiPhi, SoTien, NgayChi, GhiChu 
                  FROM ChiPhi 
                  WHERE Thang = @Thang AND Nam = @Nam 
                  ORDER BY NgayChi";
            }
            else if (radioButton2.Checked)
            {
                query = @"SELECT MaChiPhi, TenChiPhi, SoTien, NgayChi, GhiChu 
                  FROM ChiPhi 
                  WHERE Nam = @Nam 
                  ORDER BY Thang, NgayChi";
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Thang", thang);
                    cmd.Parameters.AddWithValue("@Nam", nam);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // === HIỂN THỊ LÊN DATAGRIDVIEW ===
                    dataGridView1.DataSource = dt;

                    // Làm đẹp cột
                    dataGridView1.Columns["MaChiPhi"].HeaderText = "Mã Chi Phí";
                    dataGridView1.Columns["TenChiPhi"].HeaderText = "Tên Chi Phí";
                    dataGridView1.Columns["SoTien"].HeaderText = "Số Tiền (VNĐ)";
                    dataGridView1.Columns["SoTien"].DefaultCellStyle.Format = "N0";
                    dataGridView1.Columns["SoTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dataGridView1.Columns["NgayChi"].HeaderText = "Ngày Chi";
                    dataGridView1.Columns["NgayChi"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    dataGridView1.Columns["GhiChu"].HeaderText = "Ghi Chú";

                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                    // === TÍNH VÀ HIỆN TỔNG TIỀN (không cần label) ===
                    if (dt.Rows.Count > 0)
                    {
                        decimal tongTien = 0;
                        foreach (DataRow row in dt.Rows)
                            tongTien += Convert.ToDecimal(row["SoTien"]);

                        // Cách 1: Hiện trên tiêu đề form (rất tiện)
                        this.Text = $"Báo Cáo Chi Phí - Tổng tiền: {tongTien:N0} VNĐ";

                        // Cách 2: Hoặc hiện MessageBox (bỏ comment nếu muốn)
                        // MessageBox.Show($"Tổng chi phí: {tongTien:N0} VNĐ", "Tổng kết", 
                        //                 MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        this.Text = "Báo Cáo Chi Phí - Không có dữ liệu";
                        MessageBox.Show("Không có dữ liệu chi phí nào trong khoảng thời gian này!",
                                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lấy dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // In kết quả báo cáo
            PrintDialog printDialog = new PrintDialog();
            if (printDialog.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show("Đang in báo cáo...", "Thông báo");
                // Ở đây bạn có thể dùng PrintDocument hoặc export ra PDF nếu muốn
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            comboBox1.Enabled = true;  // bật chọn tháng
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            comboBox1.Enabled = false; // tắt chọn tháng khi chọn lọc theo năm
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Khi người dùng chọn tháng
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Khi người dùng chọn năm
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
