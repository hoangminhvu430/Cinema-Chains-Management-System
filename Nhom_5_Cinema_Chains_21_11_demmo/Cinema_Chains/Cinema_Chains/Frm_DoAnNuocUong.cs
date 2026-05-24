using BUL;
using DAL;
using DTO;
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

namespace Cinema_Chains
{
    public partial class Frm_DoAnNuocUong : Form
    {
        // Danh sách lưu mã món lẻ và số lượng
        private List<(int MaHang, int SoLuong)> listMonLe = new List<(int, int)>();

        // Danh sách lưu mã combo và số lượng
        private List<(int MaCombo, int SoLuong)> listCombo = new List<(int, int)>();


        private readonly DTO_NhanVien nhanVien;
        private Dictionary<string, (int SoLuong, decimal DonGia)> gioHang
    = new Dictionary<string, (int, decimal)>();
        BUL_KhachHang bulKH = new BUL_KhachHang();
        BUL_HoaDonDoAn bulHdDoAn = new BUL_HoaDonDoAn();
        BUL_ChiTietHoaDonDoAn bulChiTietHdDoAn = new BUL_ChiTietHoaDonDoAn();
        BUL_ChiTietHoaDonCombo bulChiTietHdCombo = new BUL_ChiTietHoaDonCombo();
        BUL_Kho bulKho = new BUL_Kho();
        BUL_Combo bul_ComBo = new BUL_Combo();
        BUL_ChiTietCombo bulCTCB = new BUL_ChiTietCombo();
        private int maHD = -1;
        public Frm_DoAnNuocUong(DTO_NhanVien nv)
        {
            InitializeComponent();
            this.nhanVien = nv;
        }
        private void Frm_DoAnNuocUong_Load(object sender, EventArgs e)
        {
            cboKhachHang.DataSource = bulKH.LayDanhSachKhachHang();
            cboKhachHang.DisplayMember = "HoTen";
            cboKhachHang.ValueMember = "MaKH";
            cboKhachHang.SelectedIndex = 0;


            HienThiTatCa();
            LoadDSHoaDonDoAn();
            dgvVeDoAn.Columns["MaKH"].Visible = false;
            fpnlHienThiDSDoAn.WrapContents = true;
            fpnlHienThiDSDoAn.AutoScroll = true;
            fpnlHienThiDSDoAn.AutoSize = false;
            dgvVeDoAn.AutoGenerateColumns = true;
            dgvVeDoAn.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVeDoAn.MultiSelect = false;


        }

        private void HienThiTatCa()
        {
            fpnlHienThiDSDoAn.Controls.Clear();

            BUL_Kho bulKho = new BUL_Kho();
            BUL_Combo bulCombo = new BUL_Combo();

            // ====== Lấy danh sách món lẻ ======
            var dsMon = bulKho.LayDanhSachKhoTheoRap(nhanVien.MaRap ?? 0)
                .Where(x =>
                       (x.LoaiHang == "Bắp rang"
                     || x.LoaiHang == "Nước uống"
                     || x.LoaiHang == "Snack"
                     || x.LoaiHang == "Trái cây")
                    && x.SoLuongTon > 0
                ).ToList();

            // ====== Lấy danh sách combo ======
            var dsCombo = bulCombo.LayComboTonKho(nhanVien.MaRap??0);


            // ------------------------------------------------------
            //     Tạo FlowPanel chứa Món Lẻ
            // ------------------------------------------------------
            FlowLayoutPanel fpMonLe = new FlowLayoutPanel()
            {
                Width = fpnlHienThiDSDoAn.Width - 25,
                AutoSize = true,
                WrapContents = true,
                FlowDirection = FlowDirection.LeftToRight,
                Margin = new Padding(10)
            };

            // Tiêu đề món lẻ
            Label lblMonLe = new Label()
            {
                Text = "MÓN LẺ",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                Width = fpnlHienThiDSDoAn.Width - 20,
                Height = 40,
                TextAlign = ContentAlignment.MiddleLeft
            };


            // Thêm card món lẻ
            foreach (var item in dsMon)
            {
                fpMonLe.Controls.Add(TaoCardMonAn(item));
            }


            // ------------------------------------------------------
            //      Tạo FlowPanel chứa Combo
            // ------------------------------------------------------
            FlowLayoutPanel fpCombo = new FlowLayoutPanel()
            {
                Width = fpnlHienThiDSDoAn.Width - 25,
                AutoSize = true,
                WrapContents = true,
                FlowDirection = FlowDirection.LeftToRight,
                Margin = new Padding(10)
            };

            // Tiêu đề Combo
            Label lblCombo = new Label()
            {
                Text = "COMBO",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                Width = fpnlHienThiDSDoAn.Width - 20,
                Height = 40,
                TextAlign = ContentAlignment.MiddleLeft
            };


            // Thêm card combo
            foreach (DTO_Combo combo in dsCombo)
            {
                fpCombo.Controls.Add(TaoCardCombo(combo));
            }


            // ------------------------------------------------------
            //      3) Thêm tất cả vào FlowPanel chính
            // ------------------------------------------------------
            fpnlHienThiDSDoAn.Controls.Add(lblMonLe);
            fpnlHienThiDSDoAn.Controls.Add(fpMonLe);

            fpnlHienThiDSDoAn.Controls.Add(lblCombo);
            fpnlHienThiDSDoAn.Controls.Add(fpCombo);
        }



