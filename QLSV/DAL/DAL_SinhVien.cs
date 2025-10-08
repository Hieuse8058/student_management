using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QLSV.DTO;
using System.Data.SqlClient;

namespace QLSV.DAL
{
    public class DAL_SinhVien
    {
        private KetNoiCSDL ketNoi;

        public DAL_SinhVien()
        {
            ketNoi = new KetNoiCSDL();
        }

        public DataTable LayDanhSachSinhVien()
        {
            string sqlStr = "select sv.maSinhVien, sv.hoTen, sv.ngaySinh, sv.gioiTinh, sv.email, " +
                            "sv.maLop, l.tenLop from SinhVien sv " +
                            "inner join Lop l on sv.maLop = l.maLop " +
                            "order by sv.maSinhVien";
            return ketNoi.Excute(sqlStr);
        }

        public bool ThemSinhVien(DTO_SinhVien sinhVien)
        {
            // tạo tài khoản
            int maNguoiDung = TaoTaiKhoanSinhVien(sinhVien.HoTen, sinhVien.Email);

            string sqlStr = string.Format(
                "insert into SinhVien(maSinhVien, hoTen, ngaySinh, gioiTinh, email, maLop, maNguoiDung) " +
                "values('{0}', N'{1}', '{2}', N'{3}', '{4}', '{5}', {6})",
                sinhVien.MaSinhVien,
                sinhVien.HoTen.Replace("'", "''"),
                sinhVien.NgaySinh.ToString("yyyy-MM-dd"),
                sinhVien.GioiTinh,
                sinhVien.Email,
                sinhVien.MaLop,
                maNguoiDung);

            try
            {
                return ketNoi.ExecuteNonQuery(sqlStr) > 0;
            }
            catch (SqlException ex)
            {
                // rollback tài khoản nếu thêm sinh viên thất bại
                ketNoi.ExecuteNonQuery("delete from NguoiDung where maNguoiDung = " + maNguoiDung);
                if (ex.Number == 2601 || ex.Number == 2627)
                    throw new Exception("Mã sinh viên đã tồn tại hoặc dữ liệu trùng lặp.");
                throw;
            }
        }

        public bool CapNhatSinhVien(DTO_SinhVien sinhVien)
        {
            // đồng bộ tên và email (tên đăng nhập) sang bảng NguoiDung
            string sqlStr = string.Format(
                "update SinhVien set hoTen = N'{0}', ngaySinh = '{1}', gioiTinh = N'{2}', " +
                "email = '{3}', maLop = '{4}' where maSinhVien = '{5}'; " +
                "update NguoiDung set tenNguoiDung = N'{0}', tenDangNhap = '{3}' " +
                "where maNguoiDung = (select maNguoiDung from SinhVien where maSinhVien = '{5}')",
                sinhVien.HoTen.Replace("'", "''"),
                sinhVien.NgaySinh.ToString("yyyy-MM-dd"),
                sinhVien.GioiTinh,
                sinhVien.Email,
                sinhVien.MaLop,
                sinhVien.MaSinhVien);

            return ketNoi.ExecuteNonQuery(sqlStr) > 0;
        }

        public bool XoaSinhVien(string maSinhVien)
        {
            // kiểm tra liên quan đăng ký học phần
            string sqlCheckDangKy = string.Format(
                "select count(*) from DangKyHocPhan where maSinhVien = '{0}'", maSinhVien);
            DataTable dtCheck = ketNoi.Excute(sqlCheckDangKy);
            int count = Convert.ToInt32(dtCheck.Rows[0][0]);
            if (count > 0) return false;

            // lấy maNguoiDung để xóa kèm
            string sqlGetUser = string.Format("select maNguoiDung from SinhVien where maSinhVien = '{0}'", maSinhVien);
            DataTable dt = ketNoi.Excute(sqlGetUser);
            int maNguoiDung = 0;
            if (dt.Rows.Count > 0 && dt.Rows[0]["maNguoiDung"] != DBNull.Value)
                maNguoiDung = Convert.ToInt32(dt.Rows[0]["maNguoiDung"]);

            // xóa sinh viên và tài khoản trong cùng batch
            string sqlStr = string.Format(
                "begin try begin tran " +
                "delete from SinhVien where maSinhVien = '{0}'; " +
                (maNguoiDung > 0 ? "delete from NguoiDung where maNguoiDung = " + maNguoiDung + "; " : "") +
                "commit tran end try begin catch rollback tran; throw; end catch", maSinhVien);

            return ketNoi.ExecuteNonQuery(sqlStr) > 0;
        }

