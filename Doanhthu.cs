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
    public partial class Doanhthu : Form
    {
        public Doanhthu()
        {
            InitializeComponent();
        }

        private void Doanhthu_Load(object sender, EventArgs e)
        {
            loadDuLieu();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            databaseDataContext db = new databaseDataContext();
            dataGridView1.DataSource = db.DoanhThus.Select(d => new
            {

                d.MaDT,
                d.Thang,
                d.Nam,
                d.TongThu,
                d.TongChi,
                d.LoiNhuan

            });
        }

        private void loadDuLieu()
        {
            databaseDataContext db = new databaseDataContext();
            dataGridView1.DataSource = db.DoanhThus.OrderBy(p => p.MaDT);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string madt = textBox5.Text;
            string thang = textBox1.Text;
            string nam = textBox2.Text;
            string tongthu = textBox3.Text;
            string tongchi = textBox4.Text;


            databaseDataContext db = new databaseDataContext();
            DoanhThu n = db.DoanhThus.Where(p => p.MaDT.ToString() == madt).SingleOrDefault();
            if (n != null)
            {
                MessageBox.Show("Doanh Thu tháng này đã cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox2.Focus();
                return;
            }
            else
            {
                n = new DoanhThu();
                n.Thang = int.Parse(thang);
                n.Nam = int.Parse(nam);
                n.TongThu = decimal.Parse(tongthu);
                n.TongChi = decimal.Parse(tongchi);
                db.DoanhThus.InsertOnSubmit(n);
                db.SubmitChanges();

                loadDuLieu();
                MessageBox.Show("Thêm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);


            }

    }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
