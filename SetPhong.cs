using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyPhongTro
{
    public partial class SetPhong : Form
    {
        // Declare TextBox fields
        private TextBox txtMaPhong;
        private TextBox txtTenPhong;
        private TextBox txtDienTich;
        private TextBox txtGiaThue;

        public SetPhong()
        {
            InitializeComponent();
            // Initialize TextBox fields
            txtMaPhong = new TextBox();
            txtTenPhong = new TextBox();
            txtDienTich = new TextBox();
            txtGiaThue = new TextBox();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            databaseDataContext db = new databaseDataContext();
            dataGridView1.DataSource = db.Phongs.Select(p => new
            {
                p.MaPhong,
                p.TenPhong,
                p.DienTich,
                p.GiaThue,
                p.TrangThai,
                p.MoTa
            });
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void loadDuLieu()
        {
            databaseDataContext db = new databaseDataContext();
            dataGridView1.DataSource = db.Phongs.OrderBy(p => p.MaPhong);
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

            string maphong = textBox1.Text;
            string tenphong = textBox2.Text;
            float v = float.Parse(textBox4.Text);


            if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "" || textBox4.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            databaseDataContext db = new databaseDataContext();
            Phong p = db.Phongs.Where(x => x.MaPhong.ToString() == maphong).FirstOrDefault();
            if (p == null)
            {
                MessageBox.Show("Phòng này không tồn tại! ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                textBox1.Focus();
                return;

            }
            else
            {
                p.MaPhong = int.Parse(maphong);
                p.TenPhong = tenphong;
                float dientich = v;
                p.DienTich = dientich;
                db.SubmitChanges();
                loadDuLieu();
                MessageBox.Show("Cập nhật phòng thành công! ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                hienthidulieudong(e.RowIndex);
            }
        }
        

        private void hienthidulieudong(int idrow)
        {
            databaseDataContext db = new databaseDataContext();
            int maphong = int.Parse(dataGridView1.Rows[idrow].Cells[0].Value.ToString());
            Phong phong = db.Phongs.Where(p => p.MaPhong == maphong).SingleOrDefault();
            if (phong != null)
            {
                textBox1.Text = phong.MaPhong.ToString();
                textBox2.Text = phong.TenPhong;
                textBox3.Text = phong.DienTich.ToString();
                textBox4.Text = phong.GiaThue.ToString();
            }

        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            // Validate required fields first
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) || // DienTich
                string.IsNullOrWhiteSpace(textBox4.Text))   // GiaThue
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                SetPhong_Load(sender, e);
                return;
            }

            // Correct mapping: textBox3 = DienTich, textBox4 = GiaThue, textBox5 = TrangThai
            if (!double.TryParse(textBox3.Text, out double dienTich))
            {
                MessageBox.Show("Giá trị diện tích không hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox3.Focus();
                return;
            }

            if (!decimal.TryParse(textBox4.Text, out decimal giaThue))
            {
                MessageBox.Show("Giá thuê không hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox4.Focus();
                return;
            }

            string maphong = textBox1.Text.Trim();
            string tenphong = textBox2.Text.Trim();
            string trangthai = textBox5.Text?.Trim();
            string mota = textBox6.Text?.Trim();

            databaseDataContext db = new databaseDataContext();
            var existing = db.Phongs.FirstOrDefault(x => x.MaPhong.ToString() == maphong);
            if (existing != null)
            {
                MessageBox.Show("Phòng này đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                textBox1.Focus();
                return;
            }

            var p = new Phong
            {
                MaPhong = int.TryParse(maphong, out int id) ? id : 0,
                TenPhong = tenphong,
                TrangThai = trangthai,
                DienTich = (double?)dienTich,
                GiaThue = (decimal?)giaThue,
                MoTa = mota
            };

            db.Phongs.InsertOnSubmit(p);
            db.SubmitChanges();
            SetPhong_Load(sender, e);
            MessageBox.Show("Thêm phòng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void SetPhong_Load(object sender, EventArgs e)
        {
            databaseDataContext db = new databaseDataContext();
            dataGridView1.DataSource = db.Phongs.OrderBy(p => p.MaPhong);
        }
    }
}


