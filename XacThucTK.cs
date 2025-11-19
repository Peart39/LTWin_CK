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
    public partial class XacThucTK : Form
    {
        string taikhoan;
        public XacThucTK()
        {
            InitializeComponent();
        }

        public XacThucTK(string _taikhoan)
        {
            InitializeComponent();
            taikhoan = _taikhoan;
        }

        private void XacThucBtn_Click(object sender, EventArgs e)
        {
            //Gui email xac thuc
            databaseDataContext db = new databaseDataContext();
            NguoiDung nd = db.NguoiDungs.SingleOrDefault(p => p.Username == taikhoan);
            if (nd != null)
            {
                if (nd.OTP == OTPTxb.Text)
                {
                    DateTime otpdatesend = (DateTime)nd.OTPDateSend;
                    if ((DateTime.Now - otpdatesend).TotalMinutes <= 5)
                    {
                        nd.DateActive = DateTime.Now;
                        nd.Active = true;
                        db.SubmitChanges();
                        MessageBox.Show("Đã kích hoạt thành công!", "Thông báo");
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Mã OTP đã hết hiệu lực! Vui lòng nhập lại mã OTP mới", "Thông báo");
                        GuiMaBtn_Click(sender, e);
                    }
                }
                else
                {
                    MessageBox.Show("Mã OTP không đúng! Vui lòng kiểm tra lại", "Thông báo");
                    return;
                }
            }
        }

        private void ThoatBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void GuiMaBtn_Click(object sender, EventArgs e)
        {
            //Gui email xac thuc
            databaseDataContext db = new databaseDataContext();
            NguoiDung nd = db.NguoiDungs.SingleOrDefault(p => p.Username == taikhoan);
            if (nd != null) {
                Random rnd = new Random();
                nd.OTP = rnd.Next(1000, 9999).ToString();
                SendMail.sendMailTo(nd.Email, "Mã OTP của bạn là: " + nd.OTP);
                nd.OTPDateSend = DateTime.Now; //Kiem soat thoi gian gui OTP 5 phut hieu luc
                db.SubmitChanges();
                MessageBox.Show("Đã gửi lại mã xác thực đến email của bạn!", "Thông báo");
            }
        }

        private void XacThucTK_Load(object sender, EventArgs e)
        {
            TenTKTxt.Text = taikhoan;
        }
    }
}
