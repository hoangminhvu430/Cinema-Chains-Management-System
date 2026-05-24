using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DAL
{
    public class DAL_BangLuong
    {
        private Cinema_ChainsDataContext db;

        public DAL_BangLuong()
        {
            db = dal_KetNoi.GetDataContext();   
        }

        public string TaoMaBLIDTuDong()
        {
            using (var db = dal_KetNoi.GetDataContext())
            {
                // Lấy BLID cuối cùng theo thứ tự giảm
                var last = db.BangLuongs
                             .OrderByDescending(x => x.BLID)
                             .Select(x => x.BLID)
                             .FirstOrDefault();

                if (string.IsNullOrEmpty(last))
                {
                    return "BL0001";
                }

                // Lấy số cuối
                int number = int.Parse(last.Substring(2));
                number++;

                return "BL" + number.ToString("0000");
            }
        }

        // Tính lương cho 1 nhân viên theo tháng
        public DTO_BangLuong TinhBangLuongChoNhanVien(int maNV, int thang, int nam)
        {
            // Lấy hợp đồng gần nhất để lấy lương cơ bản
            var hopDong = db.HopDongs.Where(h => h.MaNV == maNV)
                                     .OrderByDescending(h => h.MaHDLD)
                                     .FirstOrDefault();
            decimal luongCoBan = 0m;
            if (hopDong != null)
                luongCoBan = hopDong.LuongCoBan;

            // Lấy các chấm công trong tháng
            var chams = db.ChamCongs.Where(c => c.MaNV == maNV && c.Ngay.Month == thang && c.Ngay.Year == nam).ToList();

            int soNgayCong = 0;
            decimal tongGioLamTheoCa = 0m; // giờ do ca làm
            decimal tongGioTangCa = 0m; // giờ tăng ca
            int tongPhutTre = 0;

            foreach (var c in chams)
            {
                string trangThai = c.TrangThai ?? "";
                string ca = c.CaLam ?? "";

                // Xác định có đi làm hay không
                bool coMat = trangThai.ToLower().Contains("có mặt") || trangThai.ToLower().Contains("co mat") || trangThai.ToLower().Contains("present");
                if (coMat)
                {
                    soNgayCong++;
                    // ca sáng/chiều/tối 4 giờ, fulltime 8 giờ
                    if (ca.ToLower().Contains("full"))
                        tongGioLamTheoCa += 8.0m;
                    else
                        tongGioLamTheoCa += 4.0m;
                }

                // tăng ca (hỗ trợ nhiều kiểu DB bằng Convert)
                try
                {
                    if (c.TongGioTangCa != null)
                        tongGioTangCa += Convert.ToDecimal(c.TongGioTangCa);
                }
                catch
                {
                    // ignore
                }

                // tổng phút trễ
                try
                {
                    if (c.TongPhutTre != null)
                        tongPhutTre += Convert.ToInt32(c.TongPhutTre);
                }
                catch
                {
                }
            }

            decimal tongSoGioLam = tongGioLamTheoCa + tongGioTangCa;

            // Giả sử 1 tháng chuẩn = 26 ngày * 8 giờ = 208 giờ
            decimal gioChuanTrongThang = 26.0m * 8.0m;
            decimal hourlyRate = gioChuanTrongThang > 0 ? luongCoBan / gioChuanTrongThang : 0m;

            // Tính lương: giờ làm * hourlyRate
            decimal luong = hourlyRate * tongSoGioLam;

            // Trừ trễ: quy về giờ, trừ theo hourlyRate
            decimal truTruocTre = (decimal)tongPhutTre / 60.0m * hourlyRate;
            luong -= truTruocTre;

            var dto = new DTO_BangLuong
            {
                MaNV = maNV,
                Thang = thang,
                Nam = nam,
                SoNgayCong = soNgayCong,
                TongSoGioLam = (float)tongSoGioLam,
                TongGioTangCa = (float)tongGioTangCa,
                TongPhutTre = tongPhutTre,
                LuongTong = (float)luong
            };

            // Lấy thông tin tên và NVID
            var nv = db.NhanViens.FirstOrDefault(n => n.MaNV == maNV);
            if (nv != null)
            {
                dto.TenNV = nv.HoTen;
                dto.NVID = nv.NVID;
            }

            return dto;
        }

        // Lưu hoặc cập nhật bảng lương cho 1 nhân viên theo tháng
        public bool LuuBangLuong(DTO_BangLuong dto)
        {
            try
            {
                var exist = db.BangLuongs.FirstOrDefault(b => b.MaNV == dto.MaNV && b.Thang == dto.Thang && b.Nam == dto.Nam);
                if (exist != null)
                {
                    // Cập nhật các trường nếu có (DB uses numeric types)
                    exist.TongGioTangCa = dto.TongGioTangCa;
                    exist.TongPhutTre = dto.TongPhutTre;
                    exist.SoNgayCong = dto.SoNgayCong;
                    exist.TongSoGioLam = dto.TongSoGioLam;
                    exist.LuongTong = dto.LuongTong;
                }
                else
                {
                    BangLuong b = new BangLuong();
                    b.BLID = TaoMaBLIDTuDong();
                    b.MaNV = dto.MaNV;
                    b.Thang = dto.Thang;
                    b.Nam = dto.Nam;
                    b.TongGioTangCa = dto.TongGioTangCa;
                    b.TongPhutTre = dto.TongPhutTre;
                    b.SoNgayCong = dto.SoNgayCong;
                    b.TongSoGioLam = dto.TongSoGioLam;
                    b.LuongTong = dto.LuongTong;

                    db.BangLuongs.InsertOnSubmit(b);
                }

                db.SubmitChanges();
                return true;

                
            }
            catch (Exception ex)
            {
                
                Console.WriteLine("Lỗi LuuBangLuong: " + ex.Message);
                return false;
            }
        }

        // Tính và lưu lương cho tất cả nhân viên theo tháng
        public bool TinhVaLuuBangLuongTheoThang(int thang, int nam)
        {
            try
            {
                var nhanViens = db.NhanViens.ToList();
                foreach (var nv in nhanViens)
                {
                    var dto = TinhBangLuongChoNhanVien(nv.MaNV, thang, nam);
                    LuuBangLuong(dto);
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi TinhVaLuuBangLuongTheoThang: " + ex.Message);
                return false;
            }
        }

        // Tính và lưu lương cho 1 nhân viên (hỗ trợ khi cập nhật chấm công)
        public bool TinhVaLuuBangLuongChoNhanVien(int maNV, int thang, int nam)
        {
            try
            {
                var dto = TinhBangLuongChoNhanVien(maNV, thang, nam);
                return LuuBangLuong(dto);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi TinhVaLuuBangLuongChoNhanVien: " + ex.Message);
                return false;
            }
        }

        // Lấy danh sách bảng lương theo tháng
        public List<DTO_BangLuong> LayBangLuongTheoThang(int thang, int nam)
        {
            try
            {
                var bangLuongs = db.BangLuongs.Where(b => b.Thang == thang && b.Nam == nam).ToList();
                var nhanViens = db.NhanViens.ToList();

                var qs = (from b in bangLuongs
                          join nv in nhanViens on b.MaNV equals nv.MaNV into gj
                          from nv in gj.DefaultIfEmpty()
                          orderby (nv != null ? nv.HoTen : "")
                          select new DTO_BangLuong
                          {
                              MaLuong = b.MaLuong,
                              MaNV = b.MaNV,
                              Thang = b.Thang,
                              Nam = b.Nam,
                              SoNgayCong = b.SoNgayCong,
                              TongSoGioLam = (float)Convert.ToDouble(b.TongSoGioLam),
                              TongGioTangCa = (float)Convert.ToDouble(b.TongGioTangCa),
                              TongPhutTre = b.TongPhutTre,
                              LuongTong = (float)Convert.ToDouble(b.LuongTong),
                              TenNV = nv != null ? nv.HoTen : string.Empty,
                              BLID = b.BLID,
                              NVID = nv != null ? nv.NVID : string.Empty
                          }).ToList();

                return qs;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi LayBangLuongTheoThang: " + ex.Message);
                return new List<DTO_BangLuong>();
            }
        }

       
    }
}
