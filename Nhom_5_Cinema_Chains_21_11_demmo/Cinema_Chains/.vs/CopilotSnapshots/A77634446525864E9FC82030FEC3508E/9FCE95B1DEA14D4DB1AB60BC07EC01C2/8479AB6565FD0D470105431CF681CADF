using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DAL_ChamCong
    {
        private readonly Cinema_ChainsDataContext db = dal_KetNoi.GetDataContext();

        // Tạo mã CCID tự động (CC01, CC02...)
        private string TaoMaCCIDTuDong()
        {
            var last = db.ChamCongs
                         .OrderByDescending(c => c.CCID)
                         .Select(c => c.CCID)
                         .FirstOrDefault();

            if (string.IsNullOrEmpty(last)) return "CC01";

            string numberPart = new string(last.Where(char.IsDigit).ToArray());
            if (!int.TryParse(numberPart, out int current)) return "CC01";
            return "CC" + (current + 1).ToString("D2");
        }

        // Tạo danh sách chấm công cho tất cả nhân viên nếu chưa có
        public bool TaoDanhSachChamCongTheoNgay(DateTime ngay)
        {
            try
            {
                DateTime dateOnly = ngay.Date;
                var nhanViens = db.NhanViens.ToList();

                foreach (var nv in nhanViens)
                {
                    bool exists = db.ChamCongs.Any(c => c.MaNV == nv.MaNV && c.Ngay == dateOnly);
                    if (!exists)
                    {
                        ChamCong cc = new ChamCong();
                        cc.CCID = TaoMaCCIDTuDong();
                        cc.MaNV = nv.MaNV;
                        cc.Ngay = dateOnly;
                        cc.TrangThai = "Có mặt"; // mặc định: Có mặt
                        cc.CaLam = "Fulltime"; // mặc định fulltime
                        cc.TongGioTangCa = 0;
                        cc.TongPhutTre = 0;

                        db.ChamCongs.InsertOnSubmit(cc);
                    }
                }

                db.SubmitChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi TaoDanhSachChamCongTheoNgay: " + ex.Message);
                return false;
            }
        }

        // Lấy danh sách chấm công theo ngày
        public List<DTO_ChamCong> LayDanhSachChamCongTheoNgay(DateTime ngay)
        {
            try
            {
                DateTime dateOnly = ngay.Date;
                TaoDanhSachChamCongTheoNgay(dateOnly);

                var qs = (from c in db.ChamCongs
                          join nv in db.NhanViens on c.MaNV equals nv.MaNV
                          where c.Ngay == dateOnly
                          orderby nv.HoTen
                          select new DTO_ChamCong
                          {
                              MaCC = c.MaCC,
                              CCID = c.CCID,
                              MaNV = c.MaNV,
                              Ngay = c.Ngay,
                              TrangThai = c.TrangThai,
                              CaLam = c.CaLam,
                              TongGioTangCa = (float? )c.TongGioTangCa ?? 0f,
                              TongPhutTre = c.TongPhutTre ?? 0,
                              TenNV = nv.HoTen,
                              NVID = nv.NVID
                          }).ToList();

                return qs;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi LayDanhSachChamCongTheoNgay: " + ex.Message);
                return new List<DTO_ChamCong>();
            }
        }

        // Cập nhật chấm công
        public bool CapNhatChamCong(DTO_ChamCong dto)
        {
            try
            {
                var entity = db.ChamCongs.FirstOrDefault(x => x.MaCC == dto.MaCC);
                if (entity == null) return false;

                entity.TrangThai = dto.TrangThai;
                entity.CaLam = dto.CaLam;
                entity.TongGioTangCa = dto.TongGioTangCa;
                entity.TongPhutTre = dto.TongPhutTre;

                db.SubmitChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi CapNhatChamCong: " + ex.Message);
                return false;
            }
        }

        // Xóa chấm công theo MaCC
        public bool XoaChamCong(int maCC)
        {
            try
            {
                var entity = db.ChamCongs.FirstOrDefault(x => x.MaCC == maCC);
                if (entity == null) return false;
                db.ChamCongs.DeleteOnSubmit(entity);
                db.SubmitChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi XoaChamCong: " + ex.Message);
                return false;
            }
        }
    }
}
