using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DAL_ChiTietHoaDonDoAn
    {
        private readonly Cinema_ChainsDataContext db = dal_KetNoi.GetDataContext();
        // ============================
        // LẤY CHI TIẾT HÓA ĐƠN (GỌI STORE)
        // ============================
        public List<DTO_ChiTietHoaDonDoAn> GetChiTietHoaDonDoAn(int maHDDoAn)
        {
            var data = db.sp_GetChiTietHoaDonDoAn(maHDDoAn);

            List<DTO_ChiTietHoaDonDoAn> list = new List<DTO_ChiTietHoaDonDoAn>();

            foreach (var item in data)
            {
                DTO_ChiTietHoaDonDoAn dto = new DTO_ChiTietHoaDonDoAn()
                {
                    MaCTDoAn = item.MaCTDoAn,
                    CTDAID = item.CTDAID,
                    MaHDDoAn = item.MaHDDoAn ?? 0,
                    MaHang = item.MaHang ?? 0,
                    TenHang = item.TenHang,
                    Gia = item.GiaBan,
                    SoLuong = item.SoLuong ?? 0
                };

                list.Add(dto);
            }

            return list;
        }
        public void ThemCTDoAn(int maHD, int maHang, int soLuong)
        {
            // Lấy danh sách CTDAID hiện có của hóa đơn
            var dsCT = db.ChiTietHoaDonDoAns.Where(x => x.MaHDDoAn == maHD).ToList();

            int nextNumber = 1; // mặc định bắt đầu từ 1
            if (dsCT.Count > 0)
            {
                // Lấy số cuối cùng từ CTDAID, ví dụ CT001 -> 1
                var lastCT = dsCT
                    .Select(x => {
                        string s = x.CTDAID.Replace("CT", "");
                        int.TryParse(s, out int n);
                        return n;
                    })
                    .Max();
                nextNumber = lastCT + 1;
            }

            string maCTDA = "CT" + nextNumber.ToString("D3"); // ví dụ CT001

            ChiTietHoaDonDoAn ct = new ChiTietHoaDonDoAn()
            {
                CTDAID = maCTDA,
                MaHDDoAn = maHD,
                MaHang = maHang,
                SoLuong = soLuong
            };

            db.ChiTietHoaDonDoAns.InsertOnSubmit(ct);
            db.SubmitChanges();
        }

        //lấy chi tiết hóa đơn đồ ăn theo mã hóa đơn
        public List<DTO_ChiTietHoaDonDoAn> LayCTTheoMaHD(int maHD)
        {
            var result = (
                from ct in db.ChiTietHoaDonDoAns
                join h in db.MatHangs on ct.MaHang equals h.MaHang
                where ct.MaHDDoAn == maHD
                select new DTO_ChiTietHoaDonDoAn
                {
                    TenHang = h.TenHang,
                    SoLuong = ct.SoLuong ?? 0,
                    Gia = h.GiaBan

                }
            ).ToList();

            return result;
        }


    }
}
