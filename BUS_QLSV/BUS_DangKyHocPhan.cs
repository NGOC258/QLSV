using DAL_QLSV;
using System;
using System.Data;
using System.Data.SqlClient;

namespace BUS_QLSV
{
    public class BUS_DangKyHocPhan
    {
        private DAL_DangKyHocPhan dal = new DAL_DangKyHocPhan();

        public DataTable GetAllAdmin()
        {
            return dal.GetAllAdmin();
        }

        public DataTable TimKiemAdmin(string tuKhoa)
        {
            if (string.IsNullOrWhiteSpace(tuKhoa))
                return dal.GetAllAdmin();

            return dal.TimKiemAdmin(tuKhoa.Trim());
        }

        public DataTable LocTrangThaiAdmin(string trangThai)
        {
            if (trangThai == null)
                trangThai = "";

            return dal.LocTrangThaiAdmin(trangThai);
        }

        public string HuyDangKy(int maDK)
        {
            bool kq = dal.HuyDangKy(maDK);

            if (kq)
                return "";

            return "Không thể hủy đăng ký học phần này.";
        }
        private const decimal TIN_CHI_TOI_THIEU = 5;
        private const decimal TIN_CHI_TOI_DA = 24;

        public DataTable GetHocKy()
        {
            return dal.GetHocKy();
        }

        public DataTable GetLop()
        {
            return dal.GetLop();
        }

        public DataTable GetNganh()
        {
            return dal.GetNganh();
        }

        public DataTable GetKhoa()
        {
            return dal.GetKhoa();
        }

        public DataTable GetThongTinSinhVien(string maSV)
        {
            return dal.GetThongTinSinhVien(maSV);
        }

        public DataTable GetHocPhanMo(string maSV, string maHK, string loaiLoc, string giaTriLoc, string tuKhoa)
        {
            if (string.IsNullOrWhiteSpace(maSV)) maSV = "";
            if (string.IsNullOrWhiteSpace(maHK)) maHK = "";
            if (string.IsNullOrWhiteSpace(loaiLoc)) loaiLoc = "Theo lớp sinh viên";
            if (string.IsNullOrWhiteSpace(giaTriLoc)) giaTriLoc = "";
            if (string.IsNullOrWhiteSpace(tuKhoa)) tuKhoa = "";

            return dal.GetHocPhanMo(maSV.Trim(), maHK.Trim(), loaiLoc.Trim(), giaTriLoc.Trim(), tuKhoa.Trim());
        }

