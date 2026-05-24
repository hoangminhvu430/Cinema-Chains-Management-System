using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DAL_PhanPhoiPhim
    {
        private readonly Cinema_ChainsDataContext db = dal_KetNoi.GetDataContext();

        // Lấy danh sách tất cả lịch chiếu
        public List<DTO_PhanPhoiPhim> GetAll()
        {
            var query = from pp in db.PhanPhoiPhims
                        select new DTO_PhanPhoiPhim
                        {
                            maPhanPhoi = pp.MaPhanPhoi,
                            maPhim = pp.MaPhim,
                            maRap = pp.MaRap,
                            ngayBatDau = pp.NgayBatDau,
                            ngayKetThuc = pp.NgayKetThuc
                        };

            return query.ToList();
        }

        // Thêm phân phối phim
        public bool Insert(DTO_PhanPhoiPhim dto)
        {
            try
            {
                PhanPhoiPhim pp = new PhanPhoiPhim
                {
                   MaPhim = dto.maPhim,
                   MaRap = dto.maRap,
                   NgayBatDau = dto.ngayBatDau,
                   NgayKetThuc = dto.ngayKetThuc,

                };
                db.PhanPhoiPhims.InsertOnSubmit(pp);
                db.SubmitChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        //Sửa phân phối phim
        public bool Update(DTO_PhanPhoiPhim dto)
        {
            try
            {
                var pp = db.PhanPhoiPhims
                           .FirstOrDefault(x => x.MaPhanPhoi == dto.maPhanPhoi);
                if (pp == null) return false;
                pp.MaPhim = dto.maPhim;
                pp.MaRap = dto.maRap;
                pp.NgayBatDau = dto.ngayBatDau;
                pp.NgayKetThuc = dto.ngayKetThuc;

                db.SubmitChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Xóa phân phối phim (theo MaPhim và MaRap)
        public bool Delete(int maPhim, int maRap)
        {
            try
            {
                var pp = db.PhanPhoiPhims
                           .FirstOrDefault(x => x.MaPhim == maPhim && x.MaRap == maRap);
                if (pp == null) return false;

                db.PhanPhoiPhims.DeleteOnSubmit(pp);
                db.SubmitChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        //kiểm tra hết phân phối phim
        public bool KiemTraPhimDaHetPhanPhoi(int maPhim)
        {
            var phanPhoi = db.PhanPhoiPhims
                             .Where(p => p.MaPhim == maPhim)
                             .OrderByDescending(p => p.NgayKetThuc)
                             .FirstOrDefault();

            // Nếu phim chưa được phân phối, coi như có thể xóa
            if (phanPhoi == null)
                return true;

            // Nếu ngày kết thúc đã qua
            return phanPhoi.NgayKetThuc < DateTime.Now;
        }


        public bool KiemTraTrungNgayPhanPhoi(DTO_PhanPhoiPhim dto)
        {
            try
            {
                var isTrung = db.PhanPhoiPhims.Any(pp =>
                    pp.MaPhim == dto.maPhim &&
                    pp.MaRap == dto.maRap &&
                    (
                        // Nếu ngày kết thúc bị null => coi như vô hạn
                        (dto.ngayBatDau <= (pp.NgayKetThuc ?? DateTime.MaxValue) &&
                         (dto.ngayKetThuc ?? DateTime.MaxValue) >= pp.NgayBatDau)
                    )
                );

                return isTrung;
            }
            catch
            {
                return false;
            }
        }
    }
}
