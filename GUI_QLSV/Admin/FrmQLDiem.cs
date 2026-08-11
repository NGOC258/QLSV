using System;
using System.Data;
using System.Windows.Forms;
using BUS_QLSV;
using DTO_QLSV;

namespace GUI_QLSV
{
    public partial class FrmQLDiem : Form
    {
        private BUS_BangDiem bus = new BUS_BangDiem();

        public FrmQLDiem()
        {
            InitializeComponent();
            dgvDSDiem.CellClick += dgvDSDiem_CellClick;

        }


        private void LoadDanhSach()
        {
            dgvDSDiem.DataSource = bus.GetAll();
            DinhDangGrid();
        }

        private void DinhDangGrid()
        {
            if (dgvDSDiem.Columns.Count == 0)
                return;

            dgvDSDiem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvDSDiem.Columns["MaSV"].HeaderText = "Mã SV";
            dgvDSDiem.Columns["TenSV"].HeaderText = "Họ tên";
            dgvDSDiem.Columns["MaHP"].HeaderText = "Mã HP";
            dgvDSDiem.Columns["MaMH"].HeaderText = "Mã MH";
            dgvDSDiem.Columns["TenMH"].HeaderText = "Tên môn học";
            dgvDSDiem.Columns["SoTinChi"].HeaderText = "Số TC";
            dgvDSDiem.Columns["MaHK"].HeaderText = "Mã HK";
            dgvDSDiem.Columns["TenHocKy"].HeaderText = "Học kỳ";
            dgvDSDiem.Columns["NamHoc"].HeaderText = "Năm học";
            dgvDSDiem.Columns["MaLop"].HeaderText = "Mã lớp";
            dgvDSDiem.Columns["TenLop"].HeaderText = "Tên lớp";
            dgvDSDiem.Columns["DiemGK"].HeaderText = "Điểm GK";
            dgvDSDiem.Columns["DiemCK"].HeaderText = "Điểm CK";
            dgvDSDiem.Columns["DiemTK"].HeaderText = "Điểm TK";
            dgvDSDiem.Columns["DiemChu"].HeaderText = "Điểm chữ";
            dgvDSDiem.Columns["DiemHe4"].HeaderText = "Điểm hệ 4";
            dgvDSDiem.Columns["KetQua"].HeaderText = "Kết quả";

            dgvDSDiem.Columns["MaMH"].Visible = false;
            dgvDSDiem.Columns["SoTinChi"].Visible = false;
            dgvDSDiem.Columns["MaHK"].Visible = false;
            dgvDSDiem.Columns["TenHocKy"].Visible = false;
            dgvDSDiem.Columns["NamHoc"].Visible = false;
            dgvDSDiem.Columns["MaLop"].Visible = false;
            dgvDSDiem.Columns["TenLop"].Visible = false;
        }

        private DTO_BangDiem LayDuLieuNhap()
        {
            decimal? diemGK = null;
            decimal? diemCK = null;

            if (!string.IsNullOrWhiteSpace(txtDiemGK.Text))
                diemGK = decimal.Parse(txtDiemGK.Text);

            if (!string.IsNullOrWhiteSpace(txtDiemCK.Text))
                diemCK = decimal.Parse(txtDiemCK.Text);

            return new DTO_BangDiem(
                txtMaSV.Text.Trim(),
                txtMaHP.Text.Trim(),
                diemGK,
                diemCK
            );
        }

        private void LamMoi()
        {
            txtMaHP.Clear();
            txtTenMH.Clear();
            txtMaSV.Clear();
            txtDiemGK.Clear();
            txtDiemCK.Clear();
            txtTimKiem.Clear();

            LoadDanhSach();
        }
        private decimal? LayDiemNullable(TextBox txt)
        {
            if (string.IsNullOrWhiteSpace(txt.Text))
                return null;

            decimal diem;
            if (decimal.TryParse(txt.Text.Trim(), out diem))
                return diem;

            return -1;
        }
        private DTO_BangDiem LayThongTin()
        {
            decimal? diemGK = LayDiemNullable(txtDiemGK);
            decimal? diemCK = LayDiemNullable(txtDiemCK);

            return new DTO_BangDiem(
                txtMaSV.Text.Trim(),
                txtMaHP.Text.Trim(),
                diemGK,
                diemCK
            );
        }

        private void btTimKiem_Click(object sender, EventArgs e)
        {
                      string tuKhoa = txtTimKiem.Text.Trim();

            DinhDangGrid();
        }

        private void btLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
        }

        private void dgvDSDiem_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvDSDiem.Rows[e.RowIndex];

            txtMaHP.Text = row.Cells["MaHP"].Value.ToString();
            txtTenMH.Text = row.Cells["TenMH"].Value.ToString();
            txtMaSV.Text = row.Cells["MaSV"].Value.ToString();
            txtDiemGK.Text = row.Cells["DiemGK"].Value.ToString();
            txtDiemCK.Text = row.Cells["DiemCK"].Value.ToString();
        }


       

        private void FrmQLDiem_Load(object sender, EventArgs e)
        {


            LoadDanhSach();
        }

        private void btSua_Click_1(object sender, EventArgs e)
        {
            string maSV = txtMaSV.Text.Trim();
            string maHP = txtMaHP.Text.Trim();

            decimal diemGK;
            decimal diemCK;

            if (maSV == "" || maHP == "")
            {
                MessageBox.Show("Vui lòng chọn dòng cần sửa.");
                return;
            }

            if (!decimal.TryParse(txtDiemGK.Text.Trim(), out diemGK))
            {
                MessageBox.Show("Điểm GK không hợp lệ.");
                return;
            }

            if (!decimal.TryParse(txtDiemCK.Text.Trim(), out diemCK))
            {
                MessageBox.Show("Điểm CK không hợp lệ.");
                return;
            }

            string kq = bus.LuuDiemTheoSVHP(maSV, maHP, diemGK, diemCK);

            if (kq == "")
            {
                MessageBox.Show("Lưu điểm thành công.");
                LoadDanhSach();
            }
            else
            {
                MessageBox.Show(kq);
            }
        }

        private void btXoa_Click_1(object sender, EventArgs e)
        {
            string maSV = txtMaSV.Text.Trim();
            string maHP = txtMaHP.Text.Trim();

            if (maSV == "" || maHP == "")
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa.");
                return;
            }

            string kq = bus.XoaDiemTheoSVHP(maSV, maHP);

            if (kq == "")
            {
                MessageBox.Show("Xóa điểm thành công.");
                LoadDanhSach();
            }
            else
            {
                MessageBox.Show(kq);
            }
        }

        private void btThem_Click(object sender, EventArgs e)
        {
            try
            {
                DTO_BangDiem bd = LayDuLieuNhap();
                MessageBox.Show(bus.Them(bd), "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSach();
            }
            catch
            {
                MessageBox.Show("Điểm không hợp lệ. Vui lòng nhập số từ 0 đến 10.");
            }
        }
    }
}