using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BUL;
using DAL;
using DTO;

namespace Cinema_Chains
{
    public partial class Frm_Combo : Form
    {

        private int MaCombo = -1;

        // Hàm kiểm tra giá tiền hợp lệ
        private bool KiemTraGiaTien(string giaText)
        {
            decimal gia = 0;

            if (string.IsNullOrWhiteSpace(giaText))
            {
                MessageBox.Show("Vui lòng nhập giá tiền.", "Thông báo");
                return false;
            }

            if (!decimal.TryParse(giaText, out gia))
            {
                MessageBox.Show("Giá tiền phải là số hợp lệ.", "Thông báo");
                return false;
            }

            if (gia < 0)
            {
                MessageBox.Show("Giá tiền không được nhỏ hơn 0.", "Thông báo");
                return false;
            }

            if (gia % 100 != 0)
            {
                MessageBox.Show("Giá tiền phải là bội số của  100 (ví dụ: 120000, 12500).", "Thông báo");
                return false;
            }

            if (gia > 10000000)
            {
                MessageBox.Show("Giá tiền quá lớn, vui lòng nhập giá <= 10000000đ.", "Thông báo");
                return false;
            }

            return true;
        }


        // Hàm kiểm tra tên bất kỳ (Không phải họ tên)
        private bool KiemTraTen(string ten)
        {
            if (string.IsNullOrWhiteSpace(ten))
            {
                MessageBox.Show("Vui lòng nhập tên.", "Thông báo");
                return false;
            }

            // Giới hạn độ dài
            if (ten.Length > 100)
            {
                MessageBox.Show("Tên không được vượt quá 100 ký tự.", "Thông báo");
                return false;
            }

            // Không chứa ký tự đặc biệt
            if (System.Text.RegularExpressions.Regex.IsMatch(ten, @"[!@#$%^&*()_=\[{\]};<>|/?'""\\]"))
            {
                MessageBox.Show("Tên chỉ được chứa ký tự đặc biệt +, -, ., :", "Cảnh báo");
                return false;
            }

            // Không toàn là số
            if (System.Text.RegularExpressions.Regex.IsMatch(ten, @"^\d+$"))
            {
                MessageBox.Show("Tên không được chỉ toàn số.", "Thông báo");
                return false;
            }

            // Không chứa khoảng trắng ở đầu hoặc cuối
            if (ten != ten.Trim())
            {
                MessageBox.Show("Tên không được có khoảng trắng ở đầu hoặc cuối.", "Thông báo");
                return false;
            }

            return true;
        }


        // Hàm kiểm tra disc
        private bool KiemTraMoTa(string moTa)
        {
            if (moTa.Length > 255)
            {
                MessageBox.Show("Mô tả không được vượt quá 255 ký tự.", "Thông báo");
                return false;
            }

            if (System.Text.RegularExpressions.Regex.IsMatch(moTa, @"^[\d\s\p{P}]+$"))
            {
                MessageBox.Show("Mô tả phải có ít nhất một chữ cái.", "Thông báo");
                return false;
            }
            return true;
        }



        public Frm_Combo()
        {
            InitializeComponent();
        }
        private string currentAction = "";
        private string currentActionDetail = "";
        private bul_MatHang bulMatHang = new bul_MatHang();
        private readonly BUL_Combo bulCombo = new BUL_Combo();
        private readonly BUL_ChiTietCombo bulCTCombo = new BUL_ChiTietCombo();

        // Hàm clear chi tiết combo
        private void ClearComboDetail()
        {
            txtMaCTCombo.Text = string.Empty;
            cboMaHang.SelectedIndex = 0;
            txtSoLuong.Text = string.Empty;
            txtMaCTCombo.Enabled = cboMaHang.Enabled = txtSoLuong.Enabled = btnXacNhanChiTiet.Enabled = false;
            btnThemChiTiet.BackColor = btnSuaChiTiet.BackColor = Color.White;
            btnThemChiTiet.Enabled = btnSuaChiTiet.Enabled = true;
        }

