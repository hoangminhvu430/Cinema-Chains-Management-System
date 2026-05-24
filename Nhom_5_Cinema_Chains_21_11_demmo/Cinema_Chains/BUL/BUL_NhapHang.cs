using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUL
{
    public class BUL_NhapHang
    {
        private readonly DAL_NhapHang dalNhapHang = new DAL_NhapHang();

        // ============================
        // Lấy danh sách phiếu nhập
        // ============================
        public List<object> LayDanhSachPhieuNhap(int maNV)
        {
            return dalNhapHang.LayDanhSachPhieuNhap(maNV);
        }

        // ============================
        // Thêm phiếu nhập mới
        // ============================
        public bool ThemPhieuNhap(DTO_NhapHang pn)
        {
            if (pn == null) return false;

            // Nếu chưa có mã PNID thì tự tạo
            if (string.IsNullOrWhiteSpace(pn.PNID))
                pn.PNID = TaoMaPhieuNhapMoi();

            // Nếu chưa có ngày nhập thì gán GETDATE
            if (pn.NgayNhap == default)
                pn.NgayNhap = DateTime.Now;

            return dalNhapHang.ThemPhieuNhap(pn);
        }

        // ============================
        // Sửa phiếu nhập
        // ============================
        public bool SuaPhieuNhap(DTO_NhapHang pn)
        {
            if (pn == null || pn.MaPhieuNhap <= 0)
                return false;

            return dalNhapHang.SuaPhieuNhap(pn);
        }

        // ============================
        // Xóa phiếu nhập
        // ============================
        public bool XoaPhieuNhap(int maPhieuNhap)
        {
            if (maPhieuNhap <= 0)
                return false;

            return dalNhapHang.XoaPhieuNhap(maPhieuNhap);
        }

        // ============================
        // Lấy PNID cuối cùng
        // ============================
        public string LayPNIDCuoi()
        {
            return dalNhapHang.LayPNIDCuoi();
        }

        // ============================
        // Tạo PNID mới (PN001 → PN002)
        // ============================
        public string TaoMaPhieuNhapMoi()
        {
            return dalNhapHang.TaoMaPhieuNhapMoi();
        }

        public bool NhapKhoTuPhieu(int maPhieuNhap)
        {
            return dalNhapHang.NhapKhoTuPhieu(maPhieuNhap);
        }

        public decimal TinhTongTienPhieuNhap(int maPhieuNhap)
        {
            return dalNhapHang.TinhTongTienPhieuNhap(maPhieuNhap);
        }

        public List<sp_ReportPhieuNhap_ByIDResult> ReportPhieuNhap(int maPhieuNhap)
        {
            return dalNhapHang.ReportPhieuNhap(maPhieuNhap);
        }
    }
}
