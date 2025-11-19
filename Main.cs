using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace QuanLyPhongTro
{
    public partial class Main : Form
    {
        public static string currentUserRole = ""; // Lưu role sau login: "Admin" hoặc "User"

        public Main()
        {
            InitializeComponent();
          
        }
        private void toolStripStatusLabel1_Click(object sender, EventArgs e)
        {

        }

        public Main(string _currentUserRole)
        {
            InitializeComponent();
            currentUserRole = _currentUserRole;
        }

        private void Main_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'qLPTDataSet3.DoanhThu' table. You can move, or remove it, as needed.
            this.doanhThuTableAdapter.Fill(this.qLPTDataSet3.DoanhThu);
            timer1.Enabled = true;
            if(currentUserRole == "1")
            {
                QLtaikhoan.Enabled = true;
                InfoLbl.Text = "Admin";
            }
            else
            {
                //Nếu không phải Admin thì hiện thị tên người dùng
                databaseDataContext d = new databaseDataContext();
                var user = d.NguoiDungs.FirstOrDefault(u => u.LevelID.ToString() == currentUserRole);
                InfoLbl.Text = user != null ? user.Username : "User";
                QLtaikhoan.Enabled = false;
            }

            databaseDataContext db = new databaseDataContext();
            try
            {
                // Sắp xếp theo Năm rồi đến Tháng để biểu đồ hiển thị theo thứ tự thời gian
                var duLieuBieuDo = db.DoanhThus
                    .OrderBy(dt => dt.Nam)
                    .ThenBy(dt => dt.Thang)
                    .Select(dt => new
                    {
                        // Tạo nhãn trục X: "Tháng/Năm"
                        ThangNam = dt.Thang.ToString() + "/" + dt.Nam.ToString(),
                        dt.TongThu,
                        dt.TongChi,
                        dt.LoiNhuan
                    })
                    .ToList();

                
                // --- CẤU HÌNH CHART CONTROL ---

                // Đảm bảo tên control Chart là Chart1
                chart1.Series.Clear();
                chart1.Titles.Clear();
                chart1.Titles.Add("Biểu đồ Phân tích Doanh thu (Thu - Chi - Lợi Nhuận)");

                // 3. Thiết lập 3 Series riêng biệt
                // 3.1. Series Tổng Thu
                Series sTongThu = new Series("Tổng Thu");
                sTongThu.ChartType = SeriesChartType.Column; // Biểu đồ cột
                sTongThu.Color = Color.FromArgb(70, 130, 180); // Màu xanh Steel Blue
                sTongThu.IsValueShownAsLabel = true; // Hiển thị giá trị
                chart1.Series.Add(sTongThu);

                // 3.2. Series Tổng Chi
                Series sTongChi = new Series("Tổng Chi");
                sTongChi.ChartType = SeriesChartType.Column;
                sTongChi.Color = Color.FromArgb(255, 165, 0); // Màu Cam
                sTongChi.IsValueShownAsLabel = true;
                chart1.Series.Add(sTongChi);

                // 3.3. Series Lợi Nhuận 
                Series sLoiNhuan = new Series("Lợi Nhuận");
                sLoiNhuan.ChartType = SeriesChartType.Line; // Biểu đồ đường
                sLoiNhuan.Color = Color.Red;
                sLoiNhuan.BorderWidth = 4; // Độ dày đường
                sLoiNhuan.MarkerStyle = MarkerStyle.Circle; // Thêm điểm nhấn
                sLoiNhuan.IsValueShownAsLabel = true;
                chart1.Series.Add(sLoiNhuan);

                foreach (var item in duLieuBieuDo)
                {
                    string labelX = item.ThangNam;

                    // Series Tổng Thu: (X=ThangNam, Y=TongThu)
                    sTongThu.Points.AddXY(labelX, item.TongThu);

                    // Series Tổng Chi: (X=ThangNam, Y=TongChi)
                    sTongChi.Points.AddXY(labelX, item.TongChi);

                    // Series Lợi Nhuận: (X=ThangNam, Y=LoiNhuan)
                    sLoiNhuan.Points.AddXY(labelX, item.LoiNhuan);
                }

                // Cấu hình thêm cho Chart Area (Trục)
                chart1.ChartAreas[0].AxisX.Title = "Tháng/Năm";
                chart1.ChartAreas[0].AxisY.Title = "Giá trị (VNĐ)";
                // Định dạng giá trị trên trục Y
                chart1.ChartAreas[0].AxisY.LabelStyle.Format = "N0";

                // Kết thúc: Bắt buộc gọi DataBind()
                chart1.DataBind();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu lên biểu đồ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            toolStripStatusLabel2.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss tt");
        }

        private void toolStripStatusLabel2_Click(object sender, EventArgs e)
        {
            timer1.Enabled = true;
        }

        private void Login_Menu_Click(object sender, EventArgs e)
        {
            DKkhachthue lg = new DKkhachthue(); 
            lg.ShowDialog();
        }

        private void Logout_Menu_Click(object sender, EventArgs e)
        {
            FixHD fh = new FixHD();
            fh.ShowDialog();

        }

        private void TiềnĐiện_Click(object sender, EventArgs e)
        {
            frmChiPhi cp = new frmChiPhi();
            cp.ShowDialog();

        }

        private void TiềnNước_Click(object sender, EventArgs e)
        {
            SettingChiPhi cp = new SettingChiPhi();
            cp.ShowDialog();

        }

        private void TrangChủ_Menu_Click(object sender, EventArgs e)
        {

        }

        private void ChiPhí_Menu_Click(object sender, EventArgs e)
        {

        }

        private void QuảnLý_Menu_Click(object sender, EventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void HợpĐồng_Menu_Click(object sender, EventArgs e)
        {

        }

        private void Phòng_Menu_Click(object sender, EventArgs e)
        {

        }

        private void TrợGiúp_Click(object sender, EventArgs e)
        {
            Thongtinungdung tt = new Thongtinungdung();
            tt.ShowDialog();
        }

        private void dsPhòng_Click(object sender, EventArgs e)
        {
            DSPhong dsp = new DSPhong();    
            dsp.ShowDialog();
        }

        private void QLnguoithue_Click(object sender, EventArgs e)
        {
            QlyNg ql = new QlyNg();
            ql.ShowDialog();
        }

        private void Settingphong_Click(object sender, EventArgs e)
        {
            SetPhong sp = new SetPhong();
            sp.ShowDialog();
        }

        private void Baocaophong_Click(object sender, EventArgs e)
        {
            FormBaoCaoPhong bc = new FormBaoCaoPhong();
            bc.ShowDialog();
        }

        private void Baocaochiphithang_Click(object sender, EventArgs e)
        {
            FormBaoCaoChiPhiThang bc = new FormBaoCaoChiPhiThang();
            bc.ShowDialog();
        }

        private void Trangthaiphong_Click(object sender, EventArgs e)
        {
            FormBaoCaoHopDongSapHetHan bc = new FormBaoCaoHopDongSapHetHan();
            bc.ShowDialog();
        }

        private void toolStripSeparator3_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator9_Click(object sender, EventArgs e)
        {

        }

        private void Dangxuat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void QLtaikhoan_Click(object sender, EventArgs e)
        {
                QLTaiKhoan qltk = new QLTaiKhoan();
                qltk.ShowDialog();
        }

        private void TKdoanhthu_Click(object sender, EventArgs e)
        {
            Doanhthu dt = new Doanhthu();
            dt.ShowDialog();
        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }
    }
}