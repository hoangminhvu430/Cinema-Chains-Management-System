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

    public partial class Frm_ThongKe : Form
    {
        private readonly DTO_NhanVien NhanVienLogIn;

        public Frm_ThongKe(DTO_NhanVien nhanVienLogIn)
        {
            InitializeComponent();
            NhanVienLogIn = nhanVienLogIn;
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

        private void ThongKe_Load(object sender, EventArgs e)
        {
            OpenChildForm(new Frm_ChartThongKe(NhanVienLogIn.MaRap ?? 0));
        }

    }
}
