using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUL
{
    public class BUL_ChiTietHoaDonCombo
    {
        private readonly DAL_ChiTietHoaDonCombo dal = new DAL_ChiTietHoaDonCombo();

        // ============================================
        // LẤY CHI TIẾT HÓA ĐƠN COMBO THEO MÃ HÓA ĐƠN
        // ============================================
        public List<DTO_ChiTietHoaDonCombo> GetChiTietHoaDonCombo(int maHDDoAn)
        {
            if (maHDDoAn <= 0)
                throw new ArgumentException("Mã hóa đơn không hợp lệ!");

            return dal.GetChiTietHoaDonCombo(maHDDoAn);
        }

        // ============================================
        // TÍNH TỔNG TIỀN COMBO CỦA MỘT HÓA ĐƠN
        // ============================================
        public decimal TinhTongTienCombo(int maHDDoAn)
        {
            var list = dal.GetChiTietHoaDonCombo(maHDDoAn);

            if (list == null || list.Count == 0)
                return 0;

            return list.Sum(item => item.GiaCombo * item.SoLuong);
        }

        public void ThemCTCombo(int maHD, int maCombo, int soLuong)
        {
            dal.ThemCTCombo(maHD, maCombo, soLuong);
        }

        public List<DTO_ChiTietHoaDonCombo> LayCTComboTheoMaHD(int maHD)
        {
            return dal.LayCTComboTheoMaHD(maHD);
        }

    }
}
