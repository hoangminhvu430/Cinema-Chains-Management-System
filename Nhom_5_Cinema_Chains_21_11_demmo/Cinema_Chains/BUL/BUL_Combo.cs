using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;

namespace BUL
{
    public class BUL_Combo
    {
        private readonly dal_Combo dal = new dal_Combo();


        public bool SuaCombo(DTO_Combo combo)
        {
            return dal.SuaCombo(combo);
        }
        public bool XoaCombo(int maCombo)
        {
            return dal.XoaCombo(maCombo);
        }

        public bool ThemCombo(DTO_Combo combo)
        {
            return dal.ThemCombo(combo);
        }

        public List<DTO_Combo> LayDanhSachComboDangSuDung()
        {
            return dal.LayDanhSachComboDangSuDung();
        }

        public bool KiemTraTenTrung(string tenCombo)
        {
            return dal.KiemTraTenTrung(tenCombo);
        }

        public string TaoMaComboMoi()
        {
            return dal.TaoMaComboMoi();
        }

        public List<Combo> LayComboTheoKhoVaRap(int maRap)
        {
            return dal.LayComboTheoKhoVaRap(maRap);
        }

        public List<DTO_Combo> LayComboTonKho(int maRap)
        {
            return dal.LayComboTonKho(maRap);
        }
    }
}
