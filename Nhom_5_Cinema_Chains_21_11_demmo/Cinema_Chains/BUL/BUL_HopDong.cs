using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUL
{
    public class BUL_HopDong
    {
        private readonly DAL_HopDong dal = new DAL_HopDong();

        public List<DTO_HopDong> GetDSHopDongs()
        {
            return dal.GetDSHopDongs();
        }

        public List<DTO_NhanVien> LayDSNhanVien()
        {
            return dal.LayDSNhanVien();
        }

        public string TaoMaHDIDTuDong()
        {
            return dal.TaoMaHDIDTuDong();
        }

        public bool Insert(DTO_HopDong dto)
        {
            return dal.Insert(dto);
        }

        public bool Update(DTO_HopDong dto)
        {
            return dal.Update(dto);
        }

        public bool Delete(int ma)
        {
            return dal.Delete(ma);
        }
    }
}
