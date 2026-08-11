using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BUS_QLSV;

namespace GUI_QLSV
{
    public partial class FrmBCTKe : Form
    {
        private BUS_BaoCaoThongKe bus = new BUS_BaoCaoThongKe();

        public FrmBCTKe()
        {
            InitializeComponent();
        }

        private void FrmBCTKe_Load(object sender, EventArgs e)
        {
            LoadComboBox();
            CaiDatGrid();

            cbLoaiBaoCao.SelectedIndex = 0;
            cbHocKy.SelectedIndex = 0;

            LoadSinhVienCamThi();
        }

        private void LoadComboBox()
        {
            cbLoaiBaoCao.Items.Clear();
            cbLoaiBaoCao.Items.Add("Sinh viên bị cấm thi");
            cbLoaiBaoCao.Items.Add("Sinh viên rớt môn");
            cbLoaiBaoCao.Items.Add("Sinh viên cảnh báo học vụ");

            cbHocKy.Items.Clear();
            cbHocKy.Items.Add("Tất cả");
            cbHocKy.Items.Add("Học kỳ 1");
            cbHocKy.Items.Add("Học kỳ 2");
            cbHocKy.Items.Add("Học kỳ 3");
        }

        private void CaiDatGrid()
        {
            dgvBaoCao.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBaoCao.AllowUserToAddRows = false;
            dgvBaoCao.ReadOnly = true;
            dgvBaoCao.RowHeadersVisible = false;
            dgvBaoCao.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvBaoCao.BackgroundColor = Color.White;
            dgvBaoCao.GridColor = Color.LightGray;

            dgvBaoCao.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dgvBaoCao.DefaultCellStyle.Font =
                new Font("Segoe UI", 10);

            dgvBaoCao.RowTemplate.Height = 30;
        }

        private void btnXemBaoCao_Click(object sender, EventArgs e)
        {
            if (cbLoaiBaoCao.Text == "Sinh viên bị cấm thi")
                LoadSinhVienCamThi();
            else if (cbLoaiBaoCao.Text == "Sinh viên rớt môn")
                LoadSinhVienRotMon();
            else if (cbLoaiBaoCao.Text == "Sinh viên cảnh báo học vụ")
                LoadCanhBaoHocVu();
        }

        private void btnCamThi_Click(object sender, EventArgs e)
        {
            cbLoaiBaoCao.Text = "Sinh viên bị cấm thi";
            LoadSinhVienCamThi();
        }

        private void btnRotMon_Click(object sender, EventArgs e)
        {
            cbLoaiBaoCao.Text = "Sinh viên rớt môn";
            LoadSinhVienRotMon();
        }

        private void btnCanhBaoHocVu_Click(object sender, EventArgs e)
        {
            cbLoaiBaoCao.Text = "Sinh viên cảnh báo học vụ";
            LoadCanhBaoHocVu();
        }

        private void LoadSinhVienCamThi()
        {
            lblTieuDeBang.Text = "DANH SÁCH SINH VIÊN BỊ CẤM THI";
            LoadData(bus.GetSinhVienCamThi());
        }

        private void LoadSinhVienRotMon()
        {
            lblTieuDeBang.Text = "DANH SÁCH SINH VIÊN RỚT MÔN";
            LoadData(bus.GetSinhVienRotMon());
        }

        private void LoadCanhBaoHocVu()
        {
            lblTieuDeBang.Text = "DANH SÁCH SINH VIÊN CẢNH BÁO HỌC VỤ";
            LoadData(bus.GetCanhBaoHocVu());
        }

        private void LoadData(DataTable dt)
        {
            dgvBaoCao.DataSource = dt;
            lblTongSo.Text = "Tổng số: " + dt.Rows.Count + " sinh viên";
        }
    }
}