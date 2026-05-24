using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_KhachHang
    {
        public int MaKH { get; set; }
        public string KHID { get; set; }
        public string HoTen { get; set; }
        public string GioiTinh { get; set; }
        public string DienThoai { get; set; }
        public string Email { get; set; }
        public string TrangThai { get; set; }
        public int DiemTichLuy { get; set; }


        // Constructor mặc định
        public DTO_KhachHang() { }

        // Constructor có đầy đủ tham số
        public DTO_KhachHang(int maKH, string khid, string hoTen, string gioiTinh, string dienThoai, string email, string trangThai, int diemTichLuy)
        {
            MaKH = maKH;
            KHID = khid;
            HoTen = hoTen;
            GioiTinh = gioiTinh;
            DienThoai = dienThoai;
            Email = email;
            TrangThai = trangThai;
            DiemTichLuy = diemTichLuy;
        }

        // Constructor không có MaKH
        public DTO_KhachHang(string khid, string hoTen, string gioiTinh, string dienThoai, string email, string trangThai, int diemTichLuy)
        {
            KHID = khid;
            HoTen = hoTen;
            GioiTinh = gioiTinh;
            DienThoai = dienThoai;
            Email = email;
            TrangThai = trangThai;
            DiemTichLuy = diemTichLuy;
        }
    }
}