        public bool KiemTraMaSinhVienTonTai(string maSinhVien)
        {
            try
            {
                string sqlStr = string.Format("select count(*) from SinhVien where maSinhVien = '{0}'", maSinhVien);
                DataTable dt = ketNoi.Excute(sqlStr);
                int count = Convert.ToInt32(dt.Rows[0][0]);
                return count > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi kiểm tra mã sinh viên: " + ex.Message);
                throw;
            }
        }

        public int TaoTaiKhoanSinhVien(string hoTen, string email, string matKhauMacDinh = "123")
        {
            // maLoai = 3 (sinh viên), tenDangNhap = email
            string sqlInsertUser = string.Format(
                "insert into NguoiDung(maLoai, tenNguoiDung, tenDangNhap, matKhau) " +
                "values(3, N'{0}', '{1}', '{2}'); select scope_identity();",
                hoTen.Replace("'", "''"),
                email.Replace("'", "''"),
                matKhauMacDinh);

            try
            {
                object id = ketNoi.ExecuteScalar(sqlInsertUser);
                return Convert.ToInt32(id);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                    throw new Exception("Email đăng nhập đã tồn tại.");
                throw;
            }
        }

        public int XoaNhieuSinhVien(IEnumerable<string> dsMaSinhVien)
        {
            if (dsMaSinhVien == null) return 0;
            int soDaXoa = 0;

            foreach (var ma in dsMaSinhVien.Distinct())
            {
                if (string.IsNullOrWhiteSpace(ma)) continue;

                // kiểm tra liên quan đăng ký học phần
                string sqlCheckDangKy = string.Format("select count(*) from DangKyHocPhan where maSinhVien = '{0}'", ma);
                DataTable dtCheck = ketNoi.Excute(sqlCheckDangKy);
                int count = Convert.ToInt32(dtCheck.Rows[0][0]);
                if (count > 0)
                {
                    // không xóa sinh viên đã có đăng ký học phần
                    continue;
                }

                // lấy maNguoiDung để xóa kèm
                string sqlGetUser = string.Format("select maNguoiDung from SinhVien where maSinhVien = '{0}'", ma);
                DataTable dt = ketNoi.Excute(sqlGetUser);
                int maNguoiDung = 0;
                if (dt.Rows.Count > 0 && dt.Rows[0]["maNguoiDung"] != DBNull.Value)
                    maNguoiDung = Convert.ToInt32(dt.Rows[0]["maNguoiDung"]);

                // xóa trong transaction
                string sqlDel = string.Format(
                    "begin try begin tran " +
                    "delete from SinhVien where maSinhVien = '{0}'; " +
                    (maNguoiDung > 0 ? "delete from NguoiDung where maNguoiDung = " + maNguoiDung + "; " : "") +
                    "commit tran end try begin catch rollback tran; throw; end catch", ma);

                try
                {
                    int aff = ketNoi.ExecuteNonQuery(sqlDel);
                    if (aff > 0) soDaXoa++;
                }
                catch
                {
                    // bỏ qua lỗi từng bản ghi và tiếp tục
                }
            }

            return soDaXoa;
        }

        /// Lấy thông tin sinh viên theo mã người dùng
        public DataTable LayThongTinSinhVien(int maNguoiDung)
        {
            string sql = $@"
        SELECT sv.maSinhVien, sv.hoTen, sv.gioiTinh, sv.ngaySinh, 
               sv.email, sv.maLop, l.tenLop
        FROM SinhVien sv
        INNER JOIN Lop l ON sv.maLop = l.maLop
        WHERE sv.maNguoiDung = {maNguoiDung}";
            return ketNoi.Excute(sql);
        }

