using DAL_QLSV;
using DTO_QLSV;
using System.Data;

namespace BUS_QLSV
{
    public class BUS_Khoa
    {
        DAL_Khoa dal = new DAL_Khoa();

        public DataTable GetAll()
        {
            return dal.GetAll();
        }

        public DataTable TimKiem(string tuKhoa)
        {
            return dal.TimKiem(tuKhoa);
        }

        public string Them(DTO_Khoa khoa)
        {
            if (string.IsNullOrWhiteSpace(khoa.MaKhoa))
                return "Vui lòng nhập mã khoa.";

            if (string.IsNullOrWhiteSpace(khoa.TenKhoa))
                return "Vui lòng nhập tên khoa.";

            if (dal.KiemTraTrungMa(khoa.MaKhoa))
                return "Mã khoa đã tồn tại.";

            bool kq = dal.Them(khoa);
            return kq ? "Thêm khoa thành công." : "Thêm khoa thất bại.";
        }

        public string Sua(DTO_Khoa khoa)
        {
            if (string.IsNullOrWhiteSpace(khoa.MaKhoa))
                return "Vui lòng chọn khoa cần sửa.";

            if (string.IsNullOrWhiteSpace(khoa.TenKhoa))
                return "Vui lòng nhập tên khoa.";

            bool kq = dal.Sua(khoa);
            return kq ? "Cập nhật khoa thành công." : "Cập nhật khoa thất bại.";
        }

        public string Xoa(string maKhoa)
        {
            if (string.IsNullOrWhiteSpace(maKhoa))
                return "Vui lòng chọn khoa cần xóa.";

            if (dal.KiemTraDaCoNganh(maKhoa))
                return "Không thể xóa vì khoa này đã có ngành.";

            bool kq = dal.Xoa(maKhoa);
            return kq ? "Xóa khoa thành công." : "Xóa khoa thất bại.";
        }
    }
}