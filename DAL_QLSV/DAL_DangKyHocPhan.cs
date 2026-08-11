using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL_QLSV
{
    public class DAL_DangKyHocPhan : DBConnect
    {

        public DataTable GetAllAdmin()
        {
            string sql = @"
                SELECT *
                FROM vw_DangKyHocPhan_ChiTiet
                ORDER BY NgayDangKy DESC";

            SqlDataAdapter da = new SqlDataAdapter(sql, _conn);

            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable TimKiemAdmin(string tuKhoa)
        {
            string sql = @"
                SELECT *
                FROM vw_DangKyHocPhan_ChiTiet
                WHERE CONVERT(NVARCHAR(20), MaDK) LIKE @TuKhoa
                   OR MaSV LIKE @TuKhoa
                   OR TenSV LIKE @TuKhoa
                   OR MaHP LIKE @TuKhoa
                   OR TenMH LIKE @TuKhoa
                   OR MaHK LIKE @TuKhoa
                   OR TenHocKy LIKE @TuKhoa
                   OR NamHoc LIKE @TuKhoa
                   OR MaLop LIKE @TuKhoa
                   OR TenLop LIKE @TuKhoa
                   OR HoTen LIKE @TuKhoa
                   OR TrangThai LIKE @TuKhoa
                ORDER BY NgayDangKy DESC";

            SqlDataAdapter da = new SqlDataAdapter(sql, _conn);
            da.SelectCommand.Parameters.AddWithValue("@TuKhoa", "%" + tuKhoa + "%");

            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable LocTrangThaiAdmin(string trangThai)
        {
            string sql = @"
                SELECT *
                FROM vw_DangKyHocPhan_ChiTiet
                WHERE (@TrangThai = '' OR TrangThai = @TrangThai)
                ORDER BY NgayDangKy DESC";

            SqlDataAdapter da = new SqlDataAdapter(sql, _conn);
            da.SelectCommand.Parameters.AddWithValue("@TrangThai", trangThai);

            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public bool HuyDangKy(int maDK)
        {
            try
            {
                if (_conn.State == ConnectionState.Closed)
                    _conn.Open();

                string sql = @"
                    UPDATE DangKyHocPhan
                    SET TrangThai = N'Đã hủy',
                        NgayHuy = SYSDATETIME()
                    WHERE MaDK = @MaDK
                      AND TrangThai = N'Đã đăng ký'";

                SqlCommand cmd = new SqlCommand(sql, _conn);
                cmd.Parameters.AddWithValue("@MaDK", maDK);

                return cmd.ExecuteNonQuery() > 0;
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }
        }


        public DataTable GetHocKy()
        {
            string sql = @"
                SELECT 
                    MaHK,
                    TenHocKy + N' - ' + NamHoc AS TenHK
                FROM HocKy
                ORDER BY MaHK";

            SqlDataAdapter da = new SqlDataAdapter(sql, _conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable GetLop()
        {
            string sql = @"
                SELECT 
                    MaLop,
                    TenLop
                FROM Lop
                ORDER BY MaLop";

            SqlDataAdapter da = new SqlDataAdapter(sql, _conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable GetNganh()
        {
            string sql = @"
                SELECT 
                    MaNganh,
                    TenNganh
                FROM Nganh
                ORDER BY TenNganh";

            SqlDataAdapter da = new SqlDataAdapter(sql, _conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable GetKhoa()
        {
            string sql = @"
                SELECT 
                    MaKhoa,
                    TenKhoa
                FROM Khoa
                ORDER BY TenKhoa";

            SqlDataAdapter da = new SqlDataAdapter(sql, _conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable GetThongTinSinhVien(string maSV)
        {
            string sql = @"
                SELECT 
                    sv.MaSV,
                    sv.HoTen AS TenSV,
                    sv.MaLop,
                    l.TenLop,
                    n.MaNganh,
                    n.TenNganh,
                    k.MaKhoa,
                    k.TenKhoa
                FROM SinhVien sv
                JOIN Lop l ON sv.MaLop = l.MaLop
                JOIN Nganh n ON l.MaNganh = n.MaNganh
                JOIN Khoa k ON n.MaKhoa = k.MaKhoa
                WHERE sv.MaSV = @MaSV";

            SqlDataAdapter da = new SqlDataAdapter(sql, _conn);
            da.SelectCommand.Parameters.AddWithValue("@MaSV", maSV);

            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable GetHocPhanMo(string maSV, string maHK, string loaiLoc, string giaTriLoc, string tuKhoa)
        {
            string sql = @"
        SELECT 
            hp.MaHP,
            mh.MaMH,
            mh.TenMH,
            mh.SoTinChi,

            hk.MaHK,
            hk.TenHocKy,
            hk.NamHoc,

            l.MaLop,

            n.MaNganh,
            n.TenNganh,

            k.MaKhoa,
            k.TenKhoa,

            hp.SiSoToiDa,

            COUNT(CASE WHEN dk.TrangThai = N'Đã đăng ký' THEN dk.MaSV END) AS SoDaDangKy,

            hp.SiSoToiDa 
            - COUNT(CASE WHEN dk.TrangThai = N'Đã đăng ký' THEN dk.MaSV END) AS SoConLai,

            STUFF((
                SELECT 
                    N'; Thứ ' + CAST(tkb2.Thu AS NVARCHAR(10))
                    + N' - Tiết ' + CAST(tkb2.TietBatDau AS NVARCHAR(10))
                    + N' - Phòng ' + tkb2.Phong
                FROM ThoiKhoaBieu tkb2
                WHERE tkb2.MaHP = hp.MaHP
                FOR XML PATH(''), TYPE
            ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS LichHoc

        FROM HocPhan hp
        JOIN MonHoc mh ON hp.MaMH = mh.MaMH
        JOIN HocKy hk ON hp.MaHK = hk.MaHK
        JOIN Lop l ON hp.MaLop = l.MaLop
        JOIN Nganh n ON l.MaNganh = n.MaNganh
        JOIN Khoa k ON n.MaKhoa = k.MaKhoa
        LEFT JOIN DangKyHocPhan dk ON hp.MaHP = dk.MaHP

        WHERE (@MaHK = '' OR hp.MaHK = @MaHK)

          AND (
                @TuKhoa = ''
                OR hp.MaHP LIKE @TuKhoaLike
                OR mh.MaMH LIKE @TuKhoaLike
                OR mh.TenMH LIKE @TuKhoaLike
                OR l.MaLop LIKE @TuKhoaLike
                OR l.TenLop LIKE @TuKhoaLike
              )

          AND (
                (
                    @LoaiLoc = N'Theo lớp sinh viên'
                    AND hp.MaLop = (
                        SELECT MaLop
                        FROM SinhVien
                        WHERE MaSV = @MaSV
                    )
                )

                OR (
                    @LoaiLoc = N'Theo lớp'
                    AND hp.MaLop = @GiaTriLoc
                )

                OR (
                    @LoaiLoc = N'Theo ngành'
                    AND n.MaNganh = @GiaTriLoc
                )

                OR (
                    @LoaiLoc = N'Theo khoa'
                    AND k.MaKhoa = @GiaTriLoc
                )

                OR (
                    @LoaiLoc = N'Môn đã rớt'
                    AND mh.MaMH IN (
                        SELECT DISTINCT MaMH
                        FROM vw_BangDiem_ChiTiet
                        WHERE MaSV = @MaSV
                          AND KetQua = N'Không đạt'
                    )
                )
              )

        GROUP BY 
            hp.MaHP,
            mh.MaMH,
            mh.TenMH,
            mh.SoTinChi,

            hk.MaHK,
            hk.TenHocKy,
            hk.NamHoc,

            l.MaLop,

            n.MaNganh,
            n.TenNganh,

            k.MaKhoa,
            k.TenKhoa,

            hp.SiSoToiDa

        ORDER BY mh.TenMH";

            SqlDataAdapter da = new SqlDataAdapter(sql, _conn);

            da.SelectCommand.Parameters.AddWithValue("@MaSV", maSV ?? "");
            da.SelectCommand.Parameters.AddWithValue("@MaHK", maHK ?? "");
            da.SelectCommand.Parameters.AddWithValue("@LoaiLoc", loaiLoc ?? "Theo lớp sinh viên");
            da.SelectCommand.Parameters.AddWithValue("@GiaTriLoc", giaTriLoc ?? "");
            da.SelectCommand.Parameters.AddWithValue("@TuKhoa", tuKhoa ?? "");
            da.SelectCommand.Parameters.AddWithValue("@TuKhoaLike", "%" + (tuKhoa ?? "") + "%");

            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
        public DataTable GetDaDangKyCuaSinhVien(string maSV, string maHK)
        {
            string sql = @"
        SELECT
            MaDK,
            MaSV,
            MaHP,
            MaMH,
            TenMH,
            MaLop,
            SoTinChi,
            NgayDangKy,
            LichHoc,
            TenGV
        FROM vw_DangKyHocPhan_ChiTiet
        WHERE MaSV = @MaSV
            AND (@MaHK = '' OR MaHK = @MaHK)
            AND TrangThai = N'Đã đăng ký'
        ORDER BY NgayDangKy DESC";

            SqlDataAdapter da = new SqlDataAdapter(sql, _conn);
            da.SelectCommand.Parameters.AddWithValue("@MaSV", maSV ?? "");
            da.SelectCommand.Parameters.AddWithValue("@MaHK", maHK ?? "");

            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public bool DangKy(string maSV, string maHP)
        {
            try
            {
                if (_conn.State == ConnectionState.Closed)
                    _conn.Open();

                string sql = @"
                    INSERT INTO DangKyHocPhan
                    (
                        MaSV,
                        MaHP,
                        NgayDangKy,
                        TrangThai
                    )
                    VALUES
                    (
                        @MaSV,
                        @MaHP,
                        SYSDATETIME(),
                        N'Đã đăng ký'
                    )";

                SqlCommand cmd = new SqlCommand(sql, _conn);
                cmd.Parameters.AddWithValue("@MaSV", maSV);
                cmd.Parameters.AddWithValue("@MaHP", maHP);

                return cmd.ExecuteNonQuery() > 0;
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }
        }

        public int DemScalar(string sql, params SqlParameter[] parameters)
        {
            try
            {
                if (_conn.State == ConnectionState.Closed)
                    _conn.Open();

                SqlCommand cmd = new SqlCommand(sql, _conn);

                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                object kq = cmd.ExecuteScalar();

                if (kq == null || kq == DBNull.Value)
                    return 0;

                return Convert.ToInt32(kq);
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }
        }

        public decimal LayDecimalScalar(string sql, params SqlParameter[] parameters)
        {
            try
            {
                if (_conn.State == ConnectionState.Closed)
                    _conn.Open();

                SqlCommand cmd = new SqlCommand(sql, _conn);

                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                object kq = cmd.ExecuteScalar();

                if (kq == null || kq == DBNull.Value)
                    return 0;

                return Convert.ToDecimal(kq);
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }
        }
    }
}