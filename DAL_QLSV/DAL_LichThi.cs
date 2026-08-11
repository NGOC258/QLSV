using System;
using System.Data;
using System.Data.SqlClient;
using DTO_QLSV;

namespace DAL_QLSV
{
    public class DAL_LichThi : DBConnect
    {
        public DataTable GetAll()
        {
            string sql = "SELECT * FROM vw_LichThi_ChiTiet ORDER BY NgayThi, GioThi";
            SqlDataAdapter da = new SqlDataAdapter(sql, _conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable TimKiem(string tuKhoa)
        {
            string sql = @"
                SELECT * 
                FROM vw_LichThi_ChiTiet
                WHERE MaLT LIKE @kw
                   OR MaHP LIKE @kw
                   OR TenMH LIKE @kw
                   OR PhongThi LIKE @kw
                   OR HinhThuc LIKE @kw
                ORDER BY NgayThi, GioThi";

            SqlDataAdapter da = new SqlDataAdapter(sql, _conn);
            da.SelectCommand.Parameters.AddWithValue("@kw", "%" + tuKhoa + "%");

            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public bool KiemTraTrungMa(string maLT)
        {
            string sql = "SELECT COUNT(*) FROM LichThi WHERE MaLT = @MaLT";

            if (_conn.State == ConnectionState.Closed)
               _conn.Open();

            SqlCommand cmd = new SqlCommand(sql,_conn);
            cmd.Parameters.AddWithValue("@MaLT", maLT);

            int count = (int)cmd.ExecuteScalar();
           _conn.Close();

            return count > 0;
        }

        public bool KiemTraTrungLich(string maLT, string maHP, DateTime ngayThi, TimeSpan gioThi, string phongThi)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM LichThi
                WHERE MaLT <> @MaLT
                  AND NgayThi = @NgayThi
                  AND GioThi = @GioThi
                  AND (PhongThi = @PhongThi OR MaHP = @MaHP)";

            if (_conn.State ==ConnectionState.Closed)
               _conn.Open();

            SqlCommand cmd = new SqlCommand(sql,_conn);
            cmd.Parameters.AddWithValue("@MaLT", maLT);
            cmd.Parameters.AddWithValue("@MaHP", maHP);
            cmd.Parameters.AddWithValue("@NgayThi", ngayThi.Date);
            cmd.Parameters.AddWithValue("@GioThi", gioThi);
            cmd.Parameters.AddWithValue("@PhongThi", phongThi);

            int count = (int)cmd.ExecuteScalar();
           _conn.Close();

            return count > 0;
        }

        public bool Them(DTO_LichThi lt)
        {
            string sql = @"
                INSERT INTO LichThi(MaLT, MaHP, NgayThi, GioThi, PhongThi, HinhThuc, ThoiLuong)
                VALUES(@MaLT, @MaHP, @NgayThi, @GioThi, @PhongThi, @HinhThuc, @ThoiLuong)";

            return ThucThi(sql, lt);
        }

        public bool Sua(DTO_LichThi lt)
        {
            string sql = @"
                UPDATE LichThi
                SET MaHP = @MaHP,
                    NgayThi = @NgayThi,
                    GioThi = @GioThi,
                    PhongThi = @PhongThi,
                    HinhThuc = @HinhThuc,
                    ThoiLuong = @ThoiLuong
                WHERE MaLT = @MaLT";

            return ThucThi(sql, lt);
        }

        public bool Xoa(string maLT)
        {
            string sql = "DELETE FROM LichThi WHERE MaLT = @MaLT";

            if (_conn.State == ConnectionState.Closed)
               _conn.Open();

            SqlCommand cmd = new SqlCommand(sql,_conn);
            cmd.Parameters.AddWithValue("@MaLT", maLT);

            int kq = cmd.ExecuteNonQuery();
           _conn.Close();

            return kq > 0;
        }

        private bool ThucThi(string sql, DTO_LichThi lt)
        {
            if (_conn.State == ConnectionState.Closed)
               _conn.Open();

            SqlCommand cmd = new SqlCommand(sql,_conn);
            cmd.Parameters.AddWithValue("@MaLT", lt.MaLT);
            cmd.Parameters.AddWithValue("@MaHP", lt.MaHP);
            cmd.Parameters.AddWithValue("@NgayThi", lt.NgayThi.Date);
            cmd.Parameters.AddWithValue("@GioThi", lt.GioThi);
            cmd.Parameters.AddWithValue("@PhongThi", lt.PhongThi);
            cmd.Parameters.AddWithValue("@HinhThuc", lt.HinhThuc);
            cmd.Parameters.AddWithValue("@ThoiLuong", lt.ThoiLuong);

            int kq = cmd.ExecuteNonQuery();
           _conn.Close();

            return kq > 0;
        }
        public DataTable GetLichThiSinhVien(string maSV, string maHK)
        {
            string sql = @"
        SELECT 
            lt.MaLT,
            hp.MaHP,
            mh.MaMH,
            mh.TenMH,
            mh.SoTinChi,
            l.MaLop,
            lt.NgayThi,
            lt.GioThi,
            lt.ThoiLuong,
            lt.PhongThi,
            lt.HinhThuc
        FROM LichThi lt
        JOIN HocPhan hp ON lt.MaHP = hp.MaHP
        JOIN MonHoc mh ON hp.MaMH = mh.MaMH
        JOIN Lop l ON hp.MaLop = l.MaLop
        JOIN DangKyHocPhan dk ON hp.MaHP = dk.MaHP
        WHERE dk.MaSV = @MaSV
          AND dk.TrangThai = N'Đã đăng ký'
          AND hp.MaHK = @MaHK
        ORDER BY lt.NgayThi, lt.GioThi";

            SqlDataAdapter da = new SqlDataAdapter(sql, _conn);
            da.SelectCommand.Parameters.AddWithValue("@MaSV", maSV);
            da.SelectCommand.Parameters.AddWithValue("@MaHK", maHK);

            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable GetHocKyCuaSinhVien(string maSV)
        {
            string sql = @"
        SELECT DISTINCT
            hk.MaHK,
            hk.TenHocKy + N' - ' + CONVERT(NVARCHAR(20), hk.NamHoc) AS TenHK
        FROM DangKyHocPhan dk
        JOIN HocPhan hp ON dk.MaHP = hp.MaHP
        JOIN HocKy hk ON hp.MaHK = hk.MaHK
        WHERE dk.MaSV = @MaSV
          AND dk.TrangThai = N'Đã đăng ký'
        ORDER BY hk.MaHK";

            SqlDataAdapter da = new SqlDataAdapter(sql, _conn);
            da.SelectCommand.Parameters.AddWithValue("@MaSV", maSV);

            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
        public DataTable GetHocPhanChuaCoLichThi()
        {
            string sql = @"
        SELECT hp.MaHP,
               mh.TenMH,
               hp.MaLop,
               COUNT(dk.MaDK) AS SiSo,
               hp.MaHP + ' - ' + mh.TenMH + ' - ' + hp.MaLop AS ThongTinHP
        FROM HocPhan hp
        JOIN MonHoc mh ON hp.MaMH = mh.MaMH
        LEFT JOIN DangKyHocPhan dk ON hp.MaHP = dk.MaHP
        WHERE hp.MaHP NOT IN (SELECT MaHP FROM LichThi)
        GROUP BY hp.MaHP, mh.TenMH, hp.MaLop";

            SqlDataAdapter da = new SqlDataAdapter(sql, _conn);

            DataTable dt = new DataTable();
            da.Fill(dt);

            return dt;
        }
        public string TaoMaLT()
        {
            string sql = @"
        SELECT ISNULL(MAX(CAST(RIGHT(MaLT, 3) AS INT)), 0) + 1
        FROM LichThi
        WHERE MaLT LIKE 'LT[0-9][0-9][0-9]'";

            if (_conn.State == ConnectionState.Closed)
                _conn.Open();

            SqlCommand cmd = new SqlCommand(sql, _conn);

            int so = Convert.ToInt32(cmd.ExecuteScalar());

            _conn.Close();

            return "LT" + so.ToString("000");
        }
    }
}