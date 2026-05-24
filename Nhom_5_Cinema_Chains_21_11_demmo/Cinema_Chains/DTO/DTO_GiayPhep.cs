using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_GiayPhep
    {
        public int MaGiayPhep { get; set; }
        public string SoGiayPhep { get; set; }
        public DateTime? NgayCap { get; set; }
        public DateTime? HanSuDung { get; set; }
        public string CoQuanCap { get; set; }
        public int MaPhim { get; set; }
        public int MaNPP { get; set; }

        public DTO_GiayPhep() { }

        public DTO_GiayPhep(
            int maGiayPhep,
            string soGiayPhep,
            DateTime? ngayCap,
            DateTime? hanSuDung,
            string coQuanCap,
            int maPhim,
            int maNPP)
        {
            MaGiayPhep = maGiayPhep;
            SoGiayPhep = soGiayPhep;
            NgayCap = ngayCap;
            HanSuDung = hanSuDung;
            CoQuanCap = coQuanCap;
            MaPhim = maPhim;
            MaNPP = maNPP;
        }
    }
}