        private Panel TaoCardMonAn(DTO_QuanLyKho item)
        {
            bul_MatHang bulHangHoa = new bul_MatHang();
            var hang = bulHangHoa.LayHangTheoMa(item.MaHang);

            if (hang == null)
                return new Panel();

            Panel pnl = new Panel
            {
                Width = 180,
                Height = 270,   // tăng chiều cao để chứa ô số lượng
                Margin = new Padding(10),
                BackColor = Color.WhiteSmoke,
                BorderStyle = BorderStyle.FixedSingle
            };

            PictureBox pic = new PictureBox
            {
                Width = 160,
                Height = 150,
                SizeMode = PictureBoxSizeMode.Zoom,
                Top = 10,
                Left = 10
            };

            string duongDanAnh = hang.HinhAnh;
            if (!string.IsNullOrEmpty(duongDanAnh) && !Path.IsPathRooted(duongDanAnh))
                duongDanAnh = Path.Combine(Application.StartupPath, "Image", "MatHang", duongDanAnh);

            if (File.Exists(duongDanAnh))
            {
                using (var fs = new FileStream(duongDanAnh, FileMode.Open, FileAccess.Read, FileShare.Read))
                using (var img = Image.FromStream(fs))
                    pic.Image = new Bitmap(img);
            }

            Label lblTen = new Label
            {
                Text = hang.TenHang,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Width = pnl.Width,
                Top = 165,
                Height = 20
            };

            Label lblGia = new Label
            {
                Text = $"{item.GiaBan:#,##0} đ",
                ForeColor = Color.DarkGreen,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Width = pnl.Width,
                Top = 190,
                Height = 20
            };


            // ============ Ô số lượng ============
            Button btnMinus = new Button()
            {
                Text = "-",
                Width = 30,
                Height = 25,
                Left = 40,
                Top = 220
            };

            TextBox txtSL = new TextBox()
            {
                Text = "0",
                Width = 40,
                Left = 75,
                Top = 220,
                TextAlign = HorizontalAlignment.Center
            };
            txtSL.ReadOnly = true;
            Button btnPlus = new Button()
            {
                Text = "+",
                Width = 30,
                Height = 25,
                Left = 120,
                Top = 220
            };

            // Sự kiện
            btnMinus.Click += (s, e) =>
            {
                int sl = int.Parse(txtSL.Text);
                if (sl > 0) sl--;
                txtSL.Text = sl.ToString();
                CapNhatDanhSachVaTien(hang.TenHang, sl, item.GiaBan);

                // ===== Cập nhật listMonLe =====
                if (sl == 0)
                    listMonLe.RemoveAll(x => x.MaHang == item.MaHang);
                else
                {
                    var index = listMonLe.FindIndex(x => x.MaHang == item.MaHang);
                    if (index >= 0)
                        listMonLe[index] = (item.MaHang, sl);
                    else
                        listMonLe.Add((item.MaHang, sl));
                }
            };

            btnPlus.Click += (s, e) =>
            {
                int sl = int.Parse(txtSL.Text);
                sl++;
                txtSL.Text = sl.ToString();
                CapNhatDanhSachVaTien(hang.TenHang, sl, item.GiaBan);

                // ===== Cập nhật listMonLe =====
                var index = listMonLe.FindIndex(x => x.MaHang == item.MaHang);
                if (index >= 0)
                    listMonLe[index] = (item.MaHang, sl);
                else
                    listMonLe.Add((item.MaHang, sl));
            };

            pnl.Controls.Add(pic);
            pnl.Controls.Add(lblTen);
            pnl.Controls.Add(lblGia);
            pnl.Controls.Add(btnMinus);
            pnl.Controls.Add(txtSL);
            pnl.Controls.Add(btnPlus);

            return pnl;
        }
        private Panel TaoCardCombo(DTO_Combo combo)
        {
            Panel pnl = new Panel();
            pnl.Width = 250;
            pnl.Height = 200;
            pnl.Margin = new Padding(10);
            pnl.BackColor = Color.AntiqueWhite;
            pnl.BorderStyle = BorderStyle.FixedSingle;

            PictureBox pic = new PictureBox()
            {
                Width = 80,
                Height = 80,
                Left = 10,
                Top = 10,
                SizeMode = PictureBoxSizeMode.Zoom
            };

            string imagePath = Path.Combine(Application.StartupPath, "Image", "Combo", combo.HinhAnh ?? "");

            if (File.Exists(imagePath))
                pic.Image = Image.FromFile(imagePath);

            Label lblTen = new Label
            {
                Text = combo.TenCombo,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.Maroon,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Width = pnl.Width - 100,
                Top = 10,
                Left = 100,
                Height = 80
            };

            Label lblGia = new Label
            {
                Text = $"Giá: {combo.Gia:#,##0} đ",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.DarkBlue,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Width = pnl.Width - 100,
                Top = 45,
                Left = 100,
                Height = 20
            };

            Label lblMoTa = new Label
            {
                Text = combo.MoTa,
                Font = new Font("Segoe UI", 9),
                AutoSize = false,
                Width = pnl.Width - 20,
                Top = 95,
                Left = 10,
                Height = 40
            };


            // ========= Ô số lượng ==========
            Button btnMinus = new Button()
            {
                Text = "-",
                Width = 30,
                Height = 25,
                Left = 60,
                Top = 150
            };

            TextBox txtSL = new TextBox()
            {
                Text = "0",
                Width = 45,
                Left = 95,
                Top = 150,
                TextAlign = HorizontalAlignment.Center
            };
            txtSL.ReadOnly = true;

            Button btnPlus = new Button()
            {
                Text = "+",
                Width = 30,
                Height = 25,
                Left = 145,
                Top = 150
            };

            // Sự kiện
            btnMinus.Click += (s, e) =>
            {
                int sl = int.Parse(txtSL.Text);
                if (sl > 0) sl--;
                txtSL.Text = sl.ToString();
                CapNhatDanhSachVaTien(combo.TenCombo, sl, combo.Gia);

                // ===== Cập nhật listCombo =====
                if (sl == 0)
                    listCombo.RemoveAll(x => x.MaCombo == combo.MaCombo);
                else
                {
                    var index = listCombo.FindIndex(x => x.MaCombo == combo.MaCombo);
                    if (index >= 0)
                        listCombo[index] = (combo.MaCombo, sl);
                    else
                        listCombo.Add((combo.MaCombo, sl));
                }
            };

            btnPlus.Click += (s, e) =>
            {
                int sl = int.Parse(txtSL.Text);
                sl++;
                txtSL.Text = sl.ToString();
                CapNhatDanhSachVaTien(combo.TenCombo, sl, combo.Gia);

                // ===== Cập nhật listCombo =====
                var index = listCombo.FindIndex(x => x.MaCombo == combo.MaCombo);
                if (index >= 0)
                    listCombo[index] = (combo.MaCombo, sl);
                else
                    listCombo.Add((combo.MaCombo, sl));
            };



            pnl.Controls.Add(pic);
            pnl.Controls.Add(lblTen);
            pnl.Controls.Add(lblGia);
            pnl.Controls.Add(lblMoTa);
            pnl.Controls.Add(btnMinus);
            pnl.Controls.Add(txtSL);
            pnl.Controls.Add(btnPlus);

            return pnl;
        }


