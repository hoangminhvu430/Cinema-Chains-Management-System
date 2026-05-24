using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms.DataVisualization.Charting;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BUL;
using DTO;

namespace Cinema_Chains
{
    public partial class Frm_ChartThongKe : Form
    {
        private readonly int maRapNV;
        private readonly BUL_DoanhThu tkBUL = new BUL_DoanhThu();
        public Frm_ChartThongKe(int maRapNV)
        {
            InitializeComponent();
            this.maRapNV = maRapNV;
            this.numNam.Minimum = 2000;
            this.numNam.Maximum = 2100;
            this.numNam.Value = DateTime.Now.Year;
            this.Controls.Add(this.numNam);
        }

        private void Frm_ChartThongKe_Load(object sender, EventArgs e)
        {

            cboLoaiThongKe.Items.Clear();
            cboLoaiThongKe.Items.Add("Thống kê theo phim");
            cboLoaiThongKe.Items.Add("Thống kê theo mặt hàng");
            cboLoaiThongKe.SelectedIndex = 0;
            // Khởi tạo Chart
            chart1.Series.Clear();
            chart1.ChartAreas[0].AxisX.Title = "Phim";
            chart1.ChartAreas[0].AxisY.Title = "Doanh thu (VNĐ)";
            chart1.ChartAreas[0].AxisX.Interval = 1;

            // Thiết lập nút click
            btnThongKe.Click += btnThongKe_Click;
            btnThongKe_Click(null, null);
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            try
            {
                int nam = (int)numNam.Value;
                string loai = cboLoaiThongKe.SelectedItem.ToString();

                chart1.Series.Clear();

                if (loai == "Thống kê theo phim")
                {
                    var data = tkBUL.LayDoanhThuPhimTheoNam(nam, maRapNV);

                    Series series = new Series("Doanh thu phim")
                    {
                        ChartType = SeriesChartType.Column,
                        IsValueShownAsLabel = true
                    };

                    foreach (var item in data)
                    {
                        series.Points.AddXY(item.Thang, item.DoanhThu);
                    }

                    chart1.Series.Add(series);
                    chart1.ChartAreas[0].AxisX.Title = "Phim";
                    chart1.ChartAreas[0].AxisY.Title = "Doanh thu (VNĐ)";
                }
                else if (loai == "Thống kê theo mặt hàng")
                {
                    // ============================
                    // THỐNG KÊ THEO MẶT HÀNG (COMBO + MÓN LẺ)
                    // ============================
                    var data = tkBUL.ThongKeDoanhThuTheoNam(nam, maRapNV);

                    Series series = new Series("Doanh thu mặt hàng")
                    {
                        ChartType = SeriesChartType.Column,
                        IsValueShownAsLabel = true
                    };

                    foreach (var item in data)
                    {
                        series.Points.AddXY("Tháng " + item.Thang, item.DoanhThu);
                    }

                    chart1.Series.Add(series);
                    chart1.ChartAreas[0].AxisX.Title = "Tháng";
                    chart1.ChartAreas[0].AxisY.Title = "Doanh thu (VNĐ)";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thống kê: " + ex.Message);
            }
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            Frm_ReportViewTongDoanhThu frm = new Frm_ReportViewTongDoanhThu(int.Parse(numNam.Value.ToString()), maRapNV);
            frm.ShowDialog();
        }
    }
}
