using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DAL_ChiTietHoaDonVe
    {
        private readonly Cinema_ChainsDataContext db = dal_KetNoi.GetDataContext();
        // ===========================================================
        // Lấy danh sách ghế đã đặt theo lịch chiếu
        // ===========================================================
        public List<string> LayDanhSachGheDaDatTheoLichChieu(int maLichChieu)
        {
            var ds = (from ct in db.ChiTietHoaDonVes
                      join hd in db.HoaDonVes on ct.MaHDVe equals hd.MaHDVe
                      where hd.MaLichChieu == maLichChieu
                      select ct.Ghe).ToList();

            return ds;
        }


        // ===========================================================
        // Sinh mã tự động
        // ===========================================================
        public string SinhMaChiTietTuDong()
        {
            var ctCuoi = db.ChiTietHoaDonVes
                .OrderByDescending(ct => ct.MaCTVe)
                .Select(ct => ct.CTVID)
                .FirstOrDefault();

            if (!string.IsNullOrEmpty(ctCuoi))
            {
                int soCu = int.Parse(ctCuoi.Substring(3));
                string maMoi = "CTV" + (soCu + 1).ToString("D3");
                return maMoi;
            }

            return "CTV001";
        }

        // ===========================================================
        // Thêm chi tiết hóa đơn vé
        // ===========================================================
        public bool ThemChiTietHoaDonVe(DTO.DTO_ChiTietHoaDonVe ct)
        {
            try
            {
                var newCT = new ChiTietHoaDonVe
                {
                    CTVID = ct.CTVID,
                    MaHDVe = ct.MaHDVe,
                    Ghe = ct.Ghe
                };

                db.ChiTietHoaDonVes.InsertOnSubmit(newCT);
                db.SubmitChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
