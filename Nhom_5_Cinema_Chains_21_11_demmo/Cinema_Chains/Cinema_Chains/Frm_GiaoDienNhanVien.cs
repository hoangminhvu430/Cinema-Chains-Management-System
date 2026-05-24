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
    public partial class Frm_GiaoDienNhanVien : Form
    {
        private readonly DTO_NhanVien nhanVien;
        private readonly int MaRap;
        public Frm_GiaoDienNhanVien(DTO_NhanVien nv)
        {
            InitializeComponent();
            nhanVien = nv;
            MaRap = nv.MaRap??0;

        }

        private void OpenChildForm(Form childForm)
        {
            panelMain.Controls.Clear();

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            // Thêm vào panel
            panelMain.Controls.Add(childForm);
            panelMain.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }
        private void Frm_GiaoDienKhachHang_Load(object sender, EventArgs e)
        {
            lbTenNV.Text = "Nhân viên: " + nhanVien.HoTen;
            lbTenRap.Text = "Rạp: " + nhanVien.TenRap;

            if (nhanVien.ChucVu == "Nhân viên kho")
            {
                btnNhapHang.Enabled = true;
                btnNhapHang.BackColor = Color.LightGreen;
                OpenChildForm(new Frm_NhapHang(nhanVien));
            }

            if (nhanVien.ChucVu == "Nhân viên bán vé")
            {
                btnHome.BackColor = Color.LightGreen;
                btnHome.Enabled = true;
                btnKhachHang.Enabled = true;
                btnKhachHang.BackColor = Color.LightGreen;
                OpenChildForm(new Frm_HienThiDSPhim(nhanVien));
            }

            if (nhanVien.ChucVu == "Kế toán")
            {
                btnThongKe.BackColor = Color.LightGreen;
                btnThongKe.Enabled = true;
                OpenChildForm(new Frm_ThongKe(nhanVien));
            }

            if (nhanVien.ChucVu == "Nhân viên bán đồ ăn")
            {
                btnDoAn.Enabled = true;
                btnDoAn.BackColor = Color.LightGreen;
                btnKhachHang.Enabled = true;
                btnKhachHang.BackColor = Color.LightGreen;
                OpenChildForm(new Frm_DoAnNuocUong(nhanVien));
            }
        }


        public class Phim
        {
            public string TenPhim { get; set; }
            public Image HinhAnh { get; set; }
        }

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }


        private void btnDoAn_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Frm_DoAnNuocUong(nhanVien));
        }


        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void btnKho_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Frm_QuanLyMatHang());

        }

        private void btnNhapHang_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Frm_NhapHang(nhanVien));
        }

        private void btnBangluong_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Frm_BangLuong());
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Frm_HienThiDSPhim(nhanVien));
        }

        private void btnKhachHang_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Frm_KhachHang());

        }

        private void btnTraCuu_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Frm_TraCuu());
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Frm_ThongKe(nhanVien));
        }
    }
}
