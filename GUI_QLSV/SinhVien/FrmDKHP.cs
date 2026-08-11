using BUS_QLSV;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace GUI_QLSV
{
    public partial class FrmDKHP : Form
    {
        private string maSV;
        private string maHKHienTai = "";

        private BUS_DangKyHocPhan bus = new BUS_DangKyHocPhan();
        private bool dangLoad = false;

        public FrmDKHP(string ma)
        {
            InitializeComponent();
            maSV = ma;

            this.Load -= FrmDangKyHocPhan_Load;
            this.Load += FrmDangKyHocPhan_Load;

            dgvDSHPM.CellContentClick -= dgvDSHPM_CellContentClick;
            dgvDSHPM.CellContentClick += dgvDSHPM_CellContentClick;

            dgvDSHPDK.CellContentClick -= dgvDSHPDK_CellContentClick;
            dgvDSHPDK.CellContentClick += dgvDSHPDK_CellContentClick;

            btLamMoi.Click -= btLamMoi_Click_1;
            btLamMoi.Click += btLamMoi_Click_1;
        }

        private void FrmDangKyHocPhan_Load(object sender, EventArgs e)
        {
            try
            {
                dangLoad = true;

                CauHinhGrid();
                LoadHocPhanMo();
                LoadDaDangKy();
                LoadHocPhanMo();
            }
            finally
            {
                dangLoad = false;
            }
        }

        private void CauHinhGrid()
        {
            dgvDSHPM.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDSHPM.MultiSelect = false;
            dgvDSHPM.AllowUserToAddRows = false;
            dgvDSHPM.ReadOnly = false;
            dgvDSHPM.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvDSHPM.ScrollBars = ScrollBars.Both;
            dgvDSHPM.DefaultCellStyle.WrapMode = DataGridViewTriState.False;

            dgvDSHPDK.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDSHPDK.MultiSelect = false;
            dgvDSHPDK.AllowUserToAddRows = false;
            dgvDSHPDK.ReadOnly = false;
            dgvDSHPDK.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvDSHPDK.ScrollBars = ScrollBars.Both;
            dgvDSHPDK.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
        }

        private void LoadHocPhanMo()
        {
            DataTable dt = bus.GetHocPhanMo(
                maSV,
                maHKHienTai,
                "Theo lớp sinh viên",
                "",
                ""
            );

            if (string.IsNullOrWhiteSpace(maHKHienTai)
                && dt.Rows.Count > 0
                && dt.Columns.Contains("MaHK"))
            {
                maHKHienTai = dt.Rows[0]["MaHK"].ToString();

                dt = bus.GetHocPhanMo(
                    maSV,
                    maHKHienTai,
                    "Theo lớp sinh viên",
                    "",
                    ""
                );
            }

            dgvDSHPM.DataSource = dt;
            DinhDangGridHocPhanMo();
        }

        private void LoadDaDangKy()
        {
            dgvDSHPDK.DataSource = bus.GetDaDangKyCuaSinhVien(maSV, maHKHienTai);
            DinhDangGridDaDangKy();
        }

        private void DinhDangGridHocPhanMo()
        {
            if (dgvDSHPM.Columns.Count == 0) return;

            if (!dgvDSHPM.Columns.Contains("colChon"))
            {
                DataGridViewCheckBoxColumn colChon = new DataGridViewCheckBoxColumn();
                colChon.Name = "colChon";
                colChon.HeaderText = "Chọn";
                colChon.TrueValue = true;
                colChon.FalseValue = false;
                dgvDSHPM.Columns.Insert(0, colChon);
            }

            foreach (DataGridViewColumn col in dgvDSHPM.Columns)
                col.ReadOnly = true;

            dgvDSHPM.Columns["colChon"].ReadOnly = false;

            DoiTenCot(dgvDSHPM, "MaHP", "Mã HP");
            DoiTenCot(dgvDSHPM, "MaMH", "Mã MH");
            DoiTenCot(dgvDSHPM, "TenMH", "Tên môn học");
            DoiTenCot(dgvDSHPM, "MaLop", "Lớp");
            DoiTenCot(dgvDSHPM, "SoTinChi", "Số TC");
            DoiTenCot(dgvDSHPM, "SiSoToiDa", "Số lượng");
            DoiTenCot(dgvDSHPM, "SoDaDangKy", "Đã đăng ký");
            DoiTenCot(dgvDSHPM, "SoConLai", "Còn lại");
            DoiTenCot(dgvDSHPM, "LichHoc", "Thời khóa biểu");

            AnCot(dgvDSHPM, "MaHP");
            AnCot(dgvDSHPM, "MaHK");
            AnCot(dgvDSHPM, "TenHocKy");
            AnCot(dgvDSHPM, "NamHoc");
            AnCot(dgvDSHPM, "MaNganh");
            AnCot(dgvDSHPM, "TenNganh");
            AnCot(dgvDSHPM, "MaKhoa");
            AnCot(dgvDSHPM, "TenKhoa");
            AnCot(dgvDSHPM, "SoDaDangKy");

            SetDisplayIndex(dgvDSHPM, "colChon", 0);
            SetDisplayIndex(dgvDSHPM, "MaMH", 1);
            SetDisplayIndex(dgvDSHPM, "TenMH", 2);
            SetDisplayIndex(dgvDSHPM, "MaLop", 3);
            SetDisplayIndex(dgvDSHPM, "SoTinChi", 4);
            SetDisplayIndex(dgvDSHPM, "SiSoToiDa", 5);
            SetDisplayIndex(dgvDSHPM, "SoConLai", 6);
            SetDisplayIndex(dgvDSHPM, "LichHoc", 7);

            KhoaCheckboxNeuFullHoacDaDangKy();
        }

        private void DinhDangGridDaDangKy()
        {
            if (dgvDSHPDK.Columns.Count == 0) return;

            if (!dgvDSHPDK.Columns.Contains("colXoa"))
            {
                DataGridViewButtonColumn colXoa = new DataGridViewButtonColumn();
                colXoa.Name = "colXoa";
                colXoa.HeaderText = "Xóa";
                colXoa.Text = "X";
                colXoa.UseColumnTextForButtonValue = true;
                dgvDSHPDK.Columns.Insert(0, colXoa);
            }

            foreach (DataGridViewColumn col in dgvDSHPDK.Columns)
                col.ReadOnly = true;

            DoiTenCot(dgvDSHPDK, "MaDK", "Mã ĐK");
            DoiTenCot(dgvDSHPDK, "MaHP", "Mã HP");
            DoiTenCot(dgvDSHPDK, "MaMH", "Mã MH");
            DoiTenCot(dgvDSHPDK, "TenMH", "Tên môn học");
            DoiTenCot(dgvDSHPDK, "MaLop", "Lớp");
            DoiTenCot(dgvDSHPDK, "SoTinChi", "Số TC");
            DoiTenCot(dgvDSHPDK, "NgayDangKy", "Ngày đăng ký");
            DoiTenCot(dgvDSHPDK, "LichHoc", "Thời khóa biểu");
            DoiTenCot(dgvDSHPDK, "TenGV", "Giảng viên");

            AnCot(dgvDSHPDK, "MaDK");
            AnCot(dgvDSHPDK, "MaSV");
            AnCot(dgvDSHPDK, "MaHP");

            SetDisplayIndex(dgvDSHPDK, "colXoa", 0);
            SetDisplayIndex(dgvDSHPDK, "MaMH", 1);
            SetDisplayIndex(dgvDSHPDK, "TenMH", 2);
            SetDisplayIndex(dgvDSHPDK, "MaLop", 3);
            SetDisplayIndex(dgvDSHPDK, "SoTinChi", 4);
            SetDisplayIndex(dgvDSHPDK, "NgayDangKy", 5);
            SetDisplayIndex(dgvDSHPDK, "LichHoc", 6);
            SetDisplayIndex(dgvDSHPDK, "TenGV", 7);
        }

        private void KhoaCheckboxNeuFullHoacDaDangKy()
        {
            if (!dgvDSHPM.Columns.Contains("colChon")) return;
            if (!dgvDSHPM.Columns.Contains("MaMH")) return;
            if (!dgvDSHPM.Columns.Contains("SoConLai")) return;

            HashSet<string> dsMaMHDaDangKy = LayDanhSachMaMHDaDangKy();

            foreach (DataGridViewRow row in dgvDSHPM.Rows)
            {
                if (row.IsNewRow) continue;

                string maMH = "";

                if (row.Cells["MaMH"].Value != null &&
                    row.Cells["MaMH"].Value != DBNull.Value)
                {
                    maMH = row.Cells["MaMH"].Value.ToString();
                }

                int conLai = 0;

                if (row.Cells["SoConLai"].Value != null &&
                    row.Cells["SoConLai"].Value != DBNull.Value)
                {
                    int.TryParse(row.Cells["SoConLai"].Value.ToString(), out conLai);
                }

                bool daDangKyMonNay = dsMaMHDaDangKy.Contains(maMH);
                bool hetCho = conLai <= 0;

                row.Cells["colChon"].Value = daDangKyMonNay;
                row.Cells["colChon"].ReadOnly = daDangKyMonNay || hetCho;
            }
        }

        private HashSet<string> LayDanhSachMaMHDaDangKy()
        {
            HashSet<string> ds = new HashSet<string>();

            if (dgvDSHPDK.DataSource is DataTable dt)
            {
                if (!dt.Columns.Contains("MaMH"))
                    return ds;

                foreach (DataRow row in dt.Rows)
                {
                    if (row["MaMH"] != DBNull.Value)
                        ds.Add(row["MaMH"].ToString());
                }
            }

            return ds;
        }

        private void dgvDSHPM_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dangLoad) return;

            DataGridView dgv = sender as DataGridView;
            if (dgv == null) return;

            if (e.RowIndex < 0) return;
            if (e.ColumnIndex < 0) return;
            if (e.RowIndex >= dgv.Rows.Count) return;
            if (e.ColumnIndex >= dgv.Columns.Count) return;

            if (!dgv.Columns.Contains("colChon")) return;
            if (dgv.Columns[e.ColumnIndex].Name != "colChon") return;
            if (!dgv.Columns.Contains("MaHP")) return;

            DataGridViewRow row = dgv.Rows[e.RowIndex];

            if (row == null) return;
            if (row.IsNewRow) return;
            if (row.Cells["colChon"].ReadOnly) return;
            if (row.Cells["MaHP"].Value == null) return;
            if (row.Cells["MaHP"].Value == DBNull.Value) return;

            string maHP = row.Cells["MaHP"].Value.ToString();

            try
            {
                dangLoad = true;

                string kq = bus.DangKySinhVien(maSV, maHP);

                LoadDaDangKy();
                LoadHocPhanMo();
            }
            finally
            {
                dangLoad = false;
            }
        }

        private void dgvDSHPDK_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dangLoad) return;

            DataGridView dgv = sender as DataGridView;
            if (dgv == null) return;

            if (e.RowIndex < 0) return;
            if (e.ColumnIndex < 0) return;
            if (e.RowIndex >= dgv.Rows.Count) return;
            if (e.ColumnIndex >= dgv.Columns.Count) return;

            if (!dgv.Columns.Contains("colXoa")) return;
            if (dgv.Columns[e.ColumnIndex].Name != "colXoa") return;
            if (!dgv.Columns.Contains("MaDK")) return;

            DataGridViewRow row = dgv.Rows[e.RowIndex];

            if (row == null) return;
            if (row.IsNewRow) return;
            if (row.Cells["MaDK"].Value == null) return;
            if (row.Cells["MaDK"].Value == DBNull.Value) return;

            int maDK;
            if (!int.TryParse(row.Cells["MaDK"].Value.ToString(), out maDK))
                return;

            try
            {
                dangLoad = true;

                string kq = bus.HuyDangKy(maDK);

                LoadDaDangKy();
                LoadHocPhanMo();
            }
            finally
            {
                dangLoad = false;
            }
        }

        private void btLamMoi_Click_1(object sender, EventArgs e)
        {
            if (dangLoad) return;

            try
            {
                dangLoad = true;

                LoadHocPhanMo();
                LoadDaDangKy();
                LoadHocPhanMo();
            }
            finally
            {
                dangLoad = false;
            }
        }

        private void btTimKiem_Click(object sender, EventArgs e)
        {
            if (dangLoad) return;

            LoadHocPhanMo();
        }

        private void cbLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangLoad) return;

            LoadHocPhanMo();
        }

        private void DoiTenCot(DataGridView dgv, string tenCot, string tieuDe)
        {
            if (dgv.Columns.Contains(tenCot))
                dgv.Columns[tenCot].HeaderText = tieuDe;
        }

        private void AnCot(DataGridView dgv, string tenCot)
        {
            if (dgv.Columns.Contains(tenCot))
                dgv.Columns[tenCot].Visible = false;
        }

        private void SetDisplayIndex(DataGridView dgv, string tenCot, int viTri)
        {
            if (!dgv.Columns.Contains(tenCot)) return;
            if (!dgv.Columns[tenCot].Visible) return;
            if (viTri < 0) return;
            if (viTri >= dgv.Columns.Count) return;

            dgv.Columns[tenCot].DisplayIndex = viTri;
        }
    }
}