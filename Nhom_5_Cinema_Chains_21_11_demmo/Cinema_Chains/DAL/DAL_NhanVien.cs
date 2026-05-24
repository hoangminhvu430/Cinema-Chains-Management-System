using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DAL
{
    public class DAL_NhanVien
    {

        private readonly Cinema_ChainsDataContext db = dal_KetNoi.GetDataContext();


        public List<DTO_NhanVien> GetDanhSachNhanVien()
        {
            var list = (from nv in db.NhanViens
                        join r in db.Raps on nv.MaRap equals r.MaRap
                        select new DTO_NhanVien
                        {
                            MaNV = nv.MaNV,
                            NVID = nv.NVID,
                            HoTen = nv.HoTen,
                            ChucVu = nv.ChucVu,
                            DienThoai = nv.DienThoai,
                            DiaChi = nv.DiaChi,
                            CCCD = nv.CCCD,
                            Email = nv.Email,
                            MatKhau = nv.MatKhau,
                            TrangThai = nv.TrangThai,
                            MaRap = nv.MaRap,
                            TenRap = r.TenRap
                        }).ToList();

            return list;
        }

        public List<DTO_Rap> LayDanhSachRap()
        {
            return (from r in db.Raps
                    select new DTO_Rap
                    {
                        MaRap = r.MaRap,
                        TenRap = r.TenRap,
                        DiaChi = r.DiaChi
                    }).ToList();
        }
        // Hàm kiểm tra đăng nhập
        public DTO_NhanVien DangNhap(string email, string matKhau)
        {
            var result = (from nv in db.NhanViens
                          join r in db.Raps on nv.MaRap equals r.MaRap
                          where nv.Email == email && nv.MatKhau == matKhau
                          select new DTO_NhanVien
                          {
                              MaNV = nv.MaNV,
                              NVID = nv.NVID,
                              HoTen = nv.HoTen,
                              ChucVu = nv.ChucVu,
                              DienThoai = nv.DienThoai,
                              DiaChi = nv.DiaChi,
                              CCCD = nv.CCCD,
                              Email = nv.Email,
                              MatKhau = nv.MatKhau,
                              TrangThai = nv.TrangThai,
                              MaRap = nv.MaRap,
                              TenRap = r.TenRap
                          }).FirstOrDefault();

            return result;

        }

        //lấy nhân viên theo mã
        public DTO_NhanVien LayNhanVienTheoMa(int maNV)
        {
            var nv = (from n in db.NhanViens
                      join r in db.Raps on n.MaRap equals r.MaRap
                      where n.MaNV == maNV
                      select new DTO_NhanVien
                      {
                          MaNV = n.MaNV,
                          NVID = n.NVID,
                          HoTen = n.HoTen,
                          ChucVu = n.ChucVu,
                          DienThoai = n.DienThoai,
                          DiaChi = n.DiaChi,
                          CCCD = n.CCCD,
                          Email = n.Email,
                          MatKhau = n.MatKhau,
                          TrangThai = n.TrangThai,
                          MaRap = n.MaRap,
                          TenRap = r.TenRap
                      }).FirstOrDefault();

            return nv;
        }

        // Thêm nhân viên
        public bool Insert(DTO_NhanVien nv)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(nv.NVID))
                {
                    nv.NVID = TaoMaNVIDTuDong();
                }
                var entity = new NhanVien
                {
                    NVID = nv.NVID,
                    HoTen = nv.HoTen,
                    ChucVu = nv.ChucVu,
                    DienThoai = nv.DienThoai,
                    DiaChi = nv.DiaChi,
                    CCCD = nv.CCCD,
                    Email = nv.Email,
                    MatKhau = nv.MatKhau,
                    TrangThai = nv.TrangThai,
                    MaRap = nv.MaRap
                };

                db.NhanViens.InsertOnSubmit(entity);
                db.SubmitChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi thêm nhân viên: " + ex.Message);
                return false;
            }
        }

        // Sửa nhân viên
        public bool Update(DTO_NhanVien nv)
        {
            try
            {
                var entity = db.NhanViens.FirstOrDefault(x => x.MaNV == nv.MaNV);
                if (entity == null) return false;

                entity.NVID = nv.NVID;
                entity.HoTen = nv.HoTen;
                entity.ChucVu = nv.ChucVu;
                entity.DienThoai = nv.DienThoai;
                entity.DiaChi = nv.DiaChi;
                entity.CCCD = nv.CCCD;
                entity.Email = nv.Email;
                entity.MatKhau = nv.MatKhau;
                entity.TrangThai = nv.TrangThai;
                entity.MaRap = nv.MaRap;

                db.SubmitChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi cập nhật nhân viên: " + ex.Message);
                return false;
            }
        }

        // Xóa nhân viên
        public bool Delete(int maNV)
        {
            try
            {
                var entity = db.NhanViens.FirstOrDefault(x => x.MaNV == maNV);
                if (entity == null) return false;

                db.NhanViens.DeleteOnSubmit(entity);
                db.SubmitChanges();
                return true;
            }
            catch (SqlException ex)
            {
                // Ném lại lỗi để form bắt được
                throw new Exception("SQL_ERROR: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new Exception("DELETE_ERROR: " + ex.Message, ex);
            }
        }

        // Kiểm tra trùng Email (ví dụ khi thêm nhân viên)
        public bool KiemTraTrungEmail(string email)
        {
            return db.NhanViens.Any(nv => nv.Email == email);
        }

        // Kiểm tra trùng Email trừ nhân viên hiện tại (khi sửa)
        public bool KiemTraTrungEmailKhac(string email, int maNV)
        {
            return db.NhanViens.Any(nv => nv.Email == email && nv.MaNV != maNV);
        }

        // Sinh mã NVID tự động kiểu NV01, NV02,...
        public string TaoMaNVIDTuDong()
        {
            var last = db.NhanViens
                         .OrderByDescending(nv => nv.NVID)
                         .Select(nv => nv.NVID)
                         .FirstOrDefault();

            if (string.IsNullOrEmpty(last))
                return "NV01";

            // Lấy phần số trong mã (ví dụ NV09 -> 9)
            string numberPart = new string(last.Where(char.IsDigit).ToArray());
            int nextNum = 1;
            if (int.TryParse(numberPart, out int currentNum))
            {
                nextNum = currentNum + 1;
            }

            // Tạo mã mới với 2 chữ số (D2)
            return "NV" + nextNum.ToString("D2");
        }

        public List<DTO_NhanVien> GetNhanVienTheoTrangThai(string trangThai)
        {
            var list = (from nv in db.NhanViens
                        join r in db.Raps on nv.MaRap equals r.MaRap
                        where nv.TrangThai == trangThai
                        select new DTO_NhanVien
                        {
                            MaNV = nv.MaNV,
                            NVID = nv.NVID,
                            HoTen = nv.HoTen,
                            ChucVu = nv.ChucVu,
                            DienThoai = nv.DienThoai,
                            DiaChi = nv.DiaChi,
                            CCCD = nv.CCCD,
                            Email = nv.Email,
                            MatKhau = nv.MatKhau,
                            TrangThai = nv.TrangThai,
                            MaRap = nv.MaRap,
                            TenRap = r.TenRap
                        }).ToList();
            return list;
        }
    }
}

