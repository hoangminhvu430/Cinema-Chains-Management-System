using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{

    public class dal_Combo
    {
        private readonly Cinema_ChainsDataContext db = dal_KetNoi.GetDataContext();


        // ******************************************************************************
        // ************************************************** Sửa Combo
        // ******************************************************************************
        public bool SuaCombo(DTO_Combo combo)
        {
            try
            {
                var existing = db.Combos.FirstOrDefault(c => c.MaCombo == combo.MaCombo);
                if (existing == null) return false;
                existing.CBID = combo.ComboID;
                existing.TenCombo = combo.TenCombo;
                existing.Gia = combo.Gia;
                existing.MoTa = combo.MoTa;
                existing.HinhAnh = combo.HinhAnh;

                db.SubmitChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }


        // ******************************************************************************
        // ************************************************** Xóa Combo
        // ******************************************************************************
        public bool XoaCombo(int maCombo)
        {
            try
            {
                bool daSuDung = db.HoaDonVes.Any(x => x.MaCombo == maCombo);

                var combo = db.Combos.FirstOrDefault(x => x.MaCombo == maCombo);
                if (combo == null)
                    return false;

                if (daSuDung)
                {
                    combo.TrangThai = false;
                }
                else
                {
                    var chiTietCombos = db.ChiTietCombos.Where(x => x.MaCombo == maCombo);
                    db.ChiTietCombos.DeleteAllOnSubmit(chiTietCombos);
                    db.Combos.DeleteOnSubmit(combo);
                }

                db.SubmitChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }


        // ******************************************************************************
        // ************************************************** Thêm Combo
        // ******************************************************************************
        public bool ThemCombo(DTO_Combo combo)
        {
            try
            {
                Combo c = new Combo
                {
                    CBID = combo.ComboID,
                    TenCombo = combo.TenCombo,
                    Gia = combo.Gia,
                    MoTa = combo.MoTa,
                    HinhAnh = combo.HinhAnh,
                };
                c.TrangThai = true;
                db.Combos.InsertOnSubmit(c);
                db.SubmitChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi thêm combo: " + ex.Message);
                return false;
            }
        }

        // ******************************************************************************
        // ************************************************** Lấy danh sách Combo
        // ******************************************************************************

        public List<DTO_Combo> LayDanhSachComboDangSuDung()
        {
            return db.Combos
                     .Where(c => c.TrangThai == true)
                     .Select(c => new DTO_Combo
                     {
                         MaCombo = c.MaCombo,
                         ComboID = c.CBID,
                         TenCombo = c.TenCombo,
                         Gia = c.Gia,
                         MoTa = c.MoTa,
                         HinhAnh = c.HinhAnh,
                         TrangThai = c.TrangThai
                     })
                     .ToList();
        }


        // ******************************************************************************
        // ************************************************** kiểm tra trùng tên
        // ******************************************************************************
        public bool KiemTraTenTrung(string tenCombo)
        {
            tenCombo = tenCombo.Trim().ToLower();

            return db.Combos.Any(c =>
                c.TenCombo.Trim().ToLower() == tenCombo);
        }


        // ****************************************************************************** 
        // ************************************************** Tạo mã Combo tự động
        // ****************************************************************************** 
        public string TaoMaComboMoi()
        {
            // Lấy danh sách tất cả mã Combo
            var comboIDs = db.Combos
                             .Select(c => c.CBID)
                             .ToList();

            if (comboIDs == null || comboIDs.Count == 0)
                return "CB01";

            // Lấy phần số lớn nhất
            var maxSo = comboIDs
                .Select(id =>
                {
                    if (string.IsNullOrEmpty(id) || id.Length < 3)
                        return 0;
                    if (int.TryParse(id.Substring(2), out int so))
                        return so;
                    return 0;
                })
                .Max();

            int soMoi = maxSo + 1;
            return $"CB{soMoi:00}";
        }

        public List<Combo> LayComboTheoKhoVaRap(int maRap)
        {
            // Lấy danh sách combo đang hoạt động
            var combos = db.Combos.Where(c => c.TrangThai == true);

            var result = combos.Where(combo =>
                !db.ChiTietCombos
                    .Where(ct => ct.MaCombo == combo.MaCombo)
                    .Any(ct =>
                        !db.Khos.Any(k =>
                               k.MaRap == maRap &&
                               k.MaHang == ct.MaHang &&
                               k.SoLuongTon >= ct.SoLuong)
                    )
            ).ToList();

            return result;
        }



        public List<DTO_Combo> LayComboTonKho(int maRap)
        {
            // Lấy các combo đang hoạt động
            var combos = db.Combos.Where(c => c.TrangThai == true);

            var filtered = combos.Where(combo =>
                !db.ChiTietCombos
                    .Where(ct => ct.MaCombo == combo.MaCombo)
                    .Any(ct =>
                        !db.Khos.Any(k =>
                               k.MaRap == maRap &&
                               k.MaHang == ct.MaHang &&
                               k.SoLuongTon >= ct.SoLuong)
                    )
            );

            // Map sang DTO_Combo
            var result = filtered.Select(c => new DTO_Combo
            {
                MaCombo = c.MaCombo,
                ComboID = c.CBID,
                TenCombo = c.TenCombo,
                Gia = c.Gia,
                MoTa = c.MoTa,
                HinhAnh = c.HinhAnh,
                TrangThai = c.TrangThai
            }).ToList();

            return result;
        }

    }
}
