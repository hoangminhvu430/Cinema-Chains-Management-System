using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BUL
{
    public class BUL_Phim
    {
        private readonly DAL_Phim dalPhim = new DAL_Phim();

        // Lấy danh sách phim
        public List<DTO_Phim> LayDanhSachPhim()
        {
            return dalPhim.LayDanhSachPhim();
        }

        // Lấy danh sách thể loại của 1 phim
        public List<int> LayMaTheLoaiTheoPhim(int maPhim)
        {
            return dalPhim.LayMaTheLoaiTheoPhim(maPhim);
        }

        // Lấy danh sách thể loại
        public List<TheLoai> LayDanhSachTheLoai()
        {
            return dalPhim.LayDanhSachTheLoai();
        }

        // Thêm phim + danh sách thể loại
        public bool ThemPhim(DTO_Phim phim, List<int> dsTheLoai)
        {
            if (phim == null || string.IsNullOrWhiteSpace(phim.TenPhim))
                return false;
            return dalPhim.ThemPhim(phim, dsTheLoai);
        }

        // Sửa phim + danh sách thể loại
        public bool SuaPhim(DTO_Phim phim, List<int> dsTheLoai)
        {
            if (phim == null || phim.MaPhim <= 0)
                return false;
            return dalPhim.SuaPhim(phim, dsTheLoai);
        }

        // Xóa phim
        public bool XoaPhim(int maPhim)
        {
            // Tạo đối tượng BUL_PhanPhoiPhim để kiểm tra trước khi xóa
            BUL_PhanPhoiPhim bulPhanPhoi = new BUL_PhanPhoiPhim();

            // Nếu phim chưa hết thời gian phân phối => không cho xóa
            if (!bulPhanPhoi.KiemTraPhimDaHetPhanPhoi(maPhim))
            {
                return false; // Chưa thể xóa
            }

            // Nếu đã hết hạn -> cho xóa
            return dalPhim.XoaPhim(maPhim);
        }

        // Tìm kiếm phim
        public List<DTO_Phim> TimKiemPhim(string tuKhoa)
        {
            return dalPhim.TimKiemPhim(tuKhoa);
        }

        //hàm tạo mã phim mới
        public string TaoMaPhimMoi()
        {
            string maCuoi = dalPhim.LayPMIDCuoi(); // Ví dụ: PM012
            if (string.IsNullOrEmpty(maCuoi))
                return "PM001";

            // Lấy phần số ra
            int so = int.Parse(maCuoi.Substring(2));
            so++;
            return $"PM{so:D3}"; // Format thành PM001, PM002, ...
        }

        //kiểm tra trùng tên phim
        public bool KiemTraTenPhimTrung(string tenPhim, int maPhim = 0)
        {
            return dalPhim.KiemTraTenPhimTrung(tenPhim, maPhim);
        }


        // ===============================
        //  Lấy toàn bộ lịch chiếu theo phim
        // ===============================
        public List<sp_LayLichChieuTheoPhimResult> LayLichChieuTheoPhim(int maPhim)
        {
            return dalPhim.LayLichChieuTheoPhim(maPhim).ToList();
        }

        // ===============================
        //  Lấy lịch chiếu theo phim và ngày
        // ===============================
        public List<sp_LayLichChieuTheoPhim_TheoNgayResult> LayLichChieuTheoPhimTheoNgay(int maPhim, DateTime ngay)
        {
            return dalPhim.LayLichChieuTheoPhimTheoNgay(maPhim, ngay).ToList();
        }
    }
}

