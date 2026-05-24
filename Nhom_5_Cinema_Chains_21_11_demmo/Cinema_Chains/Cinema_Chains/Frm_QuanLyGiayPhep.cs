using BUL;
using DAL;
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
    public partial class Frm_QuanLyGiayPhep : Form
    {
        public Frm_QuanLyGiayPhep()
        {
            InitializeComponent();
        }
        private int maGiayPhep;
        private string currentAction = "";

        BUL_GiayPhep bul = new BUL_GiayPhep();
        BUL_Phim bulPhim = new BUL_Phim();
        BUL_NhaPhanPhoi bulNhaPP = new BUL_NhaPhanPhoi();


        // Hàm tạo mã giấy phép tự động
        private string TaoSoGiayPhepTuDong()
        {
            string str = "GP";
            int soMoi = 1;
            try
            {
                int maxSo = 0;
                // Tìm số lớn nhất
                for (int i = 0; i < dgvGiayPhep.Rows.Count; i++)
                {
                    if (dgvGiayPhep.Rows[i].Cells["SoGiayPhep"].Value != null)
                    {
                        string ma = dgvGiayPhep.Rows[i].Cells["SoGiayPhep"].Value.ToString();
                        if (ma.StartsWith(str))
                        {
                            // lấy phần số
                            string so = ma.Substring(str.Length);
                            int soHienTai;
                            if (int.TryParse(so, out soHienTai))
                            {
                                if (soHienTai > maxSo)
                                    maxSo = soHienTai;
                            }
                        }
                    }
                }
                soMoi = maxSo + 1;
            }
            catch
            {
                soMoi = 1;
            }

            return str + soMoi.ToString("D3");
        }


        private void Clear()
        {
            // Khóa các control
            cboCoQuanCap.Enabled = dtpNgayCap.Enabled =
                dtpHanSuDung.Enabled = cboMaNCC.Enabled = cboMaPhim.Enabled = false;
            btnXacNhan.Enabled = false;

            // Xóa nội dung
            txtSoGiayPhep.Text = string.Empty;
            cboCoQuanCap.Text = string.Empty;
            dtpNgayCap.ResetText();
            dtpHanSuDung.ResetText();


            // Reset combobox về vị trí đầu
            cboCoQuanCap.SelectedIndex = 0;
            cboMaPhim.SelectedIndex = 0;
            cboMaNCC.SelectedIndex = 0;

            // Đặt lại màu nút
            btnThem.BackColor = btnSua.BackColor = Color.Gainsboro;
        }

        // Hàm load dữ liệu ban đầu của form:
        private void LoadThongTinGiayPhep()
        {


            dgvGiayPhep.DataSource = bul.LayDanhSachGiayPhep();

            // Ẩn các cột mã không cần hiển thị
            dgvGiayPhep.Columns["MaPhim"].Visible = false;
            dgvGiayPhep.Columns["MaNPP"].Visible = false;
            dgvGiayPhep.Columns["MaGiayPhep"].Visible = false;

            // Đổ dữ liệu phim vào combobox
            cboMaPhim.DataSource = bulPhim.LayDanhSachPhim();
            cboMaPhim.DisplayMember = "TenPhim";
            cboMaPhim.ValueMember = "MaPhim";

            // Đổ dữ liệu nhà phân phối vào combobox
            cboMaNCC.DataSource = bulNhaPP.LayDanhSachNhaPhanPhoi();
            cboMaNCC.DisplayMember = "TenNPP";
            cboMaNCC.ValueMember = "MaNPP";

            Clear();
        }

        private void Frm_QuanLyGiayPhep_Load(object sender, EventArgs e)
        {
            cboCoQuanCap.Items.AddRange(new string[]
                {
                "Cục Điện Ảnh Việt Nam",
                "Bộ Văn Hóa, Thể Thao và Du Lịch",
                "Sở Văn Hóa và Thể Thao TP. Hồ Chí Minh",
                "Sở Văn Hóa và Thể Thao Hà Nội",
                "Hội đồng Trung ương thẩm định phim truyện",
                "Trung tâm Chiếu phim Quốc gia",
                "Công ty TNHH CJ CGV Việt Nam",
                "Công ty BHD (Hãng phim Việt Nam)",
                "Galaxy Distribution",
                "Lotte Entertainment Việt Nam"
                });


            LoadThongTinGiayPhep();
        }

        private void dgvGiayPhep_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int dong = e.RowIndex;

            if (dong >= 0)
            {
                maGiayPhep = int.Parse(dgvGiayPhep.Rows[dong].Cells[0].Value.ToString());
                txtSoGiayPhep.Text = dgvGiayPhep.Rows[dong].Cells[1].Value.ToString();
                dtpNgayCap.Text = dgvGiayPhep.Rows[dong].Cells[2].Value.ToString();
                dtpHanSuDung.Text = dgvGiayPhep.Rows[dong].Cells[3].Value.ToString();
                cboCoQuanCap.Text = dgvGiayPhep.Rows[dong].Cells[4].Value.ToString();
                cboMaPhim.SelectedValue = dgvGiayPhep.Rows[dong].Cells[5].Value;
                cboMaNCC.SelectedValue = dgvGiayPhep.Rows[dong].Cells[7].Value;
            }
        }

        // Nút làm mới form 
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            Clear();
        }

        // Nút thêm giấy phép mới - Mở khóa các controll
        private void btnThem_Click(object sender, EventArgs e)
        {
            currentAction = "THEM";
            // Mở khóa các control
            cboCoQuanCap.Enabled = dtpNgayCap.Enabled =
                dtpHanSuDung.Enabled = cboMaNCC.Enabled =
                cboMaPhim.Enabled = btnXacNhan.Enabled = true;

            btnThem.BackColor = Color.LightGreen;
            btnSua.BackColor = Color.Gainsboro;
        }

        // Nút sửa thông tin giấy phép 
        private void btnSua_Click(object sender, EventArgs e)
        {
            currentAction = "SUA";
            if (txtSoGiayPhep.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng chọn một giấy phép để chỉnh sửa");
                return;
            }

            // Mở khóa các control cho phép chỉnh sửa
            cboCoQuanCap.Enabled = dtpNgayCap.Enabled =
                dtpHanSuDung.Enabled = cboMaNCC.Enabled =
                cboMaPhim.Enabled = btnXacNhan.Enabled = true;

            btnSua.BackColor = Color.LightGreen;
            btnThem.BackColor = Color.Gainsboro;
        }

        // Nút xóa giấy phép 
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtSoGiayPhep.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng chọn một giấy phép để Xóa");
                return;
            }

            int maGiayPhep = int.Parse(dgvGiayPhep.CurrentRow.Cells["MaGiayPhep"].Value.ToString());

            DialogResult result = MessageBox.Show(
                $"Bạn có chắc muốn xóa  không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    if (bul.XoaGiayPhep(maGiayPhep))
                    {
                        MessageBox.Show("Xóa giấy phép thành công!");
                        LoadThongTinGiayPhep();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message);
                }
            }
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            // Kiểm tra ngày cấp và hạn sử dụng
            if (dtpNgayCap.Value >= dtpHanSuDung.Value)
            {
                MessageBox.Show("Thời gian cấp phải trước hạn sử dụng.");
                return;
            }

            int maPhim = int.Parse(cboMaPhim.SelectedValue.ToString());

            var danhSach = bul.LayDanhSachGiayPhep();
            bool phimDaCoGiayPhep = danhSach.Any(x => x.MaPhim == maPhim);

            if (phimDaCoGiayPhep)
            {
                MessageBox.Show("Phim này đã có giấy phép phát hành.");
                return;
            }
            if (currentAction == "THEM")
            {
                DTO_GiayPhep gp = new DTO_GiayPhep();
                gp.SoGiayPhep = TaoSoGiayPhepTuDong();
                gp.NgayCap = dtpNgayCap.Value;
                gp.HanSuDung = dtpHanSuDung.Value;
                gp.CoQuanCap = cboCoQuanCap.Text;
                gp.MaPhim = int.Parse(cboMaPhim.SelectedValue.ToString());
                gp.MaNPP = int.Parse(cboMaNCC.SelectedValue.ToString());

                if (bul.ThemGiayPhep(gp))
                {
                    MessageBox.Show("Thêm giấy phép thành công!");
                    LoadThongTinGiayPhep();
                }
                else
                {
                    MessageBox.Show("Thêm thất bại!");
                }
            }

            if (currentAction == "SUA")
            {
                DTO_GiayPhep gp = new DTO_GiayPhep();
                gp.MaGiayPhep = maGiayPhep;
                gp.SoGiayPhep = txtSoGiayPhep.Text;
                gp.NgayCap = dtpNgayCap.Value;
                gp.HanSuDung = dtpHanSuDung.Value;
                gp.CoQuanCap = cboCoQuanCap.Text;
                gp.MaPhim = int.Parse(cboMaPhim.SelectedValue.ToString());
                gp.MaNPP = int.Parse(cboMaNCC.SelectedValue.ToString());

                if (bul.SuaGiayPhep(gp))
                {
                    MessageBox.Show("Sửa giấy phép thành công!");
                    LoadThongTinGiayPhep();
                }
                else
                {
                    MessageBox.Show("Sửa thất bại!");
                }
            }
        }
    }
}
