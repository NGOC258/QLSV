using BUS_QLSV;
using System;
using System.Data;
using System.Windows.Forms;

namespace GUI_QLSV
{
    public partial class FrmTKBGV : Form
    {
        private string maGV;
        private BUS_ThoiKhoaBieu bus = new BUS_ThoiKhoaBieu();

        public FrmTKBGV(string maGiangVien)
        {
            InitializeComponent();
            maGV = maGiangVien;
        }



        private void LoadHocKy()
        {
            DataTable dt = bus.GetHocKy();

            DataRow row = dt.NewRow();
            row["MaHK"] = "";
            row["TenHK"] = "Tất cả học kỳ";
            dt.Rows.InsertAt(row, 0);
            cbHocKy.DataSource = dt;
            cbHocKy.DisplayMember = "TenHK";
            cbHocKy.ValueMember = "MaHK";
        }

        private string LayMaHocKy()
        {
            if (cbHocKy.SelectedValue == null)
                return "";

            return cbHocKy.SelectedValue.ToString();
        }

        private void LoadTKB()
        {
            string maHK = LayMaHocKy();
            string tuKhoa = txtTimKiem.Text.Trim();

            dgvBangDiem.DataSource = bus.GetTKBGiangVien(maGV, maHK, tuKhoa);

            DinhDangGrid();
            HienThiTong();
        }

        private void DinhDangGrid()
        {
            if (dgvBangDiem.Columns.Count == 0) return;

            DoiTenCot("MaHP", "Mã HP");
            DoiTenCot("MaMH", "Mã MH");
            DoiTenCot("TenMH", "Tên môn học");
            DoiTenCot("SoTinChi", "Số TC");
            DoiTenCot("TenHocKy", "Học kỳ");
            DoiTenCot("NamHoc", "Năm học");
            DoiTenCot("TenLop", "Lớp");
            DoiTenCot("Thu", "Thứ");
            DoiTenCot("TietBatDau", "Tiết bắt đầu");
            DoiTenCot("Phong", "Phòng");

            AnCot("MaTKB");
            AnCot("MaHK");
            AnCot("MaLop");

            if (dgvBangDiem.Columns.Contains("TenMH"))
                dgvBangDiem.Columns["TenMH"].FillWeight = 180;

            if (dgvBangDiem.Columns.Contains("TenLop"))
                dgvBangDiem.Columns["TenLop"].FillWeight = 90;

            if (dgvBangDiem.Columns.Contains("Thu"))
            {
                dgvBangDiem.Columns["Thu"].FillWeight = 60;
                dgvBangDiem.Columns["Thu"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
            }

            if (dgvBangDiem.Columns.Contains("TietBatDau"))
            {
                dgvBangDiem.Columns["TietBatDau"].FillWeight = 80;
                dgvBangDiem.Columns["TietBatDau"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
            }

            if (dgvBangDiem.Columns.Contains("SoTinChi"))
            {
                dgvBangDiem.Columns["SoTinChi"].FillWeight = 60;
                dgvBangDiem.Columns["SoTinChi"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
            }
        }

        private void DoiTenCot(string tenCot, string tieuDe)
        {
            if (dgvBangDiem.Columns.Contains(tenCot))
                dgvBangDiem.Columns[tenCot].HeaderText = tieuDe;
        }

        private void AnCot(string tenCot)
        {
            if (dgvBangDiem.Columns.Contains(tenCot))
                dgvBangDiem.Columns[tenCot].Visible = false;
        }

        private void HienThiTong()
        {
            int tongMon = 0;
            int tongTiet = 0;

            if (dgvBangDiem.DataSource is DataTable dt)
            {
                tongMon = dt.DefaultView.ToTable(true, "MaHP").Rows.Count;
                tongTiet = dt.Rows.Count;
            }

            txtTongMon.Text =tongMon.ToString();
            txtTongTiet.Text = tongTiet.ToString();
        }

        private void btTimKiem_Click(object sender, EventArgs e)
        {
            LoadTKB();
        }

        private void btLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();

            if (cbHocKy.Items.Count > 0)
                cbHocKy.SelectedIndex = 0;

            LoadTKB();
        }



        private void FrmTKBGV_Load(object sender, EventArgs e)
        {
            dgvBangDiem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBangDiem.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBangDiem.MultiSelect = false;
            dgvBangDiem.ReadOnly = true;
            dgvBangDiem.AllowUserToAddRows = false;

            LoadHocKy();
            LoadTKB();
        }

        private void cbLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbHocKy.SelectedValue == null) return;

            LoadTKB();
        }
    }
}