using System;
using System.Data;
using QLSV.DAL;
using QLSV.DTO;

namespace QLSV.BLL
{
    public class BLL_KhoaNganh
    {
        private DAL_KhoaNganh dalKhoaNganh;

        public BLL_KhoaNganh()
        {
            dalKhoaNganh = new DAL_KhoaNganh();
        }

        // Quản lý Khoa
        public DataTable LayKhoa()
        {
            return dalKhoaNganh.LayTatCaKhoa();
        }

        public bool ThemKhoa(DTO_Khoa khoa)
        {
            if (string.IsNullOrWhiteSpace(khoa.MaKhoa) || string.IsNullOrWhiteSpace(khoa.TenKhoa))
                return false;

            if (dalKhoaNganh.KiemTraMaKhoaTonTai(khoa.MaKhoa))
                return false;

            return dalKhoaNganh.ThemKhoa(khoa);
        }

        public bool CapNhatKhoa(DTO_Khoa khoa)
        {
            if (string.IsNullOrWhiteSpace(khoa.MaKhoa) || string.IsNullOrWhiteSpace(khoa.TenKhoa))
                return false;

            return dalKhoaNganh.CapNhatKhoa(khoa);
        }

        public bool XoaKhoa(string maKhoa)
        {
            if (string.IsNullOrWhiteSpace(maKhoa))
                return false;

            return dalKhoaNganh.XoaKhoa(maKhoa);
        }

        // Quản lý Ngành
        public DataTable LayNganh()
        {
            return dalKhoaNganh.LayTatCaNganh();
        }

        public bool ThemNganh(DTO_Nganh nganh)
        {
            if (string.IsNullOrWhiteSpace(nganh.MaNganh) || 
                string.IsNullOrWhiteSpace(nganh.TenNganh) ||
                string.IsNullOrWhiteSpace(nganh.MaKhoa))
                return false;

            if (dalKhoaNganh.KiemTraMaNganhTonTai(nganh.MaNganh))
                return false;

            return dalKhoaNganh.ThemNganh(nganh);
        }

        public bool CapNhatNganh(DTO_Nganh nganh)
        {
            if (string.IsNullOrWhiteSpace(nganh.MaNganh) || 
                string.IsNullOrWhiteSpace(nganh.TenNganh) ||
                string.IsNullOrWhiteSpace(nganh.MaKhoa))
                return false;

            return dalKhoaNganh.CapNhatNganh(nganh);
        }

        public bool XoaNganh(string maNganh)
        {
            if (string.IsNullOrWhiteSpace(maNganh))
                return false;

            return dalKhoaNganh.XoaNganh(maNganh);
        }

        // Lấy danh sách khoa để fill ComboBox
        public DataTable LayDanhSachKhoa()
        {
            return dalKhoaNganh.LayDanhSachKhoa();
        }
    }
}