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
    public partial class Frm_TraCuu : Form
    {
        public Frm_TraCuu()
        {
            InitializeComponent();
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

        private void Frm_TraCuu_Load(object sender, EventArgs e)
        {
            
        }

        private void btnTraCuuVe_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Frm_TraCuuHoaDon());
        }

        private void btnTCHDDA_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Frm_TraCuuHDDoAn());
        }
    }
}
