using Microsoft.Reporting.WinForms;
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
    public partial class InDSChiPhi : Form
    {
        public InDSChiPhi()
        {
            InitializeComponent();
        }

        private void InDSChiPhi_Load(object sender, EventArgs e)
        {

            this.reportViewer1.RefreshReport();
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {

            ReportParameter[] para = new ReportParameter[1];
            para[0] = new ReportParameter("NguoiIn", "admin");
            this.reportViewer1.LocalReport.SetParameters(para);
            this.reportViewer1.LocalReport.DataSources.Clear();
            databaseDataContext db = new databaseDataContext();
            this.reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DataSetChiPhi",
                db.ChiPhis.OrderBy(p => p.MaChiPhi)));
            this.reportViewer1.RefreshReport();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }
    }
}
