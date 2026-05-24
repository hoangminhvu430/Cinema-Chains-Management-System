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
    public partial class Frm_HopDongLD : Form
    {
        private BUL_HopDong bul = new BUL_HopDong();
        private string action = "";
        public Frm_HopDongLD()
        {
            InitializeComponent();
        }

        private void Frm_HopDongLD_Load(object sender, EventArgs e)
        {
            LoadData();
            LoadComboNhanVien();
            LockInput();
        }

        private void LoadData()
        {
            dgvHopDong.DataSource = bul.GetDSHopDongs();
            dgvHopDong.Columns["MaNV"].Visible = false;
            dgvHopDong.Columns["MaHDLD"].Visible = false;
        }

        private void LoadComboNhanVien()
        {
            cboNV.DataSource = bul.LayDSNhanVien();
            cboNV.DisplayMember = "HoTen";
            cboNV.ValueMember = "MaNV";
        }

        private void LockInput()
        {
            txtMaNV.Enabled = false;
            txtMaHDong.Enabled = false;
            txtLuongCB.Enabled = false;
            txtPhuCap.Enabled = false;
            txtGhiChu.Enabled = false;
            cboNV.Enabled = false;
            dtpNgayHH.Enabled = false;
            dtpNgayKy.Enabled = false;
            rdoFullTime.Enabled = false;
            rdoPartTime.Enabled = false;
        }

        private void UnLockInput()
        {
            rdoPartTime.Enabled = true;
            rdoFullTime.Enabled = true;
            txtLuongCB.Enabled = true;
            txtPhuCap.Enabled = true;
            txtGhiChu.Enabled = true;
            cboNV.Enabled = true;
            dtpNgayHH.Enabled = true;
            dtpNgayKy.Enabled = true;
        }

        private void ClearInput()
        {
            txtMaNV.Clear();
            txtMaHDong.Clear();
            txtLuongCB.Clear();
            txtPhuCap.Clear();
            txtGhiChu.Clear();
            cboNV.SelectedIndex = -1;
            rdoFullTime.Checked = true;
        }

        private DTO_HopDong GetInput()
        {
            try
            {
                // Kiểm tra chọn nhân viên
                if (cboNV.SelectedIndex < 0)
                    throw new Exception("Vui lòng chọn nhân viên!");

                // Kiểm tra lương cơ bản
                if (string.IsNullOrWhiteSpace(txtLuongCB.Text))
                    throw new Exception("Vui lòng nhập lương cơ bản!");
                if (!decimal.TryParse(txtLuongCB.Text.Trim(), out decimal luongCB) || luongCB <= 0)
                    throw new Exception("Lương cơ bản phải là số dương!");

                // Kiểm tra phụ cấp (có thể bỏ trống, nhưng nếu có thì phải là số >= 0)
                decimal? phuCap = null;
                if (!string.IsNullOrWhiteSpace(txtPhuCap.Text))
                {
                    if (!decimal.TryParse(txtPhuCap.Text.Trim(), out decimal p) || p < 0)
                        throw new Exception("Phụ cấp phải là số không âm!");
                    phuCap = p;
                }

                // Kiểm tra ngày
                if (dtpNgayHH.Value <= dtpNgayKy.Value)
                    throw new Exception("Ngày hết hạn phải sau ngày ký!");

                // Ghi chú
                string ghiChu = txtGhiChu.Text.Trim();
                if (ghiChu.Length > 200)
                    throw new Exception("Ghi chú không được vượt quá 200 ký tự!");
                if (string.IsNullOrWhiteSpace(ghiChu))
                    throw new Exception("Ghi chú không được rỗng!");

                // Lấy loại hợp đồng
                string loaiHD = rdoFullTime.Checked ? "Toàn thời gian" : "Bán thời gian";
                int ma = 0;
                if (action == "edit" && dgvHopDong.SelectedRows.Count > 0)
                {
                    ma = (int)dgvHopDong.SelectedRows[0].Cells["MaNV"].Value;
                }
                // Tạo DTO
                var dto = new DTO_HopDong
                {
                    MaHDLD = ma,
                    HDID = txtMaHDong.Text.Trim(),
                    MaNV = Convert.ToInt32(cboNV.SelectedValue),
                    LoaiHopDong = loaiHD,
                    NgayKy = dtpNgayKy.Value,
                    NgayHetHan = dtpNgayHH.Value,
                    LuongCB = luongCB,
                    PhuCap = phuCap,
                    GhiChu = ghiChu
                };

                return dto;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            ClearInput();
            UnLockInput();
            action = "add";
            txtMaHDong.Text = bul.TaoMaHDIDTuDong();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            UnLockInput();
            action = "edit";
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvHopDong.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn hợp đồng cần xóa!");
                return;
            }

            int maHD = Convert.ToInt32(dgvHopDong.CurrentRow.Cells["MaHDLD"].Value);
            if (MessageBox.Show("Bạn có chắc muốn xóa hợp đồng này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (bul.Delete(maHD))
                {
                    MessageBox.Show("Xóa thành công!");
                    LoadData();
                    ClearInput();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại!");
                }
            }
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            var hd = GetInput();
            if (hd == null) return;

            if (action == "add")
            {
                // Kiểm tra nếu nhân viên đã có hợp đồng rồi
                var danhSach = bul.GetDSHopDongs();
                bool tonTai = danhSach.Any(x => x.MaNV == hd.MaNV);

                if (tonTai)
                {
                    MessageBox.Show("Nhân viên này đã có hợp đồng! Không thể thêm hợp đồng mới.",
                                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Nếu chưa có thì thêm
                if (bul.Insert(hd))
                    MessageBox.Show("Thêm hợp đồng thành công!");
                else
                    MessageBox.Show("Thêm hợp đồng thất bại!");
            }
            else if (action == "edit")
            {
                if (dgvHopDong.SelectedRows.Count > 0)
                    hd.MaHDLD = (int)dgvHopDong.SelectedRows[0].Cells["MaHDLD"].Value;

                if (bul.Update(hd))
                    MessageBox.Show("Cập nhật hợp đồng thành công!");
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
        }

        private void dgvHopDong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvHopDong.Rows[e.RowIndex];
            try
            {
                txtMaHDong.Text = row.Cells["HDID"].Value?.ToString();
                txtMaNV.Text = row.Cells["NVID"].Value?.ToString();

                var tenNVValue = row.Cells["TenNV"].Value;
                if (tenNVValue != null && tenNVValue != DBNull.Value)
                {
                    cboNV.Text = tenNVValue.ToString();
                }
                else
                {
                    cboNV.SelectedIndex = -1;
                }


                var loaiValue = row.Cells["LoaiHopDong"].Value?.ToString();
                if (!string.IsNullOrEmpty(loaiValue))
                {
                    if (loaiValue.Contains("Toàn"))
                        rdoFullTime.Checked = true;
                    else
                        rdoPartTime.Checked = true;
                }
                else
                {
                    rdoFullTime.Checked = false;
                    rdoPartTime.Checked = false;
                }


                if (DateTime.TryParse(row.Cells["NgayKy"].Value?.ToString(), out DateTime ngayKy))
                    dtpNgayKy.Value = ngayKy;
                if (DateTime.TryParse(row.Cells["NgayHetHan"].Value?.ToString(), out DateTime ngayHH))
                    dtpNgayHH.Value = ngayHH;


                txtLuongCB.Text = row.Cells["LuongCB"].Value?.ToString();
                txtPhuCap.Text = row.Cells["PhuCap"].Value?.ToString();
                txtGhiChu.Text = row.Cells["GhiChu"].Value?.ToString();
            }
            catch
            {
                MessageBox.Show("Không thể hiển thị dữ liệu của dòng được chọn!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
