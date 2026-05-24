using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUL
{
    public class BUL_ChiTietPhieuNhap
    {
        private readonly DAL_ChiTietPhieuNhap dal = new DAL_ChiTietPhieuNhap();

        // ===========================
        // Tạo mã tự động
        // ===========================
        public string TaoMaChiTietPhieuNhapTuDong()
        {
            return dal.TaoMaChiTietPhieuNhapTuDong();
        }

        // ===========================
        // Lấy danh sách chi tiết phiếu nhập
        // ===========================
        public List<sp_LayDanhSachChiTietPhieuNhapResult> LayDanhSachChiTietPhieuNhapTheoMa(int maPhieuNhap)
        {
            return dal.LayDanhSachChiTietPhieuNhapTheoMa(maPhieuNhap);
        }


        // ===========================
        // thêm chi tiết phiếu nhập
        // ===========================

        public bool ThemChiTietPhieuNhap(DTO_ChiTietNhapHang chiTietPN)
        {
            return dal.ThemChiTietPhieuNhap(chiTietPN);
        }

        // ===========================
        // Sửa chi tiết phiếu nhập
        // ===========================
        public bool SuaChiTietPhieuNhap(DTO_ChiTietNhapHang ct)
        {
            return dal.SuaChiTietPhieuNhap(ct);
        }

        // ===========================
        // Xóa chi tiết phiếu nhập
        // ===========================
        public bool XoaChiTietPhieuNhap(int maChiTietNhap)
        {

            return dal.XoaChiTietPhieuNhap(maChiTietNhap);
        }


    }
}
