using System;
using System.Data;
using QLSV.DTO;

namespace QLSV.DAL
{
    public class DAL_HocPhan
    {
        private KetNoiCSDL ketNoi;

        public DAL_HocPhan()
        {
            ketNoi = new KetNoiCSDL();
        }

        public DataTable LayTatCaMonHoc()
        {
            string sql = "select * from MonHoc order by maMonHoc";
            return ketNoi.Excute(sql);
        }

        public bool ThemMonHoc(DTO_MonHoc monHoc)
        {
            string sql = string.Format("insert into MonHoc(maMonHoc, tenMonHoc, soTinChi) values('{0}', N'{1}', {2})",
                                       monHoc.MaMonHoc.Replace("'", "''"),
                                       monHoc.TenMonHoc.Replace("'", "''"),
                                       monHoc.SoTinChi);
            return ketNoi.ExecuteNonQuery(sql) > 0;
        }

        public bool CapNhatMonHoc(DTO_MonHoc monHoc)
        {
            string sql = string.Format("update MonHoc set tenMonHoc = N'{0}', soTinChi = {1} where maMonHoc = '{2}'",
                                       monHoc.TenMonHoc.Replace("'", "''"),
                                       monHoc.SoTinChi,
                                       monHoc.MaMonHoc.Replace("'", "''"));
            return ketNoi.ExecuteNonQuery(sql) > 0;
        }

        public bool XoaMonHoc(string maMonHoc)
        {
            // Kiểm tra ràng buộc
            string sqlCheck = string.Format("select count(*) from HocPhan where maMonHoc = '{0}'", maMonHoc.Replace("'", "''"));
            DataTable dt = ketNoi.Excute(sqlCheck);
            if (Convert.ToInt32(dt.Rows[0][0]) > 0) return false;

            string sql = string.Format("delete from MonHoc where maMonHoc = '{0}'", maMonHoc.Replace("'", "''"));
            return ketNoi.ExecuteNonQuery(sql) > 0;
        }

        
        // Lấy TẤT CẢ học phần 
        public DataTable LayTatCaHocPhan()
        {
            string sql = @"
                select hp.maHocPhan, hp.maMonHoc, mh.tenMonHoc, 
                       hp.maGiangVien, gv.hoTen as tenGiangVien,
                       hp.phongHoc, hp.thoiGian, hp.maHocKy
                from HocPhan hp
                inner join MonHoc mh on hp.maMonHoc = mh.maMonHoc
                inner join GiangVien gv on hp.maGiangVien = gv.maGiangVien
                order by hp.maHocPhan";
            return ketNoi.Excute(sql);
        }

        // Lọc học phần theo học kỳ và năm học
        public DataTable LayHocPhanTheoKyVaNam(string tenHocKy, string tenNamHoc)
        {
            string sql = string.Format(@"
                select hp.maHocPhan, hp.maMonHoc, mh.tenMonHoc, 
                       hp.maGiangVien, gv.hoTen as tenGiangVien,
                       hp.phongHoc, hp.thoiGian, hp.maHocKy
                from HocPhan hp
                inner join MonHoc mh on hp.maMonHoc = mh.maMonHoc
                inner join GiangVien gv on hp.maGiangVien = gv.maGiangVien
                inner join HocKy hk on hp.maHocKy = hk.maHocKy
                where hk.tenHocKy = N'{0}' and hk.tenNamHoc = N'{1}'
                order by hp.maHocPhan",
                tenHocKy.Replace("'", "''"),
                tenNamHoc.Replace("'", "''"));
            return ketNoi.Excute(sql);
        }

        public bool ThemHocPhan(DTO_HocPhan hocPhan)
        {
            // Lấy maHocKy từ tenHocKy và tenNamHoc
            int maHocKy = LayMaHocKy(hocPhan.TenHocKy, hocPhan.TenNamHoc);
            if (maHocKy <= 0) return false;

            string sql = string.Format(@"insert into HocPhan(maMonHoc, maGiangVien, maHocKy, phongHoc, thoiGian) 
                                        values('{0}', {1}, {2}, N'{3}', N'{4}')",
                                        hocPhan.MaMonHoc.Replace("'", "''"),
                                        hocPhan.MaGiangVien,
                                        maHocKy,
                                        hocPhan.PhongHoc.Replace("'", "''"),
                                        hocPhan.ThoiGian.Replace("'", "''"));
            return ketNoi.ExecuteNonQuery(sql) > 0;
        }

        public bool CapNhatHocPhan(DTO_HocPhan hocPhan)
        {
            int maHocKy = LayMaHocKy(hocPhan.TenHocKy, hocPhan.TenNamHoc);
            if (maHocKy <= 0) return false;

            string sql = string.Format(@"update HocPhan set maMonHoc = '{0}', maGiangVien = {1}, 
                                        maHocKy = {2}, phongHoc = N'{3}', thoiGian = N'{4}' 
                                        where maHocPhan = {5}",
                                        hocPhan.MaMonHoc.Replace("'", "''"),
                                        hocPhan.MaGiangVien,
                                        maHocKy,
                                        hocPhan.PhongHoc.Replace("'", "''"),
                                        hocPhan.ThoiGian.Replace("'", "''"),
                                        hocPhan.MaHocPhan);
            return ketNoi.ExecuteNonQuery(sql) > 0;
        }

        public bool XoaHocPhan(int maHocPhan)
        {
            try
            {
                // Kiểm tra xem có sinh viên đăng ký học phần này không
                string sqlCheck = string.Format("SELECT COUNT(*) FROM DangKyHocPhan WHERE maHocPhan = {0}", maHocPhan);
                DataTable dt = ketNoi.Excute(sqlCheck);
                
                // Nếu có sinh viên đăng ký thì không cho xóa
                if (Convert.ToInt32(dt.Rows[0][0]) > 0)
                    return false;
                
                // Nếu không có đăng ký thì xóa học phần
                string sql = string.Format("DELETE FROM HocPhan WHERE maHocPhan = {0}", maHocPhan);
                return ketNoi.ExecuteNonQuery(sql) > 0;
            }
            catch
            {
                return false;
            }
        }

        private int LayMaHocKy(string tenHocKy, string tenNamHoc)
        {
            string sql = string.Format("select top 1 maHocKy from HocKy where tenHocKy = N'{0}' and tenNamHoc = N'{1}'",
                                       tenHocKy.Replace("'", "''"),
                                       tenNamHoc.Replace("'", "''"));
            DataTable dt = ketNoi.Excute(sql);
            if (dt.Rows.Count > 0)
                return Convert.ToInt32(dt.Rows[0][0]);
            return 0;
        }

        public DataTable LayDanhSachHocKy()
        {
            string sql = "select distinct tenHocKy from HocKy order by tenHocKy";
            return ketNoi.Excute(sql);
        }

        public DataTable LayDanhSachNamHoc()
        {
            string sql = "select distinct tenNamHoc from HocKy order by tenNamHoc desc";
            return ketNoi.Excute(sql);
        }

        public DataTable LayDanhSachGiangVien()
        {
            string sql = "select maGiangVien, hoTen from GiangVien order by hoTen";
            return ketNoi.Excute(sql);
        }
    }
}