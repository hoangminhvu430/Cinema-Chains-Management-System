using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DAL_LichChieu_Full
    {
        private readonly Cinema_ChainsDataContext db = dal_KetNoi.GetDataContext();

        public List<DTO_LichChieu_Full> LayLichChieu_TheoTheLoai(int? maTheLoai = null)
        {
            try
            {
                var query = from lc in db.LichChieus
                            join p in db.Phims on lc.MaPhim equals p.MaPhim
                            join pc in db.PhongChieus on lc.MaPhong equals pc.MaPhong
                            join r in db.Raps on pc.MaRap equals r.MaRap
                            where maTheLoai == null || maTheLoai == 0
                                  || db.Phim_TheLoais.Any(ptl =>
                                      ptl.MaPhim == p.MaPhim && ptl.MaTheLoai == maTheLoai)
                            select new DTO_LichChieu_Full
                            {
                                MaLichChieu = lc.MaLichChieu,
                                lichChieuID = lc.LCID,
                                MaPhim = p.MaPhim,
                                TenPhim = p.TenPhim,
                                NgayChieu = lc.NgayChieu,
                                GioBatDau = lc.GioBatDau,
                                GioKetThuc = lc.GioKetThuc,
                                TrangThai = lc.TrangThai,
                                GiaVe = lc.GiaVe,
                                MaPhong = pc.MaPhong,
                                TenPhong = pc.TenPhong,
                                MaRap = r.MaRap,
                                TenRap = r.TenRap
                            };

                return query
                    .OrderByDescending(x => x.NgayChieu)
                    .ThenBy(x => x.GioBatDau)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy lịch chiếu theo thể loại: " + ex.Message);
            }
        }
    }
}
