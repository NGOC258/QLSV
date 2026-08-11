using DTO_QLSV;
using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL_QLSV
{
    public class DAL_Nganh : DBConnect
    {
        public DataTable GetAll()
        {
            string sql = @"
                SELECT n.MaNganh, n.TenNganh, n.MaKhoa, k.TenKhoa
                FROM Nganh n
                JOIN Khoa k ON n.MaKhoa = k.MaKhoa
                ORDER BY n.MaNganh";

            SqlDataAdapter da = new SqlDataAdapter(sql, _conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable TimKiem(string tuKhoa)
        {
            string sql = @"
                SELECT n.MaNganh, n.TenNganh, n.MaKhoa, k.TenKhoa
                FROM Nganh n
                JOIN Khoa k ON n.MaKhoa = k.MaKhoa
                WHERE n.MaNganh LIKE @kw 
                   OR n.TenNganh LIKE @kw
                   OR k.TenKhoa LIKE @kw
                ORDER BY n.MaNganh";

            SqlDataAdapter da = new SqlDataAdapter(sql, _conn);
            da.SelectCommand.Parameters.AddWithValue("@kw", "%" + tuKhoa + "%");

            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public bool KiemTraTrungMa(string maNganh)
        {
            try
            {
                if (_conn.State == ConnectionState.Closed)
                    _conn.Open();

                string sql = "SELECT COUNT(*) FROM Nganh WHERE MaNganh = @MaNganh";
                SqlCommand cmd = new SqlCommand(sql, _conn);
                cmd.Parameters.AddWithValue("@MaNganh", maNganh);

                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }
        }

        public bool KiemTraDaCoLop(string maNganh)
        {
            try
            {
                if (_conn.State == ConnectionState.Closed)
                    _conn.Open();

                string sql = "SELECT COUNT(*) FROM Lop WHERE MaNganh = @MaNganh";
                SqlCommand cmd = new SqlCommand(sql, _conn);
                cmd.Parameters.AddWithValue("@MaNganh", maNganh);

                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }
        }

        public bool Them(DTO_Nganh nganh)
        {
            try
            {
                if (_conn.State == ConnectionState.Closed)
                    _conn.Open();

                string sql = @"
                    INSERT INTO Nganh(MaNganh, TenNganh, MaKhoa)
                    VALUES(@MaNganh, @TenNganh, @MaKhoa)";

                SqlCommand cmd = new SqlCommand(sql, _conn);
                cmd.Parameters.AddWithValue("@MaNganh", nganh.MaNganh);
                cmd.Parameters.AddWithValue("@TenNganh", nganh.TenNganh);
                cmd.Parameters.AddWithValue("@MaKhoa", nganh.MaKhoa);

                return cmd.ExecuteNonQuery() > 0;
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }
        }

        public bool Sua(DTO_Nganh nganh)
        {
            try
            {
                if (_conn.State == ConnectionState.Closed)
                    _conn.Open();

                string sql = @"
                    UPDATE Nganh
                    SET TenNganh = @TenNganh,
                        MaKhoa = @MaKhoa
                    WHERE MaNganh = @MaNganh";

                SqlCommand cmd = new SqlCommand(sql, _conn);
                cmd.Parameters.AddWithValue("@MaNganh", nganh.MaNganh);
                cmd.Parameters.AddWithValue("@TenNganh", nganh.TenNganh);
                cmd.Parameters.AddWithValue("@MaKhoa", nganh.MaKhoa);

                return cmd.ExecuteNonQuery() > 0;
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }
        }

        public bool Xoa(string maNganh)
        {
            try
            {
                if (_conn.State == ConnectionState.Closed)
                    _conn.Open();

                string sql = "DELETE FROM Nganh WHERE MaNganh = @MaNganh";
                SqlCommand cmd = new SqlCommand(sql, _conn);
                cmd.Parameters.AddWithValue("@MaNganh", maNganh);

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