using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUL
{
    public class BUL_NhaCungCap
    {
        private readonly DAL_NhaCungCap dal = new DAL_NhaCungCap();

        public List<DTO_NhaCungCap> LayDanhSachNCC() => dal.LayDanhSachNCC();
        public bool ThemNCC(DTO_NhaCungCap ncc) => dal.ThemNCC(ncc);
        public bool SuaNCC(DTO_NhaCungCap ncc) => dal.SuaNCC(ncc);
        public bool XoaNCC(int maNCC) => dal.XoaNCC(maNCC);
        public bool KiemTraNCCCoPhieuNhap(int maNCC)
        {
            return dal.KiemTraNhaCungCapCoPhieuNhap(maNCC);
        }

        //hàm tạo mã phim mới
        public string TaoMaNCCMoi()
        {
            string maCuoi = dal.LayPMIDCuoi(); // Ví dụ: CC012
            if (string.IsNullOrEmpty(maCuoi))
                return "CC001";

            // Lấy phần số ra
            int so = int.Parse(maCuoi.Substring(2));
            so++;
            return $"CC{so:D2}"; // Format thành PM001, PM002, ...
        }

        public bool KiemTraTrungTen(string tenNCC)
        {
            return dal.KiemTraTrungTen(tenNCC);
        }
    }
}
