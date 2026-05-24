using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cinema_Chains
{
    public partial class Frm_ReportViewXuatPhieuNhap : Form
    {

        public int MaPhieuNhap;

        public Frm_ReportViewXuatPhieuNhap(int maPhieuNhap)
        {
            InitializeComponent();
            MaPhieuNhap = maPhieuNhap;
        }

        private void Frm_ReportViewXuatPhieuNhap_Load(object sender, EventArgs e)
        {
            try
            {
                // 1. Tạo instance report
                ReportDocument rpt = new ReportDocument();
                string rptPath = System.IO.Path.Combine(Application.StartupPath, "XuatPhieuNhap.rpt");
                rpt.Load(rptPath);

                // 2. Truyền parameter
                rpt.SetParameterValue("@MaPhieuNhap", MaPhieuNhap);

                // 3. Thiết lập kết nối database từ DAL
                var connStr = dal_KetNoi.GetConnStr(); // lấy chuỗi kết nối
                var builder = new System.Data.SqlClient.SqlConnectionStringBuilder(connStr);

                ConnectionInfo crConnInfo = new ConnectionInfo
                {
                    ServerName = builder.DataSource,
                    DatabaseName = builder.InitialCatalog,
                    IntegratedSecurity = builder.IntegratedSecurity,
                    UserID = builder.UserID,
                    Password = builder.Password
                };

                // 4. Áp dụng connection cho tất cả các table trong report
                foreach (Table table in rpt.Database.Tables)
                {
                    TableLogOnInfo logOnInfo = table.LogOnInfo;
                    logOnInfo.ConnectionInfo = crConnInfo;
                    table.ApplyLogOnInfo(logOnInfo);
                }

                // 5. Gán report cho CrystalReportViewer
                crptXuatPhieuNhap.ReportSource = rpt;
                crptXuatPhieuNhap.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất phiếu: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
