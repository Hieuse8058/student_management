using System;
using System.Data;
using QLSV.DTO;

namespace QLSV.DAL
{
    public class DAL_KhoaNganh
    {
        private KetNoiCSDL ketNoi;

        public DAL_KhoaNganh()
        {
            ketNoi = new KetNoiCSDL();
        }

        // Quản lý Khoa
        public DataTable LayTatCaKhoa()
        {
            string sql = "select * from Khoa order by maKhoa";
            return ketNoi.Excute(sql);
        }

        public bool ThemKhoa(DTO_Khoa khoa)
        {
            string sql = string.Format("insert into Khoa(maKhoa, tenKhoa) values('{0}', N'{1}')",
                                       khoa.MaKhoa.Replace("'", "''"),
                                       khoa.TenKhoa.Replace("'", "''"));
            return ketNoi.ExecuteNonQuery(sql) > 0;
        }

        public bool CapNhatKhoa(DTO_Khoa khoa)
        {
            string sql = string.Format("update Khoa set tenKhoa = N'{0}' where maKhoa = '{1}'",
                                       khoa.TenKhoa.Replace("'", "''"),
                                       khoa.MaKhoa.Replace("'", "''"));
            return ketNoi.ExecuteNonQuery(sql) > 0;
        }

        public bool XoaKhoa(string maKhoa)
        {
            // Kiểm tra ràng buộc với bảng Nganh
            string sqlCheck = string.Format("select count(*) from Nganh where maKhoa = '{0}'", maKhoa.Replace("'", "''"));
            DataTable dt = ketNoi.Excute(sqlCheck);
            int count = Convert.ToInt32(dt.Rows[0][0]);
            
            if (count > 0)
            {
                return false; // Không thể xóa vì có ngành liên quan
            }

            string sql = string.Format("delete from Khoa where maKhoa = '{0}'", maKhoa.Replace("'", "''"));
            return ketNoi.ExecuteNonQuery(sql) > 0;
        }

        public bool KiemTraMaKhoaTonTai(string maKhoa, string excludeMaKhoa = null)
        {
            string sql = string.Format("select count(*) from Khoa where maKhoa = '{0}'", maKhoa.Replace("'", "''"));
            if (!string.IsNullOrEmpty(excludeMaKhoa))
            {
                sql += string.Format(" and maKhoa != '{0}'", excludeMaKhoa.Replace("'", "''"));
            }
            
            DataTable dt = ketNoi.Excute(sql);
            return Convert.ToInt32(dt.Rows[0][0]) > 0;
        }

        // Quản lý Ngành
        public DataTable LayTatCaNganh()
        {
            string sql = @"select n.maNganh, n.tenNganh, n.maKhoa, k.tenKhoa
                          from Nganh n
                          inner join Khoa k on n.maKhoa = k.maKhoa
                          order by n.maNganh";
            return ketNoi.Excute(sql);
        }

        public bool ThemNganh(DTO_Nganh nganh)
        {
            string sql = string.Format("insert into Nganh(maNganh, tenNganh, maKhoa) values('{0}', N'{1}', '{2}')",
                                       nganh.MaNganh.Replace("'", "''"),
                                       nganh.TenNganh.Replace("'", "''"),
                                       nganh.MaKhoa.Replace("'", "''"));
            return ketNoi.ExecuteNonQuery(sql) > 0;
        }

        public bool CapNhatNganh(DTO_Nganh nganh)
        {
            string sql = string.Format("update Nganh set tenNganh = N'{0}', maKhoa = '{1}' where maNganh = '{2}'",
                                       nganh.TenNganh.Replace("'", "''"),
                                       nganh.MaKhoa.Replace("'", "''"),
                                       nganh.MaNganh.Replace("'", "''"));
            return ketNoi.ExecuteNonQuery(sql) > 0;
        }

        public bool XoaNganh(string maNganh)
        {
            // Kiểm tra ràng buộc với bảng Lop
            string sqlCheck = string.Format("select count(*) from Lop where maNganh = '{0}'", maNganh.Replace("'", "''"));
            DataTable dt = ketNoi.Excute(sqlCheck);
            int count = Convert.ToInt32(dt.Rows[0][0]);
            
            if (count > 0)
            {
                return false; // Không thể xóa vì có lớp liên quan
            }

            string sql = string.Format("delete from Nganh where maNganh = '{0}'", maNganh.Replace("'", "''"));
            return ketNoi.ExecuteNonQuery(sql) > 0;
        }

        public bool KiemTraMaNganhTonTai(string maNganh, string excludeMaNganh = null)
        {
            string sql = string.Format("select count(*) from Nganh where maNganh = '{0}'", maNganh.Replace("'", "''"));
            if (!string.IsNullOrEmpty(excludeMaNganh))
            {
                sql += string.Format(" and maNganh != '{0}'", excludeMaNganh.Replace("'", "''"));
            }
            
            DataTable dt = ketNoi.Excute(sql);
            return Convert.ToInt32(dt.Rows[0][0]) > 0;
        }

        // Lấy danh sách khoa để fill vào ComboBox
        public DataTable LayDanhSachKhoa()
        {
            string sql = "select maKhoa, tenKhoa from Khoa order by tenKhoa";
            return ketNoi.Excute(sql);
        }
    }
}