        private void LoadDSHoaDonDoAn()
        {
            try
            {
                BUL_HoaDonDoAn busHD = new BUL_HoaDonDoAn();
                var ds = busHD.LayTheoMaNV(nhanVien.MaNV); // Lấy hóa đơn theo nhân viên đang đăng nhập

                // Nếu muốn hiển thị theo cột nhất định, bạn có thể map lại
                var dt = ds.Select(hd => new
                {
                    MãHĐ = hd.HDDAID,
                    HDMa = hd.MaHDDoAn,
                    NgàyLập = hd.NgayLap,
                    MaKH = hd.MaKH,
                    KháchHàng = hd.TenKhachHang,
                    MãNhânViên = hd.NVID,
                    NhânViên = hd.TenNhanVien,
                    PhươngThức = hd.PhuongThucThanhToan
                }).ToList();

                dgvVeDoAn.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi load hóa đơn: " + ex.Message);
            }
        }

        private void btnMua_Click(object sender, EventArgs e)
        {
            if(listCombo.Count == 0 && listMonLe.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn món!!!", "Thông báo");
                return;
            }

            List<(int MaHang, int SoLuong)> dsMatHangCanMua = new List<(int, int)>();
            // Món lẻ
            foreach (var item in listMonLe)
                dsMatHangCanMua.Add((item.MaHang, item.SoLuong));

            // Combo: lấy chi tiết combo rồi nhân số lượng combo
            foreach (var combo in listCombo)
            {
                var chiTiet = bulChiTietHdCombo.LayCTComboTheoMaHD(maHD);
                foreach (var ct in chiTiet)
                {
                    dsMatHangCanMua.Add((ct.MaCombo, ct.SoLuong * combo.SoLuong));
                }
            }

            // --------- KIỂM TRA TỒN KHO ---------
            foreach (var mh in dsMatHangCanMua)
            {
                int ketQua = bulKho.KiemTraTonKho(nhanVien.MaRap ?? 0, mh.MaHang, mh.SoLuong);

                if (ketQua == -1)
                {
                    MessageBox.Show("Số lượng hàng không đủ để đặt!", "Lỗi");
                    return;
                }
                else if (ketQua == 0)
                {
                    MessageBox.Show("Mặt hàng không tồn tại trong kho!", "Lỗi");
                    return;
                }
            }
            gioHang.Clear();
            LoadDSHoaDonDoAn();
            DTO_HoaDonDoAn hd = new DTO_HoaDonDoAn();
            hd.HDDAID = bulHdDoAn.TaoHDDAID();
            if (radChuyenKhoan.Checked)
            {
                hd.PhuongThucThanhToan = radChuyenKhoan.Text;
            }
            else
            {
                hd.PhuongThucThanhToan = radTienMat.Text;
            }
            hd.MaNV = nhanVien.MaNV;
            hd.MaKH = int.Parse(cboKhachHang.SelectedValue.ToString());
            hd.NgayLap = dtpNgayLap.Value;

            int maHoaDon = bulHdDoAn.ThemHoaDon(hd);
            var dsMatHang = bulHdDoAn.layMHTheoHD(maHoaDon);

            foreach (var item in listMonLe)
            {
                bulChiTietHdDoAn.ThemCTDoAn(maHoaDon, item.MaHang, item.SoLuong);
            }

            foreach (var item in listCombo)
            {
                bulChiTietHdCombo.ThemCTCombo(maHoaDon, item.MaCombo, item.SoLuong);
            }
            
            foreach( var item in dsMatHang)
            {
                
                    bulKho.TruKhoKhiBan(nhanVien.MaRap ?? 0, item.MaHang, item.SoLuong ?? 0);
                
            }
            MessageBox.Show("Đặt đồ ăn thành công.", "Thông báo");
            txtDanhSach.Clear();
            txtThanhTien.Clear();
            listMonLe.Clear();
            listCombo.Clear();
            HienThiTatCa();
            LoadDSHoaDonDoAn();
        }

