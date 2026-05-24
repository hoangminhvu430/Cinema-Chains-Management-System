using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_HoaDonDoAn
    {
        public int MaHDDoAn { get; set; }
        public string HDDAID { get; set; }
        public int MaKH { get; set; }
        public int MaNV { get; set; }
        public DateTime NgayLap { get; set; }
        public string PhuongThucThanhToan { get; set; }

        // Constructor rỗng
        public DTO_HoaDonDoAn() { }

        // Constructor đầy đủ
        public DTO_HoaDonDoAn(int maHDDoAn, string hddaId, int maKH, int maNV,
                               DateTime ngayLap, string ptThanhToan)
        {
            this.MaHDDoAn = maHDDoAn;
            this.HDDAID = hddaId;
            this.MaKH = maKH;
            this.MaNV = maNV;
            this.NgayLap = ngayLap;
            this.PhuongThucThanhToan = ptThanhToan;
        }

        // Constructor không có Identity (dùng khi thêm mới)
        public DTO_HoaDonDoAn(string hddaId, int maKH, int maNV,
                               DateTime ngayLap, string ptThanhToan)
        {
            this.HDDAID = hddaId;
            this.MaKH = maKH;
            this.MaNV = maNV;
            this.NgayLap = ngayLap;
            this.PhuongThucThanhToan = ptThanhToan;
        }
    }
}

