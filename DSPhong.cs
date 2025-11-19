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
    public partial class DSPhong : Form
    {
        public DSPhong()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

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

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void DSPhong_Load(object sender, EventArgs e)
        {
            dataGridView1.DefaultCellStyle.Font = new Font("Candara", 14F, FontStyle.Regular);
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Candara", 14F, FontStyle.Bold);
            dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.AutoResizeColumns();
            dataGridView1.AutoResizeRows();
            databaseDataContext db = new databaseDataContext();
            dataGridView1.DataSource = db.Phongs.OrderBy(p => p.MaPhong);



        }

        private void button2_Click(object sender, EventArgs e)
        {
            InDSPhong f = new InDSPhong();
            f.ShowDialog();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {


        }

        private void button4_Click(object sender, EventArgs e)
        {
            string maphong = textBox1.Text;
            string tenphong = textBox2.Text;
            string trangthai = textBox3.Text;
            databaseDataContext db = new databaseDataContext();
            if (maphong == "" && tenphong == "" && trangthai == "")
            {
                DSPhong_Load(sender, e);
            }
            else
            {
                if (maphong != "")
                {
                    dataGridView1.DataSource = db.Phongs.Where(p => p.MaPhong.ToString().Contains(maphong));
                }    
                if (tenphong != "")
                {
                    dataGridView1.DataSource = db.Phongs.Where(p => p.TenPhong.Contains(tenphong));
                }
                if (trangthai != "")
                {
                    dataGridView1.DataSource = db.Phongs.Where(p => p.TrangThai.Contains(trangthai));
                }
            }

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
