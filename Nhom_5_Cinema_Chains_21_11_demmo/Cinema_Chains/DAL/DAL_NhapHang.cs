using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DAL_NhapHang
    {
        private readonly Cinema_ChainsDataContext db = dal_KetNoi.GetDataContext();

        // ==============================
        // Lấy danh sách phiếu nhập
        // ==============================

        public List<object> LayDanhSachPhieuNhap(int maNV)
        {
            var ds = from pn in db.PhieuNhaps
                     where pn.MaNV == maNV
                     join nv in db.NhanViens on pn.MaNV equals nv.MaNV
                     join ncc in db.NhaCungCaps on pn.MaNCC equals ncc.MaNCC
                     select new
                     {
                         pn.MaPhieuNhap,
                         pn.PNID,
                         pn.NgayNhap,
                         pn.MaNCC,
                         TenNCC = ncc.TenNCC,
                         pn.MaNV,
                         nv.NVID,
                         TenNhanVien = nv.HoTen,
                         pn.TrangThai
                     };

            return ds.ToList<object>();
        }



        // ==============================
        // Thêm phiếu nhập mới
        // ==============================
        public bool ThemPhieuNhap(DTO_NhapHang phieuNhap)
        {
            try
            {
                var pn = new PhieuNhap
                {
                    PNID = phieuNhap.PNID,
                    NgayNhap = phieuNhap.NgayNhap,
                    MaNCC = phieuNhap.MaNCC,
                    MaNV = phieuNhap.MaNV,
                    TrangThai = "0"
                };

                db.PhieuNhaps.InsertOnSubmit(pn);
                db.SubmitChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi thêm phiếu nhập: " + ex.Message);
                return false;
            }
        }

        // ==============================
        // Sửa phiếu nhập
        // ==============================
        public bool SuaPhieuNhap(DTO_NhapHang phieuNhap)
        {
            try
            {
                var pn = db.PhieuNhaps.SingleOrDefault(x => x.MaPhieuNhap == phieuNhap.MaPhieuNhap);
                if (pn == null) return false;

                pn.PNID = phieuNhap.PNID;
                pn.NgayNhap = phieuNhap.NgayNhap;
                pn.MaNCC = phieuNhap.MaNCC;
                pn.MaNV = phieuNhap.MaNV;

                db.SubmitChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi sửa phiếu nhập: " + ex.Message);
                return false;
            }
        }

        // ==============================
        // Xóa phiếu nhập
        // ==============================
        public bool XoaPhieuNhap(int maPhieuNhap)
        {

                var pn = db.PhieuNhaps.SingleOrDefault(x => x.MaPhieuNhap == maPhieuNhap);
                if (pn == null) return false;
                db.PhieuNhaps.DeleteOnSubmit(pn);
                db.SubmitChanges();
               return true;
            

        }

        // ==============================
        // Lấy PNID cuối cùng (PNxxx)
        // ==============================
        public string LayPNIDCuoi()
        {
            var pn = db.PhieuNhaps
                       .OrderByDescending(p => p.MaPhieuNhap)
                       .FirstOrDefault();
            return pn?.PNID;
        }

        // ==============================
        // Tạo mã phiếu nhập mới
        // ==============================
        public string TaoMaPhieuNhapMoi()
        {
            string maCuoi = LayPNIDCuoi();
            if (string.IsNullOrEmpty(maCuoi))
                return "PN001";

            // Lấy phần số, +1 và định dạng lại
            int so = int.Parse(maCuoi.Substring(2));
            return "PN" + (so + 1).ToString("D3");
        }
        // ==============================
        // Thêm danh sách chi tiết phiếu nhập vào kho
        // ==============================
        public bool NhapKhoTuPhieu(int maPhieuNhap)
        {

            // Lấy danh sách chi tiết phiếu nhập
            var chiTietList = db.ChiTietPhieuNhaps.Where(ct => ct.MaPhieuNhap == maPhieuNhap).ToList();
            if (chiTietList.Count == 0) return false;

            // Lấy thông tin phiếu nhập
            var phieuNhap = db.PhieuNhaps.SingleOrDefault(p => p.MaPhieuNhap == maPhieuNhap);
            if (phieuNhap == null) return false;

            // Với mỗi mặt hàng trong phiếu nhập
            foreach (var ct in chiTietList)
            {
                // Tìm xem hàng đó đã có trong kho của rạp chưa
                var kho = db.Khos.SingleOrDefault(k => k.MaHang == ct.MaHang && k.MaRap == phieuNhap.NhanVien.MaRap);

                if (kho != null)
                {
                    // Nếu có rồi thì cộng thêm số lượng
                    kho.SoLuongTon += ct.SoLuongNhap;
                }
                else
                {
                    // Nếu chưa có thì thêm mới
                    var khoMoi = new Kho
                    {
                        KID = "K" + Guid.NewGuid().ToString().Substring(0, 6).ToUpper(),
                        MaHang = ct.MaHang,
                        MaRap = phieuNhap.NhanVien.MaRap ?? 0,
                        SoLuongTon = ct.SoLuongNhap
                    };
                    db.Khos.InsertOnSubmit(khoMoi);
                }
            }

            
            phieuNhap.TrangThai = "1";

            // Lưu thay đổi
            db.SubmitChanges();
            return true;

        }

        // ==============================
        // Tính tổng tiền phiếu nhập bằng store
        // ==============================
        public decimal TinhTongTienPhieuNhap(int maPhieuNhap)
        {
                // Gọi store từ DataContext (đã được ánh xạ tự động khi bạn Refresh DBML)
                var result = db.sp_TinhTongTienPhieuNhap(maPhieuNhap).FirstOrDefault();

            if (result == null)
                return 0;

            return result.TongTienNhap ?? 0; 
        }

        public List<sp_ReportPhieuNhap_ByIDResult> ReportPhieuNhap(int maPhieuNhap)
        {
            return db.sp_ReportPhieuNhap_ByID(maPhieuNhap).ToList();
        }

    }
}
