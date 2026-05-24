using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_BangLuong
    {
        public int MaLuong { get; set; }
        public string BLID { get; set; }
        public int MaNV { get; set; }
        public float TongGioTangCa { get; set; }
        public int? TongPhutTre { get; set; }
        public int SoNgayCong { get; set; }
        public int Thang { get; set; }
        public int Nam { get; set; }
        public float TongSoGioLam { get; set; }
        public float LuongTong { get; set; }
        public string TenNV { get; set; }
        public string NVID { get; set; }
    }
}
