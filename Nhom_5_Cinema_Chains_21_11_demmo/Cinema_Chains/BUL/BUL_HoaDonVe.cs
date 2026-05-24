using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUL
{
    public class BUL_HoaDonVe
    {
        DAL_HoaDonVe dal = new DAL_HoaDonVe();

        public List<sp_LayChiTietVeTheoMaHDVeResult> LayChiTietVeTheoMaHDVe(int maHDVe)
        {
            return dal.LayChiTietVeTheoMaHDVe(maHDVe);
        }

        public bool XoaHoaDonVe(int maHDVe)
        {
            return dal.XoaHoaDonVe(maHDVe);
        }

        public int ThemHoaDonVe(DTO_HoaDonVe hd)
        {
            return dal.ThemHoaDonVe(hd);
        }

        public string SinhMaHoaDonTuDong()
        {
            return dal.SinhMaHoaDonTuDong();
        }

        public List<DTO_HoaDonVe> LayDanhSachHoaDonTheoNhanVienVaLichChieu(int maNV, int maLichChieu)
        {
            return dal.LayDanhSachHoaDonTheoNhanVienVaLichChieu(maNV, maLichChieu);
        }

        public List<sp_HienThiTatCaHoaDonVeResult> LayTatCaHoaDonVe()
        {
            return dal.LayTatCaHoaDonVe();
        }

        public List<sp_TimKiemHoaDonVeResult> TimKienHoaDonDatVe(string tenKH, string tenNV, string tenPhim,
DateTime? ngayBatDau, DateTime? ngayKetThuc)
        {
            return dal.TimKienHoaDonDatVe(tenKH, tenNV, tenPhim, ngayBatDau, ngayKetThuc);
        }
    }
}
