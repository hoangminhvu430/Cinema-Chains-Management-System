using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_MatHang
    {
        public int MaHang { get; set; }
        public string MHID { get; set; }
        public string TenHang { get; set; }
        public string LoaiHang { get; set; }
        public string DonVi { get; set; }
        public decimal GiaNhap { get; set; }
        public decimal GiaBan { get; set; }
        public string GhiChu { get; set; }
        public string HinhAnh { get; set; }
        public int TrangThai { get; set; }

        public DTO_MatHang() { }
    }
}
