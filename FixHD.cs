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
    public partial class FixHD : Form
    {
        public FixHD()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            databaseDataContext db = new databaseDataContext();
            dataGridView1.DataSource = db.HopDongs.Select(p => new
            {
                p.MaHopDong,
                p.MaPhong,
                p.MaNguoiThue,
                p.NgayBatDau,
                p.NgayKetThuc,
                p.TienCoc,
                p.TienThue,
                p.GhiChu,
                p.TrangThai
            });
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string maphong = textBox1.Text;
            string manguoithue = textBox2.Text;
            DateTime ngaybatdau = dateTimePicker1.Value;
            DateTime ngayketthuc = dateTimePicker2.Value;
            decimal tiencoc = decimal.Parse(textBox5.Text);
            decimal tienthue = decimal.Parse(textBox6.Text);
            string trangthai = textBox7.Text;

            databaseDataContext db = new databaseDataContext();
            HopDong hd = db.HopDongs.Where(p => p.MaNguoiThue.ToString() == manguoithue).SingleOrDefault();

            if (maphong == "" || manguoithue == "")
            {
                MessageBox.Show("Người thuê không tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                FixHD_Load(sender, e);
                return;
            }
            else
            {
                hd = new HopDong();
                hd.MaPhong = int.Parse(maphong);
                hd.MaNguoiThue = int.Parse(manguoithue);
                hd.NgayBatDau = ngaybatdau;
                hd.NgayKetThuc = ngayketthuc;
                hd.TienCoc = tiencoc;
                hd.TienThue = tienthue;
                hd.TrangThai = trangthai;

                db.HopDongs.InsertOnSubmit(hd);
                db.SubmitChanges();
                MessageBox.Show("Sửa hợp đồng thành công!");
            }


        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            
        }
        

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void FixHD_Load(object sender, EventArgs e)
        {
            dataGridView1.DefaultCellStyle.Font = new Font("Candara", 14F, FontStyle.Regular);
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Candara", 14F, FontStyle.Bold);
            dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.AutoResizeColumns();
            dataGridView1.AutoResizeRows();
        }
    }
}
