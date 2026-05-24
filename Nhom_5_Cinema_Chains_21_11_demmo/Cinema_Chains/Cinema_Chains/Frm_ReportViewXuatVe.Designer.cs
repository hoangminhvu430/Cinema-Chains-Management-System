namespace Cinema_Chains
{
    partial class Frm_ReportViewXuatVe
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
            this.crptXuatVe = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.SuspendLayout();
            // 
            // crptXuatVe
            // 
            this.crptXuatVe.ActiveViewIndex = -1;
            this.crptXuatVe.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crptXuatVe.Cursor = System.Windows.Forms.Cursors.Default;
            this.crptXuatVe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.crptXuatVe.Location = new System.Drawing.Point(0, 0);
            this.crptXuatVe.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.crptXuatVe.Name = "crptXuatVe";
            this.crptXuatVe.Size = new System.Drawing.Size(779, 687);
            this.crptXuatVe.TabIndex = 0;
            this.crptXuatVe.ToolPanelWidth = 150;
            // 
            // Frm_ReportViewXuatVe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(779, 687);
            this.Controls.Add(this.crptXuatVe);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Frm_ReportViewXuatVe";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Frm_ReportViewXuatVe";
            this.Load += new System.EventHandler(this.Frm_ReportViewXuatVe_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private CrystalDecisions.Windows.Forms.CrystalReportViewer crptXuatVe;
    }
}