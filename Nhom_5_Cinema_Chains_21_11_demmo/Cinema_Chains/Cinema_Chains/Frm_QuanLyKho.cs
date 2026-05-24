using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DAL;
using BUL;
using DTO;
using Cinema_Chains.Properties;

namespace Cinema_Chains
{
    public partial class Frm_QuanLyKho : Form
    {
        private readonly BUL_Kho bulKho = new BUL_Kho();
        private readonly DTO_NhanVien NhanVienLogIn;
        public Frm_QuanLyKho(DTO_NhanVien nv)
        {
            InitializeComponent();
            NhanVienLogIn = nv;
        }

        private void Frm_QuanLyKho_Load(object sender, EventArgs e)
        {
            HienThiDanhSachKho();
            dgvKho.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKho.MultiSelect = false;
            dgvKho.ReadOnly = true;
            dgvKho.AllowUserToAddRows = false;
            dgvKho.Columns["MaKho"].Visible = false;
            dgvKho.Columns["MaHang"].Visible = false;
            dgvKho.Columns["MaRap"].Visible = false;
        }
        private void HienThiDanhSachKho()
        {
            dgvKho.DataSource = bulKho.LayDanhSachKhoTheoRap(NhanVienLogIn.MaRap ?? 0);
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            dgvKho.DataSource = bulKho.TimKiemKho(NhanVienLogIn.MaRap ?? 0, txtTimKiem.Text);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvKho.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một hàng để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy mã kho từ hàng đang chọn
            int maKho = Convert.ToInt32(dgvKho.SelectedRows[0].Cells["MaKho"].Value);

            // Xác nhận xóa
            DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa mặt hàng này ra khỏi kho?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                bool kq = bulKho.XoaKho(maKho);
                if (kq)
                {
                    MessageBox.Show("Xóa kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    HienThiDanhSachKho(); // Load lại danh sách sau khi xóa
                }
                else
                {
                    MessageBox.Show("Xóa kho thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }



        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }



        //hàm xắp xếp tăng/ giảm dần
        private bool tangDan = true;
        private void btnSapXep_Click(object sender, EventArgs e)
        {
            var danhSach = bulKho.LayDanhSachKhoTheoRap(NhanVienLogIn.MaRap ?? 0);

            if (tangDan)
            {
                dgvKho.DataSource = danhSach.OrderBy(k => k.SoLuongTon).ToList();
            }
            else
            {
                dgvKho.DataSource = danhSach.OrderByDescending(k => k.SoLuongTon).ToList();
            }

            tangDan = !tangDan;
        }
    }
}
