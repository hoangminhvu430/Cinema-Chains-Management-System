namespace Cinema_Chains
{
    partial class Frm_ThongTinChiTietPhim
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
            this.panelThongTinPhim = new System.Windows.Forms.Panel();
            this.txtThongTinPhim = new System.Windows.Forms.TextBox();
            this.btnBack = new System.Windows.Forms.Button();
            this.picPhim = new System.Windows.Forms.PictureBox();
            this.panelMain = new System.Windows.Forms.Panel();
            this.flpNgay = new System.Windows.Forms.FlowLayoutPanel();
            this.flpSuatChieu = new System.Windows.Forms.FlowLayoutPanel();
            this.label5 = new System.Windows.Forms.Label();
            this.flpComboDoAn = new System.Windows.Forms.FlowLayoutPanel();
            this.btnVeCombo = new System.Windows.Forms.Button();
            this.panelThongTinPhim.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPhim)).BeginInit();
            this.panelMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelThongTinPhim
            // 
            this.panelThongTinPhim.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelThongTinPhim.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelThongTinPhim.Controls.Add(this.txtThongTinPhim);
            this.panelThongTinPhim.Controls.Add(this.btnBack);
            this.panelThongTinPhim.Controls.Add(this.picPhim);
            this.panelThongTinPhim.Location = new System.Drawing.Point(16, 82);
            this.panelThongTinPhim.Margin = new System.Windows.Forms.Padding(4);
            this.panelThongTinPhim.Name = "panelThongTinPhim";
            this.panelThongTinPhim.Size = new System.Drawing.Size(745, 478);
            this.panelThongTinPhim.TabIndex = 1;
            // 
            // txtThongTinPhim
            // 
            this.txtThongTinPhim.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtThongTinPhim.Location = new System.Drawing.Point(321, 30);
            this.txtThongTinPhim.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtThongTinPhim.Multiline = true;
            this.txtThongTinPhim.Name = "txtThongTinPhim";
            this.txtThongTinPhim.ReadOnly = true;
            this.txtThongTinPhim.Size = new System.Drawing.Size(328, 377);
            this.txtThongTinPhim.TabIndex = 3;
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.Red;
            this.btnBack.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.ForeColor = System.Drawing.Color.Yellow;
            this.btnBack.Location = new System.Drawing.Point(36, 415);
            this.btnBack.Margin = new System.Windows.Forms.Padding(4);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(160, 55);
            this.btnBack.TabIndex = 2;
            this.btnBack.Text = "Quay lại";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // picPhim
            // 
            this.picPhim.Image = global::Cinema_Chains.Properties.Resources.P08;
            this.picPhim.Location = new System.Drawing.Point(36, 30);
            this.picPhim.Margin = new System.Windows.Forms.Padding(4);
            this.picPhim.Name = "picPhim";
            this.picPhim.Size = new System.Drawing.Size(264, 378);
            this.picPhim.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picPhim.TabIndex = 0;
            this.picPhim.TabStop = false;
            // 
            // panelMain
            // 
            this.panelMain.AutoScroll = true;
            this.panelMain.BackColor = System.Drawing.Color.Gray;
            this.panelMain.Controls.Add(this.flpNgay);
            this.panelMain.Controls.Add(this.flpSuatChieu);
            this.panelMain.Location = new System.Drawing.Point(16, 567);
            this.panelMain.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(745, 177);
            this.panelMain.TabIndex = 3;
            // 
            // flpNgay
            // 
            this.flpNgay.AutoScroll = true;
            this.flpNgay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpNgay.Location = new System.Drawing.Point(0, 0);
            this.flpNgay.Margin = new System.Windows.Forms.Padding(4);
            this.flpNgay.Name = "flpNgay";
            this.flpNgay.Size = new System.Drawing.Size(745, 64);
            this.flpNgay.TabIndex = 1;
            this.flpNgay.WrapContents = false;
            // 
            // flpSuatChieu
            // 
            this.flpSuatChieu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpSuatChieu.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flpSuatChieu.Location = new System.Drawing.Point(0, 64);
            this.flpSuatChieu.Margin = new System.Windows.Forms.Padding(4);
            this.flpSuatChieu.Name = "flpSuatChieu";
            this.flpSuatChieu.Size = new System.Drawing.Size(745, 113);
            this.flpSuatChieu.TabIndex = 0;
            this.flpSuatChieu.WrapContents = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.label5.Location = new System.Drawing.Point(15, 11);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(370, 58);
            this.label5.TabIndex = 4;
            this.label5.Text = "Thông tin phim";
            // 
            // flpComboDoAn
            // 
            this.flpComboDoAn.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flpComboDoAn.AutoScroll = true;
            this.flpComboDoAn.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpComboDoAn.Location = new System.Drawing.Point(795, 82);
            this.flpComboDoAn.Margin = new System.Windows.Forms.Padding(4);
            this.flpComboDoAn.Name = "flpComboDoAn";
            this.flpComboDoAn.Size = new System.Drawing.Size(383, 585);
            this.flpComboDoAn.TabIndex = 5;
            // 
            // btnVeCombo
            // 
            this.btnVeCombo.BackColor = System.Drawing.Color.Silver;
            this.btnVeCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVeCombo.Location = new System.Drawing.Point(795, 687);
            this.btnVeCombo.Name = "btnVeCombo";
            this.btnVeCombo.Size = new System.Drawing.Size(172, 57);
            this.btnVeCombo.TabIndex = 7;
            this.btnVeCombo.Text = "Vé Combo";
            this.btnVeCombo.UseVisualStyleBackColor = false;
            this.btnVeCombo.Click += new System.EventHandler(this.btnVeCombo_Click);
            // 
            // Frm_ThongTinChiTietPhim
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(1195, 791);
            this.Controls.Add(this.btnVeCombo);
            this.Controls.Add(this.flpComboDoAn);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelThongTinPhim);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Frm_ThongTinChiTietPhim";
            this.Text = "Frm_ThongTinChiTietPhim";
            this.Load += new System.EventHandler(this.Frm_ThongTinChiTietPhim_Load);
            this.panelThongTinPhim.ResumeLayout(false);
            this.panelThongTinPhim.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPhim)).EndInit();
            this.panelMain.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picPhim;
        private System.Windows.Forms.Panel panelThongTinPhim;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtThongTinPhim;
        private System.Windows.Forms.FlowLayoutPanel flpNgay;
        private System.Windows.Forms.FlowLayoutPanel flpComboDoAn;
        private System.Windows.Forms.FlowLayoutPanel flpSuatChieu;
        private System.Windows.Forms.Button btnVeCombo;
    }
}