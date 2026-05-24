using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cinema_Chains
{
    public partial class Frm_ReportViewXuatHoaDonDoAn : Form
    {
        private int maHDDoAn = -1;
        public Frm_ReportViewXuatHoaDonDoAn(int maHD)
        {
            InitializeComponent();
            this.maHDDoAn = maHD;
        }

        private void Frm_ReportViewXuatHoaDonDoAn_Load(object sender, EventArgs e)
        {
            try
            {
                // 1️ Load report
                ReportDocument rpt = new ReportDocument();
                string rptPath = Path.Combine(Application.StartupPath, "XuatHoaDonDoAn.rpt");
                rpt.Load(rptPath);

                // 2️ Thiết lập lại thông tin kết nối SQL (đọc từ DAL hoặc file connection.txt)
                string connStr = DAL.dal_KetNoi.GetConnStr();
                SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(connStr);

                ConnectionInfo connInfo = new ConnectionInfo
                {
                    ServerName = builder.DataSource,
                    DatabaseName = builder.InitialCatalog,
                    IntegratedSecurity = builder.IntegratedSecurity,
                    UserID = builder.UserID,
                    Password = builder.Password
                };

                // 3️ Áp dụng connection info cho tất cả các bảng trong report
                foreach (Table tbl in rpt.Database.Tables)
                {
                    TableLogOnInfo logonInfo = tbl.LogOnInfo;
                    logonInfo.ConnectionInfo = connInfo;
                    tbl.ApplyLogOnInfo(logonInfo);
                }

                // 4️ Truyền tham số
                rpt.SetParameterValue("@MaHDDoAn", maHDDoAn);

                // 5️ Hiển thị trong CrystalReportViewer
                crpt_XuatHoaDonDoAn.ReportSource = rpt;
                crpt_XuatHoaDonDoAn.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất vé: " + ex.Message,
                    "Lỗi Crystal Report", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
