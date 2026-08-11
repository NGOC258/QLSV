using System.Data;
using System.Data.SqlClient;
namespace DAL_QLSV
{
    public class DAL_BaoCaoThongKe : DBConnect
    {
        public DataTable GetSinhVienCamThi()
        {
            string sql = @"
                SELECT ROW_NUMBER() OVER (ORDER BY MaSV) AS STT,
                       MaSV AS [Mã SV], TenSV AS [Họ tên], TenLop AS [Lớp],
                       TenMH AS [Môn học], DiemGK AS [Điểm GK],
                       N'Cấm thi' AS [Trạng thái]
                FROM vw_BangDiem_ChiTiet
                WHERE DiemGK IS NULL OR DiemGK < 2";

            return GetData(sql);
        }

        public DataTable GetSinhVienRotMon()
        {
            string sql = @"
                SELECT ROW_NUMBER() OVER (ORDER BY MaSV) AS STT,
                       MaSV AS [Mã SV], TenSV AS [Họ tên], TenLop AS [Lớp],
                       TenMH AS [Môn học], DiemTK AS [Điểm TK],
                       DiemChu AS [Điểm chữ], KetQua AS [Kết quả]
                FROM vw_BangDiem_ChiTiet
                WHERE KetQua = N'Không đạt'";

            return GetData(sql);
        }

        public DataTable GetCanhBaoHocVu()
        {
            string sql = @"
                SELECT ROW_NUMBER() OVER (ORDER BY MaSV) AS STT,
                       MaSV AS [Mã SV], TenSV AS [Họ tên], TenLop AS [Lớp],
                       TenHocKy AS [Học kỳ], NamHoc AS [Năm học],
                       CAST(AVG(DiemHe4) AS DECIMAL(4,2)) AS [Điểm TB hệ 4],
                       N'Cảnh báo học vụ' AS [Trạng thái]
                FROM vw_BangDiem_ChiTiet
                WHERE DiemHe4 IS NOT NULL
                GROUP BY MaSV, TenSV, TenLop, TenHocKy, NamHoc
                HAVING AVG(DiemHe4) < 2.0";

            return GetData(sql);
        }

        private DataTable GetData(string sql)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = _conn)
            {
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.Fill(dt);
            }

            return dt;
        }
    }
}