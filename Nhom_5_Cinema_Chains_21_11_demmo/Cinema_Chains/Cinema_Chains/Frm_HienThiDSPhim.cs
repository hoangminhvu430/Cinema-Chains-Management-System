using BUL;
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
    public partial class Frm_HienThiDSPhim : Form
    {
        public Frm_HienThiDSPhim(DTO_NhanVien nhanVienLogIn)
        {
            InitializeComponent();
            NhanVienLogIn = nhanVienLogIn;
        }
        private readonly DTO_NhanVien NhanVienLogIn;

        private void OpenChildForm(Form childForm)
        {
            // Xóa control cũ trong panel
            //panelMain.Controls.Clear();

            // Cấu hình form con
            childForm.TopLevel = false;         // Form con không phải cửa sổ độc lập
            childForm.FormBorderStyle = FormBorderStyle.None;  // Bỏ viền
            childForm.Dock = DockStyle.Fill;    // Lấp đầy panel

            // Thêm vào panel
            panelMain.Controls.Add(childForm);
            panelMain.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private void HienThiDanhSachPhim()
        {
            flpanelPhim.Controls.Clear(); // Xóa các control cũ trước khi load

            BUL_Phim bulPhim = new BUL_Phim();


            foreach (var phim in bulPhim.LayDanhSachPhim())
            {
                // ====== Tạo Panel chứa từng phim ======
                Panel pnlPhim = new Panel();
                pnlPhim.Width = 180;
                pnlPhim.Height = 270;
                pnlPhim.Margin = new Padding(10);
                pnlPhim.BackColor = Color.WhiteSmoke;
                pnlPhim.BorderStyle = BorderStyle.FixedSingle;
                pnlPhim.Cursor = Cursors.Hand;

                // ====== Ảnh phim ======
                PictureBox picPhim = new PictureBox
                {
                    Width = 160,
                    Height = 220,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Top = 10,
                    Left = 10
                };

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

                // ====== Tên phim ======
                Label lblTenPhim = new Label();
                lblTenPhim.Text = phim.TenPhim;
                lblTenPhim.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                lblTenPhim.ForeColor = Color.DarkRed;
                lblTenPhim.AutoSize = false;
                lblTenPhim.TextAlign = ContentAlignment.MiddleCenter;
                lblTenPhim.Width = pnlPhim.Width;
                lblTenPhim.Top = 235;
                lblTenPhim.Left = 0;

                // ====== Thêm vào panel ======
                pnlPhim.Controls.Add(picPhim);
                pnlPhim.Controls.Add(lblTenPhim);

                // ====== Gán sự kiện click cho toàn bộ card ======
                EventHandler phimClickHandler = (s, e) =>
                {
                    OpenChildForm(new Frm_ThongTinChiTietPhim(phim, NhanVienLogIn));
                };

                // Gán cùng 1 handler cho 3 control
                picPhim.Click += phimClickHandler;
                lblTenPhim.Click += phimClickHandler;
                pnlPhim.Click += phimClickHandler;


                // ====== Thêm panel vào flowpanel ======
                flpanelPhim.Controls.Add(pnlPhim);
            }
        }


        private void Frm_HienThiDSPhim_Load(object sender, EventArgs e)
        {
            HienThiDanhSachPhim();
        }
    }
}
