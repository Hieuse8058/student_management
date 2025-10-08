using QLSV.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLSV.BLL
{
    public class BLL_HocPhi
    {
        private DAL_HocPhi dalHocPhi;

        public BLL_HocPhi()
        {
            dalHocPhi = new DAL_HocPhi();
        }

        /// Kiểm tra sinh viên đã thanh toán học phí trong học kỳ hay chưa
        public bool KiemTraDaThanhToan(string maSinhVien, int maHocKy)
        {
            if (string.IsNullOrWhiteSpace(maSinhVien) || maHocKy <= 0)
                return false;
            return dalHocPhi.KiemTraDaThanhToan(maSinhVien, maHocKy);
        }

        /// Cập nhật trạng thái đã thanh toán học phí
        public bool CapNhatThanhToanHocPhi(string maSinhVien, int maHocKy)
        {
            if (string.IsNullOrWhiteSpace(maSinhVien) || maHocKy <= 0)
                return false;
            return dalHocPhi.CapNhatThanhToanHocPhi(maSinhVien, maHocKy);
        }
        
        /// Hủy trạng thái thanh toán học phí
        public bool HuyThanhToanHocPhi(string maSinhVien, int maHocKy)
        {
            if (string.IsNullOrWhiteSpace(maSinhVien) || maHocKy <= 0)
                return false;
            return dalHocPhi.HuyThanhToanHocPhi(maSinhVien, maHocKy);
        }

    }
}