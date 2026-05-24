namespace Cinema_Chains
{
    partial class Frm_TraCuu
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
            this.panelMain = new System.Windows.Forms.Panel();
            this.btnTraCuuVe = new System.Windows.Forms.Button();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btnTCHDDA = new System.Windows.Forms.Button();
            this.flowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelMain
            // 
            this.panelMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelMain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelMain.Location = new System.Drawing.Point(1, 101);
            this.panelMain.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(982, 327);
            this.panelMain.TabIndex = 0;
            // 
            // btnTraCuuVe
            // 
            this.btnTraCuuVe.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTraCuuVe.Location = new System.Drawing.Point(4, 4);
            this.btnTraCuuVe.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnTraCuuVe.Name = "btnTraCuuVe";
            this.btnTraCuuVe.Size = new System.Drawing.Size(127, 81);
            this.btnTraCuuVe.TabIndex = 1;
            this.btnTraCuuVe.Text = "Tra cứu vé đặt";
            this.btnTraCuuVe.UseVisualStyleBackColor = true;
            this.btnTraCuuVe.Click += new System.EventHandler(this.btnTraCuuVe_Click);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flowLayoutPanel1.AutoScroll = true;
            this.flowLayoutPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flowLayoutPanel1.Controls.Add(this.btnTraCuuVe);
            this.flowLayoutPanel1.Controls.Add(this.btnTCHDDA);
            this.flowLayoutPanel1.Location = new System.Drawing.Point(1, 2);
            this.flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(982, 91);
            this.flowLayoutPanel1.TabIndex = 1;
            // 
            // btnTCHDDA
            // 
            this.btnTCHDDA.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTCHDDA.Location = new System.Drawing.Point(139, 4);
            this.btnTCHDDA.Margin = new System.Windows.Forms.Padding(4);
            this.btnTCHDDA.Name = "btnTCHDDA";
            this.btnTCHDDA.Size = new System.Drawing.Size(147, 81);
            this.btnTCHDDA.TabIndex = 3;
            this.btnTCHDDA.Text = "Tra cứu vé đặt đồ ăn";
            this.btnTCHDDA.UseVisualStyleBackColor = true;
            this.btnTCHDDA.Click += new System.EventHandler(this.btnTCHDDA_Click);
            // 
            // Frm_TraCuu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(985, 430);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.panelMain);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Frm_TraCuu";
            this.Text = "Frm_TraCuu";
            this.Load += new System.EventHandler(this.Frm_TraCuu_Load);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Button btnTraCuuVe;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button btnTCHDDA;
    }
}