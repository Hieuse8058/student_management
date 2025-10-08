using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QLSV.DAL;
using QLSV.DTO;

namespace QLSV.BLL
{
    public class BLL_SinhVien
    {
        private DAL_SinhVien dalSinhVien;

        public BLL_SinhVien()
        {
            dalSinhVien = new DAL_SinhVien();
        }

        public DataTable LayDanhSachSinhVien()
        {
            return dalSinhVien.LayDanhSachSinhVien();
        }

        public bool ThemSinhVien(DTO_SinhVien sinhVien)
        {
            // Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrEmpty(sinhVien.MaSinhVien) || 
                string.IsNullOrEmpty(sinhVien.HoTen) || 
                string.IsNullOrEmpty(sinhVien.MaLop))
            {
                return false;
            }

            // Kiểm tra tuổi (18-25)
            int tuoi = DateTime.Now.Year - sinhVien.NgaySinh.Year;
            if (DateTime.Now.DayOfYear < sinhVien.NgaySinh.DayOfYear) tuoi--;
            
            if (tuoi < 18 || tuoi > 25)
            {
                return false;
            }

            // Kiểm tra email hợp lệ (nếu có)
            if (!string.IsNullOrEmpty(sinhVien.Email) && 
                !System.Text.RegularExpressions.Regex.IsMatch(
                    sinhVien.Email,
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                return false;
            }

            // Gọi DAL để thêm sinh viên
            return dalSinhVien.ThemSinhVien(sinhVien);
        }

        public bool CapNhatSinhVien(DTO_SinhVien sinhVien)
        {
            // Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrEmpty(sinhVien.MaSinhVien) || 
                string.IsNullOrEmpty(sinhVien.HoTen) || 
                string.IsNullOrEmpty(sinhVien.MaLop))
            {
                return false;
            }

            // Kiểm tra tuổi (18-25)
            int tuoi = DateTime.Now.Year - sinhVien.NgaySinh.Year;
            if (DateTime.Now.DayOfYear < sinhVien.NgaySinh.DayOfYear) tuoi--;
            
            if (tuoi < 18 || tuoi > 25)
            {
                return false;
            }

            // Kiểm tra email hợp lệ (nếu có)
            if (!string.IsNullOrEmpty(sinhVien.Email) && 
                !System.Text.RegularExpressions.Regex.IsMatch(
                    sinhVien.Email,
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                return false;
            }

            // Gọi DAL để cập nhật sinh viên
            return dalSinhVien.CapNhatSinhVien(sinhVien);
        }

        public bool XoaSinhVien(string maSinhVien)
        {
            if (string.IsNullOrEmpty(maSinhVien))
            {
                return false;
            }

            return dalSinhVien.XoaSinhVien(maSinhVien);
        }

        // phương thức kiểm tra mã sinh viên đã tồn tại
        public bool KiemTraMaSinhVienTonTai(string maSinhVien)
        {
            if (string.IsNullOrEmpty(maSinhVien))
            {
                return false;
            }
            return dalSinhVien.KiemTraMaSinhVienTonTai(maSinhVien);
        }

        public int XoaNhieuSinhVien(IEnumerable<string> dsMaSinhVien)
        {
            if (dsMaSinhVien == null) return 0;
            var list = dsMaSinhVien.Where(s => !string.IsNullOrWhiteSpace(s)).ToList();
            if (list.Count == 0) return 0;
            return dalSinhVien.XoaNhieuSinhVien(list);
        }

        public DataTable LayThongTinSinhVien(int maNguoiDung)
        {
            if (maNguoiDung <= 0)
                return new DataTable();
            return dalSinhVien.LayThongTinSinhVien(maNguoiDung);
        }

        public DataTable LayHocPhanChuaDangKy(string maSinhVien, int maHocKy)
        {
            if (string.IsNullOrWhiteSpace(maSinhVien) || maHocKy <= 0)
                return new DataTable();
            return dalSinhVien.LayHocPhanChuaDangKy(maSinhVien, maHocKy);
        }

        public DataTable LayHocPhanDaDangKy(string maSinhVien, int maHocKy)
        {
            if (string.IsNullOrWhiteSpace(maSinhVien) || maHocKy <= 0)
                return new DataTable();
            return dalSinhVien.LayHocPhanDaDangKy(maSinhVien, maHocKy);
        }

        public bool DangKyHocPhan(string maSinhVien, int maHocPhan)
        {
            if (string.IsNullOrWhiteSpace(maSinhVien) || maHocPhan <= 0)
                return false;
            return dalSinhVien.DangKyHocPhan(maSinhVien, maHocPhan);
        }

        public bool HuyDangKyHocPhan(int maDangKy)
        {
            if (maDangKy <= 0)
                return false;
            return dalSinhVien.HuyDangKyHocPhan(maDangKy);
        }

        public bool KiemTraSinhVienCoDiem(string maSinhVien, int maHocKy)
        {
            if (string.IsNullOrWhiteSpace(maSinhVien) || maHocKy <= 0)
                return false;
            return dalSinhVien.KiemTraSinhVienCoDiem(maSinhVien, maHocKy);
        }

        /// Tính tổng số tín chỉ hiện tại đã đăng ký của sinh viên trong học kỳ
        public int TinhTongTinChiDaDangKy(string maSinhVien, int maHocKy)
        {
            if (string.IsNullOrWhiteSpace(maSinhVien) || maHocKy <= 0)
                return 0;
            return dalSinhVien.TinhTongTinChiDaDangKy(maSinhVien, maHocKy);
        }
    }
}