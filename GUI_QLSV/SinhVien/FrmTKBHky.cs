using System;
using System.Data;
using System.Windows.Forms;
using BUS_QLSV;

namespace GUI_QLSV
{
    public partial class FrmTKBHky : Form
    {
        private string maSV;
        private BUS_ThoiKhoaBieu bus = new BUS_ThoiKhoaBieu();

        public FrmTKBHky(string maSV)
        {
                      InitializeComponent();
            this.maSV = maSV;
            cbHocKy.SelectedIndexChanged += cbHocKy_SelectedIndexChanged;
        }
        


        private void CaiDatGrid()
        {
            dgTKBHK.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgTKBHK.AllowUserToAddRows = false;
            dgTKBHK.ReadOnly = true;
            dgTKBHK.RowHeadersVisible = false;
            dgTKBHK.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgTKBHK.MultiSelect = false;
        }
        private void cbHocKy_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadTKB();
        }

        private void LoadTKB()
        {
            if (cbHocKy.SelectedValue == null)
                return;

            string maHK = cbHocKy.SelectedValue.ToString();

            dgTKBHK.DataSource = bus.GetTKBTheoSinhVien(maSV, maHK);
        }
        private void LoadHocKy()
        {
            cbHocKy.Items.Clear();

            cbHocKy.DisplayMember = "Ten";
            cbHocKy.ValueMember = "Ma";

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

            cbHocKy.DataSource = dt;
            cbHocKy.SelectedIndex = 0;
        }
        private void FrmTKBHky_Load(object sender, EventArgs e)
        {
            LoadHocKy();
            CaiDatGrid();
            LoadTKB();
        }
    }
}