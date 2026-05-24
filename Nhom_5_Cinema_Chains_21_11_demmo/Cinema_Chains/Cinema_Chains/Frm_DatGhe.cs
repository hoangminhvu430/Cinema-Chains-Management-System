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
    public partial class Frm_DatGhe : Form
    {
        private List<string> danhSachGheDaChon = new List<string>();

        private void Clear()
        {
            cboKhachHang.SelectedIndex = 0;
            dtpNgayLap.ResetText();
            danhSachGheDaChon.Clear();
            txtGheDaChon.Text = string.Join(", ", danhSachGheDaChon);
            txtTongTien.Text = HienThiTongTien().ToString("N0") + " VND";
            LoadThongTin();
            btnXacNhan.Enabled = false;
        }
        private int MaHoaDon = 0;
        BUL_Phong bulPhong = new BUL_Phong();
        BUL_HoaDonVe bulVe = new BUL_HoaDonVe();
        BUL_ChiTietHoaDonVe bulCTVe = new BUL_ChiTietHoaDonVe();
        BUL_KhachHang bulKH = new BUL_KhachHang();

        private int maKH = 1;
        private readonly DTO_NhanVien NhanVienLogIn;
        private readonly Cinema_ChainsDataContext db = dal_KetNoi.GetDataContext();
        private int maLichChieu;
        private int? maCombo = null;
        private int? maCombo1 = null;
        public Frm_DatGhe(int maLichChieu, DTO_NhanVien nv, int? maCombo = null)
        {
            InitializeComponent();
            this.maLichChieu = maLichChieu;
            this.maCombo = maCombo;
            NhanVienLogIn = nv;
        }
        // ============================
        //Chỉ khách hàng đang hoạt động
        // ============================
        private void LoadKhachHangHoatDong()
        {
            var ds = bulKH.LayDanhSachKhachHang()
                .Select(kh => new
                {
                    MaKH = kh.MaKH,
                    KHID = kh.KHID,
                    ThongTin = kh.KHID + " - " + kh.HoTen
                }).ToList();

            cboKhachHang.DataSource = ds;
            cboKhachHang.DisplayMember = "ThongTin";
            cboKhachHang.ValueMember = "MaKH";
        }

        // ============================
        // Toàn bộ khách hàng
        // ============================
        private void LoadTatCaKhachHang()
        {
            var ds = bulKH.LayToanBoDanhSachKhachHang()
                .Select(kh => new
                {
                    MaKH = kh.MaKH,
                    KHID = kh.KHID,
                    ThongTin = kh.KHID + " - " + kh.HoTen +
                                (kh.TrangThai == "1" ? " (Ngưng hoạt động)" : "")
                }).ToList();

            cboKhachHang.DataSource = ds;
            cboKhachHang.DisplayMember = "ThongTin";
            cboKhachHang.ValueMember = "MaKH";
        }


        private void Frm_DatGhe_Load(object sender, EventArgs e)
        {
            LoadKhachHangHoatDong();
            Clear();
            LoadGhe();
            LoadDanhSachVe();
            txtGheDaChon.Cursor = Cursors.Default;
            cboKhachHang.Enabled = false;
            choPhepChonGhe = false;
            btnDatVe.BackColor = Color.White;
            maCombo1 = maCombo;





        }
        private void TaoGheTuDong(int tongSoGhe)
        {
            groupBoxGhe.Controls.Clear();

            int soCot = 10; 
            int soHang = (int)Math.Ceiling(tongSoGhe / (double)soCot);
            int khoangCach = 8;

            int maxButtonWidth = (groupBoxGhe.Width - (soCot + 1) * khoangCach) / soCot;
            int maxButtonHeight = (groupBoxGhe.Height - (soHang + 1) * khoangCach) / soHang;

            int buttonWidth = Math.Min(maxButtonWidth, 60);
            int buttonHeight = Math.Min(maxButtonHeight, (int)(buttonWidth * 0.7));

            if (buttonWidth < 35) buttonWidth = 35;
            if (buttonHeight < 25) buttonHeight = 25;

            int tongChieuRong = soCot * buttonWidth + (soCot - 1) * khoangCach;
            int tongChieuCao = soHang * buttonHeight + (soHang - 1) * khoangCach;

            int startLeft = (groupBoxGhe.Width - tongChieuRong) / 2;
            int startTop = (groupBoxGhe.Height - tongChieuCao) / 2;

            int gheDaTao = 0;

            for (int i = 0; i < soHang; i++)
            {
                char hang = (char)('A' + i);

                for (int j = 1; j <= soCot && gheDaTao < tongSoGhe; j++)
                {
                    gheDaTao++;

                    Button btnGhe = new Button();
                    btnGhe.Width = buttonWidth;
                    btnGhe.Height = buttonHeight;
                    btnGhe.Left = startLeft + (j - 1) * (buttonWidth + khoangCach);
                    btnGhe.Top = startTop + i * (buttonHeight + khoangCach);
                    btnGhe.Text = $"{hang}{j}";
                    btnGhe.Tag = $"{hang}{j}";
                    btnGhe.BackColor = Color.LightGray;
                    btnGhe.FlatStyle = FlatStyle.Flat;
                    btnGhe.Cursor = Cursors.Hand;
                    btnGhe.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                    btnGhe.Click += BtnGhe_Click;

                    groupBoxGhe.Controls.Add(btnGhe);
                }
            }
        }

        private void LoadGhe()
        {
            int sucChua = bulPhong.LayThongTinPhongTheoLichChieu(maLichChieu).SucChua ?? 0;
            TaoGheTuDong(sucChua);

            // Lấy danh sách ghế đã đặt
            List<string> gheDaDat = bulCTVe.LayDanhSachGheDaDatTheoLichChieu(maLichChieu);

            // Tô đỏ các ghế đã đặt
            foreach (Control ctrl in groupBoxGhe.Controls)
            {
                if (ctrl is Button btn && gheDaDat.Contains(btn.Text))
                {
                    btn.BackColor = Color.Red;
                    btn.Enabled = false;
                }
            }
        }

        private void LoadThongTin()
        {
            var info = (from lc in db.LichChieus
                        join ph in db.Phims on lc.MaPhim equals ph.MaPhim
                        join p in db.PhongChieus on lc.MaPhong equals p.MaPhong
                        where lc.MaLichChieu == maLichChieu
                        select new
                        {
                            ph.TenPhim,
                            lc.NgayChieu,
                            lc.GioBatDau,
                            lc.GioKetThuc,
                            p.TenPhong,
                            p.SucChua
                        }).FirstOrDefault();

            if (info != null)
            {
                txtThongTin.Multiline = true;
                txtThongTin.Clear();
                txtThongTin.Text = $"Tên phim: {info.TenPhim}\r\n" +
                                   $"Ngày chiếu: {info.NgayChieu:dd/MM/yyyy}\r\n" +
                                   $"Giờ bắt đầu: {info.GioBatDau:HH:mm}\r\n" +
                                   $"Giờ kết thúc: {info.GioKetThuc:HH:mm}\r\n" +
                                   $"Vị trí: {info.TenPhong}\r\n";

                if (maCombo != null)
                {
                    var tenCombo = db.Combos
                                     .Where(c => c.MaCombo == maCombo)
                                     .Select(c => c.TenCombo)
                                     .FirstOrDefault();

                    if (!string.IsNullOrEmpty(tenCombo))
                        txtThongTin.Text += $"\n{tenCombo}\r\n";
                }
            }
            else
            {
                txtThongTin.Text = "Không tìm thấy lịch chiếu.";
            }
        }

        private void LoadDanhSachVe()
        {
            radTienMat.Checked = true;
            dgvDSVe.DataSource = bulVe.LayDanhSachHoaDonTheoNhanVienVaLichChieu(NhanVienLogIn.MaNV, maLichChieu);
            dgvDSVe.Columns["MaHDVe"].Visible = false;
            dgvDSVe.Columns["MaLichChieu"].Visible = false;
            dgvDSVe.Columns["TenPhim"].Visible = false;
            dgvDSVe.Columns["MaKH"].Visible = false;
            dgvDSVe.Columns["MaNV"].Visible = false;
            dgvDSVe.Columns["MaCombo"].Visible = false;
        }
        // *********************************************************************
        // bắt sự kiện chọn ghế
        // *********************************************************************
        private bool choPhepChonGhe = false;

        private void BtnGhe_Click(object sender, EventArgs e)
        {

            if (!choPhepChonGhe)
            {
                MessageBox.Show("Vui lòng nhấn 'Đặt vé' để chọn ghế!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            Button btn = sender as Button;
            string tenGhe = btn.Tag.ToString();

            if (btn.BackColor == Color.LightGray)
            {
                btn.BackColor = Color.LightGreen;

                if (!danhSachGheDaChon.Contains(tenGhe))
                    danhSachGheDaChon.Add(tenGhe);

                // Hiển thị ra textbox
                txtTongTien.Text = HienThiTongTien().ToString("N0") + " VND";
            }
            else
            {
                btn.BackColor = Color.LightGray;

                danhSachGheDaChon.Remove(tenGhe);
                txtTongTien.Text = HienThiTongTien().ToString("N0") + " VND";
            }

            txtGheDaChon.Text = string.Join(", ", danhSachGheDaChon);
        }

        // *********************************************************************
        // thêm vé mới
        // *********************************************************************
        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            if(danhSachGheDaChon.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ghế!!!!");
                return;
            }
            DTO_HoaDonVe newHD = new DTO_HoaDonVe();
            newHD.HDVID = bulVe.SinhMaHoaDonTuDong();
            newHD.MaLichChieu = maLichChieu;
            newHD.MaKH = int.Parse(cboKhachHang.SelectedValue.ToString());
            newHD.MaNV = NhanVienLogIn.MaNV;
            newHD.NgayLap = dtpNgayLap.Value;
            if (radTienMat.Checked)
                newHD.PhuongThucThanhToan = radTienMat.Text;
            else newHD.PhuongThucThanhToan = radChuyenKhoan.Text;
            newHD.MaCombo = maCombo;
            int maHDVe = bulVe.ThemHoaDonVe(newHD);

            foreach (string item in danhSachGheDaChon)
            {
                DTO_ChiTietHoaDonVe newCTVe = new DTO_ChiTietHoaDonVe();
                newCTVe.CTVID = bulCTVe.SinhMaChiTietTuDong();
                newCTVe.MaHDVe = maHDVe;
                newCTVe.Ghe = item;
                bulCTVe.ThemChiTietHoaDonVe(newCTVe);
            }


            // cộng điểm tích lũy cho khách
            int maKH = int.Parse(cboKhachHang.SelectedValue.ToString());
            var kh = db.KhachHangs.FirstOrDefault(k => k.MaKH == maKH);
            if (kh != null)
            {
                kh.DiemTichLuy += danhSachGheDaChon.Count; // đặt bao nhiêu ghế sẽ được cộng bấy nhiêu điểm
                db.SubmitChanges();
            }
            Clear();
            LoadGhe();
            LoadDanhSachVe();
            MessageBox.Show("Đặt vé thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void btHuy_Click(object sender, EventArgs e)
        {
            if (dgvDSVe.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn vé cần hủy!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy mã hóa đơn từ dòng đang chọn
            int maHDVe = Convert.ToInt32(dgvDSVe.SelectedRows[0].Cells["MaHDVe"].Value);

            // Xác nhận xóa
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn hủy vé này không?",
                                                  "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                bulVe.XoaHoaDonVe(maHDVe);
                MessageBox.Show("Đã hủy vé thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Clear();
                LoadGhe();
                LoadDanhSachVe();

            }
        }

        private void cboKhachHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (int.TryParse(cboKhachHang.SelectedValue?.ToString(), out int id))
            {
                maKH = id;
            }
        }

        private void txtQuayLai_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private decimal HienThiTongTien()
        {
            // Lấy giá vé theo mã lịch chiếu
            decimal giaVe = (from lc in db.LichChieus
                             where lc.MaLichChieu == maLichChieu
                             select lc.GiaVe ?? 0).FirstOrDefault();
            decimal tongTien = giaVe * danhSachGheDaChon.Count;

            // Lấy giá combo
            decimal giaCombo = 0;
            if (maCombo.HasValue)
            {
                giaCombo = (from c in db.Combos
                            where c.MaCombo == maCombo
                            select c.Gia).FirstOrDefault();
                tongTien = (giaVe + giaCombo * (decimal)0.8) * danhSachGheDaChon.Count; 
            }
            return tongTien;
        }

        private void dgvDSVe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            btnXuatVe.Enabled = true;
            choPhepChonGhe = false;
            btnDatVe.BackColor = Color.White;
            LoadTatCaKhachHang();
            cboKhachHang.Enabled = false;
            Clear();
            int dong = e.RowIndex;
            if(dong >= 0)
            {
                MaHoaDon = int.Parse(dgvDSVe.Rows[dong].Cells["MaHDVe"].Value.ToString());
                cboKhachHang.SelectedValue = int.Parse(dgvDSVe.Rows[dong].Cells["MaKH"].Value.ToString());
                dtpNgayLap.Text = dgvDSVe.Rows[dong].Cells["NgayLap"].Value.ToString();
                if(dgvDSVe.Rows[dong].Cells["MaCombo"].Value == null)
                {
                    maCombo = null;
                }
                else
                {
                    maCombo = int.Parse(dgvDSVe.Rows[dong].Cells["MaCombo"].Value.ToString());
                    
                }
                LoadThongTin();

                // ============================================
                // 🔹 Hiển thị danh sách ghế của hóa đơn này
                // ============================================
                danhSachGheDaChon.Clear();

                // Lấy danh sách ghế trong chi tiết hóa đơn
                var gheList = (from ct in db.ChiTietHoaDonVes
                               where ct.MaHDVe == MaHoaDon
                               select ct.Ghe).ToList();

                danhSachGheDaChon.AddRange(gheList);

                // Cập nhật textbox hiển thị ghế
                txtGheDaChon.Text = string.Join(", ", danhSachGheDaChon);

                LoadGhe();

                // Tô màu xanh lá cho ghế thuộc hóa đơn đang chọn
                foreach (Control ctrl in groupBoxGhe.Controls)
                {
                    if (ctrl is Button btn && danhSachGheDaChon.Contains(btn.Text))
                    {
                        btn.BackColor = Color.LightGreen;
                    }
                }

                // Hiển thị tổng tiền tương ứng
                txtTongTien.Text = HienThiTongTien().ToString("N0") + " VND";

                if (dgvDSVe.Rows[dong].Cells["PhuongThucThanhToan"].Value.ToString() == "Tiền mặt")
                {
                    radTienMat.Checked = true;
                }
                else radChuyenKhoan.Checked = true;

            }
        }

        private void btnDatVe_Click(object sender, EventArgs e)
        {
            LoadKhachHangHoatDong();
            maCombo = maCombo1;
            Clear();
            LoadGhe();
            btnXacNhan.Enabled = true;
            cboKhachHang.Enabled = true;
            choPhepChonGhe = true;
            btnDatVe.BackColor = Color.LightGreen;
            btnXuatVe.Enabled = false;
        }

        private void btnXuatVe_Click(object sender, EventArgs e)
        {
            int maHDVe = MaHoaDon;
            Frm_ReportViewXuatVe frm = new Frm_ReportViewXuatVe(maHDVe);
            frm.ShowDialog();
        }
    }
}
