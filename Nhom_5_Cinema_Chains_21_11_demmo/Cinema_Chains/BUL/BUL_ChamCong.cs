using DAL;
using DTO;
using System;
using System.Collections.Generic;

namespace BUL
{
    public class BUL_ChamCong
    {
        private readonly DAL_ChamCong dalChamCong = new DAL_ChamCong();

        public bool TaoDanhSachTheoNgay(DateTime ngay)
        {
            return dalChamCong.TaoDanhSachChamCongTheoNgay(ngay);
        }

        public List<DTO_ChamCong> LayDanhSachTheoNgay(DateTime ngay)
        {
            return dalChamCong.LayDanhSachChamCongTheoNgay(ngay);
        }

        public bool CapNhat(DTO_ChamCong dto)
        {
            return dalChamCong.CapNhatChamCong(dto);
        }

        public bool Xoa(int maCC)
        {
            return dalChamCong.XoaChamCong(maCC);
        }
    }
}
