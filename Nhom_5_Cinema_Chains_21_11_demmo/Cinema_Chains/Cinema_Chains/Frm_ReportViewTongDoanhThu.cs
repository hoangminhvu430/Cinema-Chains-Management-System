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
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace Cinema_Chains
{
    public partial class Frm_ReportViewTongDoanhThu : Form
    {
        private int nam, maRap;
        public Frm_ReportViewTongDoanhThu(int nam, int maRap)
        {
            InitializeComponent();
            this.nam = nam;
            this.maRap = maRap;
        }

        private void Frm_ReportViewTongDoanhThu_Load(object sender, EventArgs e)
        {
            try
            {
                // 1️ Load report
                ReportDocument rpt = new ReportDocument();
                string rptPath = Path.Combine(Application.StartupPath, "XuatTongDoanhThuTrongNhieuNam.rpt");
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
                rpt.SetParameterValue("@Nam", nam);
                rpt.SetParameterValue("@MaRap", maRap);

                // 5️ Hiển thị trong CrystalReportViewer
                crptTongDoanhThu.ReportSource = rpt;
                crptTongDoanhThu.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất vé: " + ex.Message,
                    "Lỗi Crystal Report", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
