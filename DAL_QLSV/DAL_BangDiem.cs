using System;
using System.Data;
using System.Data.SqlClient;
using DTO_QLSV;

namespace DAL_QLSV
{
    public class DAL_BangDiem : DBConnect
    {
        public DataTable GetAll()
        {
            string sql = @"
                SELECT *
                FROM vw_BangDiem_ChiTiet
                ORDER BY MaHK, MaHP, MaSV";

            SqlDataAdapter da = new SqlDataAdapter(sql, _conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable TimKiem(string loaiLoc, string tuKhoa)
        {
            string sql = @"
                SELECT *
                FROM vw_BangDiem_ChiTiet
                WHERE 1 = 1";

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                if (loaiLoc == "Học phần")
                {
                    sql += " AND MaHP LIKE @TuKhoa";
                }
                else if (loaiLoc == "Môn học")
                {
                    sql += " AND (MaMH LIKE @TuKhoa OR TenMH LIKE @TuKhoa)";
                }
                else if (loaiLoc == "Sinh viên")
                {
                    sql += " AND (MaSV LIKE @TuKhoa OR TenSV LIKE @TuKhoa)";
                }
                else
                {
                    sql += @" AND (
                        MaSV LIKE @TuKhoa 
                        OR TenSV LIKE @TuKhoa 
                        OR MaHP LIKE @TuKhoa 
                        OR MaMH LIKE @TuKhoa 
                        OR TenMH LIKE @TuKhoa
                    )";
                }
            }

            sql += " ORDER BY MaHK, MaHP, MaSV";

            SqlDataAdapter da = new SqlDataAdapter(sql, _conn);
            da.SelectCommand.Parameters.AddWithValue("@TuKhoa", "%" + tuKhoa + "%");

            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public bool Them(DTO_BangDiem bd)
        {
            try
            {
                if (_conn.State == ConnectionState.Closed)
                    _conn.Open();

                string sql = @"
                    INSERT INTO BangDiem(MaSV, MaHP, DiemGK, DiemCK)
                    VALUES(@MaSV, @MaHP, @DiemGK, @DiemCK)";

                SqlCommand cmd = new SqlCommand(sql, _conn);
                cmd.Parameters.AddWithValue("@MaSV", bd.MaSV);
                cmd.Parameters.AddWithValue("@MaHP", bd.MaHP);
                cmd.Parameters.AddWithValue("@DiemGK", (object)bd.DiemGK ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DiemCK", (object)bd.DiemCK ?? DBNull.Value);

                return cmd.ExecuteNonQuery() > 0;
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }
        }

        public bool Sua(DTO_BangDiem bd)
        {
            try
            {
                if (_conn.State == ConnectionState.Closed)
                    _conn.Open();

                string sql = @"
                    UPDATE BangDiem
                    SET DiemGK = @DiemGK,
                        DiemCK = @DiemCK
                    WHERE MaSV = @MaSV AND MaHP = @MaHP";

                SqlCommand cmd = new SqlCommand(sql, _conn);
                cmd.Parameters.AddWithValue("@MaSV", bd.MaSV);
                cmd.Parameters.AddWithValue("@MaHP", bd.MaHP);
                cmd.Parameters.AddWithValue("@DiemGK", (object)bd.DiemGK ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DiemCK", (object)bd.DiemCK ?? DBNull.Value);

                return cmd.ExecuteNonQuery() > 0;
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }
        }

        public bool Xoa(string maSV, string maHP)
        {
            try
            {
                if (_conn.State == ConnectionState.Closed)
                    _conn.Open();

                string sql = @"
                    DELETE FROM BangDiem
                    WHERE MaSV = @MaSV AND MaHP = @MaHP";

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

        public bool KiemTraTonTai(string maSV, string maHP)
        {
            try
            {
                if (_conn.State == ConnectionState.Closed)
                    _conn.Open();

                string sql = @"
                    SELECT COUNT(*)
                    FROM BangDiem
                    WHERE MaSV = @MaSV AND MaHP = @MaHP";

                SqlCommand cmd = new SqlCommand(sql, _conn);
                cmd.Parameters.AddWithValue("@MaSV", maSV);
                cmd.Parameters.AddWithValue("@MaHP", maHP);

                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }
        }
        public bool SuaDiemTheoSVHP(string maSV, string maHP, decimal diemGK, decimal diemCK)
        {
            try
            {
                if (_conn.State == ConnectionState.Closed)
                    _conn.Open();

                string sql = @"
            UPDATE BangDiem
            SET DiemGK = @DiemGK,
                DiemCK = @DiemCK
            WHERE MaSV = @MaSV
              AND MaHP = @MaHP";

                SqlCommand cmd = new SqlCommand(sql, _conn);
                cmd.Parameters.AddWithValue("@MaSV", maSV);
                cmd.Parameters.AddWithValue("@MaHP", maHP);
                cmd.Parameters.AddWithValue("@DiemGK", diemGK);
                cmd.Parameters.AddWithValue("@DiemCK", diemCK);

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
            TenHocKy + N' - ' + CONVERT(NVARCHAR(20), NamHoc) AS TenHK
        FROM HocKy
        ORDER BY MaHK";

            SqlDataAdapter da = new SqlDataAdapter(sql, _conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        

        public DataTable GetBangDiemTheoHocPhanGV(string maHP, string tuKhoa)
        {
            string sql = @"
        SELECT
            dk.MaSV,
            sv.HoTen AS TenSV,
            l.TenLop,
            dk.MaHP,

            bd.DiemGK,
            bd.DiemCK,

            CAST(
                CASE 
                    WHEN bd.DiemGK IS NULL OR bd.DiemCK IS NULL THEN NULL
                    ELSE ROUND(bd.DiemGK * 0.4 + bd.DiemCK * 0.6, 2)
                END AS DECIMAL(4,2)
            ) AS DiemTK,

            CASE 
                WHEN bd.MaSV IS NULL THEN N'Chưa nhập'
                WHEN bd.DiemGK IS NULL THEN N'F'
                WHEN bd.DiemCK IS NULL THEN NULL
                WHEN bd.DiemGK < 2 OR bd.DiemCK < 2 THEN N'F'
                WHEN ROUND(bd.DiemGK * 0.4 + bd.DiemCK * 0.6, 2) >= 8.5 THEN N'A'
                WHEN ROUND(bd.DiemGK * 0.4 + bd.DiemCK * 0.6, 2) >= 7.0 THEN N'B'
                WHEN ROUND(bd.DiemGK * 0.4 + bd.DiemCK * 0.6, 2) >= 5.5 THEN N'C'
                WHEN ROUND(bd.DiemGK * 0.4 + bd.DiemCK * 0.6, 2) >= 4.0 THEN N'D'
                ELSE N'F'
            END AS DiemChu,

            CASE 
                WHEN bd.MaSV IS NULL THEN N'Chưa nhập'
                WHEN bd.DiemGK IS NULL THEN N'Cấm thi'
                WHEN bd.DiemCK IS NULL THEN N'Chưa nhập đủ điểm'
                WHEN bd.DiemGK < 2 OR bd.DiemCK < 2 THEN N'Không đạt'
                WHEN ROUND(bd.DiemGK * 0.4 + bd.DiemCK * 0.6, 2) >= 4 THEN N'Đạt'
                ELSE N'Không đạt'
            END AS KetQua

        FROM DangKyHocPhan dk
        JOIN SinhVien sv ON dk.MaSV = sv.MaSV
        JOIN Lop l ON sv.MaLop = l.MaLop
        LEFT JOIN BangDiem bd ON dk.MaSV = bd.MaSV AND dk.MaHP = bd.MaHP
        WHERE dk.MaHP = @MaHP
          AND dk.TrangThai = N'Đã đăng ký'
          AND (
                @TuKhoa = ''
                OR dk.MaSV LIKE @TuKhoaLike
                OR sv.HoTen LIKE @TuKhoaLike
                OR l.TenLop LIKE @TuKhoaLike
              )
        ORDER BY dk.MaSV";

            SqlDataAdapter da = new SqlDataAdapter(sql, _conn);
            da.SelectCommand.Parameters.AddWithValue("@MaHP", maHP);
            da.SelectCommand.Parameters.AddWithValue("@TuKhoa", tuKhoa ?? "");
            da.SelectCommand.Parameters.AddWithValue("@TuKhoaLike", "%" + (tuKhoa ?? "") + "%");

            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public bool LuuDiemGV(string maSV, string maHP, decimal? diemGK, decimal? diemCK)
        {
            try
            {
                if (_conn.State == ConnectionState.Closed)
                    _conn.Open();

                string sql = @"
            IF EXISTS (
                SELECT 1 
                FROM BangDiem 
                WHERE MaSV = @MaSV AND MaHP = @MaHP
            )
            BEGIN
                UPDATE BangDiem
                SET DiemGK = @DiemGK,
                    DiemCK = @DiemCK
                WHERE MaSV = @MaSV AND MaHP = @MaHP
            END
            ELSE
            BEGIN
                INSERT INTO BangDiem(MaSV, MaHP, DiemGK, DiemCK)
                VALUES(@MaSV, @MaHP, @DiemGK, @DiemCK)
            END";

                SqlCommand cmd = new SqlCommand(sql, _conn);
                cmd.Parameters.AddWithValue("@MaSV", maSV);
                cmd.Parameters.AddWithValue("@MaHP", maHP);
                cmd.Parameters.AddWithValue("@DiemGK", diemGK.HasValue ? (object)diemGK.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@DiemCK", diemCK.HasValue ? (object)diemCK.Value : DBNull.Value);

                return cmd.ExecuteNonQuery() > 0;
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }
        }
        public DataTable GetHocPhanNhapDiemGV(string maGV, string maHK)
        {
            string sql = @"
        SELECT DISTINCT
            MaHP,
            MaHP + N' - ' + TenMH + N' - ' + TenLop AS TenHP
        FROM vw_TKB_GiangVien
        WHERE MaGV = @MaGV
          AND MaHK = @MaHK
        ORDER BY TenHP";

            SqlDataAdapter da = new SqlDataAdapter(sql, _conn);
            da.SelectCommand.Parameters.AddWithValue("@MaGV", maGV);
            da.SelectCommand.Parameters.AddWithValue("@MaHK", maHK);

            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
        public DataTable GetHocPhanNhapDiemGV(string maGV)
        {
            string sql = @"
        SELECT DISTINCT
            MaHP,
            MaHP + N' - ' + TenHocKy + N' - ' + TenMH + N' - ' + TenLop AS TenHP
        FROM vw_TKB_GiangVien
        WHERE MaGV = @MaGV
        ORDER BY TenHP";

            SqlDataAdapter da = new SqlDataAdapter(sql, _conn);
            da.SelectCommand.Parameters.AddWithValue("@MaGV", maGV);

            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
        public DataTable GetDiemTheoSinhVien(string maSV, string hocKy)
        {
            string sql;

            if (hocKy == "Tất cả")
            {
                sql = @"
            SELECT
                TenMH AS [Môn học],
                SoTinChi AS [Số tín chỉ],
                TenHocKy AS [Học kỳ],
                NamHoc AS [Năm học],
                DiemGK AS [Điểm GK],
                DiemCK AS [Điểm CK],
                DiemTK AS [Điểm TK],
                DiemChu AS [Điểm chữ],
                DiemHe4 AS [Điểm hệ 4],
                KetQua AS [Kết quả]
            FROM vw_BangDiem_ChiTiet
            WHERE MaSV = @MaSV
            ORDER BY NamHoc, TenHocKy, TenMH";
            }
            else
            {
                sql = @"
            SELECT
                TenMH AS [Môn học],
                SoTinChi AS [Số tín chỉ],
                TenHocKy AS [Học kỳ],
                DiemGK AS [Điểm GK],
                DiemCK AS [Điểm CK],
                DiemTK AS [Điểm TK],
                DiemChu AS [Điểm chữ],
                DiemHe4 AS [Điểm hệ 4],
                KetQua AS [Kết quả]
            FROM vw_BangDiem_ChiTiet
            WHERE MaSV = @MaSV
              AND TenHocKy + ' - ' + NamHoc = @HocKy
            ORDER BY TenMH";
            }

            SqlDataAdapter da = new SqlDataAdapter(sql, _conn);
            da.SelectCommand.Parameters.AddWithValue("@MaSV", maSV);

            if (hocKy != "Tất cả")
                da.SelectCommand.Parameters.AddWithValue("@HocKy", hocKy);

            DataTable dt = new DataTable();
            da.Fill(dt);

            return dt;
        }
        public DataTable GetHocKyTheoSinhVien(string maSV)
        {
            string sql = @"
        SELECT DISTINCT 
            hk.TenHocKy + ' - ' + hk.NamHoc AS HocKy
        FROM BangDiem bd
        JOIN HocPhan hp ON bd.MaHP = hp.MaHP
        JOIN HocKy hk ON hp.MaHK = hk.MaHK
        WHERE bd.MaSV = @MaSV
        ORDER BY HocKy";

            SqlDataAdapter da = new SqlDataAdapter(sql, _conn);
            da.SelectCommand.Parameters.AddWithValue("@MaSV", maSV);

            DataTable dt = new DataTable();
            da.Fill(dt);

            return dt;
        }
        public bool LuuDiemTheoSVHP(string maSV, string maHP, decimal diemGK, decimal diemCK)
        {
            try
            {
                if (_conn.State == ConnectionState.Closed)
                    _conn.Open();

                string sql = @"
            IF EXISTS (
                SELECT 1
                FROM BangDiem
                WHERE MaSV = @MaSV
                  AND MaHP = @MaHP
            )
            BEGIN
                UPDATE BangDiem
                SET DiemGK = @DiemGK,
                    DiemCK = @DiemCK
                WHERE MaSV = @MaSV
                  AND MaHP = @MaHP
            END
            ELSE
            BEGIN
                INSERT INTO BangDiem
                (
                    MaSV,
                    MaHP,
                    DiemGK,
                    DiemCK
                )
                VALUES
                (
                    @MaSV,
                    @MaHP,
                    @DiemGK,
                    @DiemCK
                )
            END";

                SqlCommand cmd = new SqlCommand(sql, _conn);
                cmd.Parameters.AddWithValue("@MaSV", maSV);
                cmd.Parameters.AddWithValue("@MaHP", maHP);
                cmd.Parameters.AddWithValue("@DiemGK", diemGK);
                cmd.Parameters.AddWithValue("@DiemCK", diemCK);

                return cmd.ExecuteNonQuery() > 0;
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }
        }

        public bool XoaDiemTheoSVHP(string maSV, string maHP)
        {
            try
            {
                if (_conn.State == ConnectionState.Closed)
                    _conn.Open();

                string sql = @"
            DELETE FROM BangDiem
            WHERE MaSV = @MaSV
              AND MaHP = @MaHP";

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

    }
}