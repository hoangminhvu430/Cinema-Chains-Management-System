using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUL
{
    public class BUL_ChiTietHoaDonDoAn
    {
        private readonly DAL_ChiTietHoaDonDoAn dal = new DAL_ChiTietHoaDonDoAn();

        // ============================================
        // LẤY CHI TIẾT HÓA ĐƠN ĐỒ ĂN THEO MÃ HÓA ĐƠN
        // ============================================
        public List<DTO_ChiTietHoaDonDoAn> GetChiTietHoaDonDoAn(int maHDDoAn)
        {
            if (maHDDoAn <= 0)
                throw new ArgumentException("Mã hóa đơn không hợp lệ!");

            return dal.GetChiTietHoaDonDoAn(maHDDoAn);
        }

        // ============================================
        // TÍNH TỔNG TIỀN ĐỒ ĂN CỦA 1 HÓA ĐƠN
        // ============================================
        public decimal TinhTongTienDoAn(int maHDDoAn)
        {
            var list = dal.GetChiTietHoaDonDoAn(maHDDoAn);

            decimal tong = 0;

            foreach (var item in list)
            {
                tong += item.Gia * item.SoLuong;
            }

            return tong;
        }

        public void ThemCTDoAn(int maHD, int maHang, int soLuong)
        {
            dal.ThemCTDoAn(maHD, maHang, soLuong);
        }

        public List<DTO_ChiTietHoaDonDoAn> LayCTTheoMaHD(int maHD)
        {
            return dal.LayCTTheoMaHD(maHD);
        }


    }
}
