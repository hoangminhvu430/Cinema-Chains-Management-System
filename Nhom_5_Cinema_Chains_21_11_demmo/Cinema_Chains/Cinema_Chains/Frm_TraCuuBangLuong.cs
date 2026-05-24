using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using BUS_NhanVien = BUL.BUS_NhanVien;
using DTO;

namespace Cinema_Chains
{
    public partial class Frm_TraCuuBangLuong : Form
    {
        private readonly BUS_NhanVien busNV = new BUS_NhanVien();

        public Frm_TraCuuBangLuong()
        {
            InitializeComponent();
           
            btnTimKiem.Click += btnTimKiem_Click;
            cboNhanVien.SelectedIndexChanged += cboNhanVien_SelectedIndexChanged;
        }

        private void Frm_TraCuuBangLuong_Load(object sender, EventArgs e)
        {
            LoadNhanVien();

            
            dtpThang.Value = DateTime.Today;

            UpdateMaNV();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {

        }

        private void LoadNhanVien()
        {
            try
            {
                var list = busNV.GetDanhSachNhanVien();
                cboNhanVien.DataSource = list;
                cboNhanVien.DisplayMember = "HoTen";
                cboNhanVien.ValueMember = "MaNV";
                cboNhanVien.SelectedIndex = -1;
            }
            catch
            {
              
            }
        }

        private void UpdateMaNV()
        {
            try
            {
                if (cboNhanVien.SelectedItem is DTO_NhanVien nv)
                    lbMaNV.Text = nv.NVID;
                else
                    lbMaNV.Text = string.Empty;
            }
            catch
            {
                lbMaNV.Text = string.Empty;
            }
        }

        private void cboNhanVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateMaNV();
        }

        private void ApplyConnection(ReportDocument rpt)
        {
           
            ConnectionInfo connInfo = new ConnectionInfo
            {
                ServerName = "DESKTOP-LPTI80N\\MINHVU",
                DatabaseName = "Cinema_Chains",
                UserID = "",
                Password = ""
            };

          
            Tables tables = rpt.Database.Tables;
            foreach (Table table in tables)
            {
                TableLogOnInfo logonInfo = table.LogOnInfo;
                logonInfo.ConnectionInfo = connInfo;
                table.ApplyLogOnInfo(logonInfo);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboNhanVien.SelectedItem is DTO_NhanVien nv)
                {
                    int maNV = nv.MaNV;
                    int thang = dtpThang.Value.Month;
                    int nam = dtpThang.Value.Year;

                    XuatBangLuong rpt = new XuatBangLuong();

                  
                    ApplyConnection(rpt);

                    
                    ParameterDiscreteValue pMaNV = new ParameterDiscreteValue();
                    pMaNV.Value = maNV;
                    rpt.DataDefinition.ParameterFields["@MaNV"]
                        .ApplyCurrentValues(new ParameterValues { pMaNV });

                  
                    ParameterDiscreteValue pThang = new ParameterDiscreteValue();
                    pThang.Value = thang;
                    rpt.DataDefinition.ParameterFields["@Thang"]
                        .ApplyCurrentValues(new ParameterValues { pThang });

                    ParameterDiscreteValue pNam = new ParameterDiscreteValue();
                    pNam.Value = nam;
                    rpt.DataDefinition.ParameterFields["@Nam"]
                        .ApplyCurrentValues(new ParameterValues { pNam });

                    crpBangLuong.ReportSource = rpt;
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn nhân viên.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
   
    }
}

