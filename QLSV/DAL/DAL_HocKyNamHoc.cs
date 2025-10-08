using System;
using System.Data;

namespace QLSV.DAL
{
    /// Lớp DAL chung cho các thao tác với Học kỳ và Năm học
    public class DAL_HocKyNamHoc
    {
        private KetNoiCSDL ketNoi;

        public DAL_HocKyNamHoc()
        {
            ketNoi = new KetNoiCSDL();
        }

        /// Lấy danh sách tên học kỳ
        public DataTable LayDanhSachHocKy()
        {
            string sql = "SELECT DISTINCT tenHocKy FROM HocKy ORDER BY tenHocKy";
            return ketNoi.Excute(sql);
        }

        /// Lấy danh sách năm học
        public DataTable LayDanhSachNamHoc()
        {
            string sql = "SELECT DISTINCT tenNamHoc FROM HocKy ORDER BY tenNamHoc DESC";
            return ketNoi.Excute(sql);
        }

        /// Lấy mã học kỳ từ tên học kỳ và năm học
        public int LayMaHocKy(string tenHocKy, string tenNamHoc)
        {
            string sql = $"SELECT TOP 1 maHocKy FROM HocKy " +
                         $"WHERE tenHocKy = N'{tenHocKy.Replace("'", "''")}' " +
                         $"AND tenNamHoc = N'{tenNamHoc.Replace("'", "''")}'";

            DataTable dt = ketNoi.Excute(sql);
            if (dt.Rows.Count > 0)
                return Convert.ToInt32(dt.Rows[0][0]);
            return 0;
        }
    }
}