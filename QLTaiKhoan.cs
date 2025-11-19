using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace QuanLyPhongTro
{
    public partial class QLTaiKhoan : Form
    {
        public QLTaiKhoan()
        {
            InitializeComponent();
        }

        private void QLTaiKhoan_Load(object sender, EventArgs e)
        {
            LoadDuLieu();
        }

        private void LoadDuLieu()
        {
            // Load dữ liệu tài khoản từ database và hiển thị lên DataGridView
            using (var db = new databaseDataContext())
            {
                var taiKhoans = from nd in db.NguoiDungs
                                where nd.LevelID == 0
                                select new
                                {
                                    nd.Username,
                                    nd.Email,
                                    Active = nd.Active == true ? "Đã kích hoạt" : "Chưa kích hoạt",
                                    nd.DateActive
                                };
                // Nếu đã active thì hiển thị "Đã kích hoạt", ngược lại hiển thị "Chưa kích hoạt"
                
                QuanLyTaiKhoanDgv.DataSource = taiKhoans.ToList();
            }
        }

        private void HuyKichHoatTKBtn_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem có hàng nào được chọn trong DataGridView không
            if (QuanLyTaiKhoanDgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một tài khoản để hủy kích hoạt.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy Username từ hàng được chọn (giả sử cột đầu tiên là Username)
            string username = QuanLyTaiKhoanDgv.SelectedRows[0].Cells["Username"].Value.ToString();

            // Xác nhận hành động
            DialogResult result = MessageBox.Show($"Bạn có chắc chắn muốn hủy kích hoạt tài khoản '{username}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes)
                return;

            try
            {
                using (var db = new databaseDataContext())
                {
                    // Tìm tài khoản theo Username
                    var nguoiDung = db.NguoiDungs.FirstOrDefault(nd => nd.Username == username);
                    if (nguoiDung == null)
                    {
                        MessageBox.Show("Không tìm thấy tài khoản.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Nếu đã hủy kích hoạt rồi, thông báo
                    if ((bool)!nguoiDung.Active)
                    {
                        MessageBox.Show("Tài khoản này đã được hủy kích hoạt.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    // Cập nhật Active thành false
                    nguoiDung.Active = false;
                    nguoiDung.DateActive = null; // Có thể cập nhật ngày nếu cần

                    // Lưu thay đổi
                    db.SubmitChanges();

                    MessageBox.Show("Hủy kích hoạt tài khoản thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                // Refresh dữ liệu trên DataGridView
                LoadDuLieu();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi hủy kích hoạt: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void XoaTKBtn_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem có hàng nào được chọn trong DataGridView không
            if (QuanLyTaiKhoanDgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một tài khoản để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy Username từ hàng được chọn
            string username = QuanLyTaiKhoanDgv.SelectedRows[0].Cells["Username"].Value.ToString();

            // Xác nhận hành động (cảnh báo mạnh mẽ vì xóa không thể hoàn tác)
            DialogResult result = MessageBox.Show($"Bạn có chắc chắn muốn xóa tài khoản '{username}'? Hành động này không thể hoàn tác.", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes)
                return;

            try
            {
                using (var db = new databaseDataContext())
                {
                    // Tìm tài khoản theo Username
                    var nguoiDung = db.NguoiDungs.FirstOrDefault(nd => nd.Username == username);
                    if (nguoiDung == null)
                    {
                        MessageBox.Show("Không tìm thấy tài khoản.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    db.NguoiDungs.DeleteOnSubmit(nguoiDung);

                    db.SubmitChanges();

                    MessageBox.Show("Xóa tài khoản thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadDuLieu();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xóa tài khoản: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ThoatBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
