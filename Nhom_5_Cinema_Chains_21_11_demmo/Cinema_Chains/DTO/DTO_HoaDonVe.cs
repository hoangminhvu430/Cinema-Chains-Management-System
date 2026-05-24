using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_HoaDonVe
    {
        public int MaHDVe { get; set; }
        public string HDVID { get; set; }
        public int MaLichChieu { get; set; }
        public string TenPhim { get; set; }          
        public int MaKH { get; set; }
        public string TenKH { get; set; }             
        public int MaNV { get; set; }
        public string TenNV { get; set; }           
        public DateTime NgayLap { get; set; }
        public string PhuongThucThanhToan { get; set; }
        public int? MaCombo { get; set; }
        public string TenCombo { get; set; }
    }
}
