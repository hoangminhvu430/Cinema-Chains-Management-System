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
    public partial class Frm_ThongTinChiTietPhim : Form
    {
        private readonly DTO_NhanVien NhanVienLogIn;
        private DTO_Phim phim;
        private bool comboEnabled = false;
        private int? maComboChon = null;

        BUL_Phim bulPhim = new BUL_Phim();
        BUL_Combo bulCombo = new BUL_Combo();
        public Frm_ThongTinChiTietPhim(DTO_Phim phim, DTO_NhanVien nv)
        {
            InitializeComponent();
            this.phim = phim;
            NhanVienLogIn = nv;
        }

        // Hàm lấy danh sách combo đồ ăn
        private void HienThiComboDoAn()
        {
            flpComboDoAn.Controls.Clear();

            var dsCombo = bulCombo.LayDanhSachComboDangSuDung();
            if (dsCombo == null || dsCombo.Count == 0)
                return;

            foreach (var cb in dsCombo)
            {
                // Tạo panel chứa combo
                Panel pnl = new Panel();
                pnl.Width = 150;
                pnl.Height = 200;
                pnl.BorderStyle = BorderStyle.FixedSingle;
                pnl.Margin = new Padding(10);
                pnl.BackColor = Color.WhiteSmoke;

                // ========== HÌNH ẢNH ==========
                PictureBox pic = new PictureBox();
                pic.Dock = DockStyle.Top;
                pic.Height = 100;
                pic.SizeMode = PictureBoxSizeMode.Zoom;

                string duongDanAnh = cb.HinhAnh;
                if (!string.IsNullOrEmpty(duongDanAnh) && !Path.IsPathRooted(duongDanAnh))
                    duongDanAnh = Path.Combine(Application.StartupPath, "Image", "Combo", duongDanAnh);

                if (!string.IsNullOrEmpty(duongDanAnh) && File.Exists(duongDanAnh))
                {
                    try
                    {
                        using (var fs = new FileStream(duongDanAnh, FileMode.Open, FileAccess.Read, FileShare.Read))
                        {
                            using (var img = Image.FromStream(fs))
                            {
                                pic.Image = new Bitmap(img);
                            }
                        }
                    }
                    catch
                    {
                        pic.Image = null;
                    }
                }

                // ========== TÊN COMBO ==========
                TextBox txtTen = new TextBox();
                txtTen.Text = cb.TenCombo;
                txtTen.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                txtTen.TextAlign = HorizontalAlignment.Center;
                txtTen.Dock = DockStyle.Top;

                txtTen.Multiline = true;
                txtTen.ReadOnly = true;
                txtTen.BorderStyle = BorderStyle.None;
                txtTen.BackColor = Color.WhiteSmoke;
                txtTen.Height = 45;
                txtTen.ScrollBars = ScrollBars.None;
                txtTen.Cursor = Cursors.Default;
                txtTen.TabStop = false;

                // ========== GIÁ ==========
                Label lblGia = new Label();
                lblGia.Text = $"{cb.Gia:N0} đ";
                lblGia.ForeColor = Color.DarkRed;
                lblGia.Font = new Font("Segoe UI", 10, FontStyle.Regular);
                lblGia.TextAlign = ContentAlignment.MiddleCenter;
                lblGia.Dock = DockStyle.Top;
                lblGia.Height = 25;

                // ========== RADIO BUTTON CHỌN COMBO ==========
                RadioButton rdoChon = new RadioButton();
                rdoChon.Text = "Chọn combo";
                rdoChon.Dock = DockStyle.Bottom;
                rdoChon.Height = 30;
                rdoChon.TextAlign = ContentAlignment.MiddleCenter;
                rdoChon.Font = new Font("Segoe UI", 9, FontStyle.Regular);
                rdoChon.BackColor = Color.WhiteSmoke;
                rdoChon.Tag = cb; // lưu combo tương ứng

                // Khi chọn radio → bỏ chọn các radio khác
                rdoChon.CheckedChanged += (s, e) =>
                {
                    if (rdoChon.Checked)
                    {
                        maComboChon = cb.MaCombo;
                        // Bỏ chọn tất cả radio khác
                        foreach (Control item in flpComboDoAn.Controls)
                        {
                            if (item is Panel p)
                            {
                                var radios = p.Controls.OfType<RadioButton>();
                                foreach (var r in radios)
                                {
                                    if (r != rdoChon)
                                        r.Checked = false;
                                }
                            }
                        }
                    }
                };

                //Action removeSelect = () =>
                //{
                //    if (rdoChon.Checked)
                //        rdoChon.Checked = false;
                //};

                //// Double click vào panel hoặc control con → bỏ chọn combo
                //pnl.MouseDoubleClick += (s, e) => removeSelect();

                //// Gắn double click cho từng control con trong panel
                //foreach (Control ctrl in new Control[] { pic, txtTen, lblGia, rdoChon })
                //{
                //    ctrl.MouseDoubleClick += (s, e) => removeSelect();
                //}
                //foreach (Control ctrl in new Control[] { pic, txtTen, lblGia })
                //{
                //    ctrl.Click += (s, e) => rdoChon.Checked = true;
                //}
                lblGia.Cursor = Cursors.Default;
                txtTen.Cursor = Cursors.Default;
                txtTen.MouseDown += (s, e) => pnl.Focus();

                pnl.Controls.Add(rdoChon);


                pnl.Controls.Add(rdoChon);
                pnl.Controls.Add(lblGia);
                pnl.Controls.Add(txtTen);
                pnl.Controls.Add(pic);

                flpComboDoAn.Controls.Add(pnl);
            }
        }

        private void KhoaComboDoAn(bool mo)
        {
            foreach (Control panel in flpComboDoAn.Controls)
            {
                if (panel is Panel p)
                {
                    foreach (Control ctrl in p.Controls)
                    {
                        ctrl.Enabled = mo;
                    }
                }
            }

            comboEnabled = mo;
        }



        // Hàm lấy danh sách ngày chiếu của phim 
        private void LoadNgayChieu(int maPhim)
        {
            flpNgay.Controls.Clear();

            var dsNgay = bulPhim.LayLichChieuTheoPhim(maPhim)
                                      .Select(l => l.NgayChieu.HasValue ? l.NgayChieu.Value.Date : DateTime.MinValue)
                                      .Distinct()
                                      .OrderBy(d => d)
                                      .ToList();

            foreach (var ngay in dsNgay)
            {
                Button btnNgay = new Button();
                btnNgay.Text = ngay.ToString("dd/MM/yyyy");
                btnNgay.Width = 120;
                btnNgay.Height = 40;
                btnNgay.BackColor = Color.LightSteelBlue;
                btnNgay.Tag = ngay; // lưu ngày để xử lý click
                btnNgay.Click += BtnNgay_Click;

                flpNgay.Controls.Add(btnNgay);
            }
        }

        private void BtnNgay_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            DateTime ngay = (DateTime)btn.Tag;

            HienThiSuatChieu(phim.MaPhim, ngay);
        }

        // Hàm tải dữ liệu lịch chiếu
        private void HienThiSuatChieu(int maPhim, DateTime ngay)
        {
            flpSuatChieu.Controls.Clear();

            var dsLichChieu = bulPhim.LayLichChieuTheoPhimTheoNgay(maPhim, ngay);

            foreach (var lc in dsLichChieu)
            {
                Panel pnl = new Panel();
                pnl.Width = 160;
                pnl.Height = 80;
                pnl.Margin = new Padding(6);
                pnl.BackColor = Color.White; // nền trắng
                pnl.BorderStyle = BorderStyle.FixedSingle;
                pnl.Cursor = Cursors.Hand;
                pnl.Tag = lc; // lưu thông tin để xử lý khi click

                // Hiệu ứng hover
                pnl.MouseEnter += (s, e) =>
                {
                    pnl.BackColor = Color.FromArgb(240, 240, 240); // xám nhạt khi hover
                };
                pnl.MouseLeave += (s, e) =>
                {
                    pnl.BackColor = Color.White; // trở lại nền trắng
                };

                // Giờ chiếu
                Label lblGio = new Label();
                lblGio.Text = $"{lc.GioBatDau:HH\\:mm} - {lc.GioKetThuc:HH\\:mm}";
                lblGio.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                lblGio.ForeColor = Color.FromArgb(30, 30, 30);
                lblGio.TextAlign = ContentAlignment.MiddleCenter;
                lblGio.Dock = DockStyle.Top;
                lblGio.Height = 25;

                // Phòng chiếu
                Label lblPhong = new Label();
                lblPhong.Text = $"Vị trí: {lc.TenPhong}";
                lblPhong.ForeColor = Color.FromArgb(70, 70, 70);
                lblPhong.TextAlign = ContentAlignment.MiddleCenter;
                lblPhong.Dock = DockStyle.Top;
                lblPhong.Height = 25;

                // Giá vé
                Label lblGia = new Label();
                lblGia.Text = $"{lc.GiaVe:N0} đ";
                lblGia.ForeColor = Color.FromArgb(0, 120, 215); // xanh dương nhạt
                lblGia.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                lblGia.TextAlign = ContentAlignment.MiddleCenter;
                lblGia.Dock = DockStyle.Top;
                lblGia.Height = 25;

                // Thêm vào panel (thứ tự ngược vì DockStyle.Top)
                pnl.Controls.Add(lblGia);
                pnl.Controls.Add(lblPhong);
                pnl.Controls.Add(lblGio);

                // Sự kiện click chọn suất chiếu
                EventHandler clickHandler = (s, e) =>
                {
                    var thongTin = (dynamic)pnl.Tag;

                    int maLichChieu = thongTin.MaLichChieu;
                    int? maCombo = maComboChon;
                    Frm_DatGhe frmDatVe = new Frm_DatGhe(maLichChieu, NhanVienLogIn, maCombo);
                    frmDatVe.ShowDialog();

                };

                pnl.Click += clickHandler;
                lblGio.Click += clickHandler;
                lblPhong.Click += clickHandler;
                lblGia.Click += clickHandler;

                flpSuatChieu.Controls.Add(pnl);
            }
        }

        // Hàm load hình ảnh
        private void LoadHinhAnh()
        {
            // Xác định đường dẫn ảnh
            string duongDanAnh = phim.HinhAnh;

            if (!string.IsNullOrEmpty(duongDanAnh) && !Path.IsPathRooted(duongDanAnh))
            {
                duongDanAnh = Path.Combine(Application.StartupPath, "Image", "Phim", duongDanAnh);
            }

            if (!string.IsNullOrEmpty(duongDanAnh) && File.Exists(duongDanAnh))
            {
                try
                {
                    // Dùng FileStream để đọc ảnh, tránh khóa file
                    using (var fs = new FileStream(duongDanAnh, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        using (var img = Image.FromStream(fs))
                        {
                            picPhim.Image = new Bitmap(img); // tạo bản sao an toàn
                        }
                    }
                }
                catch
                {
                    // Nếu lỗi đọc file → dùng ảnh mặc định
                    picPhim.Image = null;
                }
            }
            else
            {
                // Không có ảnh hoặc file không tồn tại → ảnh mặc định
                picPhim.Image = null;
            }
        }
        private void LoadThongTinChiTietPhim()
        {
            LoadHinhAnh();
            // Hiển thị thông tin vào TextBox
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Tên phim: {phim.TenPhim}");
            sb.AppendLine("");
            sb.AppendLine("Đạo diễn:");
            sb.AppendLine($"{phim.DaoDien}");
            sb.AppendLine($"");
            sb.AppendLine("Diễn viên:");
            sb.AppendLine($"{phim.DienVien}");

            txtThongTinPhim.Text = sb.ToString();
        }


        private void Frm_ThongTinChiTietPhim_Load(object sender, EventArgs e)
        {
            LoadThongTinChiTietPhim();
            LoadNgayChieu(phim.MaPhim);
            HienThiComboDoAn();
            KhoaComboDoAn(false);
        }
        private void OpenChildForm(Form childForm)
        {
            // Xóa control cũ trong panel
            panelMain.Controls.Clear();

            // Cấu hình form con
            childForm.TopLevel = false;         
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;   

            // Thêm vào panel
            panelMain.Controls.Add(childForm);
            panelMain.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void HuyChonCombo()
        {
            foreach (Control panel in flpComboDoAn.Controls)
            {
                if (panel is Panel p)
                {
                    // Tìm RadioButton trong panel và bỏ chọn
                    foreach (var rdo in p.Controls.OfType<RadioButton>())
                    {
                        rdo.Checked = false;
                        maComboChon = null;
                    }
                }
            }
        }

        private void btnHuyCombo_Click(object sender, EventArgs e)
        {
            HuyChonCombo();
        }

        private void btnVeCombo_Click(object sender, EventArgs e)
        {
            comboEnabled = !comboEnabled;

            KhoaComboDoAn(comboEnabled);

            btnVeCombo.BackColor = comboEnabled ? Color.Red : Color.Silver;

            HuyChonCombo();
        }
    }
}
