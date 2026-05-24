using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_QuanLyKho
    {
        public int MaKho { get; set; }
        public string KID { get; set; }
        public int? MaRap { get; set; }
        public int MaHang { get; set; }
        public string TenHang { get; set; }
        public string LoaiHang { get; set; }
        public decimal GiaBan { get; set; }
        public string TenRap { get; set; }
        public int SoLuongTon { get; set; }

        // ==============================
        // Constructor mặc định
        // ==============================
        public DTO_QuanLyKho() { }
    }
}