        public DataTable GetDaDangKyCuaSinhVien(string maSV, string maHK)
        {
            return dal.GetDaDangKyCuaSinhVien(maSV, maHK);
        }
        public string DangKySinhVien(string maSV, string maHP)
        {
            if (string.IsNullOrWhiteSpace(maHP))
                return "Vui lòng chọn học phần cần đăng ký.";

            maSV = maSV.Trim();
            maHP = maHP.Trim();

            string loi = KiemTraDieuKienDangKy(maSV, maHP);
            if (loi != "")
                return loi;

            try
            {
                bool kq = dal.DangKy(maSV, maHP);
                if (!kq) return "Đăng ký học phần thất bại.";

                string canhBao = KiemTraTinChiToiThieu(maSV, maHP);
                if (canhBao != "")
                    return "Đăng ký học phần thành công.\n" + canhBao;

                return "Đăng ký học phần thành công.";
            }
            catch (Exception ex)
            {
                return "Lỗi đăng ký học phần: " + ex.Message;
            }
        }
        private string KiemTraTinChiToiThieu(string maSV, string maHP)
        {
            decimal tongTinChi = dal.LayDecimalScalar(@"
        SELECT ISNULL(SUM(mh.SoTinChi), 0)
        FROM DangKyHocPhan dk
        JOIN HocPhan hp ON dk.MaHP = hp.MaHP
        JOIN MonHoc mh ON hp.MaMH = mh.MaMH
        WHERE dk.MaSV = @MaSV
          AND dk.TrangThai = N'Đã đăng ký'
          AND hp.MaHK = (SELECT MaHK FROM HocPhan WHERE MaHP = @MaHP)",
                new SqlParameter("@MaSV", maSV),
                new SqlParameter("@MaHP", maHP));

            if (tongTinChi < TIN_CHI_TOI_THIEU)
            {
                return "Cảnh báo: Bạn chưa đăng ký đủ số tín chỉ tối thiểu. Hiện tại: "
                       + tongTinChi + ", tối thiểu: " + TIN_CHI_TOI_THIEU + ".";
            }

            return "";
        }
        private string KiemTraDieuKienDangKy(string maSV, string maHP)
        {
            int conCho = dal.DemScalar(@"
        SELECT hp.SiSoToiDa - COUNT(CASE WHEN dk.TrangThai = N'Đã đăng ký' THEN dk.MaSV END)
        FROM HocPhan hp
        LEFT JOIN DangKyHocPhan dk ON hp.MaHP = dk.MaHP
        WHERE hp.MaHP = @MaHP
        GROUP BY hp.SiSoToiDa",
                new SqlParameter("@MaHP", maHP));

            if (conCho <= 0)
                return "Học phần đã hết chỗ.";

            int daDangKyHP = dal.DemScalar(@"
        SELECT COUNT(*)
        FROM DangKyHocPhan
        WHERE MaSV = @MaSV
          AND MaHP = @MaHP
          AND TrangThai = N'Đã đăng ký'",
                new SqlParameter("@MaSV", maSV),
                new SqlParameter("@MaHP", maHP));

            if (daDangKyHP > 0)
                return "Sinh viên đã đăng ký học phần này.";

            int trungMon = dal.DemScalar(@"
    SELECT COUNT(*)
    FROM DangKyHocPhan dk
    JOIN HocPhan hpDaDK ON dk.MaHP = hpDaDK.MaHP
    JOIN HocPhan hpMoi ON hpMoi.MaHP = @MaHP
    WHERE dk.MaSV = @MaSV
      AND dk.TrangThai = N'Đã đăng ký'
      AND hpDaDK.MaHK = hpMoi.MaHK
      AND hpDaDK.MaMH = hpMoi.MaMH",
    new SqlParameter("@MaSV", maSV),
    new SqlParameter("@MaHP", maHP));

            if (trungMon > 0)
                return "Sinh viên đã đăng ký môn này ở học phần khác.";

            int trungTKB = dal.DemScalar(@"
        SELECT COUNT(*)
        FROM DangKyHocPhan dk
        JOIN HocPhan hpDaDK ON dk.MaHP = hpDaDK.MaHP
        JOIN HocPhan hpMoi ON hpMoi.MaHP = @MaHP
        JOIN ThoiKhoaBieu tkbDaDK ON hpDaDK.MaHP = tkbDaDK.MaHP
        JOIN ThoiKhoaBieu tkbMoi ON hpMoi.MaHP = tkbMoi.MaHP
        WHERE dk.MaSV = @MaSV
          AND dk.TrangThai = N'Đã đăng ký'
          AND hpDaDK.MaHK = hpMoi.MaHK
          AND tkbDaDK.Thu = tkbMoi.Thu
          AND tkbDaDK.TietBatDau = tkbMoi.TietBatDau",
                new SqlParameter("@MaSV", maSV),
                new SqlParameter("@MaHP", maHP));

            if (trungTKB > 0)
                return "Bị trùng thời khóa biểu.";

            int chuaHocTienQuyet = dal.DemScalar(@"
    SELECT COUNT(*)
    FROM MonHocTienQuyet mtq
    JOIN HocPhan hpMoi ON mtq.MaMH = hpMoi.MaMH
    WHERE hpMoi.MaHP = @MaHP
      AND NOT EXISTS (
          SELECT 1
          FROM DangKyHocPhan dk
          JOIN HocPhan hpDaHoc ON dk.MaHP = hpDaHoc.MaHP
          WHERE dk.MaSV = @MaSV
            AND hpDaHoc.MaMH = mtq.MaMHTQ
      )",
     new SqlParameter("@MaSV", maSV),
     new SqlParameter("@MaHP", maHP));
            if (chuaHocTienQuyet > 0)
                return "Sinh viên chưa học môn tiên quyết.";

            decimal tongTinChiSauDK = dal.LayDecimalScalar(@"
        SELECT 
            ISNULL((
                SELECT SUM(mh.SoTinChi)
                FROM DangKyHocPhan dk
                JOIN HocPhan hp ON dk.MaHP = hp.MaHP
                JOIN MonHoc mh ON hp.MaMH = mh.MaMH
                WHERE dk.MaSV = @MaSV
                  AND dk.TrangThai = N'Đã đăng ký'
                  AND hp.MaHK = (SELECT MaHK FROM HocPhan WHERE MaHP = @MaHP)
            ), 0)
            +
            (SELECT mh.SoTinChi
             FROM HocPhan hp
             JOIN MonHoc mh ON hp.MaMH = mh.MaMH
             WHERE hp.MaHP = @MaHP)",
                new SqlParameter("@MaSV", maSV),
                new SqlParameter("@MaHP", maHP));

            if (tongTinChiSauDK > TIN_CHI_TOI_DA)
                return "Vượt số tín chỉ tối đa";

            return "";
        }

    }
}