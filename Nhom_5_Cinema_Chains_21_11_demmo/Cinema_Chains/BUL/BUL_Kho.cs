using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUL
{
    public class BUL_Kho
    {
        private readonly DAL_Kho dalKho = new DAL_Kho();

        // ===========================================
        // Lấy danh sách kho
        // ===========================================
        public List<DTO_QuanLyKho> LayDanhSachKhoTheoRap(int maRap)
        {
            return dalKho.LayDanhSachKhoTheoRap(maRap);
        }

        // ===========================================
        // Xóa kho theo mã
        // ===========================================
        public bool XoaKho(int maKho)
        {
            return dalKho.XoaKho(maKho);
        }

        // ===========================================
        // Tìm kiếm kho theo tên hàng, số lượng, giá bán
        // ===========================================
        public List<DTO_QuanLyKho> TimKiemKho(int maRap, string tenHang = null)
        {
            return dalKho.TimKiemKho(maRap, tenHang);
        }

        public int TruKhoKhiBan(int maRap, int maHang, int soLuongBan)
        {
            return dalKho.TruKhoKhiBan(maRap, maHang, soLuongBan);
        }
        public int KiemTraTonKho(int maRap, int maHang, int soLuong)
        {
            return dalKho.KiemTraTonKho(maRap, maHang, soLuong);
        }

    }
}
