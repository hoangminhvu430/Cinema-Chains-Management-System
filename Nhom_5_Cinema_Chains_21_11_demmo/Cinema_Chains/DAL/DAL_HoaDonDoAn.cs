using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DAL_HoaDonDoAn
    {
        private readonly Cinema_ChainsDataContext db = dal_KetNoi.GetDataContext();
        // ===========================
        // THÊM HÓA ĐƠN
        // ===========================
        public int ThemHoaDon(HoaDonDoAn hd)
        {
            db.HoaDonDoAns.InsertOnSubmit(hd);
            db.SubmitChanges();
            return hd.MaHDDoAn;   // trả về ID
        }

        // ===========================
        // XÓA HÓA ĐƠN
        // ===========================
        public bool Delete(int maHD)
        {
            // 1. Lấy hóa đơn
            var hd = db.HoaDonDoAns.SingleOrDefault(x => x.MaHDDoAn == maHD);
            if (hd == null) return false;

            // 2. Lấy chi tiết món lẻ
            var ctMonLe = db.ChiTietHoaDonDoAns
                             .Where(ct => ct.MaHDDoAn == maHD)
                             .ToList();

            // 3. Lấy chi tiết combo
            var ctCombo = db.ChiTietHoaDonCombos
                             .Where(ct => ct.MaHDDoAn == maHD)
                             .ToList();

            // 4. Xóa chi tiết món lẻ
            if (ctMonLe.Count > 0)
                db.ChiTietHoaDonDoAns.DeleteAllOnSubmit(ctMonLe);

            // 5. Xóa chi tiết combo
            if (ctCombo.Count > 0)
                db.ChiTietHoaDonCombos.DeleteAllOnSubmit(ctCombo);

            // 6. Xóa hóa đơn cha
            db.HoaDonDoAns.DeleteOnSubmit(hd);

            // 7. Lưu tất cả thay đổi
            db.SubmitChanges();

            return true;
        }


        // ===========================
        // LẤY TẤT CẢ HÓA ĐƠN
        // ===========================
        public List<sp_LayHoaDonDoAnResult> GetAll()
        {
            // Gọi store trực tiếp, trả về toàn bộ
            return db.sp_LayHoaDonDoAn(0).ToList();
        }

        // ===========================
        // LẤY HÓA ĐƠN THEO MÃ NHÂN VIÊN
        // ===========================
        public List<sp_LayHoaDonDoAnResult> GetByMaNV(int maNV)
        {
            // Gọi store 1 lần và lọc trong LINQ
            // Nếu store đã hỗ trợ tham số, có thể truyền maNV trực tiếp
            return db.sp_LayHoaDonDoAn(maNV)
                     .Where(x => x.MaNV == maNV)
                     .ToList();
        }

        // ===========================
        // LẤY HÓA ĐƠN THEO MÃ KHÁCH HÀNG
        // ===========================
        public List<sp_LayHoaDonDoAnResult> GetByMaKH(int maKH)
        {
            return db.sp_LayHoaDonDoAn(0)
                     .Where(x => x.MaKH == maKH)
                     .ToList();
        }

        public string TaoHDDAID()
        {
            // Lấy mã HDDAID lớn nhất hiện có
            var lastHD = db.HoaDonDoAns
                .OrderByDescending(h => h.HDDAID)
                .FirstOrDefault();

            if (lastHD == null || string.IsNullOrEmpty(lastHD.HDDAID))
                return "HD001";

            string lastId = lastHD.HDDAID; // ví dụ "HD012"
            int number = 0;

            // Lấy số phía sau "HD"
            if (int.TryParse(lastId.Substring(2), out number))
            {
                number++; // tăng 1
            }
            else
            {
                number = 1;
            }

            // Trả về dạng "HD" + 3 chữ số
            return "HD" + number.ToString("D3");
        }


        //tra cứu hóa đơn đồ ăn
        public List<sp_TimKiemHoaDonDoAnResult> TimKiemHoaDonDoAn(
        string tenNV,
        string tenKH,
        DateTime? tuNgay,
        DateTime? denNgay)
        {
            var result = db.sp_TimKiemHoaDonDoAn(tenNV, tenKH, tuNgay, denNgay);
            return result.ToList();
        }


        //lấy tất cả hóa đơn đồ ăn
        public List<sp_LayTatCaHoaDonDoAnResult> getAll()
        {
            return db.sp_LayTatCaHoaDonDoAn().ToList();
        }
        public List<sp_LayThongTinHoaDonDoAnTheoMaHDResult> layHDTheoMaHD(int MaHD)
        {
            return db.sp_LayThongTinHoaDonDoAnTheoMaHD(MaHD).ToList();
        }
        public List<sp_GetDanhSachMatHangTrongHoaDonResult> layMHTheoHD(int maHD)
        {
            return db.sp_GetDanhSachMatHangTrongHoaDon(maHD).ToList();
        }

    }
}

