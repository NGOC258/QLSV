namespace GUI_QLSV
{
    partial class FrmBCTKe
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
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cbLoaiBaoCao = new System.Windows.Forms.ComboBox();
            this.cbHocKy = new System.Windows.Forms.ComboBox();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.btnCanhBaoHocVu = new System.Windows.Forms.Button();
            this.btnRotMon = new System.Windows.Forms.Button();
            this.btnCamThi = new System.Windows.Forms.Button();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.btnInBaoCao = new System.Windows.Forms.Button();
            this.btnGuiThongBao = new System.Windows.Forms.Button();
            this.btnXuatExcel = new System.Windows.Forms.Button();
            this.dgvBaoCao = new System.Windows.Forms.DataGridView();
            this.lblTongSo = new System.Windows.Forms.Label();
            this.lblTieuDeBang = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btXemBaoCao = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlLeft.SuspendLayout();
            this.pnlContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBaoCao)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.label2.Location = new System.Drawing.Point(85, 98);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(131, 30);
            this.label2.TabIndex = 1;
            this.label2.Text = "Loại báo cáo";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.label3.Location = new System.Drawing.Point(587, 95);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(76, 30);
            this.label3.TabIndex = 2;
            this.label3.Text = "Học kỳ";
            // 
            // cbLoaiBaoCao
            // 
            this.cbLoaiBaoCao.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbLoaiBaoCao.FormattingEnabled = true;
            this.cbLoaiBaoCao.Location = new System.Drawing.Point(259, 95);
            this.cbLoaiBaoCao.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cbLoaiBaoCao.Name = "cbLoaiBaoCao";
            this.cbLoaiBaoCao.Size = new System.Drawing.Size(232, 33);
            this.cbLoaiBaoCao.TabIndex = 3;
            // 
            // cbHocKy
            // 
            this.cbHocKy.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbHocKy.FormattingEnabled = true;
            this.cbHocKy.Location = new System.Drawing.Point(696, 95);
            this.cbHocKy.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cbHocKy.Name = "cbHocKy";
            this.cbHocKy.Size = new System.Drawing.Size(136, 33);
            this.cbHocKy.TabIndex = 4;
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.btXemBaoCao);
            this.pnlHeader.Controls.Add(this.label1);
            this.pnlHeader.Controls.Add(this.label2);
            this.pnlHeader.Controls.Add(this.label3);
            this.pnlHeader.Controls.Add(this.cbHocKy);
            this.pnlHeader.Controls.Add(this.cbLoaiBaoCao);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1372, 226);
            this.pnlHeader.TabIndex = 6;
            // 
            // pnlLeft
            // 
            this.pnlLeft.BackColor = System.Drawing.Color.White;
            this.pnlLeft.Controls.Add(this.label4);
            this.pnlLeft.Controls.Add(this.btnCanhBaoHocVu);
            this.pnlLeft.Controls.Add(this.btnRotMon);
            this.pnlLeft.Controls.Add(this.btnCamThi);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.pnlLeft.Location = new System.Drawing.Point(0, 226);
            this.pnlLeft.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(326, 566);
            this.pnlLeft.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label4.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label4.Location = new System.Drawing.Point(28, 25);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(270, 32);
            this.label4.TabIndex = 3;
            this.label4.Text = "DANH SÁCH BÁO CÁO";
            // 
            // btnCanhBaoHocVu
            // 
            this.btnCanhBaoHocVu.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnCanhBaoHocVu.Location = new System.Drawing.Point(43, 390);
            this.btnCanhBaoHocVu.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnCanhBaoHocVu.Name = "btnCanhBaoHocVu";
            this.btnCanhBaoHocVu.Size = new System.Drawing.Size(242, 48);
            this.btnCanhBaoHocVu.TabIndex = 2;
            this.btnCanhBaoHocVu.Text = "Sinh viên cảnh báo học vụ";
            this.btnCanhBaoHocVu.UseVisualStyleBackColor = true;
            this.btnCanhBaoHocVu.Click += new System.EventHandler(this.btnCanhBaoHocVu_Click);
            // 
            // btnRotMon
            // 
            this.btnRotMon.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnRotMon.Location = new System.Drawing.Point(43, 249);
            this.btnRotMon.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnRotMon.Name = "btnRotMon";
            this.btnRotMon.Size = new System.Drawing.Size(242, 50);
            this.btnRotMon.TabIndex = 1;
            this.btnRotMon.Text = "Sinh viên rớt môn";
            this.btnRotMon.UseVisualStyleBackColor = true;
            this.btnRotMon.Click += new System.EventHandler(this.btnRotMon_Click);
            // 
            // btnCamThi
            // 
            this.btnCamThi.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnCamThi.Location = new System.Drawing.Point(43, 114);
            this.btnCamThi.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnCamThi.Name = "btnCamThi";
            this.btnCamThi.Size = new System.Drawing.Size(242, 55);
            this.btnCamThi.TabIndex = 0;
            this.btnCamThi.Text = "Sinh viên bị cấm thi";
            this.btnCamThi.UseVisualStyleBackColor = true;
            this.btnCamThi.Click += new System.EventHandler(this.btnCamThi_Click);
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.White;
            this.pnlContent.Controls.Add(this.btnInBaoCao);
            this.pnlContent.Controls.Add(this.btnGuiThongBao);
            this.pnlContent.Controls.Add(this.btnXuatExcel);
            this.pnlContent.Controls.Add(this.dgvBaoCao);
            this.pnlContent.Controls.Add(this.lblTongSo);
            this.pnlContent.Controls.Add(this.lblTieuDeBang);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(326, 226);
            this.pnlContent.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1046, 566);
            this.pnlContent.TabIndex = 8;
            // 
            // btnInBaoCao
            // 
            this.btnInBaoCao.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.btnInBaoCao.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnInBaoCao.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnInBaoCao.Location = new System.Drawing.Point(861, 492);
            this.btnInBaoCao.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnInBaoCao.Name = "btnInBaoCao";
            this.btnInBaoCao.Size = new System.Drawing.Size(101, 48);
            this.btnInBaoCao.TabIndex = 5;
            this.btnInBaoCao.Text = "In báo cáo";
            this.btnInBaoCao.UseVisualStyleBackColor = false;
            // 
            // btnGuiThongBao
            // 
            this.btnGuiThongBao.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnGuiThongBao.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnGuiThongBao.Location = new System.Drawing.Point(681, 492);
            this.btnGuiThongBao.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnGuiThongBao.Name = "btnGuiThongBao";
            this.btnGuiThongBao.Size = new System.Drawing.Size(141, 48);
            this.btnGuiThongBao.TabIndex = 4;
            this.btnGuiThongBao.Text = "Gửi thông báo";
            this.btnGuiThongBao.UseVisualStyleBackColor = false;
            // 
            // btnXuatExcel
            // 
            this.btnXuatExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnXuatExcel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnXuatExcel.Location = new System.Drawing.Point(516, 492);
            this.btnXuatExcel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnXuatExcel.Name = "btnXuatExcel";
            this.btnXuatExcel.Size = new System.Drawing.Size(126, 48);
            this.btnXuatExcel.TabIndex = 3;
            this.btnXuatExcel.Text = "Xuất EXCEL";
            this.btnXuatExcel.UseVisualStyleBackColor = false;
            // 
            // dgvBaoCao
            // 
            this.dgvBaoCao.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvBaoCao.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBaoCao.Location = new System.Drawing.Point(3, 56);
            this.dgvBaoCao.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgvBaoCao.Name = "dgvBaoCao";
            this.dgvBaoCao.RowHeadersWidth = 51;
            this.dgvBaoCao.RowTemplate.Height = 24;
            this.dgvBaoCao.Size = new System.Drawing.Size(1040, 414);
            this.dgvBaoCao.TabIndex = 2;
            // 
            // lblTongSo
            // 
            this.lblTongSo.AutoSize = true;
            this.lblTongSo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblTongSo.Location = new System.Drawing.Point(806, 21);
            this.lblTongSo.Name = "lblTongSo";
            this.lblTongSo.Size = new System.Drawing.Size(183, 28);
            this.lblTongSo.TabIndex = 1;
            this.lblTongSo.Text = "Tổng số: 0 sinh viên";
            // 
            // lblTieuDeBang
            // 
            this.lblTieuDeBang.AutoSize = true;
            this.lblTieuDeBang.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTieuDeBang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblTieuDeBang.Location = new System.Drawing.Point(6, 17);
            this.lblTieuDeBang.Name = "lblTieuDeBang";
            this.lblTieuDeBang.Size = new System.Drawing.Size(423, 32);
            this.lblTieuDeBang.TabIndex = 0;
            this.lblTieuDeBang.Text = "DANH SÁCH SINH VIÊN BỊ CẤM THI";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(35)))), ((int)(((byte)(77)))));
            this.label1.Location = new System.Drawing.Point(14, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(312, 41);
            this.label1.TabIndex = 13;
            this.label1.Text = "BÁO CÁO THỐNG KÊ";
            // 
            // btXemBaoCao
            // 
            this.btXemBaoCao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btXemBaoCao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btXemBaoCao.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btXemBaoCao.ForeColor = System.Drawing.Color.White;
            this.btXemBaoCao.Location = new System.Drawing.Point(1209, 169);
            this.btXemBaoCao.Name = "btXemBaoCao";
            this.btXemBaoCao.Size = new System.Drawing.Size(125, 38);
            this.btXemBaoCao.TabIndex = 14;
            this.btXemBaoCao.Text = "Xem báo cáo";
            this.btXemBaoCao.UseVisualStyleBackColor = false;
            // 
            // FrmBCTKe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1372, 792);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlLeft);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "FrmBCTKe";
            this.Text = "FrmBCTKe";
            this.Load += new System.EventHandler(this.FrmBCTKe_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlLeft.ResumeLayout(false);
            this.pnlLeft.PerformLayout();
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBaoCao)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbLoaiBaoCao;
        private System.Windows.Forms.ComboBox cbHocKy;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnCanhBaoHocVu;
        private System.Windows.Forms.Button btnRotMon;
        private System.Windows.Forms.Button btnCamThi;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Label lblTongSo;
        private System.Windows.Forms.Label lblTieuDeBang;
        private System.Windows.Forms.Button btnInBaoCao;
        private System.Windows.Forms.Button btnGuiThongBao;
        private System.Windows.Forms.Button btnXuatExcel;
        private System.Windows.Forms.DataGridView dgvBaoCao;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btXemBaoCao;
    }
}