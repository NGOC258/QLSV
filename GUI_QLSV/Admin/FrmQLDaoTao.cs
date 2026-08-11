using BUS_QLSV;
using DTO_QLSV;
using System;
using System.Windows.Forms;

namespace GUI_QLSV
{
    public partial class FrmQLDaoTao : Form
    {
        private BUS_Khoa busKhoa = new BUS_Khoa();
        private BUS_Nganh busNganh = new BUS_Nganh();
        private BUS_HocKy busHocKy = new BUS_HocKy();

        public FrmQLDaoTao()
        {
            InitializeComponent();
            GanSuKien();
        }

        private void GanSuKien()
        {
            this.Load -= FrmQLDaoTao_Load;
            this.Load += FrmQLDaoTao_Load;

            dgvKhoa.CellClick -= dgvKhoa_CellClick;
            dgvKhoa.CellClick += dgvKhoa_CellClick;

            dgvNganh.CellClick -= dgvNganh_CellClick;
            dgvNganh.CellClick += dgvNganh_CellClick;

            dgvHocKy.CellClick -= dgvHocKy_CellClick;
            dgvHocKy.CellClick += dgvHocKy_CellClick;

            btThemKhoa.Click -= btThemKhoa_Click;
            btThemKhoa.Click += btThemKhoa_Click;

            btSuaKhoa.Click -= btSuaKhoa_Click;
            btSuaKhoa.Click += btSuaKhoa_Click;

            btXoaKhoa.Click -= btXoaKhoa_Click;
            btXoaKhoa.Click += btXoaKhoa_Click;

            btLamMoiKhoa.Click -= btLamMoiKhoa_Click;
            btLamMoiKhoa.Click += btLamMoiKhoa_Click;

            btThemNganh.Click -= btThemNganh_Click;
            btThemNganh.Click += btThemNganh_Click;

            btSuaNganh.Click -= btSuaNganh_Click;
            btSuaNganh.Click += btSuaNganh_Click;

            btXoaNganh.Click -= btXoaNganh_Click;
            btXoaNganh.Click += btXoaNganh_Click;

            btLamMoiNganh.Click -= btLamMoiNganh_Click;
            btLamMoiNganh.Click += btLamMoiNganh_Click;

            btThemHK.Click -= btThemHK_Click;
            btThemHK.Click += btThemHK_Click;

            btSuaHK.Click -= btSuaHK_Click;
            btSuaHK.Click += btSuaHK_Click;

            btXoaHK.Click -= btXoaHK_Click;
            btXoaHK.Click += btXoaHK_Click;

            btLamMoiHK.Click -= btLamMoiHK_Click;
            btLamMoiHK.Click += btLamMoiHK_Click;
        }

        private void FrmQLDaoTao_Load(object sender, EventArgs e)
        {
            CauHinhGrid();
            LoadKhoa();
            LoadComboKhoa();
            LoadNganh();
            LoadHocKy();
        }

        private void CauHinhGrid()
        {
            CauHinhMotGrid(dgvKhoa);
            CauHinhMotGrid(dgvNganh);
            CauHinhMotGrid(dgvHocKy);
        }

        private void CauHinhMotGrid(DataGridView dgv)
        {
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = false;
            dgv.AllowUserToAddRows = false;
        }

        private void LoadKhoa()
        {
            dgvKhoa.DataSource = busKhoa.GetAll();

            DoiTenCot(dgvKhoa, "MaKhoa", "Mã khoa");
            DoiTenCot(dgvKhoa, "TenKhoa", "Tên khoa");
        }

        private void LoadComboKhoa()
        {
            cbKhoaNganh.DataSource = busKhoa.GetAll();
            cbKhoaNganh.DisplayMember = "TenKhoa";
            cbKhoaNganh.ValueMember = "MaKhoa";
        }

        private void btThemKhoa_Click(object sender, EventArgs e)
        {
            DTO_Khoa khoa = new DTO_Khoa(
                txtMaKhoa.Text.Trim(),
                txtTenKhoa.Text.Trim()
            );

            MessageBox.Show(busKhoa.Them(khoa));

            LoadKhoa();
            LoadComboKhoa();
            LamMoiKhoa();
        }

        private void btSuaKhoa_Click(object sender, EventArgs e)
        {
            DTO_Khoa khoa = new DTO_Khoa(
                txtMaKhoa.Text.Trim(),
                txtTenKhoa.Text.Trim()
            );

            MessageBox.Show(busKhoa.Sua(khoa));

            LoadKhoa();
            LoadComboKhoa();
            LoadNganh();
            LamMoiKhoa();
        }

        private void btXoaKhoa_Click(object sender, EventArgs e)
        {
            MessageBox.Show(busKhoa.Xoa(txtMaKhoa.Text.Trim()));

            LoadKhoa();
            LoadComboKhoa();
            LoadNganh();
            LamMoiKhoa();
        }

        private void btLamMoiKhoa_Click(object sender, EventArgs e)
        {
            LamMoiKhoa();
            LoadKhoa();
        }

