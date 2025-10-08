using System;
using System.Data;
using QLSV.DTO;

namespace QLSV.DAL
{
    public class DAL_Lop
    {
        private KetNoiCSDL ketNoi;

        public DAL_Lop()
        {
            ketNoi = new KetNoiCSDL();
        }

        public DataTable LayDanhSachLop()
        {
            string sql = @"select l.maLop, l.tenLop, l.maNganh, n.tenNganh, n.maKhoa, k.tenKhoa
                          from Lop l
                          inner join Nganh n on l.maNganh = n.maNganh
                          inner join Khoa k on n.maKhoa = k.maKhoa
                          order by l.maLop";
            return ketNoi.Excute(sql);
        }

        public DataTable LayDanhSachNganh()
        {
            string sql = @"select n.maNganh, n.tenNganh, n.maKhoa, k.tenKhoa
                          from Nganh n
                          inner join Khoa k on n.maKhoa = k.maKhoa
                          order by n.tenNganh";
            return ketNoi.Excute(sql);
        }

        // Thêm phương thức lấy ngành theo khoa
        public DataTable LayDanhSachNganhTheoKhoa(string maKhoa)
        {
            string sql = string.Format(@"select n.maNganh, n.tenNganh, n.maKhoa, k.tenKhoa
                          from Nganh n
                          inner join Khoa k on n.maKhoa = k.maKhoa
                          where n.maKhoa = '{0}'
                          order by n.tenNganh", maKhoa.Replace("'", "''"));
            return ketNoi.Excute(sql);
        }

        // Thêm phương thức tìm lớp theo khoa và ngành
        public DataTable TimLopTheoKhoaVaNganh(string maKhoa, string maNganh)
        {
            string sql = @"select l.maLop, l.tenLop, l.maNganh, n.tenNganh, n.maKhoa, k.tenKhoa
                          from Lop l
                          inner join Nganh n on l.maNganh = n.maNganh
                          inner join Khoa k on n.maKhoa = k.maKhoa
                          where 1=1";

            if (!string.IsNullOrEmpty(maKhoa))
            {
                sql += string.Format(" and k.maKhoa = '{0}'", maKhoa.Replace("'", "''"));
            }

            if (!string.IsNullOrEmpty(maNganh))
            {
                sql += string.Format(" and n.maNganh = '{0}'", maNganh.Replace("'", "''"));
            }

            sql += " order by l.maLop";
            return ketNoi.Excute(sql);
        }

        public DataTable LayDanhSachKhoa()
        {
            string sql = "select maKhoa, tenKhoa from Khoa order by tenKhoa";
            return ketNoi.Excute(sql);
        }

        public bool ThemLop(DTO_Lop lop)
        {
            string sql = string.Format(
                "insert into Lop(maLop, tenLop, maNganh) values('{0}', N'{1}', '{2}')",
                lop.MaLop.Replace("'", "''"),
                lop.TenLop.Replace("'", "''"),
                lop.MaNganh.Replace("'", "''"));

            return ketNoi.ExecuteNonQuery(sql) > 0;
        }

        public bool CapNhatLop(DTO_Lop lop)
        {
            string sql = string.Format(
                "update Lop set tenLop = N'{0}', maNganh = '{1}' where maLop = '{2}'",
                lop.TenLop.Replace("'", "''"),
                lop.MaNganh.Replace("'", "''"),
                lop.MaLop.Replace("'", "''"));

            return ketNoi.ExecuteNonQuery(sql) > 0;
        }

        public bool XoaLop(string maLop)
        {
            // Kiểm tra ràng buộc với bảng SinhVien
            string sqlCheck = string.Format("select count(*) from SinhVien where maLop = '{0}'", maLop.Replace("'", "''"));
            DataTable dt = ketNoi.Excute(sqlCheck);
            int count = Convert.ToInt32(dt.Rows[0][0]);
            
            if (count > 0)
            {
                return false; // Không thể xóa vì có sinh viên trong lớp
            }

            string sql = string.Format("delete from Lop where maLop = '{0}'", maLop.Replace("'", "''"));
            return ketNoi.ExecuteNonQuery(sql) > 0;
        }

        public bool KiemTraMaLopTonTai(string maLop, string excludeMaLop = null)
        {
            string sql = string.Format("select count(*) from Lop where maLop = '{0}'", maLop.Replace("'", "''"));
            if (!string.IsNullOrEmpty(excludeMaLop))
            {
                sql += string.Format(" and maLop != '{0}'", excludeMaLop.Replace("'", "''"));
            }
            
            DataTable dt = ketNoi.Excute(sql);
            int count = Convert.ToInt32(dt.Rows[0][0]);
            return count > 0;
        }
    }
}