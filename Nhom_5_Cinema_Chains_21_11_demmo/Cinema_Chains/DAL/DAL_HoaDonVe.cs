using DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DAL_HoaDonVe
    {
        private readonly Cinema_ChainsDataContext db = dal_KetNoi.GetDataContext();

        public List<sp_LayChiTietVeTheoMaHDVeResult> LayChiTietVeTheoMaHDVe(int maHDVe)
        {
            return db.sp_LayChiTietVeTheoMaHDVe(maHDVe).ToList();
        }


        // ===========================================================
        // Hủy vé
        // ===========================================================
        public bool XoaHoaDonVe(int maHDVe)
        {
            try
            {
                // Xóa các ghế trong vé trước
                var chiTietList = db.ChiTietHoaDonVes.Where(ct => ct.MaHDVe == maHDVe).ToList();

                if (chiTietList.Any())
                {
                    db.ChiTietHoaDonVes.DeleteAllOnSubmit(chiTietList);
                }

                var hd = db.HoaDonVes.FirstOrDefault(x => x.MaHDVe == maHDVe);
                if (hd != null)
                {
                    db.HoaDonVes.DeleteOnSubmit(hd);
                }
                else
                {
                    return false;
                }
                db.SubmitChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi xóa hóa đơn vé: " + ex.Message);
                return false;
            }
        }


        // ===========================================================
        // Thêm vé 
        // ===========================================================
        public int ThemHoaDonVe(DTO_HoaDonVe hd)
        {
            try
            {
                var newHD = new HoaDonVe
                {
                    HDVID = hd.HDVID,
                    MaLichChieu = hd.MaLichChieu,
                    MaKH = hd.MaKH,
                    MaNV = hd.MaNV,
                    NgayLap = hd.NgayLap,
                    PhuongThucThanhToan = hd.PhuongThucThanhToan,
                    MaCombo = hd.MaCombo
                };

                db.HoaDonVes.InsertOnSubmit(newHD);
                db.SubmitChanges();
                return newHD.MaHDVe;
            }
            catch (Exception)
            {
                return 0;
            }
        }

        // ===========================================================
        // Tạo mã tự động
        // ===========================================================
        public string SinhMaHoaDonTuDong()
        {
            var hoaDonCuoi = db.HoaDonVes
                .OrderByDescending(h => h.MaHDVe)
                .Select(h => h.HDVID)
                .FirstOrDefault();

            if (!string.IsNullOrEmpty(hoaDonCuoi))
            {
                int soCu = int.Parse(hoaDonCuoi.Substring(3));
                string maMoi = "HDV" + (soCu + 1).ToString("D3");
                return maMoi;
            }

            return "HDV001";
        }

        // ===========================================================
        // Lấy danh sách vé theo nhân viên và mã lịch chiếu
        // ===========================================================
        public List<DTO_HoaDonVe> LayDanhSachHoaDonTheoNhanVienVaLichChieu(int maNV, int maLichChieu)
        {
            var list = (from hd in db.HoaDonVes
                        join kh in db.KhachHangs on hd.MaKH equals kh.MaKH
                        join nv in db.NhanViens on hd.MaNV equals nv.MaNV
                        join lc in db.LichChieus on hd.MaLichChieu equals lc.MaLichChieu
                        join ph in db.Phims on lc.MaPhim equals ph.MaPhim
                        join cb in db.Combos on hd.MaCombo equals cb.MaCombo into comboJoin
                        from c in comboJoin.DefaultIfEmpty()
                        where hd.MaNV == maNV && hd.MaLichChieu == maLichChieu
                        select new DTO_HoaDonVe
                        {
                            MaHDVe = hd.MaHDVe,
                            HDVID = hd.HDVID,
                            MaLichChieu = hd.MaLichChieu ?? 0,
                            TenPhim = ph.TenPhim,
                            MaKH = hd.MaKH ?? 0,
                            TenKH = kh.HoTen,
                            MaNV = hd.MaNV ?? 0,
                            TenNV = nv.HoTen,
                            NgayLap = (DateTime)hd.NgayLap,
                            PhuongThucThanhToan = hd.PhuongThucThanhToan,
                            MaCombo = hd.MaCombo,
                            TenCombo = c != null ? c.TenCombo : null
                        }).ToList();

            return list;
        }


        public List<sp_HienThiTatCaHoaDonVeResult> LayTatCaHoaDonVe()
        {
            return db.sp_HienThiTatCaHoaDonVe().ToList();
        }

        public List<sp_TimKiemHoaDonVeResult> TimKienHoaDonDatVe(string tenKH, string tenNV, string tenPhim,
    DateTime? ngayBatDau, DateTime? ngayKetThuc)
        {
            return db.sp_TimKiemHoaDonVe(tenKH, tenNV, tenPhim, ngayBatDau, ngayKetThuc).ToList();
        }
    }
}
