namespace Cinema_Chains
{
    partial class Frm_ReportViewTongDoanhThu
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
            this.crptTongDoanhThu = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.SuspendLayout();
            // 
            // crptTongDoanhThu
            // 
            this.crptTongDoanhThu.ActiveViewIndex = -1;
            this.crptTongDoanhThu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crptTongDoanhThu.Cursor = System.Windows.Forms.Cursors.Default;
            this.crptTongDoanhThu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.crptTongDoanhThu.Location = new System.Drawing.Point(0, 0);
            this.crptTongDoanhThu.Name = "crptTongDoanhThu";
            this.crptTongDoanhThu.Size = new System.Drawing.Size(800, 450);
            this.crptTongDoanhThu.TabIndex = 0;
            // 
            // Frm_ReportViewTongDoanhThu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.crptTongDoanhThu);
            this.Name = "Frm_ReportViewTongDoanhThu";
            this.Text = "Frm_ReportViewTongDoanhThu";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Frm_ReportViewTongDoanhThu_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private CrystalDecisions.Windows.Forms.CrystalReportViewer crptTongDoanhThu;
    }
}