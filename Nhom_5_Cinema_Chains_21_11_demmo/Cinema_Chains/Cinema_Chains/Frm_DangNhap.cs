using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BUL;
using DTO;

namespace Cinema_Chains
{
    public partial class Frm_DangNhap : Form
    {
        private readonly BUS_NhanVien busNV = new BUS_NhanVien();
        public Frm_DangNhap()
        {
            InitializeComponent();
        }

        private void Frm_DangNhap_Load(object sender, EventArgs e)
        {
            this.AcceptButton = btn_DangNhap;
            SetPlaceholder();
            this.ActiveControl = label1;
            txt_EmailDangNhap.MaxLength = 30;
            txt_MKDangNhap.MaxLength = 20;

            lbLoiEmail.Visible = false;
            lbLoiMK.Visible = false;
            txt_EmailDangNhap.Focus();
        }

        private void SetPlaceholder()
        {
            txt_EmailDangNhap.Text = "Nhập gmail";
            txt_EmailDangNhap.ForeColor = Color.Gray;
            txt_MKDangNhap.Text = "Nhập mật khẩu";
            txt_MKDangNhap.ForeColor = Color.Gray;
        }
        private void textBox1_Enter(object sender, EventArgs e)
        {
            if (txt_EmailDangNhap.Text == "Nhập gmail")
            {
                txt_EmailDangNhap.Text = "";
                txt_EmailDangNhap.ForeColor = Color.Black;
            }
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_EmailDangNhap.Text))
            {
                txt_EmailDangNhap.Text = "Nhập gmail";
                txt_EmailDangNhap.ForeColor = Color.Gray;
            }
        }

        private void textBox2_Enter(object sender, EventArgs e)
        {
            if (txt_MKDangNhap.Text == "Nhập mật khẩu")
            {
                txt_MKDangNhap.Text = "";
                txt_MKDangNhap.ForeColor = Color.Black;
            }
        }

        private void textBox2_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_MKDangNhap.Text))
            {
                txt_MKDangNhap.Text = "Nhập mật khẩu";
                txt_MKDangNhap.ForeColor = Color.Gray;
            }
        }

        private void btn_DangNhap_Click(object sender, EventArgs e)
        {

            string email = txt_EmailDangNhap.Text.Trim();
            string matKhau = txt_MKDangNhap.Text.Trim();

            // Ẩn tất cả lỗi trước khi kiểm tra
            lbLoiEmail.Visible = false;
            lbLoiMK.Visible = false;

            //Kiểm tra trống
            if (string.IsNullOrEmpty(email))
            {
                lbLoiEmail.Text = "Vui lòng nhập email!";
                lbLoiEmail.Visible = true;
            }
            if (string.IsNullOrEmpty(matKhau))
            {
                lbLoiMK.Text = "Vui lòng nhập mật khẩu!";
                lbLoiMK.Visible = true;
            }
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(matKhau))
                return;

            if (email == "admin" && matKhau == "admin")
            {
                lbLoiEmail.Visible = false;
                lbLoiMK.Visible = false;

                Frm_GiaoDienAdmin frm = new Frm_GiaoDienAdmin();
                frm.Show();
                return;
            }

            if (!KiemTraEmailHopLe(email))
            {
                lbLoiEmail.Text = "Email không hợp lệ!";
                lbLoiEmail.Visible = true;
                return;
            }

            if (!KiemTraMatKhauHopLe(matKhau))
            {
                lbLoiMK.Text = "Mật khẩu không hợp lệ!";
                lbLoiMK.Visible = true;
                return;
            }

            DTO_NhanVien nv = busNV.DangNhap(email, matKhau);

            if (nv != null)
            {
                lbLoiEmail.Visible = false;
                lbLoiMK.Visible = false;

                Frm_GiaoDienNhanVien f = new Frm_GiaoDienNhanVien(nv);
                f.Show();
            }
            else
            {
                lbLoiEmail.Text = "Email hoặc mật khẩu không đúng!";
                lbLoiMK.Text = "Email hoặc mật khẩu không đúng!";
                lbLoiEmail.Visible = true;
                lbLoiMK.Visible = true;
            }
        }


        private void linklb_QuenMK_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool KiemTraEmailHopLe(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;

            if (email.Equals("admin", StringComparison.OrdinalIgnoreCase))
                return true;

            if (email.Length < 5 || email.Length > 30) return false;

            if (!email.EndsWith("@gmail.com")) return false;

            // Lấy phần tên trước @
            string namePart = email.Substring(0, email.IndexOf("@"));

            // Không được có dấu, khoảng trắng, ký tự đặc biệt
            foreach (char c in namePart)
            {
                if (!char.IsLetterOrDigit(c)) return false;
            }

            return true;
        }


        private bool KiemTraMatKhauHopLe(string matKhau)
        {
            if (string.IsNullOrWhiteSpace(matKhau)) return false;

            if (matKhau.Equals("admin", StringComparison.OrdinalIgnoreCase))
                return true;

            if (matKhau.Length < 8 || matKhau.Length > 20) return false;

            // Không được chứa dấu cách
            if (matKhau.Contains(" ")) return false;

            // Phải có ít nhất 1 chữ hoa
            bool coChuHoa = matKhau.Any(char.IsUpper);

            // Phải có ít nhất 1 ký tự đặc biệt
            bool coKyTuDacBiet = matKhau.Any(ch => !char.IsLetterOrDigit(ch));

            // Không được chỉ toàn số
            bool chiToanSo = matKhau.All(char.IsDigit);

            // Không được chỉ toàn ký tự đặc biệt
            bool chiToanKyTuDacBiet = matKhau.All(ch => !char.IsLetterOrDigit(ch));

            if (!coChuHoa || !coKyTuDacBiet || chiToanSo || chiToanKyTuDacBiet)
                return false;

            return true;
        }

        private void txt_MKDangNhap_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsWhiteSpace(e.KeyChar))
            {
                MessageBox.Show("Mật khẩu không được chứa dấu cách!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Handled = true; // Chặn ký tự cách
            }
        }
    }
}
