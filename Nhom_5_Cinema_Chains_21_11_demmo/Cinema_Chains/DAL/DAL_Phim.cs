using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DAL_Phim
    {
        private readonly Cinema_ChainsDataContext db = dal_KetNoi.GetDataContext();
        public List<DTO_Phim> LayDanhSachPhim()
        {
            var ds = from p in db.Phims
                     select new DTO_Phim
                     {
                         MaPhim = p.MaPhim,
                         PMID = p.PMID,
                         TenPhim = p.TenPhim,
                         ThoiLuong = p.ThoiLuong,
                         TrangThai = p.TrangThai,
                         HinhAnh = p.HinhAnh,
                         DaoDien = p.DaoDien,
                         DienVien = p.DienVien
                     };
            return ds.ToList();
        }

        // ========================
        // Lấy danh sách thể loại của 1 phim
        // ========================
        public List<int> LayMaTheLoaiTheoPhim(int maPhim)
        {
            return db.Phim_TheLoais
                     .Where(pt => pt.MaPhim == maPhim)
                     .Select(pt => pt.MaTheLoai)
                     .ToList();
        }

        // ========================
        // Lấy danh sách thể loại
        // ========================
        public List<TheLoai> LayDanhSachTheLoai()
        {
            return db.TheLoais.ToList();
        }

        // ========================
        // Thêm phim mới + thể loại
        // ========================
        public bool ThemPhim(DTO_Phim p, List<int> theLoaiList)
        {
            try
            {
                var phim = new Phim
                {
                    PMID = p.PMID,
                    TenPhim = p.TenPhim,
                    ThoiLuong = p.ThoiLuong,
                    TrangThai = p.TrangThai,
                    HinhAnh = p.HinhAnh,
                    DaoDien = p.DaoDien,
                    DienVien = p.DienVien
                };

                db.Phims.InsertOnSubmit(phim);
                db.SubmitChanges();

                // Thêm thể loại liên kết
                foreach (int maTL in theLoaiList)
                {
                    var pt = new Phim_TheLoai
                    {
                        MaPhim = phim.MaPhim,
                        MaTheLoai = maTL
                    };
                    db.Phim_TheLoais.InsertOnSubmit(pt);
                }

                db.SubmitChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi thêm phim: " + ex.Message);
                return false;
            }
        }

        // ========================
        // Sửa thông tin phim
        // ========================
        public bool SuaPhim(DTO_Phim p, List<int> theLoaiList)
        {
            try
            {
                var phim = db.Phims.SingleOrDefault(x => x.MaPhim == p.MaPhim);
                if (phim == null) return false;

                phim.PMID = p.PMID;
                phim.TenPhim = p.TenPhim;
                phim.ThoiLuong = p.ThoiLuong;
                phim.TrangThai = p.TrangThai;
                phim.HinhAnh = p.HinhAnh;
                phim.DaoDien = p.DaoDien;
                phim.DienVien = p.DienVien;

                // Cập nhật thể loại
                var oldList = db.Phim_TheLoais.Where(x => x.MaPhim == p.MaPhim);
                db.Phim_TheLoais.DeleteAllOnSubmit(oldList);
                db.SubmitChanges();

                foreach (int maTL in theLoaiList)
                {
                    var pt = new Phim_TheLoai
                    {
                        MaPhim = p.MaPhim,
                        MaTheLoai = maTL
                    };
                    db.Phim_TheLoais.InsertOnSubmit(pt);
                }

                db.SubmitChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi sửa phim: " + ex.Message);
                return false;
            }
        }

        // ========================
        // Xóa phim
        // ========================
        public bool XoaPhim(int maPhim)
        {
            try
            {
                var p = db.Phims.FirstOrDefault(x => x.MaPhim == maPhim);
                if (p == null) return false;

                // Xóa thể loại liên kết trước
                var theLoaiLienKet = db.Phim_TheLoais.Where(x => x.MaPhim == maPhim);
                db.Phim_TheLoais.DeleteAllOnSubmit(theLoaiLienKet);
                db.SubmitChanges();

                db.Phims.DeleteOnSubmit(p);
                db.SubmitChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi xóa phim: " + ex.Message);
                return false;
            }
        }

        // ========================
        // Kiểm tra tên phim trùng
        // ========================
        public bool KiemTraTenPhimTrung(string tenPhim, int maPhim = 0)
        {
            tenPhim = tenPhim.Trim().ToLower();

            return db.Phims.Any(p =>
                p.TenPhim.Trim().ToLower() == tenPhim &&
                (maPhim == 0 || p.MaPhim != maPhim));
        }

        // ========================
        // Lấy PMID cuối cùng
        // ========================
        public string LayPMIDCuoi()
        {
            var phim = db.Phims.OrderByDescending(p => p.MaPhim).FirstOrDefault();
            return phim?.PMID;
        }

        // ========================
        // Tìm kiếm phim
        // ========================
        public List<DTO_Phim> TimKiemPhim(string tuKhoa)
        {
            var ds = from p in db.Phims
                     where p.TenPhim.Contains(tuKhoa)
                        || p.TrangThai.Contains(tuKhoa)
                        || p.DaoDien.Contains(tuKhoa)
                        || p.DienVien.Contains(tuKhoa)
                     select new DTO_Phim
                     {
                         MaPhim = p.MaPhim,
                         PMID = p.PMID,
                         TenPhim = p.TenPhim,
                         ThoiLuong = p.ThoiLuong,
                         TrangThai = p.TrangThai,
                         HinhAnh = p.HinhAnh,
                         DaoDien = p.DaoDien,
                         DienVien = p.DienVien
                     };
            return ds.ToList();
        }


        // ===============================
        //  Lấy toàn bộ lịch chiếu theo phim
        // ===============================
        public List<sp_LayLichChieuTheoPhimResult> LayLichChieuTheoPhim(int maPhim)
        {
            return db.sp_LayLichChieuTheoPhim(maPhim).ToList();
        }

        // ===============================
        //  Lấy lịch chiếu theo phim và ngày
        // ===============================
        public List<sp_LayLichChieuTheoPhim_TheoNgayResult> LayLichChieuTheoPhimTheoNgay(int maPhim, DateTime ngay)
        {
            return db.sp_LayLichChieuTheoPhim_TheoNgay(maPhim, ngay).ToList();
        }
    }
}
