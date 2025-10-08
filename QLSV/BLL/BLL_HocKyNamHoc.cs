using System.Data;
using QLSV.DAL;

namespace QLSV.BLL
{
    public class BLL_HocKyNamHoc
    {
        private DAL_HocKyNamHoc dal;

        public BLL_HocKyNamHoc()
        {
            dal = new DAL_HocKyNamHoc();
        }

        public DataTable LayDanhSachHocKy()
        {
            return dal.LayDanhSachHocKy();
        }

        public DataTable LayDanhSachNamHoc()
        {
            return dal.LayDanhSachNamHoc();
        }

        public int LayMaHocKy(string tenHocKy, string tenNamHoc)
        {
            if (string.IsNullOrWhiteSpace(tenHocKy) || string.IsNullOrWhiteSpace(tenNamHoc))
                return 0;

            return dal.LayMaHocKy(tenHocKy, tenNamHoc);
        }
    }
}