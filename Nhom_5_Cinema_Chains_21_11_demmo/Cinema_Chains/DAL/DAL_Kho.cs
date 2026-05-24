using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    public class DAL_Kho
    {
        private readonly Cinema_ChainsDataContext db = dal_KetNoi.GetDataContext();

        // ===========================================
        // Lấy danh sách toàn bộ kho
        // ===========================================
        public List<DTO_QuanLyKho> LayDanhSachKhoTheoRap(int maRap)
        {
            var ds = db.sp_LayDanhSachKhoTheoRap(maRap).Select(k => new DTO_QuanLyKho
            {
                MaKho = k.MaKho,
                KID = k.KID,
                MaRap = k.MaRap,
                TenRap = k.TenRap,
                LoaiHang = k.LoaiHang,
                MaHang = k.MaHang,
                TenHang = k.TenHang,
                GiaBan = k.GiaBan,
                SoLuongTon = k.SoLuongTon
            }).ToList();

            return ds;
        }

        // ===========================================
        // Xóa 1 kho theo mã
        // ===========================================
        public bool XoaKho(int maKho)
        {
            try
            {
                db.sp_XoaKho(maKho);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi xóa kho: " + ex.Message);
                return false;
            }
        }

        // ===========================================
        // Tìm kiếm kho theo tên hàng, số lượng, giá bán
        // ===========================================
        public List<DTO_QuanLyKho> TimKiemKho(int maRap, string tenHang = null)
        {
            var ds = db.sp_TimKiemKho(maRap, tenHang)
                       .Select(k => new DTO_QuanLyKho
                       {
                           MaKho = k.MaKho,
                           KID = k.KID,
                           MaRap = k.MaRap,
                           TenRap = k.TenRap,
                           MaHang = k.MaHang,
                           TenHang = k.TenHang,
                           GiaBan = k.GiaBan,
                           SoLuongTon = k.SoLuongTon
                       }).ToList();

            return ds;
        }

        // 1 = OK, 0 = thiếu số lượng
        public int TruKhoKhiBan(int maRap, int maHang, int soLuongBan)
        {
            var kho = db.Khos.SingleOrDefault(k => k.MaHang == maHang && k.MaRap == maRap);
            if (kho.SoLuongTon < soLuongBan)
                return 0; // Không đủ hàng

            kho.SoLuongTon -= soLuongBan;

            db.SubmitChanges();
            return 1; // Thành công
        }

        // 1 = đủ hàng, 0 = không có trong kho, -1 = thiếu
        public int KiemTraTonKho(int maRap, int maHang, int soLuong)
        {
            var kho = db.Khos.SingleOrDefault(k => k.MaHang == maHang && k.MaRap == maRap);

            if (kho == null)
                return 0;

            if (kho.SoLuongTon < soLuong)
                return -1;

            return 1;
        }

    }
}
