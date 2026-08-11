using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BUS_QLSV;

namespace GUI_QLSV
{
    public partial class FrmDiem : Form
    {
        private string maSV;
        private BUS_BangDiem bus = new BUS_BangDiem();

        public FrmDiem(string maSV)
        {
            InitializeComponent();
            this.maSV = maSV;
            this.Load += FrmDiem_Load;
            cbHocKy.SelectedIndexChanged += cbHocKy_SelectedIndexChanged;
        }

        private void FrmDiem_Load(object sender, EventArgs e)
        {
            CaiDatGrid();
            LoadHocKy();
            LoadDiem();
        }

        private void LoadHocKy()
        {
            cbHocKy.Items.Clear();
            cbHocKy.Items.Add("Tất cả");

            DataTable dt = bus.GetHocKyTheoSinhVien(maSV);

            foreach (DataRow row in dt.Rows)
            {
                cbHocKy.Items.Add(row["HocKy"].ToString());
            }

            cbHocKy.SelectedIndex = 0;
        }

        private void cbHocKy_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDiem();
        }

        private void LoadDiem()
        {
            if (string.IsNullOrEmpty(maSV))
            {
                MessageBox.Show("Chưa nhận được mã sinh viên");
                return;
            }

            string hocKy = "Tất cả";

            if (cbHocKy.SelectedItem != null)
                hocKy = cbHocKy.Text;

            DataTable dt = bus.GetDiemTheoSinhVien(maSV, hocKy);

            dgvDiem.DataSource = dt;

            if (dgvDiem.Columns.Contains("Môn học"))
            {
                dgvDiem.Columns["Môn học"].AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.Fill;
            }

            foreach (DataGridViewColumn col in dgvDiem.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            TinhTongKet(dt);
        }

        private void CaiDatGrid()
        {
            dgvDiem.AllowUserToAddRows = false;
            dgvDiem.ReadOnly = true;
            dgvDiem.RowHeadersVisible = false;
            dgvDiem.MultiSelect = false;

            dgvDiem.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvDiem.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.AllCells;

            dgvDiem.BackgroundColor = Color.White;
            dgvDiem.BorderStyle = BorderStyle.None;

            dgvDiem.EnableHeadersVisualStyles = false;

            dgvDiem.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;

            dgvDiem.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            dgvDiem.GridColor = Color.LightGray;

            dgvDiem.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(230, 240, 250);

            dgvDiem.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.Black;

            dgvDiem.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dgvDiem.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvDiem.DefaultCellStyle.Font =
                new Font("Segoe UI", 10);

            dgvDiem.DefaultCellStyle.ForeColor =
                Color.Black;

            dgvDiem.DefaultCellStyle.SelectionBackColor =
                Color.White;

            dgvDiem.DefaultCellStyle.SelectionForeColor =
                Color.Black;

            dgvDiem.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvDiem.DefaultCellStyle.Padding =
                new Padding(4);

            dgvDiem.ColumnHeadersHeight = 42;
            dgvDiem.RowTemplate.Height = 36;
        }

        private void TinhTongKet(DataTable dt)
        {
            decimal tongTinChi = 0;
            decimal tongDiemHe4 = 0;

            foreach (DataRow row in dt.Rows)
            {
                if (row["Số tín chỉ"] != DBNull.Value &&
                    row["Điểm hệ 4"] != DBNull.Value)
                {
                    decimal soTinChi = Convert.ToDecimal(row["Số tín chỉ"]);
                    decimal diemHe4 = Convert.ToDecimal(row["Điểm hệ 4"]);

                    tongTinChi += soTinChi;
                    tongDiemHe4 += soTinChi * diemHe4;
                }
            }

            lblTongTinChi.Text = "Tổng tín chỉ: " + tongTinChi;

            if (tongTinChi > 0)
            {
                decimal diemTB = tongDiemHe4 / tongTinChi;
                lblDiemTB.Text = "Điểm TB hệ 4: " + Math.Round(diemTB, 2);
            }
            else
            {
                lblDiemTB.Text = "Điểm TB hệ 4: 0.00";
            }
        }
    }
}