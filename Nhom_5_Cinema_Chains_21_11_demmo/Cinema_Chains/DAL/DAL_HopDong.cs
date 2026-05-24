using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DAL_HopDong
    {
        private readonly Cinema_ChainsDataContext db = dal_KetNoi.GetDataContext();
        public List<DTO_HopDong> GetDSHopDongs()
        {
            var list = (from hd in db.HopDongs
                        join nv in db.NhanViens on hd.MaNV equals nv.MaNV
                        select new DTO_HopDong
                        {
                            MaHDLD = hd.MaHDLD,
                            HDID = hd.HDID,
                            MaNV = hd.MaNV,
                            NVID = nv.NVID,
                            TenNV = nv.HoTen,
                            LoaiHopDong = hd.LoaiHopDong,
                            NgayKy = hd.NgayKy,
                            NgayHetHan = hd.NgayHetHan,
                            LuongCB = hd.LuongCoBan,
                            PhuCap = hd.PhuCap,
                            GhiChu = hd.GhiChu
                        }).ToList();
            return list;
        }

        public List<DTO_NhanVien> LayDSNhanVien()
        {
            return (from nv in db.NhanViens
                    select new DTO_NhanVien
                    {
                        MaNV = nv.MaNV,
                        HoTen = nv.HoTen
                    }).ToList();
        }

        public string TaoMaHDIDTuDong()
        {
            var last = db.HopDongs
                         .OrderByDescending(hd => hd.HDID)
                         .Select(hd => hd.HDID)
                         .FirstOrDefault();

            if (string.IsNullOrEmpty(last))
                return "HD01";

            // Lấy phần số trong mã (ví dụ NV09 -> 9)
            string numberPart = new string(last.Where(char.IsDigit).ToArray());
            int nextNum = 1;
            if (int.TryParse(numberPart, out int currentNum))
            {
                nextNum = currentNum + 1;
            }

            // Tạo mã mới với 2 chữ số (D2)
            return "HD" + nextNum.ToString("D2");
        }

        public bool Insert(DTO_HopDong hd)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(hd.HDID))
                {
                    hd.HDID = TaoMaHDIDTuDong();
                }
                var entity = new HopDong
                {
                    HDID = hd.HDID,
                    MaNV = hd.MaNV,
                    LoaiHopDong = hd.LoaiHopDong,
                    NgayKy = hd.NgayKy,
                    NgayHetHan = hd.NgayHetHan,
                    LuongCoBan = hd.LuongCB,
                    PhuCap = hd.PhuCap,
                    GhiChu = hd.GhiChu
                };

                db.HopDongs.InsertOnSubmit(entity);
                db.SubmitChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi thêm hợp đồng: " + ex.Message);
                return false;
            }
        }

        public bool Update(DTO_HopDong hd)
        {
            try
            {
                var entity = db.HopDongs.FirstOrDefault(x => x.MaHDLD == hd.MaHDLD);
                if (entity == null) return false;

                entity.HDID = hd.HDID;
                entity.MaNV = hd.MaNV;
                entity.LoaiHopDong = hd.LoaiHopDong;
                entity.NgayKy = hd.NgayKy;
                entity.NgayHetHan = hd.NgayHetHan;
                entity.LuongCoBan = hd.LuongCB;
                entity.PhuCap = hd.PhuCap;
                entity.GhiChu = hd.GhiChu;

                db.SubmitChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi cập nhật hợp đồng: " + ex.Message);
                return false;
            }
        }

        public bool Delete(int maHD)
        {
            try
            {
                var entity = db.HopDongs.FirstOrDefault(x => x.MaHDLD == maHD);
                if (entity == null) return false;

                db.HopDongs.DeleteOnSubmit(entity);
                db.SubmitChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi xóa hợp đồng: " + ex.Message);
                return false;
            }
        }
    }
}
