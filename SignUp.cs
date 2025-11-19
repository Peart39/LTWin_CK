using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
// Add the correct using directive for your LINQ to SQL DataContext
//using QLPT.Data; // <-- Change this to the actual namespace where databaseDataContext is defined

namespace QuanLyPhongTro
{
    public partial class SignUp : Form
    {
        public SignUp()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void ThoatDKBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void DangKyBtn_Click(object sender, EventArgs e)
        {
            //Kiem tra du lieu phai den day du
            if (EmailDKTxb.Text == "" || TenDangNhapDKTxb.Text == "" || MatKhauDKTxb.Text == "" || MatKhauDK2Txb.Text == "")
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin!", "Thông báo");
                return;
            }

            //Kiem tra trung lap mat khau
            if (MatKhauDKTxb.Text != MatKhauDK2Txb.Text)
            {
                MessageBox.Show("Mật khẩu không khớp!", "Thông báo");
                MatKhauDKTxb.Focus();
                return;
            }
            //Tao ma OTP ngau nhien
            string taikhoan = TenDangNhapDKTxb.Text;
            string matkhau = MatKhauDKTxb.Text;
            string email = EmailDKTxb.Text;
            Random rd = new Random();
            string otp = rd.Next(1000, 9999).ToString();

            //Ma hoa mat khau
            MD5 md5 = MD5.Create();
            byte[] inputBytes = Encoding.ASCII.GetBytes(matkhau + otp);
            byte[] hashBytes = md5.ComputeHash(inputBytes);

            //Tao va them du lieu vao database
            databaseDataContext db = new databaseDataContext();
            NguoiDung nd = new NguoiDung();
            nd.Username = taikhoan;
            nd.Password = new System.Data.Linq.Binary(hashBytes); //mat khau da duoc ma hoa
            nd.Email = email;
            nd.OTP = otp;
            nd.RandomKey = otp;
            nd.DateCreated = DateTime.Now;
            nd.OTPDateSend = DateTime.Now;
            nd.DateActive = null;
            nd.LevelID = 0; //Mặc định là user
            nd.Active = false; //Chưa kích hoạt

            db.NguoiDungs.InsertOnSubmit(nd);
            db.SubmitChanges();

            MessageBox.Show("Đăng ký thành công!", "Thông báo");
            //Gui email xac thuc
            SignUp s = new SignUp();
            this.Hide();
            SendMail.sendMailTo(nd.Email, "Mã OTP của bạn là: " + nd.OTP);
            nd.OTPDateSend = DateTime.Now; //Kiem soat thoi gian gui OTP 5 phut hieu luc
            db.SubmitChanges();

            XacThucTK xacThucTK = new XacThucTK(nd.Username);
            xacThucTK.Show();
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
