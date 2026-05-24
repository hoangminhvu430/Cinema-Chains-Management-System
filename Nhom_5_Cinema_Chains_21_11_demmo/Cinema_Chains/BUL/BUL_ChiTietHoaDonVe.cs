using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace BUL
{
    public class BUL_ChiTietHoaDonVe
    {
        DAL_ChiTietHoaDonVe dalCTVe = new DAL_ChiTietHoaDonVe();


        // ===========================================================
        // Lấy danh sách ghế đã đặt theo lịch chiếu
        // ===========================================================
        public List<string> LayDanhSachGheDaDatTheoLichChieu(int maLichChieu)
        {
            return dalCTVe.LayDanhSachGheDaDatTheoLichChieu(maLichChieu);
        }

        // ===========================================================
        // Sinh mã tự động
        // ===========================================================
        public string SinhMaChiTietTuDong()
        {
            return dalCTVe.SinhMaChiTietTuDong();
        }

        // ===========================================================
        // Thêm chi tiết hóa đơn vé
        // ===========================================================
        public bool ThemChiTietHoaDonVe(DTO.DTO_ChiTietHoaDonVe ct)
        {
            return dalCTVe.ThemChiTietHoaDonVe(ct);
        }

    }
}
