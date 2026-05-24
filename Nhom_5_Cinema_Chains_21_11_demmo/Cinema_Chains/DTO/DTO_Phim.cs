using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_Phim
    {
        public int MaPhim { get; set; }
        public string PMID { get; set; }
        public string TenPhim { get; set; }
        public int? ThoiLuong { get; set; }
        public string TrangThai { get; set; }
        public string HinhAnh { get; set; }
        public string DaoDien { get; set; }
        public string DienVien { get; set; }

        public DTO_Phim() { }

        public DTO_Phim(int maPhim, string pmid, string tenPhim, int? thoiLuong,
                        string trangThai, string hinhAnh, string daoDien, string dienVien)
        {
            MaPhim = maPhim;
            PMID = pmid;
            TenPhim = tenPhim;
            ThoiLuong = thoiLuong;
            TrangThai = trangThai;
            HinhAnh = hinhAnh;
            DaoDien = daoDien;
            DienVien = dienVien;
        }
    }
}
