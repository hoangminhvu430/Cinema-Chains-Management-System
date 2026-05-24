using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUL
{
    public class bul_MatHang
    {
        private readonly DAL_MatHang dal = new DAL_MatHang();

        public bool SuaMatHang(DTO_MatHang matHang)
        {
            return dal.SuaMatHang(matHang);
        }

        public bool XoaMatHang(int maHang)
        {
            return dal.XoaMatHang(maHang);
        }

        public bool ThemMatHang(DTO_MatHang mh)
        {
            return dal.ThemMatHang(mh);
        }
        public MatHang LayHangTheoMa(int maHang)
        {
            return dal.LayHangTheoMa(maHang);
        }
        public List<MatHang> LayDanhSachMatHang()
        {
            return dal.LayDanhSachMatHang();
        }

        public List<MatHang> LayDanhSachMatHangHoatDong()
        {
            return dal.LayDanhSachMatHangHoatDong();
        }

        public string TaoMaMatHangTuDong()
        {
            return dal.TaoMaMatHangTuDong();
        }

        public decimal LayGiaNhapTheoMaHang(int maHang)
        {
            return dal.LayGiaNhapTheoMaHang(maHang);
        }

    }
}
