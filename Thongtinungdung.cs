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
    public partial class Thongtinungdung : Form
    {
        public Thongtinungdung()
        {
            InitializeComponent();
            label1.Text = "Đây là sản phẩm cuối kỳ do nhóm Hollow knights thực hiện. Mọi thắc mắc xin vui lòng liên hệ nhóm để được giải đáp ạ :>>";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void picLogo_Click(object sender, EventArgs e)
        {

        }

        private void dgvMembers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Thongtinungdung_Load(object sender, EventArgs e)
        {
            List<DSTV> ds = new List<DSTV>();
            DSTV dstv;

            dstv = new DSTV() { Hoten = "Nguyễn Khánh Ngọc", Mssv = "50.01.104.101" };
            ds.Add(dstv);
            dstv = new DSTV() { Hoten = "Nguyễn Ngọc Trâm Anh", Mssv = "50.01.104.005" };
            ds.Add(dstv);
            dstv = new DSTV() { Hoten = "Nguyễn Lê Hương Trang", Mssv = "50.01.104.166" };
            ds.Add(dstv);
            dstv = new DSTV() { Hoten = "Võ Nguyễn Minh Khôi", Mssv = "50.01.104.078" };
            ds.Add(dstv);
            dstv = new DSTV() { Hoten = "Lê Nhật Trí", Mssv = "50.01.104.167" };
            ds.Add(dstv);

            dgvMembers.DataSource = ds;

            dgvMembers.DefaultCellStyle.Font = new Font("Candara", 14F, FontStyle.Regular);
            dgvMembers.ColumnHeadersDefaultCellStyle.Font = new Font("Candara", 14F, FontStyle.Bold);

            dgvMembers.Columns["Hoten"].HeaderText = "Họ và tên";
            dgvMembers.Columns["Mssv"].HeaderText = "MSSV";
            dgvMembers.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvMembers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMembers.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            dgvMembers.AutoResizeColumns();
            dgvMembers.AutoResizeRows();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
