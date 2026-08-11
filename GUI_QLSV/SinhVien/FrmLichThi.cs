using BUS_QLSV;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace GUI_QLSV
{
    public partial class FrmLichThi : Form
    {
        private string maSV;
        private BUS_LichThi bus = new BUS_LichThi();
        private bool dangLoad = false;

        public FrmLichThi(string maSinhVien)
        {
            InitializeComponent();
            maSV = maSinhVien;
        }


        private void CauHinhGrid()
        {
           dgvLichThi.AllowUserToAddRows = false;
           dgvLichThi.ReadOnly = true;
           dgvLichThi.RowHeadersVisible = false;
           dgvLichThi.MultiSelect = false;

           dgvLichThi.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

           dgvLichThi.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.AllCells;

           dgvLichThi.BackgroundColor = Color.White;
           dgvLichThi.BorderStyle = BorderStyle.None;

           dgvLichThi.EnableHeadersVisualStyles = false;

           dgvLichThi.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;

           dgvLichThi.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

           dgvLichThi.GridColor = Color.LightGray;

           dgvLichThi.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(230, 240, 250);

           dgvLichThi.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.Black;

           dgvLichThi.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

           dgvLichThi.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

           dgvLichThi.DefaultCellStyle.Font =
                new Font("Segoe UI", 10);

           dgvLichThi.DefaultCellStyle.ForeColor =
                Color.Black;

           dgvLichThi.DefaultCellStyle.SelectionBackColor =
                Color.White;

           dgvLichThi.DefaultCellStyle.SelectionForeColor =
                Color.Black;

           dgvLichThi.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

           dgvLichThi.DefaultCellStyle.Padding =
                new Padding(4);

           dgvLichThi.ColumnHeadersHeight = 42;
           dgvLichThi.RowTemplate.Height = 36;
        }

        private void LoadHocKy()
        {
            DataTable dt = bus.GetHocKyCuaSinhVien(maSV);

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

        private void LoadLichThi()
        {
            string maHK = LayMaHocKy();

            if (string.IsNullOrWhiteSpace(maHK))
            {
                dgvLichThi.DataSource = null;
                lbSoMon.Text = "Số môn: 0";
                return;
            }

            dgvLichThi.DataSource = bus.GetLichThiSinhVien(maSV, maHK);

            DinhDangGrid();
            CapNhatSoMon();
        }

        private void DinhDangGrid()
        {
            if (dgvLichThi.Columns.Count == 0) return;

            DoiTenCot("MaMH", "Mã MH");
            DoiTenCot("TenMH", "Tên môn học");
            DoiTenCot("SoTinChi", "Số TC");
            DoiTenCot("MaLop", "Lớp");
            DoiTenCot("NgayThi", "Ngày thi");
            DoiTenCot("GioThi", "Giờ bắt đầu");
            DoiTenCot("ThoiLuong", "Thời lượng");
            DoiTenCot("PhongThi", "Phòng thi");
            DoiTenCot("HinhThuc", "Hình thức");

            AnCot("MaLichThi");
            AnCot("MaHP");

            if (dgvLichThi.Columns.Contains("TenMH"))
                dgvLichThi.Columns["TenMH"].FillWeight = 180;

            if (dgvLichThi.Columns.Contains("NgayThi"))
                dgvLichThi.Columns["NgayThi"].DefaultCellStyle.Format = "dd/MM/yyyy";
        }

        private void DoiTenCot(string tenCot, string tieuDe)
        {
            if (dgvLichThi.Columns.Contains(tenCot))
                dgvLichThi.Columns[tenCot].HeaderText = tieuDe;
        }

        private void AnCot(string tenCot)
        {
            if (dgvLichThi.Columns.Contains(tenCot))
                dgvLichThi.Columns[tenCot].Visible = false;
        }

        private void CapNhatSoMon()
        {
            int soMon = 0;

            if (dgvLichThi.DataSource is DataTable dt)
                soMon = dt.Rows.Count;

            lbSoMon.Text = "Số môn: " + soMon;
        }

        private void cbHocKy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangLoad) return;

            LoadLichThi();
        }

        private void FrmLichThi_Load(object sender, EventArgs e)
        {
            dangLoad = true;

            CauHinhGrid();
            LoadHocKy();

            dangLoad = false;

            LoadLichThi();
        }
    }
}