using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QLSV.DAL;
using QLSV.DTO;

namespace QLSV.BLL
{
    public class BLL_NguoiDung
    {
        private DAL_NguoiDung dalNguoiDung;

        public BLL_NguoiDung()
        {
            dalNguoiDung = new DAL_NguoiDung();
        }

        public DTO_NguoiDung DangNhapHeThong(string tenDangNhap, string matKhau)
        {
            // Kiểm tra đầu vào
            if (string.IsNullOrEmpty(tenDangNhap) || string.IsNullOrEmpty(matKhau))
            {
                return null;
            }

            // Chuyển xuống tầng DAL để kiểm tra
            return dalNguoiDung.KiemTraDangNhap(tenDangNhap, matKhau);
        }


        /// Lấy thông tin người dùng theo mã người dùng
        public DataTable LayThongTinNguoiDung(int maNguoiDung)
        {
            if (maNguoiDung <= 0)
                return new DataTable();

            return dalNguoiDung.LayThongTinNguoiDung(maNguoiDung);
        }

        /// Kiểm tra mật khẩu cũ có đúng không
        public bool KiemTraMatKhauCu(int maNguoiDung, string matKhauCu)
        {
            if (maNguoiDung <= 0 || string.IsNullOrWhiteSpace(matKhauCu))
                return false;

            return dalNguoiDung.KiemTraMatKhauCu(maNguoiDung, matKhauCu);
        }

        /// Đổi mật khẩu người dùng
        public bool DoiMatKhau(int maNguoiDung, string matKhauMoi)
        {
            if (maNguoiDung <= 0 || string.IsNullOrWhiteSpace(matKhauMoi))
                return false;

            // Có thể thêm validation cho mật khẩu mới ở đây
            if (matKhauMoi.Length < 3)
                return false;

            return dalNguoiDung.DoiMatKhau(maNguoiDung, matKhauMoi);
        }
    }
}