        /// Lấy danh sách học phần có thể đăng ký 
        public DataTable LayHocPhanChuaDangKy(string maSinhVien, int maHocKy)
        {
            string sql = $@"
                SELECT hp.maHocPhan, mh.maMonHoc, mh.tenMonHoc, mh.soTinChi,
                       gv.hoTen as tenGiangVien, hp.phongHoc, hp.thoiGian
                FROM HocPhan hp
                INNER JOIN MonHoc mh ON hp.maMonHoc = mh.maMonHoc
                INNER JOIN GiangVien gv ON hp.maGiangVien = gv.maGiangVien
                WHERE hp.maHocKy = {maHocKy}
                  AND hp.maHocPhan NOT IN (
                      SELECT dk.maHocPhan 
                      FROM DangKyHocPhan dk 
                      WHERE dk.maSinhVien = '{maSinhVien}'
                  )
                ORDER BY mh.tenMonHoc";
            return ketNoi.Excute(sql);
        }

        /// Lấy danh sách học phần đã đăng ký
        public DataTable LayHocPhanDaDangKy(string maSinhVien, int maHocKy)
        {
            string sql = $@"
                SELECT dk.maDangKy, hp.maHocPhan, mh.maMonHoc, mh.tenMonHoc, mh.soTinChi,
                       gv.hoTen as tenGiangVien, hp.phongHoc, hp.thoiGian
                FROM DangKyHocPhan dk
                INNER JOIN HocPhan hp ON dk.maHocPhan = hp.maHocPhan
                INNER JOIN MonHoc mh ON hp.maMonHoc = mh.maMonHoc
                INNER JOIN GiangVien gv ON hp.maGiangVien = gv.maGiangVien
                WHERE dk.maSinhVien = '{maSinhVien}' AND hp.maHocKy = {maHocKy}
                ORDER BY mh.tenMonHoc";
            return ketNoi.Excute(sql);
        }

        /// Đăng ký học phần
        public bool DangKyHocPhan(string maSinhVien, int maHocPhan)
        {
            string sql = $@"
                INSERT INTO DangKyHocPhan (maSinhVien, maHocPhan)
                VALUES ('{maSinhVien}', {maHocPhan})";
            return ketNoi.ExecuteNonQuery(sql) > 0;
        }

        /// Hủy đăng ký học phần
        public bool HuyDangKyHocPhan(int maDangKy)
        {
            string sql = $@"
                DELETE FROM DangKyHocPhan WHERE maDangKy = {maDangKy}";
            return ketNoi.ExecuteNonQuery(sql) > 0;
        }

        /// Kiểm tra sinh viên đã có điểm trong học kỳ này chưa
        public bool KiemTraSinhVienCoDiem(string maSinhVien, int maHocKy)
        {
            string sql = $@"
                SELECT COUNT(*)
                FROM DangKyHocPhan dk
                INNER JOIN HocPhan hp ON dk.maHocPhan = hp.maHocPhan
                INNER JOIN Diem d ON dk.maDangKy = d.maDangKy
                WHERE dk.maSinhVien = '{maSinhVien}' 
                  AND hp.maHocKy = {maHocKy}
                  AND (d.diemQT IS NOT NULL OR d.diemThi IS NOT NULL)";
            
            DataTable dt = ketNoi.Excute(sql);
            return Convert.ToInt32(dt.Rows[0][0]) > 0;
        }

        /// Tính tổng số tín chỉ hiện tại đã đăng ký của sinh viên trong học kỳ
        public int TinhTongTinChiDaDangKy(string maSinhVien, int maHocKy)
        {
            string sql = $@"
                SELECT ISNULL(SUM(mh.soTinChi), 0) as tongTinChi
                FROM DangKyHocPhan dk
                INNER JOIN HocPhan hp ON dk.maHocPhan = hp.maHocPhan
                INNER JOIN MonHoc mh ON hp.maMonHoc = mh.maMonHoc
                WHERE dk.maSinhVien = '{maSinhVien}' AND hp.maHocKy = {maHocKy}";

            DataTable dt = ketNoi.Excute(sql);
            return Convert.ToInt32(dt.Rows[0]["tongTinChi"]);
        }
    }
}