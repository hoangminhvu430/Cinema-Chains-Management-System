using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BUL;
using DAL;

namespace Cinema_Chains
{
    public partial class Frm_TraCuuHDDoAn : Form
    {
        BUL_HoaDonDoAn bulhdDoAn = new BUL_HoaDonDoAn();
        int maHDDoAn = 0;
        public Frm_TraCuuHDDoAn()
        {
            InitializeComponent();
        }

        private void Frm_TraCuuHDDoAn_Load(object sender, EventArgs e)
        {

            cboBoLoc.SelectedIndex = 0;
            dgvDSHoaDonDoAn.DataSource = null;
            dgvDSHoaDonDoAn.DataSource = bulhdDoAn.getAll();
            dgvDSHoaDonDoAn.Columns["MaHDDoAn"].Visible = false;
            dgvDSHoaDonDoAn.Columns["MaNV"].Visible = false;
            dgvDSHoaDonDoAn.Columns["MaKH"].Visible = false;
            txtTimKiem.MaxLength = 30;
        }

        private void btnTimTen_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            string tenNV = null, tenKH = null;

            if (cboBoLoc.SelectedIndex == 0)
            {
                tenKH = tuKhoa;
            }
            else if (cboBoLoc.SelectedIndex == 1)
            {
                tenNV = tuKhoa;
            }
            dgvDSHoaDonDoAn.DataSource = bulhdDoAn.TimKiemHoaDonDoAn(tenNV, tenKH, null, null);
        }

        private void btnLocTheoNgay_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            string tenNV = null, tenKH = null;

            if (cboBoLoc.SelectedIndex == 0)
            {
                tenKH = tuKhoa;
            }
            else if (cboBoLoc.SelectedIndex == 1)
            {
                tenNV = tuKhoa;
            }
            dgvDSHoaDonDoAn.DataSource = bulhdDoAn.TimKiemHoaDonDoAn(tenNV, tenKH, dtpNgayBatDau.Value, dtpNgayKetThuc.Value);
        }

        private void dgvDSHoaDonDoAn_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int dong = e.RowIndex;
            if (dong >= 0)
            {
                maHDDoAn = int.Parse(dgvDSHoaDonDoAn.Rows[dong].Cells["MaHDDoAn"].Value.ToString());
                btnXuatHoaDon.Enabled = true;
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            dgvDSHoaDonDoAn.DataSource = bulhdDoAn.getAll();
        }

        private void dgvDSHoaDonDoAn_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                maHDDoAn = int.Parse(dgvDSHoaDonDoAn.Rows[e.RowIndex].Cells["MaHDDoAn"].Value.ToString());

                Frm_TraCuuChiTietHDDoAn frm = new Frm_TraCuuChiTietHDDoAn(maHDDoAn);
                frm.ShowDialog();
            }
        }

        private void btnXuatHoaDon_Click(object sender, EventArgs e)
        {
            Frm_ReportViewXuatHoaDonDoAn frm = new Frm_ReportViewXuatHoaDonDoAn(maHDDoAn);
            frm.ShowDialog();
        }
    }
}
