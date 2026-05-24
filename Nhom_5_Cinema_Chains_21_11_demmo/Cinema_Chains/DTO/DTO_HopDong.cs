using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_HopDong
    {
        public int MaHDLD { get; set; }
        public string HDID { get; set; }
        public int MaNV { get; set; }
        public string NVID { get; set; }
        public string TenNV { get; set; }
        public string LoaiHopDong { get; set; }
        public DateTime NgayKy { get; set; }
        public DateTime? NgayHetHan { get; set; }
        public decimal LuongCB { get; set; }
        public decimal? PhuCap { get; set; }
        public string GhiChu { get; set; }

        public DTO_HopDong()
        {

        }

        public DTO_HopDong(int maHDLD, string hDID, int maNV, string nVID, string tenNV, string loaiHopDong, DateTime ngayKy, DateTime? ngayHetHan, decimal luongCB, decimal? phuCap, string ghiChu)
        {
            MaHDLD = maHDLD;
            HDID = hDID;
            MaNV = maNV;
            NVID = nVID;
            TenNV = tenNV;
            LoaiHopDong = loaiHopDong;
            NgayKy = ngayKy;
            NgayHetHan = ngayHetHan;
            LuongCB = luongCB;
            PhuCap = phuCap;
            GhiChu = ghiChu;
        }
    }
}