        // Hàm clear combo
        private void ClearCombo()
        {
            dgvChiTietCombo.DataSource = null;
            ClearComboDetail();
            txtMaCombo.Text = string.Empty;
            txtTenCombo.Text = string.Empty;
            txtGia.Text = string.Empty;
            txtMoTa.Text = string.Empty;
            txtHinhAnh.Text = string.Empty;
            picAnhCombo.Image = null;
            btnChonAnh.Enabled = false;
            txtTenCombo.Enabled = txtGia.Enabled = txtMoTa.Enabled = btnXacNhan.Enabled = false;
            btnThem.BackColor = btnSua.BackColor = Color.White;
            btnThem.Enabled = btnSua.Enabled = true;
        }

        // Hàm hiển thị danh sách combo
        private void HienThiDanhSachCombo()
        {
            LoadComboBoxMatHang();
            dgvDSCombo.DataSource = bulCombo.LayDanhSachComboDangSuDung();
            dgvDSCombo.Columns["MaCombo"].Visible = false;
            dgvDSCombo.Columns["TrangThai"].Visible = false;
        }


        // Load combobox mặt hàng
        private void LoadComboBoxMatHang()
        {
            var danhSach = bulMatHang.LayDanhSachMatHang()
                .Where(h => h.LoaiHang != "Vật tư")
                .Select(h => new
                {
                    MaHang = h.MaHang,
                    HienThi = $"{h.MaHang} - {h.TenHang} ({h.GiaBan:N0}₫)"
                })
                .ToList();

            cboMaHang.DataSource = danhSach;
            cboMaHang.DisplayMember = "HienThi";
            cboMaHang.ValueMember = "MaHang";
        }
        private void Frm_Combo_Load(object sender, EventArgs e)
        {
            HienThiDanhSachCombo();
            ClearCombo();
        }

        private void dgvDSCombo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            ClearCombo();
            ClearComboDetail();
            int dong = e.RowIndex;
            if (dong >= 0)
            {
                MaCombo = int.Parse(dgvDSCombo.Rows[dong].Cells[0].Value.ToString());
                if (txtMaCombo != null)
                {
                    txtMaCombo.Text = dgvDSCombo.Rows[dong].Cells[1].Value.ToString();
                    txtTenCombo.Text = dgvDSCombo.Rows[dong].Cells[2].Value.ToString();
                    txtGia.Text = dgvDSCombo.Rows[dong].Cells[3].Value.ToString();
                    txtMoTa.Text = dgvDSCombo.Rows[dong].Cells[4].Value.ToString();

                    dgvChiTietCombo.DataSource = bulCTCombo.LayChiTietTheoMaCombo(MaCombo);

                    dgvChiTietCombo.Columns["MaChiTietCombo"].Visible = false;
                    dgvChiTietCombo.Columns["MaCombo"].Visible = false;
                    dgvChiTietCombo.Columns["MaHang"].Visible = false;

                    dgvChiTietCombo.Columns["TenHang"].DisplayIndex = 0;
                    dgvChiTietCombo.Columns["SoLuong"].DisplayIndex = 1;

                    // load hình ảnh 
                    var cellValue = dgvDSCombo.Rows[e.RowIndex].Cells["HinhAnh"].Value;

                    if (cellValue != null && !string.IsNullOrWhiteSpace(cellValue.ToString()))
                    {
                        txtHinhAnh.Text = cellValue.ToString();

                        //truy cập đường dẫn từ project
                        string duongDanAnh = Path.Combine(Application.StartupPath, "Image", "Combo", txtHinhAnh.Text);
                        if (File.Exists(duongDanAnh)) // kiểm tra nếu tồn tại thì load ảnh lên picturebox
                        {
                            if (picAnhCombo.Image != null)
                            {
                                picAnhCombo.Image.Dispose();
                                picAnhCombo.Image = null;
                            }

                            picAnhCombo.Image = Image.FromFile(duongDanAnh);// load ảnh
                        }
                        else
                        {
                            picAnhCombo.Image = null;
                        }
                    }
                    else
                    {
                        txtHinhAnh.Text = string.Empty;
                        picAnhCombo.Image = null;
                    }

                }
            }
        }

