using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BUL
{
    public class BUL_DoanhThu
    {
        private readonly DAL_DoanhThu dal = new DAL_DoanhThu();

        public List<sp_ThongKeDoanhThu_TheoNamResult> LayDoanhThuPhimTheoNam(int nam,int maRap)
        {
            return dal.ThongKeDoanhThuTheoNam(nam,maRap);
        }

        public List<sp_ThongKeSoLuongHang_TheoNamResult> ThongKeDoanhThuTheoNam(int nam, int maRap)
        {
            return dal.ThongKeDoanhThuTheoThang(nam, maRap).ToList();
        }
    }
}
