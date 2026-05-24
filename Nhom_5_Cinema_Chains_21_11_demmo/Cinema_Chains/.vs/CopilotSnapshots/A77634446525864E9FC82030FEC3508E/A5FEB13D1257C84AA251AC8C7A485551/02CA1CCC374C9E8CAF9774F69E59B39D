using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUL
{
    public class BUL_BangLuong
    {
        private readonly DAL_BangLuong dal = new DAL_BangLuong();

        public bool TinhVaLuuTheoThang(int thang, int nam)
        {
            return dal.TinhVaLuuBangLuongTheoThang(thang, nam);
        }

        public bool TinhVaLuuChoNhanVien(int maNV, int thang, int nam)
        {
            return dal.TinhVaLuuBangLuongChoNhanVien(maNV, thang, nam);
        }

        public List<DTO_BangLuong> LayTheoThang(int thang, int nam)
        {
            return dal.LayBangLuongTheoThang(thang, nam);
        }
    }
}
