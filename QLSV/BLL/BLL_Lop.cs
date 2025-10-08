using System;
using System.Data;
using QLSV.DAL;
using QLSV.DTO;

namespace QLSV.BLL
{
    public class BLL_Lop
    {
        private DAL_Lop dalLop;

        public BLL_Lop()
        {
            dalLop = new DAL_Lop();
        }

        public DataTable LayDanhSachLop()
        {
            return dalLop.LayDanhSachLop();
        }

        public DataTable LayDanhSachNganh()
        {
            return dalLop.LayDanhSachNganh();
        }

        // Thêm phương thức lấy ngành theo khoa
        public DataTable LayDanhSachNganhTheoKhoa(string maKhoa)
        {
            if (string.IsNullOrWhiteSpace(maKhoa))
                return new DataTable();

            return dalLop.LayDanhSachNganhTheoKhoa(maKhoa);
        }

        // Thêm phương thức tìm lớp theo khoa và ngành
        public DataTable TimLopTheoKhoaVaNganh(string maKhoa, string maNganh)
        {
            return dalLop.TimLopTheoKhoaVaNganh(maKhoa, maNganh);
        }

        public DataTable LayDanhSachKhoa()
        {
            return dalLop.LayDanhSachKhoa();
        }


        public bool ThemLop(DTO_Lop lop)
        {
            // Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrWhiteSpace(lop.MaLop) || 
                string.IsNullOrWhiteSpace(lop.TenLop) ||
                string.IsNullOrWhiteSpace(lop.MaNganh))
            {
                return false;
            }

            // Kiểm tra mã lớp trùng
            if (dalLop.KiemTraMaLopTonTai(lop.MaLop))
            {
                return false;
            }

            return dalLop.ThemLop(lop);
        }

        public bool CapNhatLop(DTO_Lop lop)
        {
            // Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrWhiteSpace(lop.MaLop) || 
                string.IsNullOrWhiteSpace(lop.TenLop) ||
                string.IsNullOrWhiteSpace(lop.MaNganh))
            {
                return false;
            }

            return dalLop.CapNhatLop(lop);
        }

        public bool XoaLop(string maLop)
        {
            if (string.IsNullOrWhiteSpace(maLop))
                return false;

            return dalLop.XoaLop(maLop);
        }

        public bool KiemTraMaLopTonTai(string maLop, string excludeMaLop = null)
        {
            return dalLop.KiemTraMaLopTonTai(maLop, excludeMaLop);
        }

    }
}