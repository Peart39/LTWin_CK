using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyPhongTro
{
    public partial class Login : Form
    {
        public static Login instance;
        public Login()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        public void ResetFields()
        {
            TenDangNhapDNTxb.Text = "";
            MatKhauDNTxb.Text = "";
        }

        private void DangNhapBtn_Click(object sender, EventArgs e)
        {
            string username = TenDangNhapDNTxb.Text;
            string password = MatKhauDNTxb.Text;

            if (username == "" || password == "")
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK);
                return;
            }

            databaseDataContext db = new databaseDataContext();

            NguoiDung nd = db.NguoiDungs.SingleOrDefault(u => u.Username == username);

            if (nd != null)
            {
                //kiem tra trang thai Active chua! => Nhap du lieu ma OTP
                if(nd.Active == false)
                {
                    MessageBox.Show("Tài khoản chưa được kích hoạt. Vui lòng nhập OTP để xác thực", "Thông báo");
                    XacThucTK xacThucTK = new XacThucTK(nd.Username);
                    xacThucTK.Show();
                    return;
                }

                //kiem tra mat khau
                MD5 md5 = MD5.Create();
                byte[] inputBytes = Encoding.ASCII.GetBytes(password + nd.RandomKey);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                if (nd.Password == hashBytes)
                {
                    if (nd.LevelID == 1)
                    {
                        MessageBox.Show("Xin chào Admin!", "Thông báo", MessageBoxButtons.OK);
                        Main.currentUserRole = nd.LevelID.ToString();
                    }
                    else if (nd.LevelID == 0)
                    {
                        MessageBox.Show("Xin chào " + nd.Username + "!", "Thông báo", MessageBoxButtons.OK);
                        Main.currentUserRole = nd.LevelID.ToString();
                    }
                    this.DialogResult = DialogResult.OK;
                    Login_Load(sender, e);
                    this.Close();
                    return;
                }
            }
            // Nếu đăng nhập không thành công
            MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng.");
            TenDangNhapDNTxb.Focus();
        }

        private void ThoatBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void DangKyLbl_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            SignUp signUp = new SignUp();
            signUp.ShowDialog();
            this.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Login_Load(object sender, EventArgs e)
        {
            this.SendToBack();
        }
    }
}
