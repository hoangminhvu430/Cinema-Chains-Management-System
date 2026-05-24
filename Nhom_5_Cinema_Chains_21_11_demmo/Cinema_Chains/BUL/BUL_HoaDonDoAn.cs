using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BUL
{
    public class BUL_HoaDonDoAn
    {
        private readonly DAL_HoaDonDoAn dalHoaDon = new DAL_HoaDonDoAn();
        // ===========================
        // THÊM HÓA ĐƠN
        // ===========================
        public int ThemHoaDon(DTO_HoaDonDoAn hd)
        {
            HoaDonDoAn entity = new HoaDonDoAn()
            {
                HDDAID = hd.HDDAID,
                MaKH = hd.MaKH,
                MaNV = hd.MaNV,
                NgayLap = hd.NgayLap,
                PhuongThucThanhToan = hd.PhuongThucThanhToan
            };

            return dalHoaDon.ThemHoaDon(entity);
        }

        // ===========================
        // XÓA HÓA ĐƠN
        // ===========================
        public bool XoaHoaDon(int maHD)
        {
            return dalHoaDon.Delete(maHD);
        }

        // ===========================
        // LẤY TẤT CẢ HÓA ĐƠN
        // ===========================
        public List<sp_LayHoaDonDoAnResult> LayTatCa()
        {
            return dalHoaDon.GetAll();
        }

        // ===========================
        // LẤY HÓA ĐƠN THEO MÃ NHÂN VIÊN
        // ===========================
        public List<sp_LayHoaDonDoAnResult> LayTheoMaNV(int maNV)
        {
            return dalHoaDon.GetByMaNV(maNV);
        }

        // ===========================
        // LẤY HÓA ĐƠN THEO MÃ KHÁCH HÀNG
        // ===========================
        public List<sp_LayHoaDonDoAnResult> LayTheoMaKH(int maKH)
        {
            return dalHoaDon.GetByMaKH(maKH);
        }


        public string TaoHDDAID()
        {
            return dalHoaDon.TaoHDDAID();
        }

        // tìm kiếm hóa đơn đồ ăn
        public List<sp_TimKiemHoaDonDoAnResult> TimKiemHoaDonDoAn(
        string tenNV,
        string tenKH,
        DateTime? tuNgay,
        DateTime? denNgay)
        {
            return dalHoaDon.TimKiemHoaDonDoAn(tenNV, tenKH, tuNgay, denNgay);
        }

        //lấy tất cả hóa đơn đồ ăn
        public List<sp_LayTatCaHoaDonDoAnResult> getAll()
        {
            return dalHoaDon.getAll();
        }
        public List<sp_LayThongTinHoaDonDoAnTheoMaHDResult> layHDTheoMaHD(int MaHD)
        {
            return dalHoaDon.layHDTheoMaHD(MaHD);
        }
        public List<sp_GetDanhSachMatHangTrongHoaDonResult> layMHTheoHD(int maHD)
        {
            return dalHoaDon.layMHTheoHD(maHD).ToList();
        }
    }
}
