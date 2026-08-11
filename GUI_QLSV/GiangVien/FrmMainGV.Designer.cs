namespace GUI_QLSV.GiangVien
{
    partial class FrmMainGV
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
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.btNhapDiem = new System.Windows.Forms.ToolStripButton();
            this.btXemTKB = new System.Windows.Forms.ToolStripButton();
            this.pnHienThi = new System.Windows.Forms.Panel();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStrip1
            // 
            this.toolStrip1.AutoSize = false;
            this.toolStrip1.Dock = System.Windows.Forms.DockStyle.None;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btNhapDiem,
            this.btXemTKB});
            this.toolStrip1.Location = new System.Drawing.Point(13, 9);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Padding = new System.Windows.Forms.Padding(0, 0, 3, 0);
            this.toolStrip1.Size = new System.Drawing.Size(1585, 72);
            this.toolStrip1.TabIndex = 17;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // btNhapDiem
            // 
            this.btNhapDiem.Image = global::GUI_QLSV.Properties.Resources.college_3D_32;
            this.btNhapDiem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btNhapDiem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.btNhapDiem.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btNhapDiem.Name = "btNhapDiem";
            this.btNhapDiem.Size = new System.Drawing.Size(138, 67);
            this.btNhapDiem.Text = "Nhập Điểm";
            this.btNhapDiem.Click += new System.EventHandler(this.btNhapDiem_Click);
            // 
            // btXemTKB
            // 
            this.btXemTKB.Image = global::GUI_QLSV.Properties.Resources.Courses_icon;
            this.btXemTKB.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.btXemTKB.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btXemTKB.Name = "btXemTKB";
            this.btXemTKB.Size = new System.Drawing.Size(118, 67);
            this.btXemTKB.Text = "Xem TKB";
            this.btXemTKB.Click += new System.EventHandler(this.btXemTKB_Click);
            // 
            // pnHienThi
            // 
            this.pnHienThi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.pnHienThi.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnHienThi.Location = new System.Drawing.Point(0, 100);
            this.pnHienThi.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnHienThi.Name = "pnHienThi";
            this.pnHienThi.Size = new System.Drawing.Size(1607, 954);
            this.pnHienThi.TabIndex = 18;
            // 
            // FrmMainGV
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1607, 1054);
            this.Controls.Add(this.pnHienThi);
            this.Controls.Add(this.toolStrip1);
            this.Name = "FrmMainGV";
            this.Text = "FrmMainGV";
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton btNhapDiem;
        private System.Windows.Forms.ToolStripButton btXemTKB;
        private System.Windows.Forms.Panel pnHienThi;
    }
}