        private void CapNhatDanhSachVaTien(string ten, int soluong, decimal dongia)
        {
            // Cập nhật giỏ hàng
            if (soluong == 0)
            {
                if (gioHang.ContainsKey(ten))
                    gioHang.Remove(ten);
            }
            else
            {
                gioHang[ten] = (soluong, dongia);
            }

            // ======= Cập nhật danh sách multiline =======
            List<string> lines = new List<string>();
            foreach (var item in gioHang)
            {
                lines.Add($"{item.Key} x {item.Value.SoLuong}");
            }
            txtDanhSach.Lines = lines.ToArray();

            // ======= Tính tổng tiền =======
            decimal tong = 0;
            foreach (var item in gioHang)
            {
                tong += item.Value.SoLuong * item.Value.DonGia;
            }

            txtThanhTien.Text = tong.ToString("#,##0") + " đ";
        }

        private void dgvVeDoAn_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int dong = e.RowIndex;
            if (dong >= 0)
            {
                cboKhachHang.SelectedValue = int.Parse(dgvVeDoAn.Rows[dong].Cells["MaKH"].Value.ToString());
                dtpNgayLap.Text = dgvVeDoAn.Rows[dong].Cells["NgàyLập"].Value.ToString();
                if (dgvVeDoAn.Rows[dong].Cells["PhươngThức"].Value.ToString() == radChuyenKhoan.Text)
                {
                    radChuyenKhoan.Checked = true;
                }
                else
                {
                    radTienMat.Checked = true;
                }
                maHD = int.Parse(dgvVeDoAn.Rows[dong].Cells["HDMa"].Value.ToString());
                HienThiChiTietHoaDon(maHD);

            }
        }

