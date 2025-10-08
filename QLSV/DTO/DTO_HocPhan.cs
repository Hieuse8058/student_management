using System;

namespace QLSV.DTO
{
    public class DTO_HocPhan
    {
        public int MaHocPhan { get; set; }
        public string MaMonHoc { get; set; }
        public string TenMonHoc { get; set; }
        public int MaGiangVien { get; set; }
        public string TenGiangVien { get; set; }
        public string PhongHoc { get; set; }
        public string ThoiGian { get; set; } // Thứ + Buổi
        public string TenHocKy { get; set; }
        public string TenNamHoc { get; set; }

        public DTO_HocPhan()
        {
        }

        public DTO_HocPhan(int maHocPhan, string maMonHoc, int maGiangVien, string phongHoc, 
                          string thoiGian, string tenHocKy, string tenNamHoc)
        {
            MaHocPhan = maHocPhan;
            MaMonHoc = maMonHoc;
            MaGiangVien = maGiangVien;
            PhongHoc = phongHoc;
            ThoiGian = thoiGian;
            TenHocKy = tenHocKy;
            TenNamHoc = tenNamHoc;
        }
    }
}