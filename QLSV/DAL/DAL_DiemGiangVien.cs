using System;
using System.Data;

namespace QLSV.DAL
{
    /// <summary>
    /// Lớp DAL cho quản lý điểm từ phía giảng viên
    /// </summary>
    public class DAL_DiemGiangVien
    {
        private KetNoiCSDL ketNoi;

        public DAL_DiemGiangVien()
        {
            ketNoi = new KetNoiCSDL();
        }

        /// Lấy danh sách học phần mà giảng viên dạy trong học kỳ/năm học
        public DataTable LayHocPhanTheoGiangVien(int maGiangVien, string tenHocKy, string tenNamHoc)
        {
            string sql = $@"
                SELECT hp.maHocPhan, mh.maMonHoc, mh.tenMonHoc, hp.phongHoc, hp.thoiGian, 
                       hk.tenHocKy, hk.tenNamHoc
                FROM HocPhan hp
                INNER JOIN MonHoc mh ON hp.maMonHoc = mh.maMonHoc
                INNER JOIN HocKy hk ON hp.maHocKy = hk.maHocKy
                WHERE hp.maGiangVien = {maGiangVien}
                  AND hk.tenHocKy = N'{tenHocKy.Replace("'", "''")}'
                  AND hk.tenNamHoc = N'{tenNamHoc.Replace("'", "''")}'
                ORDER BY mh.tenMonHoc";
            return ketNoi.Excute(sql);
        }

        /// Lấy danh sách sinh viên đã đăng ký học phần kèm điểm
        public DataTable LaySinhVienTheoHocPhan(int maHocPhan)
        {
            string sql = $@"
                SELECT sv.maSinhVien, sv.hoTen, dk.maDangKy, 
                       d.diemQT, d.diemThi, d.diemTong, 
                       hp.phongHoc, hp.thoiGian
                FROM DangKyHocPhan dk
                INNER JOIN SinhVien sv ON dk.maSinhVien = sv.maSinhVien
                INNER JOIN HocPhan hp ON dk.maHocPhan = hp.maHocPhan
                LEFT JOIN Diem d ON dk.maDangKy = d.maDangKy
                WHERE dk.maHocPhan = {maHocPhan}
                ORDER BY sv.hoTen";
            return ketNoi.Excute(sql);
        }

        /// Cập nhật điểm quá trình và điểm thi cho sinh viên
        public bool CapNhatDiemSinhVien(int maDangKy, decimal? diemQT, decimal? diemThi)
        {
            try
            {
                // Kiểm tra xem đã có bản ghi điểm chưa
                string sqlCheck = $"SELECT COUNT(*) FROM Diem WHERE maDangKy = {maDangKy}";
                DataTable dt = ketNoi.Excute(sqlCheck);
                bool daCoRecord = Convert.ToInt32(dt.Rows[0][0]) > 0;

                string sql;
                if (daCoRecord)
                {
                    // Cập nhật điểm - sử dụng định dạng số thập phân đúng
                    sql = $@"UPDATE Diem 
                            SET diemQT = {(diemQT.HasValue ? diemQT.Value.ToString("F2", System.Globalization.CultureInfo.InvariantCulture) : "NULL")}, 
                                diemThi = {(diemThi.HasValue ? diemThi.Value.ToString("F2", System.Globalization.CultureInfo.InvariantCulture) : "NULL")} 
                            WHERE maDangKy = {maDangKy}";
                }
                else
                {
                    // Thêm mới điểm - sử dụng định dạng số thập phân đúng
                    sql = $@"INSERT INTO Diem(maDangKy, diemQT, diemThi) 
                            VALUES({maDangKy}, 
                                  {(diemQT.HasValue ? diemQT.Value.ToString("F2", System.Globalization.CultureInfo.InvariantCulture) : "NULL")}, 
                                  {(diemThi.HasValue ? diemThi.Value.ToString("F2", System.Globalization.CultureInfo.InvariantCulture) : "NULL")})";
                }

                return ketNoi.ExecuteNonQuery(sql) > 0;
            }
            catch (Exception ex)
            {
                // Log exception for debugging
                System.Diagnostics.Debug.WriteLine($"Lỗi cập nhật điểm: {ex.Message}");
                return false;
            }
        }

        /// Lấy thông tin giảng viên theo mã người dùng
        public DataTable LayThongTinGiangVien(int maNguoiDung)
        {
            string sql = $@"
                SELECT gv.maGiangVien, gv.hoTen, gv.gioiTinh, gv.dienThoai, 
                       gv.email, gv.maKhoa, k.tenKhoa
                FROM GiangVien gv
                INNER JOIN Khoa k ON gv.maKhoa = k.maKhoa
                WHERE gv.maNguoiDung = {maNguoiDung}";
            return ketNoi.Excute(sql);
        }
    }
}