using System;

namespace QLSV.DTO
{
    public class DTO_GiangVien
    {
        public int MaGiangVien { get; set; }
        public string HoTen { get; set; }
        public string GioiTinh { get; set; }
        public string DienThoai { get; set; }
        public string Email { get; set; }
        public string MaKhoa { get; set; }
        public string TenKhoa { get; set; }
        public int? MaNguoiDung { get; set; }

        public DTO_GiangVien()
        {
        }

        public DTO_GiangVien(int maGiangVien, string hoTen, string gioiTinh, string dienThoai, string email, string maKhoa, string tenKhoa)
        {
            MaGiangVien = maGiangVien;
            HoTen = hoTen;
            GioiTinh = gioiTinh;
            DienThoai = dienThoai;
            Email = email;
            MaKhoa = maKhoa;
            TenKhoa = tenKhoa;
        }
    }
}