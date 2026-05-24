using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DAL_ChiTietHoaDonCombo
    {
        private readonly Cinema_ChainsDataContext db = dal_KetNoi.GetDataContext();


        public List<DTO_ChiTietHoaDonCombo> GetChiTietHoaDonCombo(int maHDDoAn)
        {
            return db.sp_GetChiTietHoaDonCombo(maHDDoAn)
                     .Select(item => new DTO_ChiTietHoaDonCombo
                     {
                         MaCTCombo = item.MaCTCombo,
                         CTCBID = item.CTCBID,
                         MaHDDoAn = item.MaHDDoAn,
                         MaCombo = item.MaCombo,
                         TenCombo = item.TenCombo,
                         GiaCombo = item.Gia,
                         SoLuong = item.SoLuong
                     }).ToList();
        }

        public void ThemCTCombo(int maHD, int maCombo, int soLuong)
        {
            // Lấy danh sách CTCBID hiện có của hóa đơn
            var dsCT = db.ChiTietHoaDonCombos.Where(x => x.MaHDDoAn == maHD).ToList();

            int nextNumber = 1; // bắt đầu từ 1
            if (dsCT.Count > 0)
            {
                var lastCT = dsCT
                    .Select(x => {
                        string s = x.CTCBID.Replace("CTC", "");
                        int.TryParse(s, out int n);
                        return n;
                    })
                    .Max();
                nextNumber = lastCT + 1;
            }

            string maCTCB = "CTC" + nextNumber.ToString("D3"); // ví dụ CTC001

            ChiTietHoaDonCombo ct = new ChiTietHoaDonCombo()
            {
                CTCBID = maCTCB,
                MaHDDoAn = maHD,
                MaCombo = maCombo,
                SoLuong = soLuong
            };

            db.ChiTietHoaDonCombos.InsertOnSubmit(ct);
            db.SubmitChanges();
        }
        //lấy chi tiết hóa đơn combo
        public List<DTO_ChiTietHoaDonCombo> LayCTComboTheoMaHD(int maHD)
        {
            var result = (
                from ct in db.ChiTietHoaDonCombos
                join c in db.Combos on ct.MaCombo equals c.MaCombo
                where ct.MaHDDoAn == maHD
                select new DTO_ChiTietHoaDonCombo
                {
                    TenCombo = c.TenCombo,
                    SoLuong = ct.SoLuong,
                    GiaCombo = c.Gia,
                }
            ).ToList();

            return result;
        }


    }
}
