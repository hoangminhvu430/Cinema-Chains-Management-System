using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class dal_GiayPhep
    {
        private readonly Cinema_ChainsDataContext db = dal_KetNoi.GetDataContext();

        /******************************************************************************
        **************************** Chỉnh sửa giấy phép
        ******************************************************************************/
        public bool SuaGiayPhep(DTO_GiayPhep gp)
        {
            try
            {
                var giayPhep = db.GiayPhepPhatHanhs
                    .FirstOrDefault(x => x.MaGiayPhep == gp.MaGiayPhep);

                if (giayPhep == null)
                    throw new Exception("Không tìm thấy giấy phép cần sửa.");

                giayPhep.SoGiayPhep = gp.SoGiayPhep;
                giayPhep.NgayCap = gp.NgayCap;
                giayPhep.HanSuDung = gp.HanSuDung;
                giayPhep.CoQuanCap = gp.CoQuanCap;
                giayPhep.MaPhim = gp.MaPhim;
                giayPhep.MaNPP = gp.MaNPP;

                db.SubmitChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi sửa giấy phép: " + ex.Message);
            }
        }


        /******************************************************************************
        **************************** Xóa giấy phép
        ******************************************************************************/


        public bool XoaGiayPhep(int maGiayPhep)
        {
            try
            {
                var giayPhep = db.GiayPhepPhatHanhs
                    .SingleOrDefault(x => x.MaGiayPhep == maGiayPhep);

                if (giayPhep == null)
                    throw new Exception("Không tìm thấy giấy phép cần xóa.");

                db.GiayPhepPhatHanhs.DeleteOnSubmit(giayPhep);
                db.SubmitChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi xóa giấy phép: " + ex.Message);
            }
        }

        /******************************************************************************
        **************************** Lấy danh sách giấy phép
        ******************************************************************************/

        public bool ThemGiayPhep(DTO_GiayPhep gp)
        {
            try
            {
                var newGP = new GiayPhepPhatHanh
                {
                    SoGiayPhep = gp.SoGiayPhep,
                    NgayCap = gp.NgayCap,
                    HanSuDung = gp.HanSuDung,
                    CoQuanCap = gp.CoQuanCap,
                    MaPhim = gp.MaPhim,
                    MaNPP = gp.MaNPP
                };

                db.GiayPhepPhatHanhs.InsertOnSubmit(newGP);
                db.SubmitChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thêm giấy phép: " + ex.Message);
            }
        }


        // ******************************************************************************
        // **************************** Lấy danh sách giấy phép
        // ******************************************************************************

        public List<sp_LayDanhSachGiayPhepPhatHanhResult> LayDanhSachGiayPhep()
        {
            return db.sp_LayDanhSachGiayPhepPhatHanh().ToList();
        }
    }
}
