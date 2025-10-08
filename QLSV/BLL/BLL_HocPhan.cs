using System;
using System.Data;
using QLSV.DAL;
using QLSV.DTO;

namespace QLSV.BLL
{
    public class BLL_HocPhan
    {
        private DAL_HocPhan dalHocPhan;

        public BLL_HocPhan()
        {
            dalHocPhan = new DAL_HocPhan();
        }

        // Quản lý Môn học
        public DataTable LayMonHoc()
        {
            return dalHocPhan.LayTatCaMonHoc();
        }

        public bool ThemMonHoc(DTO_MonHoc monHoc)
        {
            if (string.IsNullOrWhiteSpace(monHoc.MaMonHoc) || 
                string.IsNullOrWhiteSpace(monHoc.TenMonHoc) ||
                monHoc.SoTinChi <= 0)
                return false;

            return dalHocPhan.ThemMonHoc(monHoc);
        }

        public bool CapNhatMonHoc(DTO_MonHoc monHoc)
        {
            if (string.IsNullOrWhiteSpace(monHoc.MaMonHoc) || 
                string.IsNullOrWhiteSpace(monHoc.TenMonHoc) ||
                monHoc.SoTinChi <= 0)
                return false;

            return dalHocPhan.CapNhatMonHoc(monHoc);
        }

        public bool XoaMonHoc(string maMonHoc)
        {
            if (string.IsNullOrWhiteSpace(maMonHoc))
                return false;

            return dalHocPhan.XoaMonHoc(maMonHoc);
        }

        
        // Lấy TẤT CẢ học phần
        public DataTable LayTatCaHocPhan()
        {
            return dalHocPhan.LayTatCaHocPhan();
        }

        // Lọc học phần theo học kỳ và năm học
        public DataTable LayHocPhanTheoKyVaNam(string tenHocKy, string tenNamHoc)
        {
            if (string.IsNullOrWhiteSpace(tenHocKy) || string.IsNullOrWhiteSpace(tenNamHoc))
                return new DataTable();

            return dalHocPhan.LayHocPhanTheoKyVaNam(tenHocKy, tenNamHoc);
        }

        public bool ThemHocPhan(DTO_HocPhan hocPhan)
        {
            if (string.IsNullOrWhiteSpace(hocPhan.MaMonHoc) ||
                hocPhan.MaGiangVien <= 0 ||
                string.IsNullOrWhiteSpace(hocPhan.PhongHoc) ||
                string.IsNullOrWhiteSpace(hocPhan.ThoiGian) ||
                string.IsNullOrWhiteSpace(hocPhan.TenHocKy) ||
                string.IsNullOrWhiteSpace(hocPhan.TenNamHoc))
                return false;

            return dalHocPhan.ThemHocPhan(hocPhan);
        }

        public bool CapNhatHocPhan(DTO_HocPhan hocPhan)
        {
            if (hocPhan.MaHocPhan <= 0 ||
                string.IsNullOrWhiteSpace(hocPhan.MaMonHoc) ||
                hocPhan.MaGiangVien <= 0 ||
                string.IsNullOrWhiteSpace(hocPhan.PhongHoc) ||
                string.IsNullOrWhiteSpace(hocPhan.ThoiGian) ||
                string.IsNullOrWhiteSpace(hocPhan.TenHocKy) ||
                string.IsNullOrWhiteSpace(hocPhan.TenNamHoc))
                return false;

            return dalHocPhan.CapNhatHocPhan(hocPhan);
        }

        public bool XoaHocPhan(int maHocPhan)
        {
            if (maHocPhan <= 0)
                return false;

            return dalHocPhan.XoaHocPhan(maHocPhan);
        }

        // Lấy danh sách cho ComboBox
        public DataTable LayDanhSachHocKy()
        {
            return dalHocPhan.LayDanhSachHocKy();
        }

        public DataTable LayDanhSachNamHoc()
        {
            return dalHocPhan.LayDanhSachNamHoc();
        }

        public DataTable LayDanhSachGiangVien()
        {
            return dalHocPhan.LayDanhSachGiangVien();
        }
    }
}