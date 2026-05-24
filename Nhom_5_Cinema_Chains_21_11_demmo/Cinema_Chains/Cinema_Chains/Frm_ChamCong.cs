using BUL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Cinema_Chains
{
    public partial class Frm_ChamCong : Form
    {
        BUL_ChamCong bul_ChamCong = new BUL_ChamCong();
        BUS_NhanVien bus_NV = new BUS_NhanVien();
        private string action = "";
        private bool isUpdating = false;

        public Frm_ChamCong()
        {
            InitializeComponent();
        }

        private void Frm_ChamCong_Load(object sender, EventArgs e)
        {
            LoadCaLam();
            LoadNhanVien();
            LoadTrangThai();
            dtpNgay.Value = DateTime.Now.Date;
            LoadChamCongTheoNgay(dtpNgay.Value);
            LockInput();
            UpdateMaNhanVien();
        }

        private void LoadCaLam()
        {
            var listCa = new List<string> { "Sáng", "Chiều", "Tối", "Fulltime" };
            cboCaLam.DataSource = listCa;
            cboCaLam.SelectedIndex = -1;
        }

        private void UpdateMaNhanVien()
        {
            if (cboNhanVien.SelectedItem is DTO_NhanVien nv)
            {
                lbMaNV.Text = nv.NVID;   // Hiển thị NVID
            }
            else
            {
                lbMaNV.Text = "";
            }
        }

        private void LoadNhanVien()
        {
            cboNhanVien.DataSource = bus_NV.GetDanhSachNhanVien();
            cboNhanVien.DisplayMember = "HoTen";
            cboNhanVien.ValueMember = "MaNV";
            cboNhanVien.SelectedIndex = -1;
        }

        private void LoadTrangThai()
        {
            List<string> listTrangThai = new List<string>
                {
                    "Có mặt",
                    "Vắng",
                    "Nghỉ có phép",
                    "Nghỉ không phép"
                };

            cboTrangThai.DataSource = listTrangThai;
            cboTrangThai.SelectedIndex = -1;
        }

        private void LoadChamCongTheoNgay(DateTime ngay)
        {
            var ds = bul_ChamCong.LayDanhSachTheoNgay(ngay.Date);
            dgvChamCong.DataSource = ds;

            // Ẩn các cột không cần thiết
            if (dgvChamCong.Columns["MaCC"] != null) dgvChamCong.Columns["MaCC"].Visible = false;
            if (dgvChamCong.Columns["MaNV"] != null) dgvChamCong.Columns["MaNV"].Visible = false;
            if (dgvChamCong.Columns["CCID"] != null) dgvChamCong.Columns["CCID"].Visible = false;

            dgvChamCong.ClearSelection();
        }

        private void LockInput()
        {
            cboCaLam.Enabled = false;
            cboTrangThai.Enabled = false;
            btnXacNhan.Enabled = false;
        }

        private void UnlockInput()
        {
            cboCaLam.Enabled = true;
            cboNhanVien.Enabled = true;
            cboTrangThai.Enabled = true;
            btnXacNhan.Enabled = true;
        }

        private void ClearInput()
        {
            cboCaLam.SelectedIndex = -1;
            cboNhanVien.SelectedIndex = -1;
            cboTrangThai.SelectedIndex = -1;
            numericUpDown1.Value = 0;
            numericUpDown2.Value = 0;
        }

        private void cboCaLam_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvChamCong.CurrentRow == null) return;
            UnlockInput();
            isUpdating = true;
            action = "edit";

            var dto = dgvChamCong.CurrentRow.DataBoundItem as DTO_ChamCong;
            if (dto != null)
            {
                // chọn nhân viên trong combobox
                cboNhanVien.SelectedValue = dto.MaNV;
                cboTrangThai.Text = dto.TrangThai;
                cboCaLam.Text = dto.CaLam;
                numericUpDown1.Value = (decimal)dto.TongGioTangCa;
                numericUpDown2.Value = dto.TongPhutTre;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvChamCong.CurrentRow == null) return;
            var dto = dgvChamCong.CurrentRow.DataBoundItem as DTO_ChamCong;
            if (dto == null) return;

            var r = MessageBox.Show("Bạn có muốn xóa bản ghi chấm công này?", "Xác nhận", MessageBoxButtons.YesNo);
            if (r == DialogResult.Yes)
            {
                bool ok = bul_ChamCong.Xoa(dto.MaCC);
                if (ok)
                {
                    MessageBox.Show("Xóa thành công", "Thông báo");
                    LoadChamCongTheoNgay(dtpNgay.Value);
                    ClearInput();
                    LockInput();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại", "Lỗi");
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ClearInput();
            LoadChamCongTheoNgay(dtpNgay.Value);
            LockInput();
            action = "";
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            if (cboNhanVien.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên", "Thông báo");
                return;
            }

            var selectedNV = cboNhanVien.SelectedItem as DTO_NhanVien;
            if (selectedNV == null) return;

            // nếu đang edit thì cập nhật bản ghi chọn
            if (isUpdating && dgvChamCong.CurrentRow != null)
            {
                var dto = dgvChamCong.CurrentRow.DataBoundItem as DTO_ChamCong;
                if (dto == null) return;

                dto.TrangThai = cboTrangThai.Text;
                dto.CaLam = cboCaLam.Text;
                dto.TongGioTangCa = (float)numericUpDown1.Value;
                dto.TongPhutTre = (int)numericUpDown2.Value;

                bool ok = bul_ChamCong.CapNhat(dto);
                if (ok)
                {
                    MessageBox.Show("Cập nhật thành công", "Thông báo");
                    LoadChamCongTheoNgay(dtpNgay.Value);
                    ClearInput();
                    LockInput();
                    isUpdating = false;
                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại", "Lỗi");
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn bản ghi để sửa (bấm Sửa trước)", "Thông báo");
            }
        }

        private void dgvChamCong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var dto = dgvChamCong.Rows[e.RowIndex].DataBoundItem as DTO_ChamCong;
            if (dto == null) return;

            cboNhanVien.SelectedValue = dto.MaNV;
            cboTrangThai.Text = dto.TrangThai;
            cboCaLam.Text = dto.CaLam;
            numericUpDown1.Value = (decimal)dto.TongGioTangCa;
            numericUpDown2.Value = dto.TongPhutTre;
        }

        private void dtpNgay_ValueChanged(object sender, EventArgs e)
        {
            // khi đổi ngày, tự động tạo danh sách chấm công cho ngày đó và load
            bul_ChamCong.TaoDanhSachTheoNgay(dtpNgay.Value.Date);
            LoadChamCongTheoNgay(dtpNgay.Value);
        }

        private void cboNhanVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateMaNhanVien();
        }

        private void btnTatCa_Click(object sender, EventArgs e)
        {
            // Hiển thị tất cả nhân viên trong dgv theo ngày
            LoadChamCongTheoNgay(dtpNgay.Value);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
