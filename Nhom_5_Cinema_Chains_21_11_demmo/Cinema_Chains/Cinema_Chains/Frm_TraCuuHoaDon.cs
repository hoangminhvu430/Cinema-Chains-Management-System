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

namespace Cinema_Chains
{
    public partial class Frm_TraCuuHoaDon : Form
    {
        public Frm_TraCuuHoaDon()
        {
            InitializeComponent();
        }

        BUL_HoaDonVe bulVe = new BUL_HoaDonVe();
        private int maVe = 0;

        private void Frm_TraCuuHoaDon_Load(object sender, EventArgs e)
        {
            cboBoLoc.SelectedIndex = 0;
            dgvDSHoaDonVe.DataSource = bulVe.LayTatCaHoaDonVe();
            dgvDSHoaDonVe.Columns["MaHDVe"].Visible = false;
            dgvDSHoaDonVe.Columns["MaLichChieu"].Visible = false;
            dgvDSHoaDonVe.Columns["LCID"].Visible = false;
            dgvDSHoaDonVe.Columns["MaPhim"].Visible = false;
            dgvDSHoaDonVe.Columns["PMID"].Visible = false;
            dgvDSHoaDonVe.Columns["MaCombo"].Visible = false;

            dgvDSHoaDonVe.Columns["NgayChieu"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvDSHoaDonVe.Columns["NgayLap"].DefaultCellStyle.Format = "dd/MM/yyyy";

            // Format cột giờ
            dgvDSHoaDonVe.Columns["GioBatDau"].DefaultCellStyle.Format = "HH:mm";
        }

        private void btnTimTen_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            string tenKH = null, tenNV = null, tenPhim = null;

            if (cboBoLoc.SelectedIndex == 0)
                tenKH = tuKhoa;
            else if (cboBoLoc.SelectedIndex == 1)
                tenNV = tuKhoa;
            else if (cboBoLoc.SelectedIndex == 2)
                tenPhim = tuKhoa;


            dgvDSHoaDonVe.DataSource = bulVe.TimKienHoaDonDatVe(tenKH, tenNV, tenPhim, null, null);
        }

        private void btnLocTheoNgay_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            string tenKH = null, tenNV = null, tenPhim = null;
            if (tuKhoa != null)
            {
                if (cboBoLoc.SelectedIndex == 0)
                    tenKH = tuKhoa;
                else if (cboBoLoc.SelectedIndex == 1)
                    tenNV = tuKhoa;
                else if (cboBoLoc.SelectedIndex == 2)
                    tenPhim = tuKhoa;
            }
            dgvDSHoaDonVe.DataSource = bulVe.TimKienHoaDonDatVe(tenKH, tenNV, tenPhim, dtpNgayBatDau.Value, dtpNgayKetThuc.Value);

        }

        private void dgvDSHoaDonVe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int dong = e.RowIndex;
            if(dong >= 0)
            {
                maVe = int.Parse(dgvDSHoaDonVe.Rows[dong].Cells["MaHDVe"].Value.ToString());
                btnXuatVe.Enabled = true;
            }
        }

        private void btnXuatVe_Click(object sender, EventArgs e)
        {
            if (maVe != 0)
            {
                Frm_ReportViewXuatVe frm = new Frm_ReportViewXuatVe(maVe);
                frm.ShowDialog();
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Text = string.Empty;
            dtpNgayBatDau.ResetText();
            dtpNgayKetThuc.ResetText();
            btnXuatVe.Enabled = false;
        }
    }
}
