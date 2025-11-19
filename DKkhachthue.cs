using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace QuanLyPhongTro
{
    public partial class DKkhachthue : Form
    {
        public DKkhachthue()
        {

            InitializeComponent();
        }
        public class Customer
        {
            public string HoTen { get; set; }
            public DateTime NgaySinh { get; set; }
            public string GioiTinh { get; set; }
            public string CCCD { get; set; }
            public string SDT { get; set; }
            public string PhongSo { get; set; }
            public override string ToString() => $"{HoTen},{NgaySinh:yyyy-MM-dd},{GioiTinh},{CCCD},{SDT},{PhongSo}";
        }
        List<Customer> ds = new List<Customer>();
        string fileData = "khach.csv";

        private void button1_Click(object sender, EventArgs e)
        {
            string hoten = textBox1.Text;
            DateTime ngaysinh = dateTimePicker1.Value;
            string gioitinh = comboBox1.Text;
            string cccd = textBox2.Text;
            string sdt = textBox3.Text;
            string phong = textBox4.Text;

            databaseDataContext db = new databaseDataContext();
            NguoiThue n = db.NguoiThues.Where (p => p.HoTen.ToString() == hoten && p.CMND.ToString() == cccd).SingleOrDefault();
            Phong ph = db.Phongs.Where (x => x.MaPhong.ToString() == phong).SingleOrDefault();
            if (n != null)
            {
                MessageBox.Show("Họ tên và CCCD không được để trống!");
                textBox1.Focus();
                return;
            }
            else
            {
                n = new NguoiThue();
                ph = new Phong();
                n.HoTen = hoten;
                n.NgaySinh = ngaysinh;
                n.GioiTinh = gioitinh;
                n.CMND = cccd;
                n.SDT = sdt;
                ph.TenPhong = phong;
                db.NguoiThues.InsertOnSubmit(n);
                db.SubmitChanges();
                db.Phongs.InsertOnSubmit(ph);
                db.SubmitChanges();
                DKkhachthue_Load(sender, e);
                MessageBox.Show("Đăng ký thành công!");
            } 
                
        }

        private void DKkhachthue_Load(object sender, EventArgs e)
        {
            
        }

        private void button2_Click(object sender, EventArgs e, Main mainForm)
        {
            // Sửa thông tin dựa vào CCCD
            string id = textBox2.Text.Trim();
            var found = ds.FirstOrDefault(x => x.CCCD == id);
            if (found == null)
            {
                MessageBox.Show("Không tìm thấy CCCD này!");
                return;
            }

            found.HoTen = textBox1.Text;
            found.NgaySinh = dateTimePicker1.Value;
            found.GioiTinh = comboBox1.Text;
            found.SDT = textBox3.Text;
            found.PhongSo = textBox4.Text;

            File.WriteAllLines(fileData, ds.Select(x => x.ToString()));
            MessageBox.Show("Đã cập nhật!");
            Main frm = new Main();
            frm.ShowDialog();
        }


        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
