using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_ChiTietNhapHang
    {
        public int MaChiTietNhap { get; set; }
        public string CTPNID { get; set; }
        public int MaPhieuNhap { get; set; } 
        public int MaHang { get; set; } 
        public string MHID { get; set; }       
        public int SoLuongNhap { get; set; }

        // Constructor mặc định
        public DTO_ChiTietNhapHang() { }
    }
}
