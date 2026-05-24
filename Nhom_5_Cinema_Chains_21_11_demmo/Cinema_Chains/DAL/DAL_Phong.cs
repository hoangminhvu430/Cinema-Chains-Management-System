using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DAL_Phong
    {
        private readonly Cinema_ChainsDataContext db = dal_KetNoi.GetDataContext();

        public List<DTO_Phong> GetAll()
        {
            var query = from p in db.PhongChieus
                        select new DTO_Phong
                        {
                            maPhong = p.MaPhong,
                            tenPhong = p.TenPhong,
                            sucChua = p.SucChua,
                            maRap = p.MaRap
                        };
            return query.ToList();
        }

        public PhongChieu LayPhongTheoMa(int maPhong)
        {
            return db.PhongChieus.FirstOrDefault(p => p.MaPhong == maPhong);
        }

        public PhongChieu LayThongTinPhongTheoLichChieu(int maLichChieu)
        {
            var phong = (from lc in db.LichChieus
                         join p in db.PhongChieus on lc.MaPhong equals p.MaPhong
                         where lc.MaLichChieu == maLichChieu
                         select p).FirstOrDefault();

            return phong;
        }
    }
}
