using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace QuanLyPhongTro
{
    public partial class Printer : Form
    {
        public Printer()
        {
            InitializeComponent();
        }

        private void Printer_Load(object sender, EventArgs e)
        {
            ReportParameter[] para = new ReportParameter[1];
            para[0] = new ReportParameter("nguoidung", "admin");
            this.reportViewer1.LocalReport.SetParameters(para);
            this.reportViewer1.LocalReport.DataSources.Clear();
            databaseDataContext db = new databaseDataContext();
            this.reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DataSet1",
                db.NguoiThues.OrderBy(p => p.MaNguoiThue)));
            this.reportViewer1.RefreshReport();
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {

        }
    }
}
