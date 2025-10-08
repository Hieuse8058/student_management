using System;

namespace QLSV.DTO
{
    public class DTO_Nganh
    {
        public string MaNganh { get; set; }
        public string TenNganh { get; set; }
        public string MaKhoa { get; set; }
        public string TenKhoa { get; set; }

        public DTO_Nganh()
        {
        }

        public DTO_Nganh(string maNganh, string tenNganh, string maKhoa)
        {
            MaNganh = maNganh;
            TenNganh = tenNganh;
            MaKhoa = maKhoa;
        }

        public DTO_Nganh(string maNganh, string tenNganh, string maKhoa, string tenKhoa)
        {
            MaNganh = maNganh;
            TenNganh = tenNganh;
            MaKhoa = maKhoa;
            TenKhoa = tenKhoa;
        }
    }
}