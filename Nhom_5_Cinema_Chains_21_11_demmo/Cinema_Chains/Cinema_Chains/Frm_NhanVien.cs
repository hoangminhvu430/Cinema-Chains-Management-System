using BUL;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Cinema_Chains
{
    public partial class Frm_NhanVien : Form
    {
        private BUS_NhanVien busNV = new BUS_NhanVien();
        private string action = "";

        public Frm_NhanVien()
        {
            InitializeComponent();
        }

        private void Frm_NhanVien_Load(object sender, EventArgs e)
        {

            LoadData();
            LoadChucVu();
            LockInput();
            LoadComboRap();
            LoadTrangThai();
        }

        private void LoadData()
        {
            dgvNhanVien.DataSource = busNV.GetDanhSachNhanVien();
            dgvNhanVien.Columns["MaNV"].Visible = false;
        }

        private void LoadComboRap()
        {
            cboRap.DataSource = busNV.LayDanhSachRap();
            cboRap.DisplayMember = "TenRap";
            cboRap.ValueMember = "MaRap";
        }

        private void LoadChucVu()
        {
            var list = new List<object>()
            {
                new { Value = 2, Text = "Kế toán" },
                new { Value = 1, Text = "Nhân viên bán vé" },
                new { Value = 0, Text = "Nhân viên kho" },
                new { Value = 3, Text = "Nhân viên bán đồ ăn" },
            };

            cboChucVu.DataSource = list;
            cboChucVu.DisplayMember = "Text";
            cboChucVu.ValueMember = "Value";
            cboChucVu.SelectedIndex = -1;
        }

        private void LoadTrangThai()
        {
            var list = new List<object>()
            {
                new { Value = 0, Text = "Đã nghỉ" },
                new { Value = 1, Text = "Đang làm" },
                // thêm trạng thái khác nếu cần
            };

            cboTrangThai.DataSource = list;
            cboTrangThai.DisplayMember = "Text";
            cboTrangThai.ValueMember = "Value";
            cboTrangThai.SelectedIndex = -1;
        }
        private void LockInput()
        {
            txtMaNhanVien.Enabled = false;
            txtHoTen.Enabled = false;
            cboChucVu.Enabled = false;
            txtDienThoai.Enabled = false;
            txtDiaChi.Enabled = false;
            txtCCCD.Enabled = false;
            txtEmail.Enabled = false;
            txtMatKhau.Enabled = false;
            cboRap.Enabled = false;
            btnXacNhan.Enabled = false;
            cboTrangThai.Enabled = false;
        }

        private void UnlockInput()
        {
            txtMaNhanVien.Enabled = false;
            txtHoTen.Enabled = true;
            cboChucVu.Enabled = true;
            txtDienThoai.Enabled = true;
            txtDiaChi.Enabled = true;
            txtCCCD.Enabled = true;
            txtEmail.Enabled = true;
            txtMatKhau.Enabled = true;
            cboRap.Enabled = true;
            btnXacNhan.Enabled = true;
            cboTrangThai.Enabled = true;
        }

        private void ClearInput()
        {
            txtMaNhanVien.Clear();
            txtHoTen.Clear();
            txtDienThoai.Clear();
            txtDiaChi.Clear();
            txtCCCD.Clear();
            txtEmail.Clear();
            txtMatKhau.Clear();
            cboChucVu.SelectedIndex = -1;
            cboRap.SelectedIndex = -1;
        }

        private DTO_NhanVien GetInput()
        {
            try
            {
                string id = txtMaNhanVien.Text.Trim();
                string hoTen = txtHoTen.Text.Trim();
                string chucVu = cboChucVu.Text.Trim();
                string dienThoai = txtDienThoai.Text.Trim();
                string diaChi = txtDiaChi.Text.Trim();
                string cccd = txtCCCD.Text.Trim();
                string email = txtEmail.Text.Trim();
                string matKhau = txtMatKhau.Text.Trim();
                string trangThai = cboTrangThai.Text;
                int maRap = cboRap.SelectedValue != null ? (int)cboRap.SelectedValue : 0;

                // Regex kiểm tra hợp lệ
                Regex regexChu = new Regex(@"^[\p{L}\s]+$");
                Regex regexSo = new Regex(@"^[0-9]{9,11}$");
                Regex regexDiaChi = new Regex(@"^[\p{L}0-9\s,./-]+$");
                Regex regexCCCD = new Regex(@"^[0-9]{12}$");
                Regex regexEmail = new Regex(@"^[\w\-\.]+@([\w\-]+\.)+[\w\-]{2,4}$");

                if (string.IsNullOrWhiteSpace(hoTen) || !regexChu.IsMatch(hoTen))
                {
                    MessageBox.Show("Họ tên không hợp lệ!");
                    txtHoTen.Focus();
                    return null;
                }

                if (!regexSo.IsMatch(dienThoai))
                {
                    MessageBox.Show("Số điện thoại không hợp lệ!");
                    txtDienThoai.Focus();
                    return null;
                }

                if (string.IsNullOrWhiteSpace(diaChi) || !regexDiaChi.IsMatch(diaChi))
                {
                    MessageBox.Show("Địa chỉ không hợp lệ!");
                    txtDiaChi.Focus();
                    return null;
                }

                if (!regexCCCD.IsMatch(cccd))
                {
                    MessageBox.Show("CCCD phải gồm đúng 12 chữ số!");
                    txtCCCD.Focus();
                    return null;
                }

                if (!regexEmail.IsMatch(email))
                {
                    MessageBox.Show("Email không hợp lệ!");
                    txtEmail.Focus();
                    return null;
                }

                if (cboTrangThai.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn trạng thái.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboTrangThai.Focus();
                    return null;
                }

                if (string.IsNullOrWhiteSpace(matKhau))
                {
                    MessageBox.Show("Mật khẩu không được để trống!");
                    txtMatKhau.Focus();
                    return null;
                }
                string chucVuText = cboChucVu.Text;
                int ma = 0;
                if (action == "edit" && dgvNhanVien.SelectedRows.Count > 0)
                {
                    ma = (int)dgvNhanVien.SelectedRows[0].Cells["MaNV"].Value;
                }
                DTO_NhanVien nv = new DTO_NhanVien
                {
                    MaNV = ma,
                    NVID = id,
                    HoTen = hoTen,
                    ChucVu = chucVuText,
                    DienThoai = dienThoai,
                    DiaChi = diaChi,
                    CCCD = cccd,
                    Email = email,
                    MatKhau = matKhau,
                    TrangThai = trangThai,
                    MaRap = maRap
                };

                return nv;
            }
            catch
            {
                MessageBox.Show("Dữ liệu nhập không hợp lệ!");
                return null;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            UnlockInput();
            ClearInput();

            // Hiển thị mã tự động gợi ý
            txtMaNhanVien.Text = busNV.TaoMaNVIDTuDong();
            action = "add";
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            UnlockInput();
            action = "edit";
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa!");
                return;
            }

            int ma = (int)dgvNhanVien.SelectedRows[0].Cells["MaNV"].Value;
            string hoTen = dgvNhanVien.SelectedRows[0].Cells["HoTen"].Value.ToString();

            if (MessageBox.Show($"Bạn có chắc muốn xóa nhân viên:\n{hoTen}?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    if (busNV.Delete(ma))
                    {
                        MessageBox.Show("Xóa nhân viên thành công!", "Thành công",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                        ClearInput();
                    }
                }
                catch (SqlException ex)
                {
                    string errorMsg = "Không thể xóa nhân viên này vì đang được sử dụng ở:\n\n";

                    // Bắt lỗi FK cụ thể
                    if (ex.Message.Contains("FK_HopDong_NhanVien") || ex.Message.Contains("HopDong"))
                        errorMsg += "• Hợp đồng lao động\n";
                    if (ex.Message.Contains("FK_BangLuong_NhanVien") || ex.Message.Contains("BangLuong"))
                        errorMsg += "• Bảng lương\n";
                    if (ex.Message.Contains("FK_ChamCong_NhanVien") || ex.Message.Contains("ChamCong"))
                        errorMsg += "• Chấm công\n";
                    if (ex.Message.Contains("FK_HoaDonVe_NhanVien") || ex.Message.Contains("HoaDonVe"))
                        errorMsg += "• Hóa đơn vé\n";
                    if (ex.Message.Contains("FK_HoaDonDoAn_NhanVien") || ex.Message.Contains("HoaDonDoAn"))
                        errorMsg += "• Hóa đơn đồ ăn\n";
                    if (ex.Message.Contains("FK_PhieuNhap_NhanVien") || ex.Message.Contains("PhieuNhap"))
                        errorMsg += "• Phiếu nhập hàng\n";

                    // Nếu không khớp, hiện lỗi chung
                    if (errorMsg == "Không thể xóa nhân viên này vì đang được sử dụng ở:\n\n")
                    {
                        errorMsg = "Không thể xóa do ràng buộc dữ liệu. Vui lòng kiểm tra lại.\n\nChi tiết lỗi: " + ex.Message;
                    }
                    else
                    {
                        errorMsg += "\nVui lòng xóa hoặc cập nhật dữ liệu liên quan trước.";
                    }

                    MessageBox.Show(errorMsg, "Lỗi xóa nhân viên",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi không xác định: " + ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            var nv = GetInput();
            if (nv == null) return;

            if (action == "add")
            {
                if (busNV.Insert(nv))
                    MessageBox.Show("Thêm nhân viên thành công!");
                else
                    MessageBox.Show("Thêm thất bại!");
            }
            else if (action == "edit")
            {
                if (dgvNhanVien.SelectedRows.Count > 0)
                    nv.MaNV = (int)dgvNhanVien.SelectedRows[0].Cells["MaNV"].Value;

                if (busNV.Update(nv))
                    MessageBox.Show("Cập nhật thành công!");
                else
                    MessageBox.Show("Cập nhật thất bại!");
            }

            action = "";
            LoadData();
            LockInput();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ClearInput();
            LoadData();
        }



        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvNhanVien.Rows[e.RowIndex];
            try
            {
                txtMaNhanVien.Text = row.Cells["NVID"].Value.ToString();
                txtHoTen.Text = row.Cells["HoTen"].Value.ToString();
                var chucVuValue = row.Cells["ChucVu"].Value;
                if (chucVuValue != null && chucVuValue != DBNull.Value)
                {
                    if (int.TryParse(chucVuValue.ToString(), out int val))
                    {
                        cboChucVu.SelectedValue = val;
                    }
                    else
                    {

                        cboChucVu.Text = chucVuValue.ToString();
                    }
                }
                else
                {
                    cboChucVu.SelectedIndex = -1;
                }
                txtDienThoai.Text = row.Cells["DienThoai"].Value.ToString();
                txtDiaChi.Text = row.Cells["DiaChi"].Value.ToString();
                txtCCCD.Text = row.Cells["CCCD"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();
                txtMatKhau.Text = row.Cells["MatKhau"].Value.ToString();
                cboRap.Text = row.Cells["TenRap"].Value.ToString();
                cboTrangThai.Text = row.Cells["TrangThai"].Value.ToString();
            }
            catch { }
        }

        private void btnDangLam_Click(object sender, EventArgs e)
        {
            dgvNhanVien.DataSource = busNV.GetNhanVienTheoTrangThai("Đang làm");
            dgvNhanVien.Columns["MaNV"].Visible = false;
        }

        private void btnDaNghi_Click(object sender, EventArgs e)
        {
            dgvNhanVien.DataSource = busNV.GetNhanVienTheoTrangThai("Đã nghỉ");
            dgvNhanVien.Columns["MaNV"].Visible = false;
        }


    }
}
