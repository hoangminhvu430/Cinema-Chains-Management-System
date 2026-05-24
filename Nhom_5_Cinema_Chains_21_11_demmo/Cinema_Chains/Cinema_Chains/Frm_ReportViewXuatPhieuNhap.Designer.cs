namespace Cinema_Chains
{
    partial class Frm_ReportViewXuatPhieuNhap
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
            this.crptXuatPhieuNhap = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.SuspendLayout();
            // 
            // crptXuatPhieuNhap
            // 
            this.crptXuatPhieuNhap.ActiveViewIndex = -1;
            this.crptXuatPhieuNhap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crptXuatPhieuNhap.Cursor = System.Windows.Forms.Cursors.Default;
            this.crptXuatPhieuNhap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.crptXuatPhieuNhap.Location = new System.Drawing.Point(0, 0);
            this.crptXuatPhieuNhap.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.crptXuatPhieuNhap.Name = "crptXuatPhieuNhap";
            this.crptXuatPhieuNhap.Size = new System.Drawing.Size(600, 366);
            this.crptXuatPhieuNhap.TabIndex = 0;
            this.crptXuatPhieuNhap.ToolPanelWidth = 150;
            // 
            // Frm_ReportViewXuatPhieuNhap
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 366);
            this.Controls.Add(this.crptXuatPhieuNhap);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Frm_ReportViewXuatPhieuNhap";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Frm_ReportViewXuatPhieuNhap";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Frm_ReportViewXuatPhieuNhap_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private CrystalDecisions.Windows.Forms.CrystalReportViewer crptXuatPhieuNhap;
    }
}