using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DAL_DoanhThu
    {
        private readonly Cinema_ChainsDataContext db = dal_KetNoi.GetDataContext();

        // Doanh thu theo năm

        public List<sp_ThongKeDoanhThu_TheoNamResult> ThongKeDoanhThuTheoNam(int nam, int maRap)
        {
            return db.sp_ThongKeDoanhThu_TheoNam(nam, maRap).ToList();
        }

        public List<sp_ThongKeSoLuongHang_TheoNamResult>ThongKeDoanhThuTheoThang(int nam, int maRap)
        {
                return db.sp_ThongKeSoLuongHang_TheoNam(nam, maRap).ToList();
        }

    }
}
