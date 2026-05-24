namespace Cinema_Chains
{
    partial class Frm_DoAnNuocUong
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtThanhTien = new System.Windows.Forms.TextBox();
            this.txtDanhSach = new System.Windows.Forms.TextBox();
            this.btnMua = new System.Windows.Forms.Button();
            this.label17 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.btnXuatHoaDon = new System.Windows.Forms.Button();
            this.radChuyenKhoan = new System.Windows.Forms.RadioButton();
            this.radTienMat = new System.Windows.Forms.RadioButton();
            this.label1 = new System.Windows.Forms.Label();
            this.dtpNgayLap = new System.Windows.Forms.DateTimePicker();
            this.cboKhachHang = new System.Windows.Forms.ComboBox();
            this.dgvVeDoAn = new System.Windows.Forms.DataGridView();
            this.fpnlHienThiDSDoAn = new System.Windows.Forms.FlowLayoutPanel();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVeDoAn)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.txtThanhTien);
            this.panel1.Controls.Add(this.btnXuatHoaDon);
            this.panel1.Controls.Add(this.txtDanhSach);
            this.panel1.Controls.Add(this.btnMua);
            this.panel1.Controls.Add(this.label17);
            this.panel1.Controls.Add(this.label15);
            this.panel1.Location = new System.Drawing.Point(660, 138);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(550, 480);
            this.panel1.TabIndex = 7;
            // 
            // txtThanhTien
            // 
            this.txtThanhTien.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtThanhTien.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtThanhTien.Location = new System.Drawing.Point(19, 343);
            this.txtThanhTien.Name = "txtThanhTien";
            this.txtThanhTien.ReadOnly = true;
            this.txtThanhTien.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtThanhTien.Size = new System.Drawing.Size(512, 55);
            this.txtThanhTien.TabIndex = 3;
            // 
            // txtDanhSach
            // 
            this.txtDanhSach.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDanhSach.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDanhSach.Location = new System.Drawing.Point(19, 65);
            this.txtDanhSach.Multiline = true;
            this.txtDanhSach.Name = "txtDanhSach";
            this.txtDanhSach.ReadOnly = true;
            this.txtDanhSach.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDanhSach.Size = new System.Drawing.Size(512, 238);
            this.txtDanhSach.TabIndex = 2;
            // 
            // btnMua
            // 
            this.btnMua.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMua.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMua.Location = new System.Drawing.Point(19, 404);
            this.btnMua.Name = "btnMua";
            this.btnMua.Size = new System.Drawing.Size(240, 61);
            this.btnMua.TabIndex = 1;
            this.btnMua.Text = "Mua";
            this.btnMua.UseVisualStyleBackColor = true;
            this.btnMua.Click += new System.EventHandler(this.btnMua_Click);
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(14, 311);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(125, 29);
            this.label17.TabIndex = 0;
            this.label17.Text = "Tổng tiền:";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(14, 18);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(166, 29);
            this.label15.TabIndex = 0;
            this.label15.Text = "Món đã chọn:";
            // 
            // btnXuatHoaDon
            // 
            this.btnXuatHoaDon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnXuatHoaDon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnXuatHoaDon.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXuatHoaDon.Location = new System.Drawing.Point(291, 404);
            this.btnXuatHoaDon.Name = "btnXuatHoaDon";
            this.btnXuatHoaDon.Size = new System.Drawing.Size(240, 61);
            this.btnXuatHoaDon.TabIndex = 8;
            this.btnXuatHoaDon.Text = "Xuất hóa đơn";
            this.btnXuatHoaDon.UseVisualStyleBackColor = false;
            this.btnXuatHoaDon.Click += new System.EventHandler(this.btnXuatHoaDon_Click);
            // 
            // radChuyenKhoan
            // 
            this.radChuyenKhoan.AutoSize = true;
            this.radChuyenKhoan.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radChuyenKhoan.Location = new System.Drawing.Point(761, 67);
            this.radChuyenKhoan.Name = "radChuyenKhoan";
            this.radChuyenKhoan.Size = new System.Drawing.Size(197, 33);
            this.radChuyenKhoan.TabIndex = 14;
            this.radChuyenKhoan.Text = "Chuyển khoản";
            this.radChuyenKhoan.UseVisualStyleBackColor = true;
            // 
            // radTienMat
            // 
            this.radTienMat.AutoSize = true;
            this.radTienMat.Checked = true;
            this.radTienMat.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radTienMat.Location = new System.Drawing.Point(588, 67);
            this.radTienMat.Name = "radTienMat";
            this.radTienMat.Size = new System.Drawing.Size(133, 33);
            this.radTienMat.TabIndex = 15;
            this.radTienMat.TabStop = true;
            this.radTienMat.Text = "Tiền mặt";
            this.radTienMat.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(579, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(288, 29);
            this.label1.TabIndex = 11;
            this.label1.Text = "Phương thức thanh toán:";
            // 
            // dtpNgayLap
            // 
            this.dtpNgayLap.Enabled = false;
            this.dtpNgayLap.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpNgayLap.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNgayLap.Location = new System.Drawing.Point(34, 64);
            this.dtpNgayLap.Name = "dtpNgayLap";
            this.dtpNgayLap.Size = new System.Drawing.Size(295, 36);
            this.dtpNgayLap.TabIndex = 13;
            // 
            // cboKhachHang
            // 
            this.cboKhachHang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKhachHang.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboKhachHang.FormattingEnabled = true;
            this.cboKhachHang.Location = new System.Drawing.Point(34, 12);
            this.cboKhachHang.Name = "cboKhachHang";
            this.cboKhachHang.Size = new System.Drawing.Size(411, 37);
            this.cboKhachHang.TabIndex = 12;
            // 
            // dgvVeDoAn
            // 
            this.dgvVeDoAn.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvVeDoAn.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVeDoAn.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVeDoAn.Location = new System.Drawing.Point(12, 638);
            this.dgvVeDoAn.Name = "dgvVeDoAn";
            this.dgvVeDoAn.RowHeadersWidth = 51;
            this.dgvVeDoAn.RowTemplate.Height = 24;
            this.dgvVeDoAn.Size = new System.Drawing.Size(1198, 169);
            this.dgvVeDoAn.TabIndex = 10;
            this.dgvVeDoAn.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvVeDoAn_CellClick);
            // 
            // fpnlHienThiDSDoAn
            // 
            this.fpnlHienThiDSDoAn.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.fpnlHienThiDSDoAn.AutoScroll = true;
            this.fpnlHienThiDSDoAn.BackColor = System.Drawing.Color.White;
            this.fpnlHienThiDSDoAn.Location = new System.Drawing.Point(12, 138);
            this.fpnlHienThiDSDoAn.Name = "fpnlHienThiDSDoAn";
            this.fpnlHienThiDSDoAn.Size = new System.Drawing.Size(608, 480);
            this.fpnlHienThiDSDoAn.TabIndex = 9;
            // 
            // Frm_DoAnNuocUong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(1222, 819);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.radChuyenKhoan);
            this.Controls.Add(this.radTienMat);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dtpNgayLap);
            this.Controls.Add(this.cboKhachHang);
            this.Controls.Add(this.dgvVeDoAn);
            this.Controls.Add(this.fpnlHienThiDSDoAn);
            this.Name = "Frm_DoAnNuocUong";
            this.Text = "Frm_DoAnNuocUong";
            this.Load += new System.EventHandler(this.Frm_DoAnNuocUong_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVeDoAn)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtThanhTien;
        private System.Windows.Forms.TextBox txtDanhSach;
        private System.Windows.Forms.Button btnMua;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Button btnXuatHoaDon;
        private System.Windows.Forms.RadioButton radChuyenKhoan;
        private System.Windows.Forms.RadioButton radTienMat;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpNgayLap;
        private System.Windows.Forms.ComboBox cboKhachHang;
        private System.Windows.Forms.DataGridView dgvVeDoAn;
        private System.Windows.Forms.FlowLayoutPanel fpnlHienThiDSDoAn;
    }
}