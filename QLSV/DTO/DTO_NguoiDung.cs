using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLSV.DTO
{
    public class DTO_NguoiDung
    {
        private int maNguoiDung;
        private int maLoai;
        private string tenNguoiDung;
        private string tenDangNhap;
        private string matKhau;
        private string tenLoai;

        public int MaNguoiDung { get => maNguoiDung; set => maNguoiDung = value; }
        public int MaLoai { get => maLoai; set => maLoai = value; }
        public string TenNguoiDung { get => tenNguoiDung; set => tenNguoiDung = value; }
        public string TenDangNhap { get => tenDangNhap; set => tenDangNhap = value; }
        public string MatKhau { get => matKhau; set => matKhau = value; }
        public string TenLoai { get => tenLoai; set => tenLoai = value; }

        public DTO_NguoiDung() { }

        public DTO_NguoiDung(int maNguoiDung, int maLoai, string tenNguoiDung, string tenDangNhap, string matKhau)
        {
            this.maNguoiDung = maNguoiDung;
            this.maLoai = maLoai;
            this.tenNguoiDung = tenNguoiDung;
            this.tenDangNhap = tenDangNhap;
            this.matKhau = matKhau;
        }

        public DTO_NguoiDung(int maNguoiDung, int maLoai, string tenNguoiDung, string tenDangNhap, string matKhau, string tenLoai)
        {
            this.maNguoiDung = maNguoiDung;
            this.maLoai = maLoai;
            this.tenNguoiDung = tenNguoiDung;
            this.tenDangNhap = tenDangNhap;
            this.matKhau = matKhau;
            this.tenLoai = tenLoai;
        }
    }
}