using BUL;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cinema_Chains
{
    public partial class Frm_KhachHang : Form
    {
        //khai báo biến
        private BUL_KhachHang bulKhachHang = new BUL_KhachHang();
        private string chucNang = "";
        int MaKh = -1;
        public Frm_KhachHang()
        {
            InitializeComponent();
            LoadDSKhachHang();
            dgvKhachHang.Columns["MaKH"].Visible = false;
            dgvKhachHang.Columns["TRANGTHAI"].Visible = false;
            txtEmailKH.Enabled = false;

            txtMaKhachHang.MaxLength = 10;
            txtTenKhachHang.MaxLength = 100; 
            txtEmailKH.MaxLength = 50;      
            txtDiemTichLuy.MaxLength = 10;
        }


        // ===============================
        // ==== CÁC HÀM CHÍNH ============
        // ===============================


        // ===============================
        // ==== HÀM KIỂM TRA LỖI NHẬP ====
        // ===============================
        private bool KiemTraLoiNhap()
        {
            // Kiểm tra tên khách hàng
            if (string.IsNullOrWhiteSpace(txtTenKhachHang.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên khách hàng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTenKhachHang.Focus();
                return false;
            }

            string ten = txtTenKhachHang.Text;

            // Không được có khoảng trắng đầu hoặc cuối
            if (ten != ten.Trim())
            {
                MessageBox.Show("Họ tên không được có khoảng trắng ở đầu hoặc cuối!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTenKhachHang.Focus();
                return false;
            }

            //Không được có 2 khoảng trắng liên tiếp
            if (ten.Contains("  "))
            {
                MessageBox.Show("Họ tên không được chứa 2 khoảng trắng liên tiếp!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTenKhachHang.Focus();
                return false;
            }

            if (ten.Length > 100)
            {
                MessageBox.Show("Tên khách hàng không được vượt quá 100 ký tự!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTenKhachHang.Focus();
                return false;
            }

            //Chỉ chứa chữ cái và khoảng trắng
            if (!System.Text.RegularExpressions.Regex.IsMatch(ten, @"^[\p{L}\s]+$"))
            {
                MessageBox.Show("Họ tên chỉ được chứa chữ cái và khoảng trắng, không được chứa số hoặc ký tự đặc biệt!",
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTenKhachHang.Focus();
                return false;
            }

            //Giới tính
            if (!radNam.Checked && !radNu.Checked)
            {
                MessageBox.Show("Vui lòng chọn giới tính!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            //Số điện thoại
            string sdt = txtSDTKH.Text;
            if (string.IsNullOrWhiteSpace(sdt))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSDTKH.Focus();
                return false;
            }


            // Bắt buộc nhập
            if (string.IsNullOrWhiteSpace(sdt))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSDTKH.Focus();
                return false;
            }

            // Không được chứa khoảng trắng
            if (sdt.Contains(" "))
            {
                MessageBox.Show("Số điện thoại không được chứa khoảng trắng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSDTKH.Focus();
                return false;
            }

            // Không vượt quá độ dài
            if (sdt.Length > 10||sdt.Length < 10)
            {
                MessageBox.Show("Số điện thoại không hợp lệ!!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSDTKH.Focus();
                return false;
            }

            // Chỉ được chứa số (cấm ký tự, dấu, chữ cái,...)
            if (!System.Text.RegularExpressions.Regex.IsMatch(sdt, @"^\d+$"))
            {
                MessageBox.Show("Số điện thoại chỉ được phép chứa các chữ số (0-9)!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSDTKH.Focus();
                return false;
            }

            //Không được chứa khoảng trắng
            if (sdt.Contains(" "))
            {
                MessageBox.Show("Số điện thoại không được chứa khoảng trắng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSDTKH.Focus();
                return false;
            }

            if (sdt.Length > 20)
            {
                MessageBox.Show("Số điện thoại không được vượt quá 20 ký tự!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSDTKH.Focus();
                return false;
            }

            // Chỉ chứa số
            if (!System.Text.RegularExpressions.Regex.IsMatch(sdt, @"^[0-9]+$"))
            {
                MessageBox.Show("Số điện thoại chỉ được chứa số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSDTKH.Focus();
                return false;
            }

            //Email
            string email = txtEmailKH.Text;
            if (!string.IsNullOrEmpty(email))
            {
                //Không được có khoảng trắng
                if (email.Contains(" "))
                {
                    MessageBox.Show("Email không được chứa khoảng trắng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtEmailKH.Focus();
                    return false;
                }

                //Không được có khoảng trắng đầu/cuối
                if (email != email.Trim())
                {
                    MessageBox.Show("Email không được có khoảng trắng ở đầu hoặc cuối!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtEmailKH.Focus();
                    return false;
                }

                if (email.Length > 100)
                {
                    MessageBox.Show("Email không được vượt quá 100 ký tự!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtEmailKH.Focus();
                    return false;
                }

                //Định dạng hợp lệ
                if (!System.Text.RegularExpressions.Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    MessageBox.Show("Địa chỉ email không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtEmailKH.Focus();
                    return false;
                }

                // Bắt buộc @gmail.com
                if (!email.EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Email phải có đuôi @gmail.com!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtEmailKH.Focus();
                    return false;
                }
            }

            // Điểm tích lũy
            if (!string.IsNullOrWhiteSpace(txtDiemTichLuy.Text))
            {
                if (!int.TryParse(txtDiemTichLuy.Text, out int diem))
                {
                    MessageBox.Show("Điểm tích lũy phải là số nguyên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtDiemTichLuy.Focus();
                    return false;
                }
                if (diem < 0)
                {
                    MessageBox.Show("Điểm tích lũy không được âm!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtDiemTichLuy.Focus();
                    return false;
                }
            }

            return true;
        }




        private void LoadDSKhachHang()
        {
            dgvKhachHang.DataSource = bulKhachHang.LayDanhSachKhachHang();
        }


        private void SetEnable(bool value)
        {
            txtTenKhachHang.Enabled = value;
            txtSDTKH.Enabled = value;
            txtEmailKH.Enabled = value;
            txtDiemTichLuy.Enabled = value;
            radNam.Enabled = value;
            radNu.Enabled = value;
            txtDiemTichLuy.Enabled = false;
            btnXacNhan.Enabled = value;
        }


        private void LamMoi()
        {
            txtMaKhachHang.Clear();
            txtTenKhachHang.Clear();
            txtSDTKH.Clear();
            txtEmailKH.Clear();
            txtDiemTichLuy.Clear();
            radNam.Checked = false;
            radNu.Checked = false;
        }
        

        
        private void Frm_KhachHang_Load(object sender, EventArgs e)
        {
            //dgvKhachHang.Sort(dgvKhachHang.Columns["KHID"],ListSortDirection.Ascending);
        }

        //hàm nút thêm
        private void btnThem_Click(object sender, EventArgs e)
        {
            LamMoi();
            SetEnable(true);
            chucNang = "them";
            string maMoi = bulKhachHang.TaoMaKHIDTuDong();
            txtMaKhachHang.Text = maMoi;
            txtDiemTichLuy.Text = "0";
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaKhachHang.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần chỉnh sửa!");
                return;
            }
            SetEnable(true);
            chucNang = "sua";
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaKhachHang.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!");
                return;
            }

            int maKH = MaKh;
            if (MessageBox.Show("Bạn có chắc muốn xóa khách hàng này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (bulKhachHang.XoaKhachHang(maKH))
                {
                    MessageBox.Show("Đã xóa khách hàng thành công!");
                    LoadDSKhachHang();
                    LamMoi();
                }
                else
                {
                    MessageBox.Show("Xóa khách hàng thất bại!");
                }
            }
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {

            if (!KiemTraLoiNhap())
                return;

            string khid = txtMaKhachHang.Text;
            string hoTen = txtTenKhachHang.Text;
            string gioiTinh = radNam.Checked ? "Nam" : "Nữ";
            string dienThoai = txtSDTKH.Text;
            string email = txtEmailKH.Text;
            string trangThai = "0";
            int diem = 0;

            if (chucNang == "them")
            {
                if (bulKhachHang.KiemTraTonTaiSDT(dienThoai))
                {
                    MessageBox.Show("Số điện thoại đã tồn tại trong hệ thống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (bulKhachHang.KiemTraTonTaiEmail(email))
                {
                    MessageBox.Show("Email đã tồn tại trong hệ thống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else if (chucNang == "sua")
            {
                // Khi sửa, cần bỏ qua kiểm tra với chính KH đang sửa
                var khHienTai = bulKhachHang.LayKhachHangTheoMa(MaKh);
                if (khHienTai != null)
                {
                    if (khHienTai.DienThoai != dienThoai && bulKhachHang.KiemTraTonTaiSDT(dienThoai))
                    {
                        MessageBox.Show("Số điện thoại đã tồn tại trong hệ thống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (khHienTai.Email != email && bulKhachHang.KiemTraTonTaiEmail(email))
                    {
                        MessageBox.Show("Email đã tồn tại trong hệ thống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
            }



            if (chucNang == "sua")
            {
                diem = string.IsNullOrEmpty(txtDiemTichLuy.Text) ? 0 : int.Parse(txtDiemTichLuy.Text);
            }

            DTO_KhachHang kh = new DTO_KhachHang(khid, hoTen, gioiTinh, dienThoai, email, trangThai, diem);

            if (chucNang == "them")
            {
                if (bulKhachHang.ThemKhachHang(kh))
                    MessageBox.Show("Thêm khách hàng thành công!");
                else
                    MessageBox.Show("Thêm khách hàng thất bại!");
            }
            else if (chucNang == "sua")
            {
                kh.MaKH = MaKh;
                if (bulKhachHang.SuaKhachHang(kh))
                    MessageBox.Show("Cập nhật khách hàng thành công!");
                else
                    MessageBox.Show("Cập nhật khách hàng thất bại!");
            }

            LoadDSKhachHang();
            LamMoi();
            SetEnable(false);
            chucNang = "";
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
            SetEnable(false);
            chucNang = "";
        }

        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKhachHang.Rows[e.RowIndex];
                MaKh = int.Parse(row.Cells["MaKH"].Value?.ToString());
                txtMaKhachHang.Text = row.Cells["KHID"].Value?.ToString();
                txtTenKhachHang.Text = row.Cells["HoTen"].Value?.ToString();
                txtSDTKH.Text = row.Cells["DienThoai"].Value?.ToString();
                txtEmailKH.Text = row.Cells["Email"].Value?.ToString();
                txtDiemTichLuy.Text = row.Cells["DiemTichLuy"].Value?.ToString();

                string gioiTinh = row.Cells["GioiTinh"].Value?.ToString();
                radNam.Checked = gioiTinh == "Nam";
                radNu.Checked = gioiTinh == "Nữ";
            }
            SetEnable(false);

        }
    }
}
