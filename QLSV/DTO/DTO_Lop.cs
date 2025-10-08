using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLSV.DTO
{
    public class DTO_Lop
    {
        private string maLop;
        private string tenLop;
        private string maNganh;
        private string tenNganh;

        public string MaLop { get => maLop; set => maLop = value; }
        public string TenLop { get => tenLop; set => tenLop = value; }
        public string MaNganh { get => maNganh; set => maNganh = value; }
        public string TenNganh { get => tenNganh; set => tenNganh = value; }

        public DTO_Lop() { }

        public DTO_Lop(string maLop, string tenLop, string maNganh)
        {
            this.maLop = maLop;
            this.tenLop = tenLop;
            this.maNganh = maNganh;
        }

        public DTO_Lop(string maLop, string tenLop, string maNganh, string tenNganh)
        {
            this.maLop = maLop;
            this.tenLop = tenLop;
            this.maNganh = maNganh;
            this.tenNganh = tenNganh;
        }
    }
}