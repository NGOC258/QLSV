namespace GUI_QLSV
{
    partial class FrmMainAdmin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMainAdmin));
            this.lbChao = new System.Windows.Forms.Label();
            this.btThoat = new System.Windows.Forms.Button();
            this.pnHienThi = new System.Windows.Forms.Panel();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.btSinhVien = new System.Windows.Forms.ToolStripButton();
            this.btDaoTao = new System.Windows.Forms.ToolStripButton();
            this.btMonHoc = new System.Windows.Forms.ToolStripButton();
            this.btHocPhan = new System.Windows.Forms.ToolStripButton();
            this.btDKHP = new System.Windows.Forms.ToolStripButton();
            this.btDiem = new System.Windows.Forms.ToolStripButton();
            this.btTKB = new System.Windows.Forms.ToolStripButton();
            this.btLichThi = new System.Windows.Forms.ToolStripButton();
            this.btHeDaoTao = new System.Windows.Forms.ToolStripButton();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbChao
            // 
            this.lbChao.AutoSize = true;
            this.lbChao.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.lbChao.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.lbChao.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbChao.Location = new System.Drawing.Point(988, -143);
            this.lbChao.Margin = new System.Windows.Forms.Padding(0);
            this.lbChao.Name = "lbChao";
            this.lbChao.Size = new System.Drawing.Size(0, 54);
            this.lbChao.TabIndex = 15;
            // 
            // btThoat
            // 
            this.btThoat.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btThoat.BackColor = System.Drawing.Color.LightSlateGray;
            this.btThoat.Image = ((System.Drawing.Image)(resources.GetObject("btThoat.Image")));
            this.btThoat.Location = new System.Drawing.Point(39, 1307);
            this.btThoat.Name = "btThoat";
            this.btThoat.Size = new System.Drawing.Size(291, 10);
            this.btThoat.TabIndex = 10;
            this.btThoat.Text = "Đăng Xuất";
            this.btThoat.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btThoat.UseVisualStyleBackColor = false;
            // 
            // pnHienThi
            // 
            this.pnHienThi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.pnHienThi.Location = new System.Drawing.Point(13, 86);
            this.pnHienThi.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnHienThi.Name = "pnHienThi";
            this.pnHienThi.Size = new System.Drawing.Size(1581, 954);
            this.pnHienThi.TabIndex = 12;
            // 
            // toolStrip1
            // 
            this.toolStrip1.AutoSize = false;
            this.toolStrip1.Dock = System.Windows.Forms.DockStyle.None;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btSinhVien,
            this.btDaoTao,
            this.btMonHoc,
            this.btHocPhan,
            this.btDKHP,
            this.btDiem,
            this.btTKB,
            this.btLichThi,
            this.btHeDaoTao});
            this.toolStrip1.Location = new System.Drawing.Point(13, 9);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Padding = new System.Windows.Forms.Padding(0, 0, 3, 0);
            this.toolStrip1.Size = new System.Drawing.Size(1585, 72);
            this.toolStrip1.TabIndex = 16;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // btSinhVien
            // 
            this.btSinhVien.Image = global::GUI_QLSV.Properties.Resources.graduated;
            this.btSinhVien.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btSinhVien.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.btSinhVien.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btSinhVien.Name = "btSinhVien";
            this.btSinhVien.Size = new System.Drawing.Size(121, 67);
            this.btSinhVien.Text = "Sinh Viên";
            this.btSinhVien.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btSinhVien.Click += new System.EventHandler(this.btSinhVien_Click);
            // 
            // btDaoTao
            // 
            this.btDaoTao.Image = global::GUI_QLSV.Properties.Resources.Graduate_Diploma_24;
            this.btDaoTao.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.btDaoTao.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btDaoTao.Name = "btDaoTao";
            this.btDaoTao.Size = new System.Drawing.Size(107, 67);
            this.btDaoTao.Text = "Đào Tạo";
            this.btDaoTao.Click += new System.EventHandler(this.btDaoTao_Click);
            // 
            // btMonHoc
            // 
            this.btMonHoc.Image = global::GUI_QLSV.Properties.Resources.college_3D_32;
            this.btMonHoc.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.btMonHoc.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btMonHoc.Name = "btMonHoc";
            this.btMonHoc.Size = new System.Drawing.Size(122, 67);
            this.btMonHoc.Text = "Môn Học";
            this.btMonHoc.Click += new System.EventHandler(this.btMonHoc_Click);
            // 
            // btHocPhan
            // 
            this.btHocPhan.Image = global::GUI_QLSV.Properties.Resources.Books_1_icon;
            this.btHocPhan.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.btHocPhan.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btHocPhan.Name = "btHocPhan";
            this.btHocPhan.Size = new System.Drawing.Size(124, 67);
            this.btHocPhan.Text = "Học Phần";
            this.btHocPhan.Click += new System.EventHandler(this.btHocPhan_Click);
            // 
            // btDKHP
            // 
            this.btDKHP.Image = global::GUI_QLSV.Properties.Resources.alarme_old_school;
            this.btDKHP.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.btDKHP.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btDKHP.Name = "btDKHP";
            this.btDKHP.Size = new System.Drawing.Size(195, 67);
            this.btDKHP.Text = "Đăng Ký Học Phần";
            this.btDKHP.Click += new System.EventHandler(this.btDKHP_Click);
            // 
            // btDiem
            // 
            this.btDiem.Image = global::GUI_QLSV.Properties.Resources.Award;
            this.btDiem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.btDiem.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btDiem.Name = "btDiem";
            this.btDiem.Size = new System.Drawing.Size(90, 67);
            this.btDiem.Text = "Điểm";
            this.btDiem.Click += new System.EventHandler(this.btDiem_Click);
            // 
            // btTKB
            // 
            this.btTKB.Image = global::GUI_QLSV.Properties.Resources.Courses_icon;
            this.btTKB.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.btTKB.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btTKB.Name = "btTKB";
            this.btTKB.Size = new System.Drawing.Size(77, 67);
            this.btTKB.Text = "TKB";
            this.btTKB.Click += new System.EventHandler(this.btTKB_Click);
            // 
            // btLichThi
            // 
            this.btLichThi.Image = global::GUI_QLSV.Properties.Resources.gnome_fs_loading_icon;
            this.btLichThi.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.btLichThi.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btLichThi.Name = "btLichThi";
            this.btLichThi.Size = new System.Drawing.Size(106, 67);
            this.btLichThi.Text = "Lịch Thi";
            this.btLichThi.Click += new System.EventHandler(this.btLichThi_Click);
            // 
            // btHeDaoTao
            // 
            this.btHeDaoTao.Image = global::GUI_QLSV.Properties.Resources.strategy_planning_32;
            this.btHeDaoTao.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.btHeDaoTao.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btHeDaoTao.Name = "btHeDaoTao";
            this.btHeDaoTao.Size = new System.Drawing.Size(202, 67);
            this.btHeDaoTao.Text = "Báo cáo - Thống kê";
            this.btHeDaoTao.Click += new System.EventHandler(this.btHeDaoTao_Click);
            // 
            // FrmMainAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1607, 1054);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.lbChao);
            this.Controls.Add(this.btThoat);
            this.Controls.Add(this.pnHienThi);
            this.MinimumSize = new System.Drawing.Size(1200, 700);
            this.Name = "FrmMainAdmin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý sinh viên";
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbChao;
        private System.Windows.Forms.Button btThoat;
        private System.Windows.Forms.Panel pnHienThi;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton btSinhVien;
        private System.Windows.Forms.ToolStripButton btDKHP;
        private System.Windows.Forms.ToolStripButton btDiem;
        private System.Windows.Forms.ToolStripButton btMonHoc;
        private System.Windows.Forms.ToolStripButton btDaoTao;
        private System.Windows.Forms.ToolStripButton btTKB;
        private System.Windows.Forms.ToolStripButton btHocPhan;
        private System.Windows.Forms.ToolStripButton btLichThi;
        private System.Windows.Forms.ToolStripButton btHeDaoTao;
    }
}