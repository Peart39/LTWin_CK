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
    public partial class frmChiPhi : Form
    {
        public frmChiPhi()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            databaseDataContext db = new databaseDataContext();
            dataGridView1.DataSource = db.ChiPhis.Select(p => new
            {
                p.MaChiPhi,
                p.MaPhong,
                p.MaLoai,
                p.Thang,
                p.Nam,
                p.SoTien,
                p.NgayTao,
                p.GhiChu

            });
        }

        private void frmChiPhi_Load(object sender, EventArgs e)
        {
            dataGridView1.DefaultCellStyle.Font = new Font("Candara", 14F, FontStyle.Regular);
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Candara", 14F, FontStyle.Bold);
            dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.AutoResizeColumns();
            dataGridView1.AutoResizeRows();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            InDSChiPhi report = new InDSChiPhi();
            report.ShowDialog();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
           

            string machiphi = textBox1.Text;
            string maphong = textBox2.Text;
            string maloaicp = textBox3.Text;
            int sotien = int.Parse(textBox4.Text);
            int thang = int.Parse(textBox5.Text);
            int nam = int.Parse(textBox7.Text);
            DateTime ngayghi = dateTimePicker1.Value;
            string ghichu = textBox8.Text;

            
           
            databaseDataContext db = new databaseDataContext();
            ChiPhi cp = db.ChiPhis.Where(p => p.MaChiPhi.ToString() == machiphi).SingleOrDefault();

            if (cp != null)
            {
                MessageBox.Show("Chi phí đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Focus();
                return;
            }
            else
            {
                cp = new ChiPhi();
                cp.MaChiPhi = int.Parse(machiphi);
                cp.MaPhong = int.Parse(maphong);
                cp.MaLoai = int.Parse(maloaicp);
                cp.SoTien = sotien;
                cp.Thang = thang;
                cp.Nam = nam;
                cp.NgayTao = ngayghi;
                cp.GhiChu = ghichu;

                db.ChiPhis.InsertOnSubmit(cp);
                db.SubmitChanges();
                frmChiPhi_Load(sender, e);
                MessageBox.Show("Cập nhật chi phí thành công!", "Thông báo", MessageBoxButtons.OK);
                
            }
                
                
            

        }

        private void ChiPhi_Load(object sender, EventArgs e)
        {
            databaseDataContext db = new databaseDataContext();
            

        }

        private void button4_Click(object sender, EventArgs e)
        {
            string machiphi = textBox1.Text.Trim();
            string maphong = textBox2.Text.Trim();
            string maloaicp = textBox3.Text?.Trim();
            string sotien = textBox4.Text?.Trim();


            var db = new databaseDataContext();
            var cp = db.ChiPhis.SingleOrDefault(p => p.MaChiPhi.ToString() == machiphi);
            if (cp == null)
            {
                MessageBox.Show("Người thuê này không tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Focus();
                return;
            }
            // validate numeric safely
            if (!string.IsNullOrWhiteSpace(textBox3.Text) && long.TryParse(textBox3.Text.Trim(), out long maloaicpValue))
            {
                cp.MaLoai = int.Parse(maloaicp);
            }
            else
            {
                MessageBox.Show("Mã loại không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            cp.MaChiPhi = int.Parse(machiphi);
            cp.MaLoai = int.Parse(maloaicp);
            cp.MaPhong = int.Parse(maphong);
            db.SubmitChanges();

            frmChiPhi_Load(sender,e);
            MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string machiphi = textBox1.Text;

            databaseDataContext db = new databaseDataContext();
            ChiPhi cp = db.ChiPhis.Where(p => p.MaChiPhi.ToString() == machiphi).SingleOrDefault();
            if (cp == null)
            {
                MessageBox.Show("Chi phí này không tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Focus();
                return;
            }
            else
            {
                db.ChiPhis.DeleteOnSubmit(cp);
                db.SubmitChanges();

                frmChiPhi_Load(sender, e);
                MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
