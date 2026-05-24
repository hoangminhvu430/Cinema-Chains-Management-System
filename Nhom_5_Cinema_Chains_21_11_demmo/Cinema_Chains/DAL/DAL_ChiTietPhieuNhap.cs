using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    public class DAL_ChiTietPhieuNhap
    {
        private readonly Cinema_ChainsDataContext db = dal_KetNoi.GetDataContext();

        // ===========================
        // tạo mã tự động
        // ===========================
        public string TaoMaChiTietPhieuNhapTuDong()
        {
            // Lấy mã CTPNID lớn nhất hiện có
            var maLonNhat = db.ChiTietPhieuNhaps
                .OrderByDescending(ct => ct.CTPNID)
                .Select(ct => ct.CTPNID)
                .FirstOrDefault();

            if (string.IsNullOrEmpty(maLonNhat))
            {
                // Nếu bảng rỗng, trả về mã đầu tiên
                return "CTPN001";
            }

            // Lấy phần số trong mã, ví dụ "CTPN005" -> 5
            int so = int.Parse(maLonNhat.Substring(4));

            // Tăng lên 1
            so++;

            // Ghép lại với tiền tố "CTPN" và định dạng 3 chữ số
            return "CTPN" + so.ToString("D3");
        }

        // ===========================
        // Lấy chi tiết phiếu nhập theo mã phiếu nhập
        // ===========================
        //public List<DTO_ChiTietNhapHang> LayDanhSachChiTietPhieuNhapTheoMa(int maPhieuNhap)
        //{
        //    var ds = from ct in db.ChiTietPhieuNhaps
        //             join mh in db.MatHangs on ct.MaHang equals mh.MaHang
        //             where ct.MaPhieuNhap == maPhieuNhap
        //             select new DTO_ChiTietNhapHang
        //             {
        //                 MaChiTietNhap = ct.MaChiTietNhap,
        //                 CTPNID = ct.CTPNID,
        //                 MaPhieuNhap = ct.MaPhieuNhap,
        //                 MaHang = ct.MaHang,
        //                 MHID = mh.MHID,
        //                 SoLuongNhap = ct.SoLuongNhap
        //             };
        //    return ds.ToList();
        //}




        public List<sp_LayDanhSachChiTietPhieuNhapResult> LayDanhSachChiTietPhieuNhapTheoMa(int maPhieuNhap)
        {
            try
            {
                return db.sp_LayDanhSachChiTietPhieuNhap(maPhieuNhap).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách chi tiết phiếu nhập: " + ex.Message);
            }
        }

        // ===========================
        // Thêm chi tiết phiếu nhập
        // ===========================
        public bool ThemChiTietPhieuNhap(DTO_ChiTietNhapHang ct)
        {

                ChiTietPhieuNhap newCT = new ChiTietPhieuNhap
                {
                    CTPNID = ct.CTPNID,
                    MaPhieuNhap = ct.MaPhieuNhap,
                    MaHang = ct.MaHang,
                    SoLuongNhap = ct.SoLuongNhap,
                };

                db.ChiTietPhieuNhaps.InsertOnSubmit(newCT);
                db.SubmitChanges();
                return true;
            
        }

        // ===========================
        // Sửa chi tiết phiếu nhập
        // ===========================
        public bool SuaChiTietPhieuNhap(DTO_ChiTietNhapHang ct)
        {

                var existingCT = db.ChiTietPhieuNhaps
                                   .FirstOrDefault(x => x.MaChiTietNhap == ct.MaChiTietNhap);

                if (existingCT == null)
                    return false;

                existingCT.CTPNID = ct.CTPNID;
                existingCT.MaPhieuNhap = ct.MaPhieuNhap;
                existingCT.MaHang = ct.MaHang;
                existingCT.SoLuongNhap = ct.SoLuongNhap;

                db.SubmitChanges();
                return true;
            

        }

        // ===========================
        // Xóa chi tiết phiếu nhập
        // ===========================
        public bool XoaChiTietPhieuNhap(int maChiTietNhap)
        {
                var ct = db.ChiTietPhieuNhaps
                           .FirstOrDefault(x => x.MaChiTietNhap == maChiTietNhap);

                if (ct == null)
                    return false;

                db.ChiTietPhieuNhaps.DeleteOnSubmit(ct);
                db.SubmitChanges();
                return true;

        }
    }
}