        //hàm hiển thị chi tiết hóa đơn
        private void HienThiChiTietHoaDon(int maHD)
        {
            txtDanhSach.Clear();

            List<string> lines = new List<string>();
            decimal tongTienMonLe = 0;
            decimal tongTienCombo = 0;

            // Lấy chi tiết món lẻ
            var ctMonLe = bulChiTietHdDoAn.LayCTTheoMaHD(maHD);
            foreach (var ct in ctMonLe)
            {
                lines.Add($"{ct.TenHang} x {ct.SoLuong}");
                tongTienMonLe += ct.SoLuong * ct.Gia;

            }

            // Lấy chi tiết combo
            var ctCombo = bulChiTietHdCombo.LayCTComboTheoMaHD(maHD);
            foreach (var ct in ctCombo)
            {
                lines.Add($"{ct.TenCombo} x {ct.SoLuong}");
                tongTienCombo += ct.SoLuong * ct.GiaCombo;
            }
            decimal tongTien = tongTienMonLe + tongTienCombo;
            txtThanhTien.Text = tongTien.ToString("#,##0") + " đ";
            txtDanhSach.Lines = lines.ToArray();
        }

        private void btnXuatHoaDon_Click(object sender, EventArgs e)
        {
            // Nếu chưa chọn dòng → maHD vẫn = -1
            if (maHD == -1)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn trong danh sách trước khi xuất!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            // Nếu đã chọn
            Frm_ReportViewXuatHoaDonDoAn frm = new Frm_ReportViewXuatHoaDonDoAn(maHD);
            frm.ShowDialog();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            DialogResult rs = MessageBox.Show("Bạn có muốn xóa không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (rs == DialogResult.Yes)
            {

                bulHdDoAn.XoaHoaDon(maHD);

                MessageBox.Show("Xóa thành công.", "Thông báo");

                txtDanhSach.Clear();
                txtThanhTien.Clear();
                listMonLe.Clear();
                listCombo.Clear();
                HienThiTatCa();
                LoadDSHoaDonDoAn();
            }
        }
    }
}
