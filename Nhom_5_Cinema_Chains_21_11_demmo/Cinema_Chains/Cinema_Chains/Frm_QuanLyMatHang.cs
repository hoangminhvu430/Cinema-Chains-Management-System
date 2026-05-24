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
using DTO;

namespace Cinema_Chains
{
    public partial class Frm_QuanLyMatHang : Form
    {
        public Frm_QuanLyMatHang()
        {
            InitializeComponent();
        }
        private readonly bul_MatHang bul = new bul_MatHang();
        private string currentAction = "";
        private int MaMatHang = -1;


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
                MessageBox.Show("Giá tiền phải là bội số của  100 (ví dụ: 50000, 120000, 12500).", "Thông báo");
                return false;
            }

            if (gia > 10000000)
            {
                MessageBox.Show("Giá tiền quá lớn, vui lòng nhập giá <= 10000000đ.", "Thông báo");
                return false;
            }

            return true;
        }


        // Hàm kiểm tra tên bất kỳ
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
                MessageBox.Show("Tên chỉ được chứa ký tự đặc biệt +   -   .   : ", "Cảnh báo");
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

        // Hàm kiểm tra cột ghi chú
        private bool KiemTraGhiChu(string moTa)
        {
            if (moTa.Length > 200)
            {
                MessageBox.Show("Mô tả không được vượt quá 200 ký tự.", "Thông báo");
                return false;
            }

            if (System.Text.RegularExpressions.Regex.IsMatch(moTa, @"^[\d\s\p{P}]+$"))
            {
                MessageBox.Show("Mô tả phải có ít nhất một chữ cái.", "Thông báo");
                return false;
            }
            return true;
        }

        // ==========================================
        // Kiểm tra đơn vị bán chỉ được nhập chữ
        // ==========================================
        private bool KiemTraDonViBan(string donVi)
        {
            if (string.IsNullOrWhiteSpace(donVi))
            {
                MessageBox.Show("Vui lòng nhập đơn vị bán.", "Thông báo");
                return false;
            }

            // Chỉ cho phép chữ cái, dấu cách và các ký tự có dấu tiếng Việt
            if (!System.Text.RegularExpressions.Regex.IsMatch(donVi, @"^[\p{L}\s]+$"))
            {
                MessageBox.Show("Đơn vị bán chỉ được chứa chữ cái (vd: Ly, Gói, Chai...).", "Cảnh báo");
                return false;
            }

            // Không cho phép độ dài quá lớn
            if (donVi.Length > 50)
            {
                MessageBox.Show("Đơn vị bán không được vượt quá 50 ký tự.", "Thông báo");
                return false;
            }

            return true;
        }


        // ==========================================
        // Kiểm tra giá nhập < giá xuất
        // ==========================================
        private bool KiemTraGiaNhapXuat(string giaNhapText, string giaXuatText)
        {
            if (!decimal.TryParse(giaNhapText, out decimal giaNhap) ||
                !decimal.TryParse(giaXuatText, out decimal giaXuat))
            {
                MessageBox.Show("Giá nhập và giá xuất phải là số hợp lệ.", "Thông báo");
                return false;
            }

            if (giaNhap >= giaXuat)
            {
                MessageBox.Show("Giá nhập phải nhỏ hơn giá bán (giá xuất).", "Cảnh báo");
                return false;
            }

            return true;
        }


        // hàm làm mới 
        private void Clear()
        {
            cboLoaiHang.SelectedIndex = 0;

            txtMaMatHang.Text = txtTenHang.Text = txtHinhAnh.Text
                = txtDonViBan.Text = txtGhiChu.Text
                = txtGiaNhap.Text = txtGIaXuat.Text = string.Empty;

            txtTenHang.Enabled = txtDonViBan.Enabled = txtGiaNhap.Enabled
                = txtGhiChu.Enabled = txtGIaXuat.Enabled = false;

            picHinhAnh.Image = null;
            btnXacNhan.Enabled = false;
            currentAction = "";
        }

        // hàm tải thông tin mặt hàng
        private void LoadThongTinMatHang()
        {
            dgvMatHang.DataSource = bul.LayDanhSachMatHangHoatDong();
            dgvMatHang.Columns["MaHang"].Visible = false;
            dgvMatHang.Columns["TrangThai"].Visible = false;
            Clear();
        }

        private void Frm_QuanLyMatHang_Load(object sender, EventArgs e)
        {
            LoadThongTinMatHang();
        }

        // **************************************************
        // bắt sự kiện nút thêm mặt hàng
        // **************************************************

        private void btnThem_Click(object sender, EventArgs e)
        {
            Clear();

            txtMaMatHang.Text = bul.TaoMaMatHangTuDong();

            currentAction = "THEM";
            btnThem.BackColor = Color.LightGreen;
            btnSua.BackColor = Color.Gainsboro;
            btnXacNhan.Enabled = true;

            txtTenHang.Enabled = txtDonViBan.Enabled = txtGiaNhap.Enabled
                = txtGhiChu.Enabled = txtGIaXuat.Enabled = true;
        }


        // **************************************************
        // bắt sự kiện nút sửa mặt hàng
        // **************************************************
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtTenHang.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng chọn mặt hàng cần sửa!", "Thông báo");
                return;
            }

            currentAction = "SUA";
            btnSua.BackColor = Color.LightGreen;
            btnThem.BackColor = Color.Gainsboro;
            btnXacNhan.Enabled = true;

            txtTenHang.Enabled = txtDonViBan.Enabled = txtGiaNhap.Enabled
                = txtGhiChu.Enabled = txtGIaXuat.Enabled = true;
        }

        // **************************************************
        // bắt sự kiện nút Xóa mặt hàng
        // **************************************************
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvMatHang.CurrentRow != null)
            {
                int maHang = Convert.ToInt32(dgvMatHang.CurrentRow.Cells["MaHang"].Value);

                DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa mặt hàng này không?",
                                                      "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    bool xoaThanhCong = bul.XoaMatHang(maHang);

                    if (xoaThanhCong)
                    {
                        MessageBox.Show("Đã xóa mặt hàng thành công!");
                        LoadThongTinMatHang();
                    }
                    else
                    {
                        MessageBox.Show("Không thể xóa! Mặt hàng này đang được sử dụng trong hệ thống.",
                                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        // **************************************************
        // bắt sự kiện nút lưu dữ liệu vào danh sách
        // **************************************************
        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            if (!KiemTraTen(txtTenHang.Text)) return;
            if (!KiemTraGiaTien(txtGiaNhap.Text)) return;
            if (!KiemTraGiaTien(txtGIaXuat.Text)) return;
            if (!KiemTraGhiChu(txtGhiChu.Text)) return;
            if (!KiemTraDonViBan(txtDonViBan.Text)) return;
            if (!KiemTraGiaNhapXuat(txtGiaNhap.Text, txtGIaXuat.Text)) return;


            if (currentAction == "THEM")
            {
                DTO_MatHang mh = new DTO_MatHang
                {
                    MHID = txtMaMatHang.Text,
                    TenHang = txtTenHang.Text.Trim(),
                    LoaiHang = cboLoaiHang.Text,
                    DonVi = txtDonViBan.Text.Trim(),
                    GiaNhap = decimal.Parse(txtGiaNhap.Text),
                    GiaBan = decimal.Parse(txtGIaXuat.Text),
                    GhiChu = txtGhiChu.Text,
                    HinhAnh = txtHinhAnh.Text,
                    TrangThai = 1
                };

                if (bul.ThemMatHang(mh))
                {
                    MessageBox.Show("Thêm mặt hàng thành công!", "Thông báo");
                    LoadThongTinMatHang();
                }

                btnThem.BackColor = btnSua.BackColor = Color.Gainsboro;
                currentAction = "";
            }

            if (currentAction == "SUA")
            {
                DTO_MatHang mh = new DTO_MatHang
                {
                    MaHang = MaMatHang,
                    MHID = txtMaMatHang.Text.Trim(),
                    TenHang = txtTenHang.Text.Trim(),
                    LoaiHang = cboLoaiHang.Text,
                    DonVi = txtDonViBan.Text.Trim(),
                    GiaNhap = decimal.Parse(txtGiaNhap.Text),
                    GiaBan = decimal.Parse(txtGIaXuat.Text),
                    GhiChu = txtGhiChu.Text.Trim(),
                    HinhAnh = txtHinhAnh.Text,
                    TrangThai = 1
                };

                if (bul.SuaMatHang(mh))
                {
                    MessageBox.Show("Cập nhật mặt hàng thành công!", "Thông báo");
                    LoadThongTinMatHang();
                }


                btnThem.BackColor = btnSua.BackColor = Color.Gainsboro;
                currentAction = "";
            }

        }

        // **************************************************
        // bắt sự kiện nút làm mới
        // **************************************************
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            Clear();
            btnThem.BackColor = btnSua.BackColor = Color.Gainsboro;
        }

        private void dgvMatHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            Clear();
            int i = 0;
            int dong = e.RowIndex;
            if (dong >= 0)
            {
                MaMatHang = int.Parse(dgvMatHang.Rows[dong].Cells[i++].Value.ToString());
                txtMaMatHang.Text = dgvMatHang.Rows[dong].Cells[i++].Value.ToString();
                txtTenHang.Text = dgvMatHang.Rows[dong].Cells[i++].Value.ToString();
                cboLoaiHang.Text = dgvMatHang.Rows[dong].Cells[i++].Value.ToString();
                txtDonViBan.Text = dgvMatHang.Rows[dong].Cells[i++].Value.ToString();
                txtGiaNhap.Text = dgvMatHang.Rows[dong].Cells[i++].Value.ToString();
                txtGIaXuat.Text = dgvMatHang.Rows[dong].Cells[i++].Value.ToString();
                txtGhiChu.Text = dgvMatHang.Rows[dong].Cells[i++].Value.ToString();

                // load hình ảnh 
                var cellValue = dgvMatHang.Rows[e.RowIndex].Cells["HinhAnh"].Value;

                if (cellValue != null && !string.IsNullOrWhiteSpace(cellValue.ToString()))
                {
                    txtHinhAnh.Text = cellValue.ToString();

                    //truy cập đường dẫn từ project
                    string duongDanAnh = Path.Combine(Application.StartupPath, "Image", "MatHang", txtHinhAnh.Text);
                    if (File.Exists(duongDanAnh)) // kiểm tra nếu tồn tại thì load ảnh lên picturebox
                    {
                        if (picHinhAnh.Image != null)
                        {
                            picHinhAnh.Image.Dispose();
                            picHinhAnh.Image = null;
                        }

                        picHinhAnh.Image = Image.FromFile(duongDanAnh);// load ảnh
                    }
                    else
                    {
                        picHinhAnh.Image = null;
                    }
                }
                else
                {
                    txtHinhAnh.Text = string.Empty;
                    picHinhAnh.Image = null;
                }
            }
        }

        // **************************************************
        // bắt sự kiện nút chọn hình ảnh
        // **************************************************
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
                    string thuMucDich = Path.Combine(Application.StartupPath, "Image", "MatHang");
                    string duongDanDich = Path.Combine(thuMucDich, tenFileAnh);

                    // nếu thư mục chưa tồn tại thì tạo mới
                    if (!Directory.Exists(thuMucDich))
                        Directory.CreateDirectory(thuMucDich);

                    // nếu ảnh chưa tồn tại thì copy ảnh đã chọn vào thư mục project
                    if (!File.Exists(duongDanDich))
                        File.Copy(fileNguon, duongDanDich, false);

                    txtHinhAnh.Text = tenFileAnh;

                    picHinhAnh.Image = Image.FromFile(duongDanDich);
                }
            }
        }

        private void cboLoaiHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnChonAnh.Enabled = true;
            txtGIaXuat.Text = string.Empty;
            if (cboLoaiHang.Text == "Vật tư")
            {
                btnChonAnh.Enabled = false;
                txtGIaXuat.Text = "0";
            }
        }
    }
}
