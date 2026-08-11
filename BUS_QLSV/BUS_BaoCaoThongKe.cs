using System.Data;
using DAL_QLSV;

namespace BUS_QLSV
{
    public class BUS_BaoCaoThongKe
    {
        private DAL_BaoCaoThongKe dal = new DAL_BaoCaoThongKe();

        public DataTable GetSinhVienCamThi()
        {
            return dal.GetSinhVienCamThi();
        }

        public DataTable GetSinhVienRotMon()
        {
            return dal.GetSinhVienRotMon();
        }

        public DataTable GetCanhBaoHocVu()
        {
            return dal.GetCanhBaoHocVu();
        }
    }
}