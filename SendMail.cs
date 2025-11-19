using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyPhongTro
{
    public static class SendMail
    {
        public static string taikhoan = "melbiedu1302@gmail.com";
        public static string matkhau = "oyoimouhgebbjhrr";

        public static bool sendMailTo(string toEmail, string content)
        {
            databaseDataContext db = new databaseDataContext();
            NguoiDung nd = db.NguoiDungs.Where(x => x.Email == toEmail).FirstOrDefault();
            var fromAddress = new MailAddress(taikhoan, "Admin Quan Ly Phong Tro");
            var toAddress = new MailAddress(toEmail, toEmail);
            string fromPassword = matkhau;
            string subject = "Thông báo từ hệ thống Quản lý phòng trọ";
            string body = content;

            var smtp = new SmtpClient
            {
                Host = "smtp.gmail.com",
                Port = 587,
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(fromAddress.Address, fromPassword)
            };
            try
            {
                using (var message = new MailMessage(fromAddress, toAddress)
                {
                    Subject = subject,
                    Body = body
                })
                {
                    smtp.Send(message);
                }
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
