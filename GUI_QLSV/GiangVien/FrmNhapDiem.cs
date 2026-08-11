using System;
using System.Data;
using System.Windows.Forms;
using BUS_QLSV;

namespace GUI_QLSV
{
    public partial class FrmNhapDiem : Form
    {
        private string maGV = "";
        private BUS_BangDiem bus = new BUS_BangDiem();
        private bool dangLoad = false;

        public FrmNhapDiem(string maGiangVien)
        {
            InitializeComponent();
            maGV = maGiangVien;
        }



        private void CauHinhGrid()
        {
            dgvBangDiem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBangDiem.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBangDiem.MultiSelect = false;
            dgvBangDiem.AllowUserToAddRows = false;
            dgvBangDiem.ReadOnly = false;
        }

        

        

        private string LayMaHocPhan()
        {
            if (cbHocPhan.SelectedValue == null)
                return "";

            return cbHocPhan.SelectedValue.ToString();
        }

        private void LoadHocPhan()
        {
            DataTable dt = bus.GetHocPhanNhapDiemGV(maGV);

            cbHocPhan.DataSource = null;

            if (dt == null || dt.Rows.Count == 0)
            {
                dgvBangDiem.DataSource = null;
                lbTongSV.Text = "Tổng sinh viên: 0";
                MessageBox.Show("Giảng viên này chưa có học phần trong TKB.");
                return;
            }

            cbHocPhan.DataSource = dt;
            cbHocPhan.DisplayMember = "TenHP";
            cbHocPhan.ValueMember = "MaHP";
        }
        private void LoadBangDiem()
        {
            string maHP = LayMaHocPhan();
            string tuKhoa = txtTimKiem.Text.Trim();

            if (string.IsNullOrWhiteSpace(maHP))
            {
                dgvBangDiem.DataSource = null;
                lbTongSV.Text = "Tổng sinh viên: 0";
                return;
            }

            dgvBangDiem.DataSource = bus.GetBangDiemTheoHocPhanGV(maHP, tuKhoa);

            DinhDangGrid();
            CapNhatTong();
        }

