using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DAL_NhaPhanPhoi
    {
        private readonly Cinema_ChainsDataContext db = dal_KetNoi.GetDataContext();

        // Lấy danh sách toàn bộ nhà phân phối
        public List<DTO_NhaPhanPhoi> LayDanhSachNhaPhanPhoi()
        {
            var ds = from n in db.NhaPhanPhois
                     select new DTO_NhaPhanPhoi
                     {
                         MaNPP = n.MaNPP,
                         PPId = n.PPID,
                         TenNPP = n.TenNPP,
                         DiaChi = n.DiaChi,
                         SoDienThoai = n.DienThoai
                     };
            return ds.ToList();
        }

        // Lấy thông tin chi tiết theo mã
        public DTO_NhaPhanPhoi LayNhaPhanPhoiTheoMa(int maNPP)
        {
            var npp = db.NhaPhanPhois.FirstOrDefault(n => n.MaNPP == maNPP);
            if (npp == null) return null;

            return new DTO_NhaPhanPhoi
            {
                MaNPP = npp.MaNPP,
                PPId = npp.PPID,
                TenNPP = npp.TenNPP,
                DiaChi = npp.DiaChi,
                SoDienThoai = npp.DienThoai
            };
        }

        // Thêm nhà phân phối mới
        public bool Insert(DTO_NhaPhanPhoi dto)
        {
            try
            {
                NhaPhanPhoi npp = new NhaPhanPhoi
                {
                    PPID = dto.PPId,
                    TenNPP = dto.TenNPP,
                    DiaChi = dto.DiaChi,
                    DienThoai = dto.SoDienThoai
                };
                db.NhaPhanPhois.InsertOnSubmit(npp);
                db.SubmitChanges();
                return true;
            }
            catch { return false; }
        }

        // Sửa nhà phân phối
        public bool Update(DTO_NhaPhanPhoi dto)
        {
            try
            {
                NhaPhanPhoi npp = db.NhaPhanPhois.FirstOrDefault(x => x.MaNPP == dto.MaNPP);
                if (npp == null) return false;
                npp.PPID = dto.PPId;
                npp.TenNPP = dto.TenNPP;
                npp.DiaChi = dto.DiaChi;
                npp.DienThoai = dto.SoDienThoai;
                db.SubmitChanges();
                return true;
            }
            catch { return false; }
        }

        //Xóa nhà phân phối
        public bool Delete(int ma)
        {
            try
            {
                var npp = db.NhaPhanPhois.FirstOrDefault(x => x.MaNPP == ma);
                if (npp == null) return false;
                db.NhaPhanPhois.DeleteOnSubmit(npp);
                db.SubmitChanges();
                return true;
            }
            catch { return false; }
        }


        public bool KiemTraTrungTen(string tenNPP)
        {
            return db.NhaPhanPhois.Any(n => n.TenNPP.ToLower() == tenNPP.ToLower());
        }

        public bool KiemTraTrungTenKhac(string ten, int maNPP)
        {
            return db.NhaPhanPhois.Any(npp => npp.TenNPP == ten && npp.MaNPP != maNPP);
        }

        public string TaoMaPPIDTuDong()
        {
            var last = db.NhaPhanPhois
                         .OrderByDescending(pp => pp.PPID)
                         .Select(pp => pp.PPID)
                         .FirstOrDefault();

            if (string.IsNullOrEmpty(last))
                return "PP01";

            // Lấy phần số trong mã (ví dụ NV09 -> 9)
            string numberPart = new string(last.Where(char.IsDigit).ToArray());
            int nextNum = 1;
            if (int.TryParse(numberPart, out int currentNum))
            {
                nextNum = currentNum + 1;
            }

            // Tạo mã mới với 2 chữ số (D2)
            return "PP" + nextNum.ToString("D2");
        }
    }
}
