using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DAL_MatHang
    {

        private readonly Cinema_ChainsDataContext db = dal_KetNoi.GetDataContext();

        // ===========================================================
        // Sửa mặt hàng
        // ===========================================================
        public bool SuaMatHang(DTO_MatHang matHang)
        {
            try
            {
                var mh = db.MatHangs.FirstOrDefault(m => m.MaHang == matHang.MaHang);
                if (mh == null) return false;

                mh.MHID = matHang.MHID;
                mh.TenHang = matHang.TenHang;
                mh.LoaiHang = matHang.LoaiHang;
                mh.DonVi = matHang.DonVi;
                mh.GiaNhap = matHang.GiaNhap;
                mh.GiaBan = matHang.GiaBan;
                mh.GhiChu = matHang.GhiChu;
                mh.HinhAnh = matHang.HinhAnh;
                mh.TrangThai = matHang.TrangThai;

                db.SubmitChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // ===========================================================
        // Xóa mặt hàng mới
        // ===========================================================
        public bool XoaMatHang(int maHang)
        {
            // Kiểm tra mặt hàng có đang được dùng ở các bảng khác không
            bool daSuDung =
                db.ChiTietCombos.Any(x => x.MaHang == maHang) ||
                db.ChiTietHoaDonDoAns.Any(x => x.MaHang == maHang) ||
                db.ChiTietPhieuNhaps.Any(x => x.MaHang == maHang);

            bool coPhieuNhapDangHoatDong = (
                from ctpn in db.ChiTietPhieuNhaps
                join pn in db.PhieuNhaps on ctpn.MaPhieuNhap equals pn.MaPhieuNhap
                where ctpn.MaHang == maHang && pn.TrangThai == "0"
                select ctpn
            ).Any();

            // Kiểm tra mặt hàng trong kho
            var tonKho = db.Khos.FirstOrDefault(x => x.MaHang == maHang);

            if (tonKho == null) // kiểm tra nếu hàng không tồn kho ... 
            {
                //và không dùng ở đâu hết thì Xóa dữ liệu
                if (!daSuDung)
                {
                    var matHang = db.MatHangs.FirstOrDefault(x => x.MaHang == maHang);
                    if (matHang != null)
                    {
                        db.MatHangs.DeleteOnSubmit(matHang);
                        db.SubmitChanges();
                        return true;
                    }
                }
                else if (daSuDung && !coPhieuNhapDangHoatDong) // mặt hàng đã từng sử dụng thì ẩn
                {
                    var matHang = db.MatHangs.FirstOrDefault(x => x.MaHang == maHang);
                    if (matHang != null)
                    {
                        matHang.TrangThai = 0;
                        db.SubmitChanges();
                        return true;
                    }
                }
            }
            return false;
        }


        // ===========================================================
        // Thêm mặt hàng mới
        // ===========================================================
        public bool ThemMatHang(DTO_MatHang mh)
        {
            try
            {
                MatHang m = new MatHang
                {
                    MHID = mh.MHID,
                    TenHang = mh.TenHang,
                    LoaiHang = mh.LoaiHang,
                    DonVi = mh.DonVi,
                    GiaNhap = mh.GiaNhap,
                    GiaBan = mh.GiaBan,
                    GhiChu = mh.GhiChu,
                    HinhAnh = mh.HinhAnh,
                    TrangThai = 1
                };
                db.MatHangs.InsertOnSubmit(m);
                db.SubmitChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi thêm mặt hàng: " + ex.Message);
                return false;
            }
        }


        // ===========================================================
        // Lấy tất cả mặt hàng
        // ===========================================================
        public List<MatHang> LayDanhSachMatHang()
        {
            return db.MatHangs.OrderBy(k => k.MHID).ToList();
        }

        // ===========================================================
        // Lấy mặt hàng đang sử dụng
        // ===========================================================
        public List<MatHang> LayDanhSachMatHangHoatDong()
        {
            return db.MatHangs
                     .Where(x => x.TrangThai == 1)
                     .OrderBy(x => x.MHID)
                     .ToList();
        }


        // ===========================================================
        // Tạo mã mặt hàng tự động (ưu tiên chèn vào mã bị thiếu)
        // Chỉ xét những mặt hàng có TrangThai == 0
        // ===========================================================
        public string TaoMaMatHangTuDong()
        {
            // Lấy danh sách mã các mặt hàng có trạng thái = 1
            var danhSachMa = db.MatHangs
                               .Where(m => m.TrangThai == 1)
                               .Select(m => m.MHID)
                               .ToList();

            // Nếu chưa có mặt hàng nào => bắt đầu từ MH001
            if (danhSachMa == null || danhSachMa.Count == 0)
                return "MH001";

            // Lấy phần số trong mã (VD: MH005 -> 5)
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
                // nếu phát hiện "lỗ hổng"
                if (danhSachSo[i] != i + 1)
                {
                    nextNum = i + 1;
                    return "MH" + nextNum.ToString("D3");
                }
            }

            // Nếu không có lỗ hổng, gán mã tiếp theo
            nextNum = danhSachSo.Last() + 1;
            return "MH" + nextNum.ToString("D3");
        }

        public decimal LayGiaNhapTheoMaHang(int maHang)
        {
            var hang = db.MatHangs.FirstOrDefault(m => m.MaHang == maHang);
            return hang != null ? hang.GiaNhap : 0;
        }
        public MatHang LayHangTheoMa(int maHang)
        {
            return db.MatHangs.FirstOrDefault(h => h.MaHang == maHang);
        }


    }
}
