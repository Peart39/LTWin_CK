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
    public partial class QlyNg : Form
    {
        public QlyNg()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void QlyNg_Load(object sender, EventArgs e)
        {
            loadDuLieu();
        }
        private void loadDuLieu()
        {
            databaseDataContext db = new databaseDataContext();
            dgvKhach.DataSource = db.NguoiThues.OrderBy(p => p.MaNguoiThue);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string manguoithue = txtMaNguoiThue.Text;
            string hoten = txtHoTen.Text;
            string cmnd = txtCMND.Text;
            string sdt = txtSDT.Text;
            

            databaseDataContext db = new databaseDataContext();
            NguoiThue n = db.NguoiThues.Where(p => p.MaNguoiThue.ToString() == manguoithue).SingleOrDefault();
            if( n != null)
            {
                MessageBox.Show("Người thuê này đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtHoTen.Focus();
                return;
            }
            else
            {
                n = new NguoiThue();
                n.HoTen = hoten;
                n.CMND = cmnd;
                n.SDT = sdt;
                db.NguoiThues.InsertOnSubmit(n);
                db.SubmitChanges();

                loadDuLieu();
                MessageBox.Show("Thêm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string manguoithue = txtMaNguoiThue.Text.Trim();
            string hoten = txtHoTen.Text.Trim();
            string cmnd = txtCMND.Text?.Trim();
            string sdt = txtSDT.Text?.Trim();

            
            var db = new databaseDataContext();
            var n = db.NguoiThues.SingleOrDefault(p => p.MaNguoiThue.ToString() == manguoithue);
            if (n == null)
            {
                MessageBox.Show("Người thuê này không tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtHoTen.Focus();
                return;
            }
            // validate numeric safely
            if (!string.IsNullOrWhiteSpace(txtCMND.Text) && long.TryParse(txtCMND.Text.Trim(), out long cmndValue))
            {
                n.CMND = cmndValue.ToString();
            }
            else
            {
                MessageBox.Show("CMND must be numeric.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            n.HoTen = hoten;
            n.CMND = cmnd;
            n.SDT = sdt;
            db.SubmitChanges();

            loadDuLieu();
            MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dgvKhach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                hienthidulieudong(e.RowIndex);
            }
        }

        private void hienthidulieudong(int idrow)
        {
            databaseDataContext db = new databaseDataContext();
            string manguoithue = dgvKhach.Rows[idrow].Cells[0].Value.ToString();
            NguoiThue nt = db.NguoiThues.Where(p => p.MaNguoiThue.ToString() == manguoithue).SingleOrDefault();
            if(nt != null)
            {
                txtMaNguoiThue.Text = nt.MaNguoiThue.ToString();
                txtHoTen.Text = nt.HoTen;
                txtCMND.Text = nt.CMND;
                txtSDT.Text = nt.SDT;
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string manguoithue = txtMaNguoiThue.Text;


            databaseDataContext db = new databaseDataContext();
            NguoiThue n = db.NguoiThues.Where(p => p.MaNguoiThue.ToString() == manguoithue).SingleOrDefault();
            if (n == null)
            {
                MessageBox.Show("Người thuê này không tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtHoTen.Focus();
                return;
            }
            else
            {
                db.NguoiThues.DeleteOnSubmit(n);
                db.SubmitChanges();

                loadDuLieu();
                MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string timkiem = txtTimKiem.Text;
            databaseDataContext db = new databaseDataContext();

            if (timkiem == "") loadDuLieu();
            else
                dgvKhach.DataSource = db.NguoiThues.Where(p => p.MaNguoiThue.ToString().Contains(timkiem));
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            Printer pt = new Printer();
            pt.ShowDialog();
        }

        private void dgvKhach_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void txtHoTen_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
