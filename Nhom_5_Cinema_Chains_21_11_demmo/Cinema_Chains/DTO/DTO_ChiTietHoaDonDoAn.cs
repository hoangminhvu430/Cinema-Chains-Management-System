using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_ChiTietHoaDonDoAn
    {
        public int MaCTDoAn { get; set; }   
        public string CTDAID { get; set; }   

        public int MaHDDoAn { get; set; }  
        public int MaHang { get; set; }    

        public int SoLuong { get; set; }  

        public string TenHang { get; set; }
        public decimal Gia { get; set; }
    }
}
