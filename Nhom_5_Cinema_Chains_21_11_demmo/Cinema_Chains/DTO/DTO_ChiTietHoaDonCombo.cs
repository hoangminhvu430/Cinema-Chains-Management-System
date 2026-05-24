using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_ChiTietHoaDonCombo
    {
        public int MaCTCombo { get; set; } 
        public string CTCBID { get; set; }  

        public int MaHDDoAn { get; set; }
        public int MaCombo { get; set; }  

        public int SoLuong { get; set; }

        // Thường dùng trong BUS để hiển thị combo
        public string TenCombo { get; set; }
        public decimal GiaCombo { get; set; }
    }
}
