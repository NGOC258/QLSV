namespace DTO_QLSV
{
    public class DTO_Nganh
    {
        public string MaNganh { get; set; }
        public string TenNganh { get; set; }
        public string MaKhoa { get; set; }

        public DTO_Nganh() { }

        public DTO_Nganh(string maNganh, string tenNganh, string maKhoa)
        {
            MaNganh = maNganh;
            TenNganh = tenNganh;
            MaKhoa = maKhoa;
        }
    }
}