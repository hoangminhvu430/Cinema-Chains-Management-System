using BUL;
using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Cinema_Chains
{
    public partial class Frm_BangLuong : Form
    {
        private readonly BUL_BangLuong bulBL = new BUL_BangLuong();
        private readonly BUS_NhanVien busNV = new BUS_NhanVien();

        public Frm_BangLuong()
        {
            InitializeComponent();
            btnIn.Click += btnIn_Click;
        }

        private void Frm_BangLuong_Load(object sender, EventArgs e)
        {
            LoadNhanVien();

            // mặc định tháng hiện tại
            dtpThang.Value = DateTime.Today;

            // tự động tạo và tính bảng lương cho tháng hiện tại nếu chưa có, rồi hiển thị
            EnsureAndLoadPayrollForCurrentMonth();
        }

        private void EnsureAndLoadPayrollForCurrentMonth()
        {
            int thang = dtpThang.Value.Month;
            int nam = dtpThang.Value.Year;

            bulBL.TinhVaLuuTheoThang(thang, nam);
            LoadData();
        }

        private void LoadNhanVien()
        {
            var list = busNV.GetDanhSachNhanVien();
            cboNhanVien.DataSource = list;
            cboNhanVien.DisplayMember = "HoTen";
            cboNhanVien.ValueMember = "MaNV";
            cboNhanVien.SelectedIndex = -1;
        }

        private void LoadData()
        {
            int thang = dtpThang.Value.Month;
            int nam = dtpThang.Value.Year;

            var list = bulBL.LayTheoThang(thang, nam) ?? new List<DTO_BangLuong>();
            dgvBangLuong.DataSource = list;

            // Format và ẩn cột không cần thiết
            if (dgvBangLuong.Columns["MaLuong"] != null) dgvBangLuong.Columns["MaLuong"].Visible = false;
            if (dgvBangLuong.Columns["MaNV"] != null) dgvBangLuong.Columns["MaNV"].Visible = false;
            if (dgvBangLuong.Columns["BLID"] != null) dgvBangLuong.Columns["BLID"].Visible = false;
            // SHOW NVID column if exists
            if (dgvBangLuong.Columns["NVID"] != null) dgvBangLuong.Columns["NVID"].Visible = true;

            if (dgvBangLuong.Columns["LuongTong"] != null)
            {
                dgvBangLuong.Columns["LuongTong"].DefaultCellStyle.Format = "N0";
                dgvBangLuong.Columns["LuongTong"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvBangLuong.Columns["LuongTong"].HeaderText = "Lương (VNĐ)";
            }

            if (dgvBangLuong.Columns["TongSoGioLam"] != null)
                dgvBangLuong.Columns["TongSoGioLam"].HeaderText = "Tổng giờ";

            if (dgvBangLuong.Columns["TongGioTangCa"] != null)
                dgvBangLuong.Columns["TongGioTangCa"].HeaderText = "Giờ tăng ca";

            if (dgvBangLuong.Columns["TenNV"] != null)
                dgvBangLuong.Columns["TenNV"].HeaderText = "Nhân viên";

            dgvBangLuong.AutoResizeColumns();
            
        }

        private void UpdateMaNV()
        {
            try
            {
                if (cboNhanVien.SelectedItem is DTO_NhanVien nv)
                    lbMaNV.Text = nv.NVID;
                else
                    lbMaNV.Text = string.Empty;
            }
            catch
            {
                lbMaNV.Text = string.Empty;
            }
        }

        private void btnTinhLuong_Click(object sender, EventArgs e)
        {
            // Tính lại toàn bộ bảng lương cho tháng đang chọn và load lại
            int thang = dtpThang.Value.Month;
            int nam = dtpThang.Value.Year;
            bool ok = bulBL.TinhVaLuuTheoThang(thang, nam);
            if (ok)
            {
                MessageBox.Show("Tính lương và lưu thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            else
            {
                MessageBox.Show("Tính lương thất bại", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            cboNhanVien.SelectedIndex = -1;
            lbMaNV.Text = string.Empty;
            LoadData();
        }

        private void dgvBangLuong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var dto = dgvBangLuong.Rows[e.RowIndex].DataBoundItem as DTO_BangLuong;
            if (dto == null) return;

            // Chọn nhân viên tương ứng
            try { cboNhanVien.SelectedValue = dto.MaNV; } catch { }
            lbMaNV.Text = dto.NVID ?? string.Empty;

            // Hiển thị tóm tắt
            txtSoNgayCong.Text = dto.SoNgayCong.ToString();
            lbTongTien.Text = dto.LuongTong.ToString("N0") + " đ";
        }

        private void cboNhanVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateMaNV();

            // Khi chọn nhân viên, có thể cuộn đến dòng tương ứng
            if (cboNhanVien.SelectedItem is DTO_NhanVien nv)
            {
                for (int i = 0; i < dgvBangLuong.Rows.Count; i++)
                {
                    var rowDto = dgvBangLuong.Rows[i].DataBoundItem as DTO_BangLuong;
                    if (rowDto != null && rowDto.MaNV == nv.MaNV)
                    {
                        dgvBangLuong.ClearSelection();
                        dgvBangLuong.Rows[i].Selected = true;
                        dgvBangLuong.FirstDisplayedScrollingRowIndex = i;

                        txtSoNgayCong.Text = rowDto.SoNgayCong.ToString();
                        lbTongTien.Text = rowDto.LuongTong.ToString("N0") + " đ";
                        break;
                    }
                }
            }
        }

        private void dtpThang_ValueChanged(object sender, EventArgs e)
        {
            EnsureAndLoadPayrollForCurrentMonth();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            // Cho phép lưu sửa thủ công: lấy dòng hiện tại và lưu DTO
            if (dgvBangLuong.CurrentRow == null) return;
            var dto = dgvBangLuong.CurrentRow.DataBoundItem as DTO_BangLuong;
            if (dto == null) return;

            // Lưu trực tiếp (giả sử người dùng sửa thông qua DataGridView)
            var dal = new DAL_BangLuong();
            if (dal.LuuBangLuong(dto))
            {
                MessageBox.Show("Lưu thay đổi thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            else
            {
                MessageBox.Show("Lưu thất bại", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            var frmReport = new Frm_TraCuuBangLuong();
            frmReport.ShowDialog();
        }

      
    }
}
