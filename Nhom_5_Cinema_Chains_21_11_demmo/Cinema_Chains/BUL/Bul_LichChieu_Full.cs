using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUL
{
    public class Bul_LichChieu_Full
    {
        private DAL_LichChieu_Full dal = new DAL_LichChieu_Full();
        public List<DTO_LichChieu_Full> LayLichChieu_TheoTheLoai(int? maTheLoai = null)
        {
            return dal.LayLichChieu_TheoTheLoai(maTheLoai);
        }
    }
}
