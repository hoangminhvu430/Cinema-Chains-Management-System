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
    public partial class Frm_NhapHang : Form
    {
        private readonly Cinema_ChainsDataContext db = dal_KetNoi.GetDataContext();
        private readonly BUL_NhapHang bulNhapHang = new BUL_NhapHang();
        private readonly BUL_NhaCungCap bulNCC = new BUL_NhaCungCap();
        private readonly BUS_NhanVien bulNV = new BUS_NhanVien();
        private readonly bul_MatHang bul_MatHang = new bul_MatHang();
        private bool isThem = false;
        private bool isSua = false;
        int maPhieuNhap = -1;
        private readonly DTO_NhanVien NhanVienLogIn;
        public Frm_NhapHang(DTO_NhanVien nv)
        {
            InitializeComponent();
            NhanVienLogIn = nv;
        }



        //hàm load các combobox
        private void LoadComboBox()
        {
            cboMaNCC.DataSource = bulNCC.LayDanhSachNCC();
            cboMaNCC.DisplayMember = "TenNCC";
            cboMaNCC.ValueMember = "MaNCC";

            //cboTenNhanVien.DataSource = bulNV.LayDanhSachNhanVien();
            //cboTenNhanVien.DisplayMember = "HoTen";
            //cboTenNhanVien.ValueMember = "MaNV";
        }
        // ===============================
        // Khoá / mở nhập liệu
        // ===============================
        private void KhoaNhapLieu()
        {
            txtMaPhieuNhap.Enabled = false;
            dtpNgayNhap.Enabled = false;
            cboMaNCC.Enabled = false;
            //cboTenNhanVien.Enabled = false;
        }

        private void MoNhapLieu()
        {
            dtpNgayNhap.Enabled = true;
            cboMaNCC.Enabled = true;
        }


        private void Frm_NhapHang_Load(object sender, EventArgs e)
        {
            dgvPhieuNhapHang.CellFormatting += dgvPhieuNhapHang_CellFormatting;
            HienThiDanhSachPhieuNhap();
            LoadComboBox();
            //cboTenNhanVien.SelectedIndexChanged += cboTenNhanVien_SelectedIndexChanged;
            txtSoLuongCT.TextChanged += txtSoLuongCT_TextChanged;
            KhoaNhapLieu();
            txtMaPhieuNhap.Text = bulNhapHang.TaoMaPhieuNhapMoi();
            dtpNgayNhap.Value = DateTime.Now;
            //cboTenNhanVien.Visible = false;


            if(NhanVienLogIn !=null)
            {
                //cboTenNhanVien.SelectedValue = NhanVienLogIn.MaNV;
                txtMaNV.Text = NhanVienLogIn.NVID;
                lblTenNV.Text = NhanVienLogIn.HoTen;
            }
            txtSoLuongCT.MaxLength = 10000;
            HienGiaMatHang();
        }
        // ===============================
        // Hiển thị danh sách phiếu nhập
        // ===============================
        private void HienThiDanhSachPhieuNhap()
        {
            if(NhanVienLogIn!=null)
            {
                dgvPhieuNhapHang.DataSource = bulNhapHang.LayDanhSachPhieuNhap(NhanVienLogIn.MaNV);
                lblTenNV.Text = NhanVienLogIn.HoTen;
            }
            dgvPhieuNhapHang.Columns["MaPhieuNhap"].Visible = false;
            dgvPhieuNhapHang.Columns["MaNV"].Visible = false;
            dgvPhieuNhapHang.Columns["MaNCC"].Visible = false;
            dgvPhieuNhapHang.Columns["NVID"].Visible = false;
            dgvPhieuNhapHang.Columns["TenNhanVien"].Visible = false;
            dgvPhieuNhapHang.Columns["NgayNhap"].DefaultCellStyle.Format = "yyyy-MM-dd";

            dgvPhieuNhapHang.Columns["PNID"].HeaderText = "Mã phiếu nhập";
            dgvPhieuNhapHang.Columns["MaNCC"].HeaderText = "Mã nhà cung cấp";
            dgvPhieuNhapHang.Columns["NgayNhap"].HeaderText = "Ngày nhập";
            dgvPhieuNhapHang.Columns["TenNCC"].HeaderText = "Tên nhà cung cấp";
            dgvPhieuNhapHang.Columns["TrangThai"].HeaderText = "Trạng thái";



            cboTenMatHangCT.DataSource = bul_MatHang.LayDanhSachMatHangHoatDong();
            cboTenMatHangCT.DisplayMember = "TenHang";
            cboTenMatHangCT.ValueMember = "MaHang";

        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaPhieuNhap.Clear();
            dtpNgayNhap.Value = DateTime.Now;
            cboMaNCC.SelectedIndex = -1;
            isThem = false;
            isSua = false;
            KhoaNhapLieu();
        }

        private void dgvPhieuNhapHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            btnThem.Enabled = true;
            btnSua.Enabled = true;
            KhoaNhapLieu();
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvPhieuNhapHang.Rows[e.RowIndex];
                maPhieuNhap = int.Parse(row.Cells["MaPhieuNhap"].Value.ToString());
                txtMaPhieuNhap.Text = row.Cells["PNID"].Value.ToString();
                dtpNgayNhap.Value = Convert.ToDateTime(row.Cells["NgayNhap"].Value);
                cboMaNCC.SelectedValue = row.Cells["MaNCC"].Value;
                //txtMaNV.Text = row.Cells["MaNV"].Value.ToString();
                //cboTenNhanVien.SelectedValue = Convert.ToInt32(row.Cells["MaNV"].Value.ToString());

                // --- Lấy mã nhân viên từ dgv ---
                int maNV = Convert.ToInt32(row.Cells["MaNV"].Value);

                // --- Chọn tên nhân viên tương ứng ---
                //cboTenNhanVien.SelectedValue = maNV;
                lblTenNV.Text = NhanVienLogIn.HoTen;

                // --- Tìm nhân viên trong danh sách để lấy NVID ---
                var nv = bulNV.GetDanhSachNhanVien()
                              .FirstOrDefault(n => n.MaNV == maNV);

                if (nv != null)
                    txtMaNV.Text = nv.NVID;  // hiển thị NVID thay vì MaNV
                else
                    txtMaNV.Clear();

                if (int.Parse(row.Cells["TrangThai"].Value.ToString()) == 1)
                {
                    btnDaNhapHang.Enabled = false;
                    btnThemChiTiet.Enabled = false;
                    btnThem.Enabled = false;
                    btnChinhSuaCT.Enabled = false;
                    btnSua.Enabled = false;
                    btnXoaCT.Enabled = false;
                    btnLamMoiChiTiet.Enabled=false;
                    btnLamMoi.Enabled=false;
                    btnXacNhanCT.Enabled = false;
                    btnXacNhan.Enabled = false;

                }
                else
                {
                    btnThemChiTiet.Enabled = true;
                    btnChinhSuaCT.Enabled = true;
                    btnXoaCT.Enabled = true;
                    btnLamMoiChiTiet.Enabled= true;
                    btnXacNhanCT.Enabled = true;
                    btnDaNhapHang.Enabled = true;
                    btnLamMoi.Enabled = true;

                }
                int trangThai = int.Parse(row.Cells["TrangThai"].Value.ToString());

                // Nếu phiếu đã nhập (trạng thái = 1) → hiển thị toàn bộ mặt hàng
                if (trangThai == 1)
                {
                    cboTenMatHangCT.DataSource = bul_MatHang.LayDanhSachMatHang(); // tất cả mặt hàng
                }
                else
                {
                    cboTenMatHangCT.DataSource = bul_MatHang.LayDanhSachMatHangHoatDong(); // chỉ hàng hoạt động
                }

                cboTenMatHangCT.DisplayMember = "TenHang";
                cboTenMatHangCT.ValueMember = "MaHang";
                cboTenMatHangCT.SelectedIndex = 0;

            }



            LoadDanhSachChiTiet();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            btnLamMoi.PerformClick();
            MoNhapLieu();
            isThem = true;
            txtMaPhieuNhap.Text = bulNhapHang.TaoMaPhieuNhapMoi();
            btnSua.Enabled = true;
            btnThem.Enabled = false;
            btnXacNhan.Enabled=true;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvPhieuNhapHang.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn dòng cần sửa!");
                return;
            }

            MoNhapLieu();
            isSua = true;
            isThem = false;
            btnSua.Enabled = false;
            btnThem.Enabled = true;
            btnXacNhan.Enabled = true;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvPhieuNhapHang.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn phiếu cần xóa!");
                return;
            }

            int maPhieuNhap = Convert.ToInt32(dgvPhieuNhapHang.CurrentRow.Cells["MaPhieuNhap"].Value);
            if (MessageBox.Show("Bạn có chắc muốn xóa phiếu này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                bool kq = bulNhapHang.XoaPhieuNhap(maPhieuNhap);
                if (kq)
                {
                    MessageBox.Show("Xóa thành công!");
                    HienThiDanhSachPhieuNhap();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại!");
                }
            }
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            if (!isThem && !isSua)
            {
                MessageBox.Show("Bạn chưa chọn thao tác (Thêm hoặc Sửa)!");
                return;
            }

            // Lấy dữ liệu từ các control
            DTO_NhapHang pn = new DTO_NhapHang
            {
                PNID = txtMaPhieuNhap.Text.Trim(),
                NgayNhap = dtpNgayNhap.Value,
                MaNCC = Convert.ToInt32(cboMaNCC.SelectedValue),
                MaNV = NhanVienLogIn.MaNV
            };

            bool ketQua = false;

            if (isThem)
            {
                ketQua = bulNhapHang.ThemPhieuNhap(pn);
                if (ketQua) MessageBox.Show("Đã thêm phiếu nhập thành công!");
            }
            else if (isSua)
            {
                pn.MaPhieuNhap = Convert.ToInt32(dgvPhieuNhapHang.CurrentRow.Cells["MaPhieuNhap"].Value);
                ketQua = bulNhapHang.SuaPhieuNhap(pn);
                if (ketQua) MessageBox.Show("Đã cập nhật phiếu nhập thành công!");
            }

            if (ketQua)
            {
                HienThiDanhSachPhieuNhap();
                btnLamMoi.PerformClick();
            }
            else
            {
                MessageBox.Show("Xử lý thất bại!", "Lỗi");
            }
        }







        // ========================================================================
        // FORM CHI TIẾT PHIẾU NHẬP
        // ========================================================================


        private readonly BUL_ChiTietPhieuNhap bulCTPN = new BUL_ChiTietPhieuNhap();
        private bool isAdding = false;
        private bool isEditing = false;

        

        private void LoadDanhSachChiTiet()
        {


            dgvChiTietPhieuNhap.DataSource = bulCTPN.LayDanhSachChiTietPhieuNhapTheoMa(maPhieuNhap);
            dgvChiTietPhieuNhap.Columns["MaPhieuNhap"].Visible = false;
            dgvChiTietPhieuNhap.Columns["MaChiTietNhap"].Visible = false;
            dgvChiTietPhieuNhap.Columns["MaHang"].Visible = false;
            dgvChiTietPhieuNhap.Columns["SoLuongNhap"].HeaderText = "Số lượng nhập";
            dgvChiTietPhieuNhap.Columns["CTPNID"].HeaderText = "Mã chi tiết phiếu nhập";
            dgvChiTietPhieuNhap.ClearSelection();
            if (maPhieuNhap > 0)
            {
                decimal tongTien = bulNhapHang.TinhTongTienPhieuNhap(maPhieuNhap);
                lbTongTien.Text = tongTien.ToString("N0") + " VNĐ";
            }
            else
            {
                lbTongTien.Text = "0 VNĐ";
            }
        }

        private void KhoaTextBox()
        {
            cboTenMatHangCT.Enabled = false;
            txtSoLuongCT.Enabled = false;
        }

        private void MoTextBox()
        {
            cboTenMatHangCT.Enabled = true;
            txtSoLuongCT.Enabled = true;
        }

        private void btnThemChiTiet_Click(object sender, EventArgs e)
        {
            isAdding = true;
            isEditing = false;
            MoTextBox();
            LamMoi();
            txtMaCTPN.Text = bulCTPN.TaoMaChiTietPhieuNhapTuDong();
            btnXacNhanCT.Enabled = true;
            btnThemChiTiet.Enabled = false;
            btnChinhSuaCT.Enabled = true;

        }
        private void LamMoi()
        {
            cboTenMatHangCT.SelectedIndex = 0;
            txtSoLuongCT.Clear();
        }

        private void btnLamMoiChiTiet_Click(object sender, EventArgs e)
        {
            LamMoi();
        }

        private void btnChinhSuaCT_Click(object sender, EventArgs e)
        {
            if (dgvChiTietPhieuNhap.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một dòng để chỉnh sửa!", "Thông báo");
                return;
            }

            isEditing = true;
            isAdding = false;
            btnXacNhanCT.Enabled = true;
            btnThemChiTiet.Enabled = true;
            btnChinhSuaCT.Enabled = false;
            MoTextBox();
        }

        private void btnXacNhanCT_Click(object sender, EventArgs e)
        {
            try
            {
                int maHang = int.Parse(cboTenMatHangCT.SelectedValue.ToString());
                int soLuongNhap = int.Parse(txtSoLuongCT.Text);

                if (isAdding)
                {
                    // Kiểm tra xem mặt hàng này đã có trong phiếu nhập chưa
                    var chiTietTrung = bulCTPN.LayDanhSachChiTietPhieuNhapTheoMa(maPhieuNhap)
                        .FirstOrDefault(ct => ct.MaHang == maHang);

                    if (chiTietTrung != null)
                    {


                        // Nếu đã có thì cộng dồn số lượng
                        chiTietTrung.SoLuongNhap += soLuongNhap;

                        DTO_ChiTietNhapHang dtoCT = new DTO_ChiTietNhapHang
                        {
                            MaChiTietNhap = chiTietTrung.MaChiTietNhap,
                            CTPNID = chiTietTrung.CTPNID,
                            MaPhieuNhap = chiTietTrung.MaPhieuNhap,
                            MaHang = chiTietTrung.MaHang,
                            SoLuongNhap = chiTietTrung.SoLuongNhap
                        };

                        if (bulCTPN.SuaChiTietPhieuNhap(dtoCT))
                        {
                            MessageBox.Show("Đã thêm mặt hàng thành công!", "Thông báo");
                        }
                        else
                        {

                        }
                        {
                            MessageBox.Show("Cập nhật thất bại!", "Lỗi");
                        }
                    }
                    else
                    {
                        // Nếu chưa có thì thêm mới
                        DTO_ChiTietNhapHang ct = new DTO_ChiTietNhapHang
                        {
                            CTPNID = txtMaCTPN.Text,
                            MaPhieuNhap = maPhieuNhap,
                            MaHang = maHang,
                            SoLuongNhap = soLuongNhap,
                        };

                        if (bulCTPN.ThemChiTietPhieuNhap(ct))
                        {
                            MessageBox.Show("Thêm thành công!");
                        }
                        else
                        {
                            MessageBox.Show("Thêm thất bại!");
                        }
                    }

                    LoadDanhSachChiTiet();
                    LamMoi();
                    KhoaTextBox();
                }
                else if (isEditing)
                {
                    int maCT = Convert.ToInt32(dgvChiTietPhieuNhap.CurrentRow.Cells["MaChiTietNhap"].Value);

                    // Kiểm tra có mặt hàng trùng không (ngoại trừ chính dòng đang sửa)
                    var chiTietTrung = bulCTPN.LayDanhSachChiTietPhieuNhapTheoMa(maPhieuNhap)
                        .FirstOrDefault(ct => ct.MaHang == maHang && ct.MaChiTietNhap != maCT);

                    if (chiTietTrung != null)
                    {


                        // Nếu trùng thì cộng dồn vào dòng cũ và xóa dòng hiện tại
                        chiTietTrung.SoLuongNhap += soLuongNhap;
                        DTO_ChiTietNhapHang dtoCT = new DTO_ChiTietNhapHang
                        {
                            MaChiTietNhap = chiTietTrung.MaChiTietNhap,
                            CTPNID = chiTietTrung.CTPNID,
                            MaPhieuNhap = chiTietTrung.MaPhieuNhap,
                            MaHang = chiTietTrung.MaHang,
                            SoLuongNhap = chiTietTrung.SoLuongNhap
                        };
                        if (bulCTPN.SuaChiTietPhieuNhap(dtoCT))
                        {
                            bulCTPN.XoaChiTietPhieuNhap(maCT);
                            MessageBox.Show("đã cập nhật số lượng mặt hàng thành công", "Thông báo");
                        }
                        else
                        {
                            MessageBox.Show("Lỗi khi cộng dồn!", "Lỗi");
                        }
                    }
                    else
                    {
                        // Nếu không trùng thì cập nhật bình thường
                        DTO_ChiTietNhapHang ct = new DTO_ChiTietNhapHang
                        {
                            MaChiTietNhap = maCT,
                            CTPNID = dgvChiTietPhieuNhap.CurrentRow.Cells["CTPNID"].Value.ToString(),
                            MaPhieuNhap = maPhieuNhap,
                            MaHang = maHang,
                            SoLuongNhap = soLuongNhap
                        };

                        if (bulCTPN.SuaChiTietPhieuNhap(ct))
                        {
                            MessageBox.Show("Cập nhật thành công!");
                        }
                        else
                        {
                            MessageBox.Show("Cập nhật thất bại!");
                        }
                    }

                    LoadDanhSachChiTiet();
                    LamMoi();
                    KhoaTextBox();
                }
                else
                {
                    MessageBox.Show("Hãy chọn thêm hoặc chỉnh sửa trước khi xác nhận!", "Thông báo");
                }


                isAdding = false;
                isEditing = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
            btnChinhSuaCT.Enabled = true;
            btnThemChiTiet.Enabled = true;
        }

        private void dgvChiTietPhieuNhap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Bỏ qua header hoặc click ngoài lề
            if (e.RowIndex < 0)
                return;

            // Lấy dòng hiện tại
            DataGridViewRow row = dgvChiTietPhieuNhap.Rows[e.RowIndex];

            // Gán giá trị từ dòng được chọn lên các textbox
            txtMaCTPN.Text = row.Cells["CTPNID"].Value.ToString();
            cboTenMatHangCT.SelectedValue = row.Cells["MaHang"].Value;
            cboTenMatHangCT.Text = row.Cells["TenHang"].Value.ToString();
            txtGiaNhap.Text = row.Cells["GiaNhap"].Value.ToString();
            txtSoLuongCT.Text = row.Cells["SoLuongNhap"].Value.ToString();

            // Có thể tắt mở textbox tùy vào trạng thái
            KhoaTextBox();
            btnXacNhanCT.Enabled = false;
        }

        private void btnXoaCT_Click(object sender, EventArgs e)
        {
            if (dgvChiTietPhieuNhap.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa!", "Thông báo");
                return;
            }

            int maCT = Convert.ToInt32(dgvChiTietPhieuNhap.CurrentRow.Cells["MaChiTietNhap"].Value);

            var confirm = MessageBox.Show("Bạn có chắc muốn xóa dòng này?", "Xác nhận", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.Yes)
            {
                if (bulCTPN.XoaChiTietPhieuNhap(maCT))
                {
                    MessageBox.Show("Xóa thành công!");
                    LoadDanhSachChiTiet();
                }
                else
                    MessageBox.Show("Xóa thất bại!");
            }
        }

        private void btnKho_Click(object sender, EventArgs e)
        {
            Frm_QuanLyKho frmKho = new Frm_QuanLyKho(NhanVienLogIn);
            frmKho.ShowDialog(this);
        }

        private void dgvPhieuNhapHang_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvPhieuNhapHang.Columns[e.ColumnIndex].Name == "TrangThai" && e.Value != null)
            {
                string value = e.Value.ToString();
                if (value == "0")
                    e.Value = "Chưa nhập";
                else if (value == "1")
                    e.Value = "Đã nhập";

                e.FormattingApplied = true;
            }
        }

        private void btnDaNhapHang_Click(object sender, EventArgs e)
        {
            if (bulNhapHang.NhapKhoTuPhieu(maPhieuNhap))
            {
                MessageBox.Show("Nhập hàng thành công!");
                HienThiDanhSachPhieuNhap();
            } else
            {
                MessageBox.Show("Nhập hàng thành bại!");
            }
        }

        private void txtSoLuongCT_TextChanged(object sender, EventArgs e)
        {
            if (System.Text.RegularExpressions.Regex.IsMatch(txtSoLuongCT.Text, "[^0-9]"))
            {
                MessageBox.Show("Chỉ được nhập số!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoLuongCT.Text = System.Text.RegularExpressions.Regex.Replace(txtSoLuongCT.Text, "[^0-9]", "");
                txtSoLuongCT.SelectionStart = txtSoLuongCT.Text.Length; // giữ con trỏ ở cuối
            }
        }
        private void HienGiaMatHang()
        {
            if (cboTenMatHangCT.SelectedValue != null && cboTenMatHangCT.SelectedValue is int)
            {
                int maHang = Convert.ToInt32(cboTenMatHangCT.SelectedValue);
                decimal giaNhap = bul_MatHang.LayGiaNhapTheoMaHang(maHang);

                txtGiaNhap.Text = giaNhap.ToString("N0");
            }
        }
        private void cboTenMatHangCT_SelectedIndexChanged(object sender, EventArgs e)
        {
            HienGiaMatHang();
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            int MaPhieuNhap = maPhieuNhap;
            Frm_ReportViewXuatPhieuNhap frm = new Frm_ReportViewXuatPhieuNhap(MaPhieuNhap);
            frm.ShowDialog();
        }
    }
}
