using BUL;
using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Cinema_Chains
{
    public partial class Frm_QuanLyLichChieu : Form
    {
        private BUL_LichChieu bulLichChieu = new BUL_LichChieu();
        private BUL_Phim bulPhim = new BUL_Phim();
        private BUL_Phong bulPhong = new BUL_Phong();
        private Bul_LichChieu_Full bul_LichChieu_Full = new Bul_LichChieu_Full();
        private readonly Cinema_ChainsDataContext db = dal_KetNoi.GetDataContext();
        private string action = "";
        public Frm_QuanLyLichChieu()
        {
            InitializeComponent();
        }

        private void Frm_QuanLyLichChieu_Load(object sender, EventArgs e)
        {
            LoadPhim();
            LoadPhong();
            LoadData();
            LockInput();
            LoadTrangThai();
            LoadTheLoai();
        }

        private void LoadData()
        {
            dgvLichChieu.DataSource = bulLichChieu.GetAll();
            dgvLichChieu.Columns["MaLichChieu"].Visible = false;
            dgvLichChieu.Columns["gioBatDau"].DefaultCellStyle.Format = "hh:mm tt";
            dgvLichChieu.Columns["gioKetThuc"].DefaultCellStyle.Format = "hh:mm tt";
        }

        private void LoadPhim()
        {
            var dsPhim = bulPhim.LayDanhSachPhim();
            cboPhim.DataSource = dsPhim;
            cboPhim.DisplayMember = "TenPhim";
            cboPhim.ValueMember = "MaPhim";
        }

        private void LoadPhong()
        {
            var dsPhong = bulPhong.GetAll();
            cboPhong.DataSource = dsPhong;
            cboPhong.DisplayMember = "TenPhong";
            cboPhong.ValueMember = "MaPhong";
        }

        private void LoadTrangThai()
        {
            var list = new List<object>()
            {
                new { Value = 1, Text = "Còn vé" },
                new { Value = 0, Text = "Hết vé" },
                // thêm trạng thái khác nếu cần
            };

            cboTrangThai.DataSource = list;
            cboTrangThai.DisplayMember = "Text";
            cboTrangThai.ValueMember = "Value";
            cboTrangThai.SelectedIndex = -1;
        }

        private void LoadTheLoai()
        {
            var theLoai = db.TheLoais
                .Select(tl => new { tl.MaTheLoai, tl.TenTheLoai })
                .OrderBy(tl => tl.TenTheLoai)
                .ToList();

            // Thêm "Tất cả"
            theLoai.Insert(0, new { MaTheLoai = 0, TenTheLoai = "-- Tất cả thể loại --" });

            cboTheLoai.DataSource = theLoai;
            cboTheLoai.DisplayMember = "TenTheLoai";
            cboTheLoai.ValueMember = "MaTheLoai";
            cboTheLoai.SelectedIndex = 0;
        }
        private void LockInput()
        {
            cboPhim.Enabled = false;
            cboPhong.Enabled = false;
            txt_lichChieuID.Enabled = false;
            dtpNgayChieu.Enabled = false;
            dtpGioBatDau.Enabled = false;
            dtpGioKetThuc.Enabled = false;
            cboTrangThai.Enabled = false;
            txtGiaVe.Enabled = false;

            btnXacNhan.Enabled = false;
        }

        private void UnlockInput()
        {
            cboPhim.Enabled = true;
            cboPhong.Enabled = true;
            txt_lichChieuID.Enabled = true;
            dtpNgayChieu.Enabled = true;
            dtpGioBatDau.Enabled = true;
            dtpGioKetThuc.Enabled = true;
            cboTrangThai.Enabled = true;
            txtGiaVe.Enabled = true;

            btnXacNhan.Enabled = true;
        }

        private void ClearInput()
        {
            cboPhim.SelectedIndex = -1;
            cboPhong.SelectedIndex = -1;
            txt_lichChieuID.Clear();
            cboTrangThai.SelectedIndex = -1;
            txtGiaVe.Clear();
        }

        private DTO_LichChieu GetInput()
        {
            try
            {
                // Lấy và trim
                var phimSelected = cboPhim.SelectedValue;
                var phongSelected = cboPhong.SelectedValue;
                string trangThai = cboTrangThai.Text;
                string lcId = txt_lichChieuID.Text?.Trim() ?? "";
                string giaVeText = txtGiaVe.Text?.Trim() ?? "";

                // Kiểm tra Selection của combobox
                if (phimSelected == null || Convert.ToInt32(phimSelected) <= 0)
                {
                    MessageBox.Show("Vui lòng chọn phim.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboPhim.Focus();
                    return null;
                }
                if (phongSelected == null || Convert.ToInt32(phongSelected) <= 0)
                {
                    MessageBox.Show("Vui lòng chọn phòng.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboPhong.Focus();
                    return null;
                }

                // Kiểm tra rỗng
                if (string.IsNullOrWhiteSpace(lcId))
                {
                    MessageBox.Show("Mã lịch chiếu không được để trống.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txt_lichChieuID.Focus();
                    return null;
                }

                // Regex: chỉ cho phép chữ cái, số, gạch dưới, gạch ngang
                Regex rLcId = new Regex(@"^[a-zA-Z0-9_-]+$");
                if (!rLcId.IsMatch(lcId))
                {
                    MessageBox.Show("Mã lịch chiếu không được chứa ký tự đặc biệt. Chỉ được dùng chữ, số, '-' hoặc '_'.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txt_lichChieuID.Focus();
                    return null;
                }

                DateTime ngay = dtpNgayChieu.Value.Date;
                DateTime nowDate = DateTime.Now.Date;
                if (action == "add" && ngay < nowDate)
                {
                    MessageBox.Show("Ngày chiếu phải là tương lai!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dtpNgayChieu.Focus();
                    return null;
                }
                else if (action == "edit" && ngay < nowDate)
                {
                    MessageBox.Show("Bạn đang chỉnh sửa lịch chiếu trong quá khứ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                DateTime gioBD = dtpGioBatDau.Value;
                DateTime gioKT = dtpGioKetThuc.Value;
                // So sánh chỉ theo TimeOfDay nếu user dùng same datepicker cho both
                if (gioBD.TimeOfDay >= gioKT.TimeOfDay)
                {
                    MessageBox.Show("Giờ bắt đầu phải nhỏ hơn giờ kết thúc.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dtpGioBatDau.Focus();
                    return null;
                }

                // Kiểm tra trạng thái (không rỗng, không toàn khoảng trắng, không ký tự lạ)
                if (cboTrangThai.SelectedValue == null || Convert.ToInt32(phongSelected) <= 0)
                {
                    MessageBox.Show("Vui lòng chọn trạng thái.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboPhong.Focus();
                    return null;
                }


                // Kiểm tra Giá vé (sử dụng TryParse an toàn)
                if (string.IsNullOrWhiteSpace(giaVeText))
                {
                    MessageBox.Show("Giá vé không được để trống.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtGiaVe.Focus();
                    return null;
                }

                if (string.IsNullOrWhiteSpace(giaVeText))
                {
                    MessageBox.Show("Giá vé không được để trống.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtGiaVe.Focus();
                    return null;
                }

                if (!Regex.IsMatch(giaVeText, @"^\d+([.,]\d{1,2})?$"))
                {
                    MessageBox.Show("Giá vé chỉ được nhập số, ví dụ: 50000 hoặc 50.000", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtGiaVe.Focus();
                    return null;
                }

                // Kiểm tra giá vé chỉ gồm tối đa 6 chữ số
                if (!Regex.IsMatch(giaVeText, @"^\d{1,6}$"))
                {
                    MessageBox.Show("Giá vé chỉ được nhập số và tối đa 6 chữ số (ví dụ: 50000).",
                        "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtGiaVe.Focus();
                    return null;
                }

                decimal giaVe = decimal.Parse(giaVeText.Replace(",", "."), CultureInfo.InvariantCulture);

                if (giaVe < 0)
                {
                    MessageBox.Show("Giá vé phải lớn hơn hoặc bằng 0.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtGiaVe.Focus();
                    return null;
                }

                string trangThaiText = cboTrangThai.Text;
                int ma = 0;
                if (action == "edit" && dgvLichChieu.SelectedRows.Count > 0)
                {
                    ma = (int)dgvLichChieu.SelectedRows[0].Cells["MaLichChieu"].Value;
                }
                DTO_LichChieu a = new DTO_LichChieu(
                    ma,
                    (int)cboPhim.SelectedValue,
                    (int)cboPhong.SelectedValue,
                    txt_lichChieuID.Text,
                    dtpNgayChieu.Value,
                    dtpGioBatDau.Value,
                    dtpGioKetThuc.Value,
                    trangThaiText,
                    decimal.Parse(txtGiaVe.Text)
                );


                if (bulLichChieu.KiemTraTrungLich(a))
                {
                    MessageBox.Show("Trùng lịch!!");
                    return null;
                }
                return a;

            }
            catch
            {
                MessageBox.Show("Vui lòng nhập đầy đủ và đúng định dạng dữ liệu!");
                return null;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            UnlockInput();
            ClearInput();
            action = "add";
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            UnlockInput();
            action = "edit";
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvLichChieu.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa!");
                return;
            }

            int ma = (int)dgvLichChieu.SelectedRows[0].Cells["maLichChieu"].Value;
            if (MessageBox.Show("Bạn có chắc muốn xóa lịch chiếu này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (bulLichChieu.Delete(ma))
                    MessageBox.Show("Xóa thành công!");
                else
                    MessageBox.Show("Xóa thất bại!");
                LoadData();
            }
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            var lich = GetInput();
            DateTime ngay = dtpNgayChieu.Value.Date;
            DateTime nowDate = DateTime.Now.Date;
            if (lich == null) return;

            if (action == "add")
            {
                if (bulLichChieu.Insert(lich))
                    MessageBox.Show("Thêm lịch chiếu thành công!");
                else
                    MessageBox.Show("Thêm thất bại!");
            }
            else if (action == "edit")
            {
                if (dgvLichChieu.SelectedRows.Count > 0)
                    lich.maLichChieu = (int)dgvLichChieu.SelectedRows[0].Cells["maLichChieu"].Value;

                if (bulLichChieu.Update(lich))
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
            LockInput();
            action = "";
        }

        private void dgvLichChieu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Nếu click vào tiêu đề cột thì bỏ qua
            if (e.RowIndex < 0)
                return;

            // Chọn nguyên dòng
            dgvLichChieu.Rows[e.RowIndex].Selected = true;

            // Lấy dòng hiện tại
            var row = dgvLichChieu.Rows[e.RowIndex];

            try
            {
                // Lấy dữ liệu và gán vào control
                cboPhim.SelectedValue = Convert.ToInt32(row.Cells["MaPhim"].Value);
                cboPhong.SelectedValue = Convert.ToInt32(row.Cells["MaPhong"].Value);
                txt_lichChieuID.Text = row.Cells["lichChieuID"].Value.ToString();

                dtpNgayChieu.Value = Convert.ToDateTime(row.Cells["NgayChieu"].Value);
                dtpGioBatDau.Value = Convert.ToDateTime(row.Cells["GioBatDau"].Value);
                dtpGioKetThuc.Value = Convert.ToDateTime(row.Cells["GioKetThuc"].Value);

                txtGiaVe.Text = row.Cells["GiaVe"].Value.ToString();
                var trangThaiValue = row.Cells["TrangThai"].Value;
                if (trangThaiValue != null && trangThaiValue != DBNull.Value)
                {
                    // Nếu cột TrangThai trong DB là int
                    if (int.TryParse(trangThaiValue.ToString(), out int val))
                    {
                        cboTrangThai.SelectedValue = val;
                    }
                    else
                    {
                        // Nếu là chuỗi (VD: "Hoạt động", "Hủy")
                        cboTrangThai.Text = trangThaiValue.ToString();
                    }
                }
                else
                {
                    cboTrangThai.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể hiển thị dữ liệu: " + ex.Message);
            }
        }

        private void cboTheLoai_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboTheLoai.SelectedValue == null) return;

            int maTheLoai = 0;
            if (int.TryParse(cboTheLoai.SelectedValue.ToString(), out int val))
                maTheLoai = val;

            var ds = bul_LichChieu_Full.LayLichChieu_TheoTheLoai(maTheLoai > 0 ? maTheLoai : (int?)null);

            dgvLichChieu.DataSource = ds;
            dgvLichChieu.Columns["MaLichChieu"].Visible = false;

            // Định dạng giờ
            if (dgvLichChieu.Columns["GioBatDau"] != null)
                dgvLichChieu.Columns["GioBatDau"].DefaultCellStyle.Format = "hh:mm tt";
            if (dgvLichChieu.Columns["GioKetThuc"] != null)
                dgvLichChieu.Columns["GioKetThuc"].DefaultCellStyle.Format = "hh:mm tt";
        }
    }
}


