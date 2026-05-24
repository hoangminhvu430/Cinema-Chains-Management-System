using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_NhapHang
    {
        public int MaPhieuNhap { get; set; }
        public string PNID { get; set; }
        public DateTime NgayNhap { get; set; }
        public int MaNCC { get; set; }
        public int? MaNV { get; set; }
        public string TrangThai { get; set; }

        public DTO_NhapHang() { }

        public DTO_NhapHang(int maPhieuNhap, string pnid, DateTime ngayNhap, int maNCC, int? maNV, string trangThai)
        {
            MaPhieuNhap = maPhieuNhap;
            PNID = pnid;
            NgayNhap = ngayNhap;
            MaNCC = maNCC;
            MaNV = maNV;
            TrangThai = trangThai;
        }
    }
}
