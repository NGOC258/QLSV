using DAL_QLSV;
using DTO_QLSV;
using System.Data;

namespace BUS_QLSV
{
    public class BUS_Nganh
    {
        DAL_Nganh dal = new DAL_Nganh();

        public DataTable GetAll()
        {
            return dal.GetAll();
        }

        public DataTable TimKiem(string tuKhoa)
        {
            return dal.TimKiem(tuKhoa);
        }

        public string Them(DTO_Nganh nganh)
        {
            if (string.IsNullOrWhiteSpace(nganh.MaNganh))
                return "Vui lòng nhập mã ngành.";

            if (string.IsNullOrWhiteSpace(nganh.TenNganh))
                return "Vui lòng nhập tên ngành.";

            if (string.IsNullOrWhiteSpace(nganh.MaKhoa))
                return "Vui lòng chọn khoa.";

            if (dal.KiemTraTrungMa(nganh.MaNganh))
                return "Mã ngành đã tồn tại.";

            bool kq = dal.Them(nganh);
            return kq ? "Thêm ngành thành công." : "Thêm ngành thất bại.";
        }

        public string Sua(DTO_Nganh nganh)
        {
            if (string.IsNullOrWhiteSpace(nganh.MaNganh))
                return "Vui lòng chọn ngành cần sửa.";

            if (string.IsNullOrWhiteSpace(nganh.TenNganh))
                return "Vui lòng nhập tên ngành.";

            if (string.IsNullOrWhiteSpace(nganh.MaKhoa))
                return "Vui lòng chọn khoa.";

            bool kq = dal.Sua(nganh);
            return kq ? "Cập nhật ngành thành công." : "Cập nhật ngành thất bại.";
        }

        public string Xoa(string maNganh)
        {
            if (string.IsNullOrWhiteSpace(maNganh))
                return "Vui lòng chọn ngành cần xóa.";

            if (dal.KiemTraDaCoLop(maNganh))
                return "Không thể xóa vì ngành này đã có lớp.";

            bool kq = dal.Xoa(maNganh);
            return kq ? "Xóa ngành thành công." : "Xóa ngành thất bại.";
        }
    }
}