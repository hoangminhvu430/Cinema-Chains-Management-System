namespace Cinema_Chains
{
    partial class Frm_ReportViewXuatHoaDonDoAn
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
            this.crpt_XuatHoaDonDoAn = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.SuspendLayout();
            // 
            // crpt_XuatHoaDonDoAn
            // 
            this.crpt_XuatHoaDonDoAn.ActiveViewIndex = -1;
            this.crpt_XuatHoaDonDoAn.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crpt_XuatHoaDonDoAn.Cursor = System.Windows.Forms.Cursors.Default;
            this.crpt_XuatHoaDonDoAn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.crpt_XuatHoaDonDoAn.Location = new System.Drawing.Point(0, 0);
            this.crpt_XuatHoaDonDoAn.Name = "crpt_XuatHoaDonDoAn";
            this.crpt_XuatHoaDonDoAn.Size = new System.Drawing.Size(800, 450);
            this.crpt_XuatHoaDonDoAn.TabIndex = 0;
            // 
            // Frm_ReportViewXuatHoaDonDoAn
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.crpt_XuatHoaDonDoAn);
            this.Name = "Frm_ReportViewXuatHoaDonDoAn";
            this.Text = "Frm_ReportViewXuatHoaDonDoAn";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Frm_ReportViewXuatHoaDonDoAn_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private CrystalDecisions.Windows.Forms.CrystalReportViewer crpt_XuatHoaDonDoAn;
    }
}