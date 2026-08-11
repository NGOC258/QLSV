using DAL_QLSV;
using DTO_QLSV;
using System;
using System.Data;

namespace BUS_QLSV
{
    public class BUS_BangDiem
    {
        private DAL_BangDiem dal = new DAL_BangDiem();

        public DataTable GetAll()
        {
            return dal.GetAll();
        }

        public DataTable TimKiem(string loaiLoc, string tuKhoa)
        {
            return dal.TimKiem(loaiLoc, tuKhoa);
        }

        public string Them(DTO_BangDiem bd)
        {
            string loi = KiemTraDuLieu(bd);
            if (loi != "")
                return loi;

            if (dal.KiemTraTonTai(bd.MaSV, bd.MaHP))
                return "Sinh viên này đã có điểm cho học phần này.";

            return dal.Them(bd) ? "Thêm điểm thành công." : "Thêm điểm thất bại.";
        }

        public string Sua(DTO_BangDiem bd)
        {
            string loi = KiemTraDuLieu(bd);
            if (loi != "")
                return loi;

            return dal.Sua(bd) ? "Sửa điểm thành công." : "Sửa điểm thất bại.";
        }

        public string Xoa(string maSV, string maHP)
        {
            if (string.IsNullOrWhiteSpace(maSV) || string.IsNullOrWhiteSpace(maHP))
                return "Vui lòng chọn dòng điểm cần xóa.";

            return dal.Xoa(maSV, maHP) ? "Xóa điểm thành công." : "Xóa điểm thất bại.";
        }

        private string KiemTraDuLieu(DTO_BangDiem bd)
        {
            if (string.IsNullOrWhiteSpace(bd.MaSV))
                return "Mã sinh viên không được để trống.";

            if (string.IsNullOrWhiteSpace(bd.MaHP))
                return "Mã học phần không được để trống.";

            if (bd.DiemGK.HasValue && (bd.DiemGK.Value < 0 || bd.DiemGK.Value > 10))
                return "Điểm GK phải từ 0 đến 10.";

            if (bd.DiemCK.HasValue && (bd.DiemCK.Value < 0 || bd.DiemCK.Value > 10))
                return "Điểm CK phải từ 0 đến 10.";

            if (!bd.DiemGK.HasValue && bd.DiemCK.HasValue)
                return "Sinh viên không có điểm GK thì bị cấm thi, không được nhập điểm CK.";

            return "";
        }

        // ===============================
        // PHẦN GIẢNG VIÊN NHẬP ĐIỂM
        // ===============================

        public DataTable GetHocKy()
        {
            return dal.GetHocKy();
        }


        public DataTable GetHocPhanNhapDiemGV(string maGV, string maHK)
        {
            if (string.IsNullOrWhiteSpace(maGV))
                return new DataTable();

            if (string.IsNullOrWhiteSpace(maHK))
                return new DataTable();

            return dal.GetHocPhanNhapDiemGV(maGV.Trim(), maHK.Trim());
        }
        public DataTable GetBangDiemTheoHocPhanGV(string maHP, string tuKhoa)
        {
            if (string.IsNullOrWhiteSpace(maHP))
                return new DataTable();

            if (string.IsNullOrWhiteSpace(tuKhoa))
                tuKhoa = "";

            return dal.GetBangDiemTheoHocPhanGV(maHP.Trim(), tuKhoa.Trim());
        }

        public string LuuDiemGV(string maSV, string maHP, decimal? diemGK, decimal? diemCK)
        {
            if (string.IsNullOrWhiteSpace(maSV))
                return "Thiếu mã sinh viên.";

            if (string.IsNullOrWhiteSpace(maHP))
                return "Thiếu mã học phần.";

            if (diemGK.HasValue && (diemGK.Value < 0 || diemGK.Value > 10))
                return "Điểm GK không hợp lệ.";

            if (diemCK.HasValue && (diemCK.Value < 0 || diemCK.Value > 10))
                return "Điểm CK không hợp lệ.";

            if (!diemGK.HasValue && diemCK.HasValue)
                return "Sinh viên không có điểm GK thì bị cấm thi, không được nhập điểm CK.";

            try
            {
                return dal.LuuDiemGV(maSV, maHP, diemGK, diemCK) ? "" : "Lưu điểm thất bại.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        public string SuaDiemTheoSVHP(string maSV, string maHP, decimal diemGK, decimal diemCK)
        {
            if (string.IsNullOrWhiteSpace(maSV))
                return "Vui lòng chọn sinh viên.";

            if (string.IsNullOrWhiteSpace(maHP))
                return "Vui lòng chọn học phần.";

            if (diemGK < 0 || diemGK > 10)
                return "Điểm GK phải từ 0 đến 10.";

            if (diemCK < 0 || diemCK > 10)
                return "Điểm CK phải từ 0 đến 10.";

            bool kq = dal.SuaDiemTheoSVHP(maSV.Trim(), maHP.Trim(), diemGK, diemCK);

            if (kq)
                return "";

            return "Sửa điểm thất bại.";
        }
        public DataTable GetHocPhanNhapDiemGV(string maGV)
        {
            if (string.IsNullOrWhiteSpace(maGV))
                return new DataTable();

            return dal.GetHocPhanNhapDiemGV(maGV.Trim().ToUpper());
        }
        public DataTable GetDiemTheoSinhVien(string maSV, string hocKy)
        {
            return dal.GetDiemTheoSinhVien(maSV, hocKy);
        }

        public DataTable GetHocKyTheoSinhVien(string maSV)
        {
            return dal.GetHocKyTheoSinhVien(maSV);
        }
        public string LuuDiemTheoSVHP(string maSV, string maHP, decimal diemGK, decimal diemCK)
        {
            if (string.IsNullOrWhiteSpace(maSV))
                return "Vui lòng chọn sinh viên.";

            if (string.IsNullOrWhiteSpace(maHP))
                return "Vui lòng chọn học phần.";

            if (diemGK < 0 || diemGK > 10)
                return "Điểm GK phải từ 0 đến 10.";

            if (diemCK < 0 || diemCK > 10)
                return "Điểm CK phải từ 0 đến 10.";

            bool kq = dal.LuuDiemTheoSVHP(maSV.Trim(), maHP.Trim(), diemGK, diemCK);

            if (kq)
                return "";

            return "Lưu điểm thất bại.";
        }

        public string XoaDiemTheoSVHP(string maSV, string maHP)
        {
            if (string.IsNullOrWhiteSpace(maSV))
                return "Vui lòng chọn sinh viên.";

            if (string.IsNullOrWhiteSpace(maHP))
                return "Vui lòng chọn học phần.";

            bool kq = dal.XoaDiemTheoSVHP(maSV.Trim(), maHP.Trim());

            if (kq)
                return "";

            return "Xóa điểm thất bại hoặc sinh viên chưa có điểm.";
        }

    }
}