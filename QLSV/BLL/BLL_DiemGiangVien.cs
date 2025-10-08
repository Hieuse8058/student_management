using System.Data;
using QLSV.DAL;

namespace QLSV.BLL
{
    public class BLL_DiemGiangVien
    {
        private DAL_DiemGiangVien dal;

        public BLL_DiemGiangVien()
        {
            dal = new DAL_DiemGiangVien();
        }

        public DataTable LayHocPhanTheoGiangVien(int maGiangVien, string tenHocKy, string tenNamHoc)
        {
            if (maGiangVien <= 0 || string.IsNullOrWhiteSpace(tenHocKy) || string.IsNullOrWhiteSpace(tenNamHoc))
                return new DataTable();

            return dal.LayHocPhanTheoGiangVien(maGiangVien, tenHocKy, tenNamHoc);
        }

        public DataTable LaySinhVienTheoHocPhan(int maHocPhan)
        {
            if (maHocPhan <= 0)
                return new DataTable();

            return dal.LaySinhVienTheoHocPhan(maHocPhan);
        }

        public bool CapNhatDiemSinhVien(int maDangKy, decimal? diemQT, decimal? diemThi)
        {
            if (maDangKy <= 0)
                return false;

            // Kiểm tra điểm hợp lệ
            if (diemQT.HasValue && (diemQT.Value < 0 || diemQT.Value > 10))
                return false;

            if (diemThi.HasValue && (diemThi.Value < 0 || diemThi.Value > 10))
                return false;

            return dal.CapNhatDiemSinhVien(maDangKy, diemQT, diemThi);
        }

        public DataTable LayThongTinGiangVien(int maNguoiDung)
        {
            if (maNguoiDung <= 0)
                return new DataTable();

            return dal.LayThongTinGiangVien(maNguoiDung);
        }
    }
}