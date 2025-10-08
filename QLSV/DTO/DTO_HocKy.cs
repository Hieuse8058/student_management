using System;

namespace QLSV.DTO
{
    public class DTO_HocKy
    {
        public string TenHocKy { get; set; }
        public string TenNamHoc { get; set; }

        public DTO_HocKy()
        {
        }

        public DTO_HocKy(string tenHocKy, string tenNamHoc)
        {
            TenHocKy = tenHocKy;
            TenNamHoc = tenNamHoc;
        }
    }
}