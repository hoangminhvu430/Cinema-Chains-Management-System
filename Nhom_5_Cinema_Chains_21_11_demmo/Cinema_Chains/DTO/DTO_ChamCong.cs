using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_ChamCong
    {
        public int MaCC { get; set; }
        public string CCID { get; set; }
        public int MaNV { get; set; }
        public DateTime Ngay { get; set; }
        public string TrangThai { get; set; }
        public string CaLam { get; set; }
        public float TongGioTangCa { get; set; }
        public int TongPhutTre { get; set; }

        // Thông tin từ bảng NhanVien
        public string TenNV { get; set; }
        public string NVID { get; set; }

        public DTO_ChamCong()
        {

        }

        public DTO_ChamCong(int maCC, string cCID, int maNV, DateTime ngay, string trangThai, string caLam, float tongGioTangCa, int tongPhutTre)
        {
            MaCC = maCC;
            CCID = cCID;
            MaNV = maNV;
            Ngay = ngay;
            TrangThai = trangThai;
            CaLam = caLam;
            TongGioTangCa = tongGioTangCa;
            TongPhutTre = tongPhutTre;
        }
    }
}
