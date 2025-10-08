using System;

namespace QLSV.DTO
{
    public class DTO_MonHoc
    {
        public string MaMonHoc { get; set; }
        public string TenMonHoc { get; set; }
        public int SoTinChi { get; set; }

        public DTO_MonHoc()
        {
        }

        public DTO_MonHoc(string maMonHoc, string tenMonHoc, int soTinChi)
        {
            MaMonHoc = maMonHoc;
            TenMonHoc = tenMonHoc;
            SoTinChi = soTinChi;
        }
    }
}