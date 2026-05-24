using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_LichChieu_Full
    {
        public int MaLichChieu { get; set; }
        public string lichChieuID { get; set; }
        public int MaPhim { get; set; }
        public string TenPhim { get; set; }
        public DateTime? NgayChieu { get; set; }
        public DateTime? GioBatDau { get; set; }
        public DateTime? GioKetThuc { get; set; }
        public string TrangThai { get; set; }
        public decimal? GiaVe { get; set; }
        public int MaPhong { get; set; }
        public string TenPhong { get; set; }
        public int MaRap { get; set; }
        public string TenRap { get; set; }
    }
}