        private void DinhDangGrid()
        {
            if (dgvBangDiem.Columns.Count == 0) return;

            foreach (DataGridViewColumn col in dgvBangDiem.Columns)
            {
                col.ReadOnly = true;
            }

            DoiTenCot("MaSV", "Mã SV");
            DoiTenCot("TenSV", "Họ tên");
            DoiTenCot("TenMH", "Tên môn học");
            DoiTenCot("TenLop", "Lớp");
            DoiTenCot("DiemGK", "Điểm GK");
            DoiTenCot("DiemCK", "Điểm CK");
            DoiTenCot("DiemTK", "Điểm TK");
            DoiTenCot("DiemChu", "Điểm chữ");
            DoiTenCot("KetQua", "Kết quả");

            AnCot("MaHP");

            if (dgvBangDiem.Columns.Contains("DiemGK"))
            {
                dgvBangDiem.Columns["DiemGK"].ReadOnly = false;
                dgvBangDiem.Columns["DiemGK"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
            }

            if (dgvBangDiem.Columns.Contains("DiemCK"))
            {
                dgvBangDiem.Columns["DiemCK"].ReadOnly = false;
                dgvBangDiem.Columns["DiemCK"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
            }

            if (dgvBangDiem.Columns.Contains("MaSV"))
            {
                dgvBangDiem.Columns["MaSV"].DisplayIndex = 0;
                dgvBangDiem.Columns["MaSV"].FillWeight = 80;
            }

            if (dgvBangDiem.Columns.Contains("TenSV"))
            {
                dgvBangDiem.Columns["TenSV"].DisplayIndex = 1;
                dgvBangDiem.Columns["TenSV"].FillWeight = 170;
            }

            if (dgvBangDiem.Columns.Contains("TenMH"))
            {
                dgvBangDiem.Columns["TenMH"].DisplayIndex = 2;
                dgvBangDiem.Columns["TenMH"].FillWeight = 90;
            }

            if (dgvBangDiem.Columns.Contains("TenLop"))
            {
                dgvBangDiem.Columns["TenLop"].DisplayIndex = 2;
                dgvBangDiem.Columns["TenLop"].FillWeight = 90;
            }

            if (dgvBangDiem.Columns.Contains("DiemGK"))
            {
                dgvBangDiem.Columns["DiemGK"].DisplayIndex = 3;
                dgvBangDiem.Columns["DiemGK"].FillWeight = 80;
            }

            if (dgvBangDiem.Columns.Contains("DiemCK"))
            {
                dgvBangDiem.Columns["DiemCK"].DisplayIndex = 4;
                dgvBangDiem.Columns["DiemCK"].FillWeight = 80;
            }

            if (dgvBangDiem.Columns.Contains("DiemTK"))
            {
                dgvBangDiem.Columns["DiemTK"].DisplayIndex = 5;
                dgvBangDiem.Columns["DiemTK"].FillWeight = 80;
                dgvBangDiem.Columns["DiemTK"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
            }

            if (dgvBangDiem.Columns.Contains("DiemChu"))
            {
                dgvBangDiem.Columns["DiemChu"].DisplayIndex = 6;
                dgvBangDiem.Columns["DiemChu"].FillWeight = 80;
                dgvBangDiem.Columns["DiemChu"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
            }

            if (dgvBangDiem.Columns.Contains("KetQua"))
            {
                dgvBangDiem.Columns["KetQua"].DisplayIndex = 7;
                dgvBangDiem.Columns["KetQua"].FillWeight = 120;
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

        private void CapNhatTong()
        {
            int tong = 0;

            if (dgvBangDiem.DataSource is DataTable dt)
                tong = dt.Rows.Count;

            lbTongSV.Text = "Tổng sinh viên: " + tong;
        }

        private bool KiemTraDiemHopLe(object value)
        {
            if (value == null || value == DBNull.Value)
                return true;

            string s = value.ToString().Trim();

            if (s == "")
                return true;

            decimal diem;
            if (!decimal.TryParse(s, out diem))
                return false;

            return diem >= 0 && diem <= 10;
        }

     

  



 

        private void FrmNhapDiem_Load(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(maGV))
            {
                MessageBox.Show("Chưa truyền mã giảng viên.");
                return;
            }

            dangLoad = true;

            CauHinhGrid();
            

            dangLoad = false;

            LoadHocPhan();
            LoadBangDiem();
        }

        private void cbHocPhan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangLoad) return;

            LoadBangDiem();
        }

        private void btLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            LoadBangDiem();
        }

        private void btTimKiem_Click(object sender, EventArgs e)
        {
            LoadBangDiem();
        }

        private void btLuu_Click(object sender, EventArgs e)
        {
            dgvBangDiem.EndEdit();

            if (!(dgvBangDiem.DataSource is DataTable dt) || dt.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu điểm để lưu.");
                return;
            }

            string maHP = LayMaHocPhan();

            if (string.IsNullOrWhiteSpace(maHP))
            {
                MessageBox.Show("Vui lòng chọn học phần.");
                return;
            }

            int thanhCong = 0;
            int thatBai = 0;
            string loi = "";

            foreach (DataRow row in dt.Rows)
            {
                string maSV = row["MaSV"].ToString();

                decimal? diemGK = null;
                decimal? diemCK = null;

                if (row["DiemGK"] != DBNull.Value && row["DiemGK"].ToString().Trim() != "")
                    diemGK = Convert.ToDecimal(row["DiemGK"]);

                if (row["DiemCK"] != DBNull.Value && row["DiemCK"].ToString().Trim() != "")
                    diemCK = Convert.ToDecimal(row["DiemCK"]);

                string kq = bus.LuuDiemGV(maSV, maHP, diemGK, diemCK);

                if (kq == "")
                {
                    thanhCong++;
                }
                else
                {
                    thatBai++;
                    loi += maSV + ": " + kq + "\n";
                }
            }

            MessageBox.Show(
                "Lưu điểm xong.\nThành công: " + thanhCong + "\nThất bại: " + thatBai +
                (loi == "" ? "" : "\n\nLỗi:\n" + loi),
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            LoadBangDiem();
        }

        private void dgvBangDiem_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            string tenCot = dgvBangDiem.Columns[e.ColumnIndex].Name;

            if (tenCot != "DiemGK" && tenCot != "DiemCK")
                return;

            object value = dgvBangDiem.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;

            if (!KiemTraDiemHopLe(value))
            {
                MessageBox.Show(
                    "Điểm phải nằm trong khoảng từ 0 đến 10.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                dgvBangDiem.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = DBNull.Value;
            }
        }

        private void dgvBangDiem_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvBangDiem.Rows[e.RowIndex];

            txtMaHP.Text = row.Cells["MaHP"].Value.ToString();
           // txtTenMH.Text = row.Cells["TenMH"].Value.ToString();
            txtMaSV.Text = row.Cells["MaSV"].Value.ToString();
            txtDiemGK.Text = row.Cells["DiemGK"].Value.ToString();
            txtDiemCK.Text = row.Cells["DiemCK"].Value.ToString();
        }

        private void btSua_Click(object sender, EventArgs e)
        {
            string maSV = txtMaSV.Text.Trim();
            string maHP = txtMaHP.Text.Trim();

            decimal diemGK;
            decimal diemCK;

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
                LoadBangDiem();
            }
            else
            {
                MessageBox.Show(kq);
            }
        }
    }
    
}