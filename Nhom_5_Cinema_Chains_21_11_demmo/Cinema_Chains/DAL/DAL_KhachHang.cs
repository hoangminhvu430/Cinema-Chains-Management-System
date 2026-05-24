using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DAL_KhachHang
    {
        private readonly Cinema_ChainsDataContext db = dal_KetNoi.GetDataContext();

        // Lấy danh sách khách hàng (chỉ lấy khách hàng chưa bị xóa)
        public List<DTO_KhachHang> LayDanhSachKhachHang()
        {
            // "0" = hoạt động, "1" = đã xóa
            var query = from kh in db.KhachHangs
                        where kh.TRANGTHAI == "0"
                        select new DTO_KhachHang
                        {
                            MaKH = kh.MaKH,
                            KHID = kh.KHID,
                            HoTen = kh.HoTen,
                            GioiTinh = kh.GioiTinh,
                            DienThoai = kh.DienThoai,
                            Email = kh.Email,
                            TrangThai = kh.TRANGTHAI,
                            DiemTichLuy = kh.DiemTichLuy ?? 0
                        };
            return query.OrderBy(k => k.KHID).ToList();
        }


        // Lấy danh sách khách hàng (lấy hết)
        public List<DTO_KhachHang> LayToanBoDanhSachKhachHang()
        {
            var query = from kh in db.KhachHangs
                        select new DTO_KhachHang
                        {
                            MaKH = kh.MaKH,
                            KHID = kh.KHID,
                            HoTen = kh.HoTen,
                            GioiTinh = kh.GioiTinh,
                            DienThoai = kh.DienThoai,
                            Email = kh.Email,
                            TrangThai = kh.TRANGTHAI,
                            DiemTichLuy = kh.DiemTichLuy ?? 0
                        };
            return query.ToList();
        }

        //lấy kh theo mã
        public DTO_KhachHang LayKhachHangTheoMa(int maKH)
        {
            var kh = db.KhachHangs.FirstOrDefault(k => k.MaKH == maKH);
            if (kh == null)
                return null;

            return new DTO_KhachHang
            {
                MaKH = kh.MaKH,
                KHID = kh.KHID,
                HoTen = kh.HoTen,
                GioiTinh = kh.GioiTinh,
                DienThoai = kh.DienThoai,
                Email = kh.Email,
                TrangThai = kh.TRANGTHAI ?? "0",
                DiemTichLuy = kh.DiemTichLuy ?? 0
            };
        }

        // Thêm khách hàng mới
        public bool ThemKhachHang(DTO_KhachHang khach)
        {
            try
            {
                var kh = new KhachHang
                {
                    KHID = khach.KHID,
                    HoTen = khach.HoTen,
                    GioiTinh = khach.GioiTinh,
                    DienThoai = khach.DienThoai,
                    Email = khach.Email,
                    TRANGTHAI = khach.TrangThai ?? "0", // mặc định là bình thường
                    DiemTichLuy = khach.DiemTichLuy
                };

                db.KhachHangs.InsertOnSubmit(kh);
                db.SubmitChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Cập nhật thông tin khách hàng
        public bool SuaKhachHang(DTO_KhachHang khach)
        {
            try
            {
                var kh = db.KhachHangs.FirstOrDefault(x => x.MaKH == khach.MaKH && x.TRANGTHAI == "0");
                if (kh == null) return false;

                kh.KHID = khach.KHID;
                kh.HoTen = khach.HoTen;
                kh.GioiTinh = khach.GioiTinh;
                kh.DienThoai = khach.DienThoai;
                kh.Email = khach.Email;
                kh.TRANGTHAI = khach.TrangThai;
                kh.DiemTichLuy = khach.DiemTichLuy;

                db.SubmitChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Xóa mềm khách hàng (chuyển trạng thái thành '1')
        public bool XoaKhachHang(int maKH)
        {
            try
            {
                var kh = db.KhachHangs.FirstOrDefault(x => x.MaKH == maKH && x.TRANGTHAI == "0");
                if (kh == null) return false;

                kh.TRANGTHAI = "1"; // đánh dấu là đã xóa
                db.SubmitChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public string TaoMaKHIDTuDong()
        {
            // Lấy tất cả mã KH của khách hàng đang hoạt động (TRANGTHAI = "0")
            var danhSachMa = db.KhachHangs
                               .Where(kh => kh.TRANGTHAI == "0")
                               .Select(kh => kh.KHID)
                               .ToList();

            if (danhSachMa == null || danhSachMa.Count == 0)
                return "KH001";

            // Lấy phần số trong mã (VD: KH004 -> 4)
            var danhSachSo = danhSachMa
                .Select(ma =>
                {
                    string so = new string(ma.Where(char.IsDigit).ToArray());
                    return int.TryParse(so, out int num) ? num : 0;
                })
                .Where(num => num > 0)
                .OrderBy(num => num)
                .ToList();

            // Tìm số nhỏ nhất bị thiếu
            int nextNum = 1;
            for (int i = 0; i < danhSachSo.Count; i++)
            {
                if (danhSachSo[i] != i + 1)
                {
                    nextNum = i + 1;
                    return "KH" + nextNum.ToString("D3");
                }
            }

            // Nếu không có mã nào bị thiếu → tạo mã tiếp theo
            nextNum = danhSachSo.Last() + 1;
            return "KH" + nextNum.ToString("D3");
        }


        public bool KiemTraTonTaiSDT(string sdt)
        {
            return db.KhachHangs.Any(k => k.DienThoai == sdt);
        }

        public bool KiemTraTonTaiEmail(string email)
        {
            return db.KhachHangs.Any(k => k.Email == email);
        }

    }
}
