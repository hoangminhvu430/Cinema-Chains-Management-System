using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BUL;
using DTO;

namespace Cinema_Chains
{
    public partial class Frm_TraCuuChiTietHDDoAn : Form
    {
        BUL_KhachHang bulKH = new BUL_KhachHang();
        BUL_HoaDonDoAn bulHdDoAn = new BUL_HoaDonDoAn();
        BUL_ChiTietHoaDonDoAn bulChiTietHdDoAn = new BUL_ChiTietHoaDonDoAn();
        BUL_ChiTietHoaDonCombo bulChiTietHdCombo = new BUL_ChiTietHoaDonCombo();
        int maHD = 0;
        public Frm_TraCuuChiTietHDDoAn(int maHD)
        {
            InitializeComponent();
            this.maHD = maHD;
        }

        private void Frm_TraCuuChiTietHDDoAn_Load(object sender, EventArgs e)
        {
            HienThiChiTietHoaDon(maHD);
        }

        private void HienThiChiTietHoaDon(int maHD)
        {
            // Lấy hóa đơn
            var hd = bulHdDoAn.layHDTheoMaHD(maHD).FirstOrDefault();

            if (hd != null)
            {
                lbMaHDDoAn.Text = hd.HDDAID;
                lbTenKH.Text = hd.TenKhachHang ?? "Không có";
                lbTenNV.Text = hd.TenNhanVien ?? "Không có";
                lbNgayLap.Text = hd.NgayLap.ToString();
            }
            else
            {
                MessageBox.Show("Không tìm thấy hóa đơn!", "Thông báo");
            }


            // ============================
            // 1) Lấy danh sách món lẻ
            // ============================
            var ctMonLe = bulChiTietHdDoAn.LayCTTheoMaHD(maHD);
            List<string> DSMonAnLe = new List<string>();
            decimal tongTienMonLe = 0;

            if (ctMonLe != null)
            {
                foreach (var ct in ctMonLe)
                {
                    DSMonAnLe.Add($"{ct.TenHang} x {ct.SoLuong}");
                    tongTienMonLe += ct.SoLuong * ct.Gia;
                }

                lbDSMonAnLe.Text = string.Join("\n", DSMonAnLe);
            }
            else
            {
                lbDSMonAnLe.Text = "Không có";

            }


            // ============================
            // 2) Lấy danh sách combo
            // ============================
            var ctCombo = bulChiTietHdCombo.LayCTComboTheoMaHD(maHD);
            List<string> DSMonAnCombo = new List<string>();
            decimal tongTienCombo = 0;

            if (ctCombo != null)
            {
                foreach (var ct in ctCombo)
                {
                    DSMonAnCombo.Add($"{ct.TenCombo} x {ct.SoLuong}");
                    tongTienCombo += ct.SoLuong * ct.GiaCombo;
                }

                lbDSMonAnCombo.Text = string.Join("\n", DSMonAnCombo);
            }
            else
            {
                lbDSMonAnCombo.Text = "Không có";

            }


            // ============================
            // 3) Tổng tiền = món lẻ + combo
            // ============================
            decimal tongTien = tongTienMonLe + tongTienCombo;
            lbTongTien.Text = tongTien.ToString("#,##0") + " đ";
        }
    }
}