        private void dgvKhoa_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvKhoa.Rows[e.RowIndex];

            txtMaKhoa.Text = row.Cells["MaKhoa"].Value.ToString();
            txtTenKhoa.Text = row.Cells["TenKhoa"].Value.ToString();

        }

        private void LamMoiKhoa()
        {
            txtMaKhoa.Clear();
            txtTenKhoa.Clear();

            txtMaKhoa.Focus();
        }

        private void LoadNganh()
        {
            dgvNganh.DataSource = busNganh.GetAll();

            DoiTenCot(dgvNganh, "MaNganh", "Mã ngành");
            DoiTenCot(dgvNganh, "TenNganh", "Tên ngành");
            DoiTenCot(dgvNganh, "MaKhoa", "Mã khoa");
            DoiTenCot(dgvNganh, "TenKhoa", "Tên khoa");
        }

        private void btThemNganh_Click(object sender, EventArgs e)
        {
            DTO_Nganh nganh = new DTO_Nganh(
                txtMaNganh.Text.Trim(),
                txtTenNganh.Text.Trim(),
                cbKhoaNganh.SelectedValue.ToString()
            );

            MessageBox.Show(busNganh.Them(nganh));

            LoadNganh();
            LamMoiNganh();
        }

        private void btSuaNganh_Click(object sender, EventArgs e)
        {
            DTO_Nganh nganh = new DTO_Nganh(
                txtMaNganh.Text.Trim(),
                txtTenNganh.Text.Trim(),
                cbKhoaNganh.SelectedValue.ToString()
            );

            MessageBox.Show(busNganh.Sua(nganh));

            LoadNganh();
            LamMoiNganh();
        }

        private void btXoaNganh_Click(object sender, EventArgs e)
        {
            MessageBox.Show(busNganh.Xoa(txtMaNganh.Text.Trim()));

            LoadNganh();
            LamMoiNganh();
        }

        private void btLamMoiNganh_Click(object sender, EventArgs e)
        {
            LamMoiNganh();
            LoadNganh();
        }

        private void dgvNganh_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvNganh.Rows[e.RowIndex];

            txtMaNganh.Text = row.Cells["MaNganh"].Value.ToString();
            txtTenNganh.Text = row.Cells["TenNganh"].Value.ToString();
            cbKhoaNganh.SelectedValue = row.Cells["MaKhoa"].Value.ToString();

        }

        private void LamMoiNganh()
        {
            txtMaNganh.Clear();
            txtTenNganh.Clear();


            if (cbKhoaNganh.Items.Count > 0)
                cbKhoaNganh.SelectedIndex = 0;

            txtMaNganh.Focus();
        }

        private void LoadHocKy()
        {
            dgvHocKy.DataSource = busHocKy.GetAll();

            DoiTenCot(dgvHocKy, "MaHK", "Mã học kỳ");
            DoiTenCot(dgvHocKy, "TenHocKy", "Tên học kỳ");
            DoiTenCot(dgvHocKy, "NamHoc", "Năm học");
        }

        private void btThemHK_Click(object sender, EventArgs e)
        {
            DTO_HocKy hk = new DTO_HocKy(
                txtMaHK.Text.Trim(),
                txtTenHocKy.Text.Trim(),
                txtNamHoc.Text.Trim()
            );

            MessageBox.Show(busHocKy.Them(hk));

            LoadHocKy();
            LamMoiHocKy();
        }

        private void btSuaHK_Click(object sender, EventArgs e)
        {
            DTO_HocKy hk = new DTO_HocKy(
                txtMaHK.Text.Trim(),
                txtTenHocKy.Text.Trim(),
                txtNamHoc.Text.Trim()
            );

            MessageBox.Show(busHocKy.Sua(hk));

            LoadHocKy();
            LamMoiHocKy();
        }

        private void btXoaHK_Click(object sender, EventArgs e)
        {
            MessageBox.Show(busHocKy.Xoa(txtMaHK.Text.Trim()));

            LoadHocKy();
            LamMoiHocKy();
        }

        private void btLamMoiHK_Click(object sender, EventArgs e)
        {
            LamMoiHocKy();
            LoadHocKy();
        }

        private void dgvHocKy_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvHocKy.Rows[e.RowIndex];

            txtMaHK.Text = row.Cells["MaHK"].Value.ToString();
            txtTenHocKy.Text = row.Cells["TenHocKy"].Value.ToString();
            txtNamHoc.Text = row.Cells["NamHoc"].Value.ToString();

        }

        private void LamMoiHocKy()
        {
            txtMaHK.Clear();
            txtTenHocKy.Clear();
            txtNamHoc.Clear();
            txtMaHK.Focus();
        }

        private void DoiTenCot(DataGridView dgv, string tenCot, string tieuDe)
        {
            if (dgv.Columns.Contains(tenCot))
                dgv.Columns[tenCot].HeaderText = tieuDe;
        }
    }
}