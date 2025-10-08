using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLSV.DTO
{
    public class DTO_SinhVien
    {
        private string maSinhVien;
        private string hoTen;
        private DateTime ngaySinh;
        private string gioiTinh;
        private string email;
        private string maLop;
        private int maNguoiDung;
        private string tenLop;

        public string MaSinhVien { get => maSinhVien; set => maSinhVien = value; }
        public string HoTen { get => hoTen; set => hoTen = value; }
        public DateTime NgaySinh { get => ngaySinh; set => ngaySinh = value; }
        public string GioiTinh { get => gioiTinh; set => gioiTinh = value; }
        public string Email { get => email; set => email = value; }
        public string MaLop { get => maLop; set => maLop = value; }
        public int MaNguoiDung { get => maNguoiDung; set => maNguoiDung = value; }
        public string TenLop { get => tenLop; set => tenLop = value; }

        public DTO_SinhVien() { }

        public DTO_SinhVien(string maSinhVien, string hoTen, DateTime ngaySinh, string gioiTinh, string email, string maLop, string tenLop)
        {
            this.maSinhVien = maSinhVien;
            this.hoTen = hoTen;
            this.ngaySinh = ngaySinh;
            this.gioiTinh = gioiTinh;
            this.email = email;
            this.maLop = maLop;
            this.tenLop = tenLop;
        }
    }
}