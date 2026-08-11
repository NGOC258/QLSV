using BUS_QLSV;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace GUI_QLSV
{
    public partial class FrmTKBTuan : Form
    {
        private string maSV;
        private BUS_ThoiKhoaBieu bus = new BUS_ThoiKhoaBieu();

        public FrmTKBTuan()
        {
            InitializeComponent();
            this.Load += FrmTKBTuan_Load;
        }

        public FrmTKBTuan(string maSV)
        {
            InitializeComponent();
            this.maSV = maSV;
            this.Load += FrmTKBTuan_Load;
        }

        private void FrmTKBTuan_Load(object sender, EventArgs e)
        {
            CaiDatGrid();
            LoadHocKy();
            LoadTKB();
        }

        private void LoadHocKy()
        {
            

            DataTable dt = new DataTable();
            dt.Columns.Add("Ma");
            dt.Columns.Add("Ten");

            dt.Rows.Add("", "Tất cả");
            dt.Rows.Add("241", "Học kỳ 1 - 2024-2025");
            dt.Rows.Add("242", "Học kỳ 2 - 2024-2025");
            dt.Rows.Add("243", "Học kỳ 3 - 2024-2025");
            dt.Rows.Add("251", "Học kỳ 1 - 2025-2026");
            dt.Rows.Add("252", "Học kỳ 2 - 2025-2026");
            dt.Rows.Add("253", "Học kỳ 3 - 2025-2026");

            
        }

        private void cbHocKy_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadTKB();
        }

        private void CaiDatGrid()
        {
            dgvTKBTuan.Columns.Clear();
            dgvTKBTuan.Rows.Clear();

            dgvTKBTuan.Columns.Add("Tiet", "Ca");
            dgvTKBTuan.Columns.Add("T2", "Thứ 2");
            dgvTKBTuan.Columns.Add("T3", "Thứ 3");
            dgvTKBTuan.Columns.Add("T4", "Thứ 4");
            dgvTKBTuan.Columns.Add("T5", "Thứ 5");
            dgvTKBTuan.Columns.Add("T6", "Thứ 6");
            dgvTKBTuan.Columns.Add("T7", "Thứ 7");
            dgvTKBTuan.Columns.Add("CN", "CN");

            dgvTKBTuan.Rows.Add("\r  07:00\n    ...\n  11:25", "", "", "", "", "", "", "");
            dgvTKBTuan.Rows.Add("\r  12:45\n   ...\n  17:10", "", "", "", "", "", "", "");
            dgvTKBTuan.Rows.Add("\r  17:30\n     ...\n  20:00", "", "", "", "", "", "", "");

            dgvTKBTuan.AllowUserToAddRows = false;
            dgvTKBTuan.ReadOnly = true;
            dgvTKBTuan.RowHeadersVisible = false;
            dgvTKBTuan.MultiSelect = false;
            dgvTKBTuan.SelectionMode = DataGridViewSelectionMode.CellSelect;

            dgvTKBTuan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTKBTuan.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            dgvTKBTuan.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            dgvTKBTuan.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgvTKBTuan.GridColor = Color.LightGray;
            dgvTKBTuan.BackgroundColor = Color.White;

            dgvTKBTuan.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            dgvTKBTuan.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            dgvTKBTuan.DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopLeft;
            dgvTKBTuan.DefaultCellStyle.Padding = new Padding(8);

            dgvTKBTuan.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvTKBTuan.ColumnHeadersHeight = 35;

            dgvTKBTuan.Columns[0].Width = 110;
            dgvTKBTuan.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvTKBTuan.Columns[0].DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvTKBTuan.Columns[0].DefaultCellStyle.BackColor = Color.FromArgb(230, 240, 250);

            dgvTKBTuan.EnableHeadersVisualStyles = false;
            dgvTKBTuan.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(210, 225, 240);
            dgvTKBTuan.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;

            dgvTKBTuan.DefaultCellStyle.ForeColor = Color.Black;
            dgvTKBTuan.DefaultCellStyle.SelectionBackColor = Color.White;
            dgvTKBTuan.DefaultCellStyle.SelectionForeColor = Color.Black;

            int rowHeight = (dgvTKBTuan.Height - dgvTKBTuan.ColumnHeadersHeight - 2) / 3;

            if (rowHeight < 110)
                rowHeight = 110;
            foreach (DataGridViewColumn col in dgvTKBTuan.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            foreach (DataGridViewRow row in dgvTKBTuan.Rows)
            {
                row.Height = rowHeight;
            }
        }


        private void LoadTKB()
        {
            DataTable dt = bus.GetTKBTuanTheoSinhVien(maSV);

            foreach (DataRow row in dt.Rows)
            {
                int thu = Convert.ToInt32(row["Thu"]);
                int tiet = Convert.ToInt32(row["TietBatDau"]);

                string mon = "MH: " + row["TenMH"].ToString()
           + "\r\nPhòng: " + row["Phong"].ToString()
           + "\r\nGV: " + row["TenGV"].ToString();

                int dong = 0;

                if (tiet >= 1 && tiet <= 6)
                    dong = 0;
                else if (tiet >= 7 && tiet <= 12)
                    dong = 1;
                else
                    dong = 2;

                int cot = thu - 1;

                dgvTKBTuan.Rows[dong].Cells[cot].Value = mon;
            }
        }
    }
    
}