        private void dgvChiTietCombo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int dong = e.RowIndex;
            if (dong >= 0)
            {
                txtMaCTCombo.Text = dgvChiTietCombo.Rows[dong].Cells[0].Value?.ToString();
                cboMaHang.SelectedValue = dgvChiTietCombo.Rows[dong].Cells[2].Value;
                txtSoLuong.Text = dgvChiTietCombo.Rows[dong].Cells[3].Value.ToString();
            }
        }

        // Hàm thêm 1 combo
        private void btnThem_Click(object sender, EventArgs e)
        {
            currentAction = "THEM";
            ClearCombo();
            txtMaCombo.Text = bulCombo.TaoMaComboMoi();

            txtTenCombo.Enabled = true;
            txtGia.Enabled = true;
            txtMoTa.Enabled = true;

            btnChonAnh.Enabled = true;
            btnXacNhan.Enabled = true;


            btnThem.BackColor = Color.LightGreen;
            btnSua.BackColor = Color.White;
            btnThem.Enabled = false;
            btnSua.Enabled = true;



        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ClearCombo();
        }

        // Nút chọn ảnh
        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string fileNguon = openFileDialog.FileName;
                    string tenFileAnh = Path.GetFileName(fileNguon); // lấy tên file ảnh    

                    // đường dẫn ảnh của project
                    string thuMucDich = Path.Combine(Application.StartupPath, "Image", "Combo");
                    string duongDanDich = Path.Combine(thuMucDich, tenFileAnh);

                    // nếu thư mục chưa tồn tại thì tạo mới
                    if (!Directory.Exists(thuMucDich))
                        Directory.CreateDirectory(thuMucDich);

                    // nếu ảnh chưa tồn tại thì copy ảnh đã chọn vào thư mục project
                    if (!File.Exists(duongDanDich))
                        File.Copy(fileNguon, duongDanDich, false);

                    txtHinhAnh.Text = tenFileAnh;

                    picAnhCombo.Image = Image.FromFile(duongDanDich);
                }
            }
        }


        // hàm kích hoạt các field để chỉnh sửa
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtTenCombo.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng chọn một combo để chỉnh sửa");
                return;
            }

            currentAction = "CHINHSUA";

            txtTenCombo.Enabled = true;
            txtGia.Enabled = true;
            txtMoTa.Enabled = true;

            btnChonAnh.Enabled = true;
            btnXacNhan.Enabled = true;

            btnThem.BackColor = Color.White;
            btnSua.BackColor = Color.LightGreen;
            btnThem.Enabled = true;
            btnSua.Enabled = false;
        }


        // hàm lưu thông tin
        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            if (!KiemTraTen(txtTenCombo.Text))
            {
                return;
            }

            // Gọi hàm kiểm tra giá tiền hợp lệ
            if (!KiemTraGiaTien(txtGia.Text))
            {
                return;
            }

            // Hàm kiểm tra field mô tả
            if (!KiemTraMoTa(txtMoTa.Text))
            {
                return;
            }

            if (currentAction == "THEM")
            {
                DTO_Combo combo = new DTO_Combo
                {
                    TenCombo = txtTenCombo.Text,
                    Gia = decimal.Parse(txtGia.Text),
                    MoTa = txtMoTa.Text,
                    HinhAnh = txtHinhAnh.Text,
                };
                //gọi bul để kiểm tra trùng tên combo
                if (bulCombo.KiemTraTenTrung(txtTenCombo.Text.Trim()))
                {
                    MessageBox.Show("Tên combo này đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (bulCombo.ThemCombo(combo))
                {
                    MessageBox.Show("Thêm combo thành công!");
                    HienThiDanhSachCombo();
                    ClearCombo();
                }
                else
                {
                    MessageBox.Show("Thêm combo thất bại!");
                }
            }
            if (currentAction == "CHINHSUA")
            {

                // Tạo DTO_Combo để cập nhật
                DTO_Combo combo = new DTO_Combo
                {
                    MaCombo = MaCombo,
                    ComboID = txtMaCombo.Text,
                    TenCombo = txtTenCombo.Text,
                    Gia = int.Parse(txtGia.Text),
                    MoTa = txtMoTa.Text,
                    HinhAnh = txtHinhAnh.Text
                };

                // Gọi BUL để sửa combo
                if (bulCombo.SuaCombo(combo))
                {
                    MessageBox.Show("Cập nhật combo thành công!");
                    HienThiDanhSachCombo();
                    ClearCombo();
                }
                else
                {
                    MessageBox.Show("Cập nhật combo thất bại!");
                }


            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // kiểm tra nếu chưa chọn dòng thì thông báo
            if (txtTenCombo.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng chọn combo cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            DialogResult result = MessageBox.Show(
                $"Bạn có chắc muốn xóa không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                if (bulCombo.XoaCombo(MaCombo))
                {
                    MessageBox.Show("Xóa combo thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    HienThiDanhSachCombo();
                    ClearCombo();
                }
                else
                {
                    MessageBox.Show("Xóa combo thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnThemChiTiet_Click(object sender, EventArgs e)
        {
            currentActionDetail = "THEM";
            ClearComboDetail();

            cboMaHang.Enabled = true;
            txtSoLuong.Enabled = true;

            btnXacNhanChiTiet.Enabled = true;
            btnThemChiTiet.BackColor = Color.LightGreen;
            btnSuaChiTiet.BackColor = Color.White;
            btnThemChiTiet.Enabled = false;
            btnSuaChiTiet.Enabled = true;
        }

        private void btnLamMoiChiTiet_Click(object sender, EventArgs e)
        {
            ClearComboDetail();
        }

        private void btnSuaChiTiet_Click(object sender, EventArgs e)
        {
            if (txtMaCTCombo.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng chọn một món ăn trong combo để chỉnh sửa");
                return;
            }

            currentActionDetail = "CHINHSUA";

            txtSoLuong.Enabled = true;

            btnXacNhanChiTiet.Enabled = true;
            btnThemChiTiet.BackColor = Color.White;
            btnSuaChiTiet.BackColor = Color.LightGreen;
            btnThemChiTiet.Enabled = true;
            btnSuaChiTiet.Enabled = false;
        }

        private void btnXacNhanChiTiet_Click(object sender, EventArgs e)
        {

            // kiểm tra dữ liệu nhập

            if (!int.TryParse(txtSoLuong.Text, out int soLuong) || soLuong <= 0)
            {
                MessageBox.Show("Số lượng phải là số nguyên dương!");
                return;
            }

            if (cboMaHang.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn mặt hàng!");
                return;
            }

            int maCombo = MaCombo;
            int maHang = (int)cboMaHang.SelectedValue;

            DTO_ChiTietCombo ct = new DTO_ChiTietCombo
            {
                MaCombo = maCombo,
                MaHang = maHang,
                SoLuong = soLuong
            };

            if (currentActionDetail == "THEM")
            {
                if (bulCTCombo.ThemChiTietCombo(ct))
                {
                    MessageBox.Show("Đã thêm chi tiết combo thành công!");
                    dgvChiTietCombo.DataSource = bulCTCombo.LayChiTietTheoMaCombo(MaCombo);
                    ClearComboDetail();
                }
                else
                {
                    MessageBox.Show(" Thêm chi tiết combo thất bại!");
                }
            }


            if (currentActionDetail == "CHINHSUA")
            {
                ct.MaChiTietCombo = int.Parse(txtMaCTCombo.Text);

                if (bulCTCombo.SuaChiTietCombo(ct))
                {
                    MessageBox.Show("Cập nhật chi tiết combo thành công!");
                    dgvChiTietCombo.DataSource = bulCTCombo.LayChiTietTheoMaCombo(maCombo);
                    ClearComboDetail();
                }
                else
                {
                    MessageBox.Show("Cập nhật chi tiết combo thất bại!");
                }
            }
        }

        private void btnXoaChiTiet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaCTCombo.Text))
            {
                MessageBox.Show("Vui lòng chọn chi tiết combo cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maChiTietCombo = int.Parse(txtMaCTCombo.Text);

            var confirm = MessageBox.Show("Bạn có chắc muốn xóa chi tiết combo này không?",
                                          "Xác nhận",
                                          MessageBoxButtons.YesNo,
                                          MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                bool ketQua = bulCTCombo.XoaChiTietCombo(maChiTietCombo);

                if (ketQua)
                {
                    MessageBox.Show("Xóa chi tiết combo thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgvChiTietCombo.DataSource = bulCTCombo.LayChiTietTheoMaCombo(MaCombo);
                    ClearComboDetail();
                }
                else
                {
                    MessageBox.Show("Không thể xóa chi tiết combo!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
