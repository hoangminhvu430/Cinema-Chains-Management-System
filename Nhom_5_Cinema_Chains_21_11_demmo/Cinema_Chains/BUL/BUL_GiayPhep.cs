using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUL
{
    public class BUL_GiayPhep
    {
        dal_GiayPhep dal = new dal_GiayPhep();

        public bool SuaGiayPhep(DTO_GiayPhep gp)
        {
            return dal.SuaGiayPhep(gp);
        }
        public bool XoaGiayPhep(int maGiayPhep)
        {
            return dal.XoaGiayPhep(maGiayPhep);
        }

        public List<sp_LayDanhSachGiayPhepPhatHanhResult> LayDanhSachGiayPhep()
        {
            return dal.LayDanhSachGiayPhep();
        }

        public bool ThemGiayPhep(DTO_GiayPhep gp)
        {
            return dal.ThemGiayPhep(gp);
        }
    }
}
