using System;
using System.Data;
using QLSV.DTO;

namespace QLSV.DAL
{
    public class DAL_GiangVien
    {
        private KetNoiCSDL ketNoi;

        public DAL_GiangVien()
        {
            ketNoi = new KetNoiCSDL();
        }

        // ấy tất cả giảng viên
        public DataTable LayTatCaGiangVien_DonGian()
        {
            string sql = "select * from GiangVien order by maGiangVien";
            return ketNoi.Excute(sql);
        }

        // lấy giảng viên theo khoa
        public DataTable LayGiangVienTheoMaKhoa_DonGian(string maKhoa)
        {
            string mk = (maKhoa ?? "").Replace("'", "''");
            string sql = $"select * from GiangVien where maKhoa = '{mk}' order by maGiangVien";
            return ketNoi.Excute(sql);
        }

        public DataTable LayDanhSachKhoa()
        {
            string sql = "select maKhoa, tenKhoa from Khoa order by tenKhoa";
            return ketNoi.Excute(sql);
        }

        public bool ThemGiangVien(DTO_GiangVien giangVien)
        {
            string sql = string.Format(
                "insert into GiangVien(hoTen, gioiTinh, dienThoai, email, maKhoa, maNguoiDung) " +
                "values(N'{0}', N'{1}', '{2}', '{3}', '{4}', {5})",
                giangVien.HoTen.Replace("'", "''"),
                giangVien.GioiTinh,
                giangVien.DienThoai,
                giangVien.Email,
                giangVien.MaKhoa,
                giangVien.MaNguoiDung.HasValue ? giangVien.MaNguoiDung.Value.ToString() : "NULL");

            try
            {
                return ketNoi.ExecuteNonQuery(sql) > 0;
            }
            catch
            {
                return false;
            }
        }

        public bool CapNhatGiangVien(DTO_GiangVien giangVien)
        {
            string sql = string.Format(
                "update GiangVien set hoTen = N'{0}', gioiTinh = N'{1}', dienThoai = '{2}', " +
                "email = '{3}', maKhoa = '{4}' where maGiangVien = {5}",
                giangVien.HoTen.Replace("'", "''"),
                giangVien.GioiTinh,
                giangVien.DienThoai,
                giangVien.Email,
                giangVien.MaKhoa,
                giangVien.MaGiangVien);

            return ketNoi.ExecuteNonQuery(sql) > 0;
        }

        public bool XoaGiangVien(int maGiangVien)
        {
            // Kiểm tra ràng buộc với bảng HocPhan
            string sqlCheck = string.Format("select count(*) from HocPhan where maGiangVien = {0}", maGiangVien);
            DataTable dt = ketNoi.Excute(sqlCheck);
            int count = Convert.ToInt32(dt.Rows[0][0]);
            
            if (count > 0)
            {
                return false; // Không thể xóa vì có học phần liên quan
            }

            // Lấy maNguoiDung để xóa kèm
            string sqlGetUser = string.Format("select maNguoiDung from GiangVien where maGiangVien = {0}", maGiangVien);
            DataTable dtUser = ketNoi.Excute(sqlGetUser);
            int maNguoiDung = 0;
            if (dtUser.Rows.Count > 0 && dtUser.Rows[0]["maNguoiDung"] != DBNull.Value)
                maNguoiDung = Convert.ToInt32(dtUser.Rows[0]["maNguoiDung"]);

            // Xóa giảng viên và tài khoản
            string sql = string.Format(
                "begin try begin tran " +
                "delete from GiangVien where maGiangVien = {0}; " +
                (maNguoiDung > 0 ? "delete from NguoiDung where maNguoiDung = " + maNguoiDung + "; " : "") +
                "commit tran end try begin catch rollback tran; throw; end catch", maGiangVien);

            return ketNoi.ExecuteNonQuery(sql) > 0;
        }

        public bool KiemTraEmailTonTai(string email, int? excludeId = null)
        {
            string sql = string.Format("select count(*) from GiangVien where email = '{0}'", email.Replace("'", "''"));
            if (excludeId.HasValue)
            {
                sql += string.Format(" and maGiangVien != {0}", excludeId.Value);
            }
            
            DataTable dt = ketNoi.Excute(sql);
            int count = Convert.ToInt32(dt.Rows[0][0]);
            return count > 0;
        }

        public int TaoTaiKhoanGiangVien(string hoTen, string email, string matKhauMacDinh = "123")
        {
            // maLoai = 2 (Giảng viên)
            string sql = string.Format(
                "insert into NguoiDung(maLoai, tenNguoiDung, tenDangNhap, matKhau) " +
                "values(2, N'{0}', '{1}', '{2}'); select scope_identity();",
                hoTen.Replace("'", "''"),
                email.Replace("'", "''"),
                matKhauMacDinh);

            try
            {
                object id = ketNoi.ExecuteScalar(sql);
                return Convert.ToInt32(id);
            }
            catch
            {
                return 0;
            }
        }
    }
}