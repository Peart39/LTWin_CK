using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyPhongTro
{
    public partial class SettingChiPhi : Form
    {
        // Add this declaration to define comboRooms as a ComboBox control
        private ComboBox comboRooms;

        public SettingChiPhi()
        {
            InitializeComponent();
        }
        private void loadDuLieu()
        {
            databaseDataContext db = new databaseDataContext();
            dataGridView1.DataSource = db.ChiPhis.OrderBy(p => p.MaChiPhi);


        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            string machiphi = txtMaChiPhi.Text;
            string maloai = txtMaLoai.Text;
            string maphong = txtMaPhong.Text;
            string sotien = txtSoTien.Text;


            databaseDataContext db = new databaseDataContext();
            ChiPhi n = db.ChiPhis.Where(p => p.MaChiPhi.ToString() == machiphi).SingleOrDefault();
            if (n != null)
            {
                MessageBox.Show("Mã chi phí này đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMaChiPhi.Focus();
                return;
            }
            else
            {
                n = new ChiPhi();
                n.MaChiPhi = int.Parse(machiphi);
                n.MaPhong = int.Parse(maphong.StartsWith("P", StringComparison.OrdinalIgnoreCase) ? maphong.Substring(1) : maphong);
                n.MaLoai = int.Parse(maloai);
                n.SoTien = decimal.Parse(sotien);

                loadDuLieu();
                MessageBox.Show("Thêm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string sotien = txtSoTien.Text;
            string machiphi = txtMaChiPhi.Text;

            var db = new databaseDataContext();
            var n = db.ChiPhis.SingleOrDefault(p => p.MaChiPhi.ToString() == machiphi);
            if (n == null)
            {
                MessageBox.Show("Người thuê này không tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMaChiPhi.Focus();
                return;
            }

            n.MaChiPhi = int.Parse(machiphi);
            n.SoTien = decimal.Parse(sotien);
            db.SubmitChanges();

            loadDuLieu();
            MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string timkiem = textBox1.Text;
            databaseDataContext db = new databaseDataContext();

            if (timkiem == "") loadDuLieu();
            else
                dataGridView1.DataSource = db.ChiPhis.Where(p => p.MaChiPhi.ToString().Contains(timkiem));
        }
        private void hienthidulieudong(int idrow)
        {

            databaseDataContext db = new databaseDataContext();
            var cell = dataGridView1.Rows[idrow].Cells["MaChiPhi"]; // column Name from designer
            string manguoithue = cell?.Value?.ToString();
            if (string.IsNullOrEmpty(manguoithue)) return;
            ChiPhi nt = db.ChiPhis.Where(p => p.MaChiPhi.ToString() == manguoithue).SingleOrDefault();
            if (nt != null)
            {
                txtMaChiPhi.Text = nt.MaChiPhi.ToString();
                txtMaLoai.Text = nt.MaLoai.HasValue ? nt.MaLoai.Value.ToString() : "";
                txtMaPhong.Text = nt.MaPhong.HasValue ? nt.MaPhong.Value.ToString() : "";
                txtSoTien.Text = nt.SoTien.HasValue ? nt.SoTien.Value.ToString() : "";

            }
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void SettingChiPhi_Load(object sender, EventArgs e)
        {
            loadDuLieu();

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                hienthidulieudong(e.RowIndex);
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            using (var db = new databaseDataContext())
            {
                if (!int.TryParse(txtMaChiPhi.Text, out int maChiPhi)) { MessageBox.Show("Invalid MaChiPhi"); return; }
                var n = db.ChiPhis.SingleOrDefault(p => p.MaChiPhi == maChiPhi);
                if (n == null) { MessageBox.Show("Not found"); return; }

                // parse MaPhong
                string maphongText = txtMaPhong.Text?.Trim();
                int? newMaPhong = null;
                if (!string.IsNullOrEmpty(maphongText))
                {
                    if (maphongText.StartsWith("P", StringComparison.OrdinalIgnoreCase))
                        maphongText = maphongText.Substring(1);
                    if (!int.TryParse(maphongText, out int mpVal)) { MessageBox.Show("Invalid MaPhong"); return; }
                    if (!db.Phongs.Any(p => p.MaPhong == mpVal)) { MessageBox.Show("Mã phòng không tồn tại"); return; }
                    newMaPhong = mpVal;
                }

                n.MaPhong = newMaPhong;
                if (!decimal.TryParse(txtSoTien.Text, out decimal soTien)) { MessageBox.Show("Invalid SoTien"); return; }
                n.SoTien = soTien;


                db.SubmitChanges();
            }
        }
    }
}
