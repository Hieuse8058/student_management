using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QLSV.DTO;

namespace QLSV.DAL
{
    public class DAL_NguoiDung
    {
        private KetNoiCSDL ketNoi;

        public DAL_NguoiDung()
        {
            ketNoi = new KetNoiCSDL();
        }

        public DTO_NguoiDung KiemTraDangNhap(string tenDangNhap, string matKhau)
        {
            string sqlStr = string.Format("select nd.*, ln.tenLoai from NguoiDung nd " +
                                         "inner join LoaiNguoiDung ln on nd.maLoai = ln.maLoai " +
                                         "where nd.tenDangNhap = '{0}' and nd.matKhau = '{1}'", 
                                         tenDangNhap, matKhau);
            
            DataTable dt = ketNoi.Excute(sqlStr);
            
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new DTO_NguoiDung(
                    Convert.ToInt32(row["maNguoiDung"]),
                    Convert.ToInt32(row["maLoai"]),
                    row["tenNguoiDung"].ToString(),
                    row["tenDangNhap"].ToString(),
                    row["matKhau"].ToString(),
                    row["tenLoai"].ToString().Trim()
                );
            }
            
            return null;
        }


        // Lấy thông tin người dùng theo mã người dùng
        public DataTable LayThongTinNguoiDung(int maNguoiDung)
        {
            string sqlStr = string.Format("select nd.*, ln.tenLoai from NguoiDung nd " +
                                         "inner join LoaiNguoiDung ln on nd.maLoai = ln.maLoai " +
                                         "where nd.maNguoiDung = {0}", maNguoiDung);
            return ketNoi.Excute(sqlStr);
        }


        // Kiểm tra mật khẩu cũ có đúng không
        public bool KiemTraMatKhauCu(int maNguoiDung, string matKhauCu)
        {
            string sqlStr = string.Format("select count(*) from NguoiDung " +
                                         "where maNguoiDung = {0} and matKhau = '{1}'", 
                                         maNguoiDung, matKhauCu.Replace("'", "''"));
            
            DataTable dt = ketNoi.Excute(sqlStr);
            int count = Convert.ToInt32(dt.Rows[0][0]);
            return count > 0;
        }

        /// Đổi mật khẩu người dùng
        public bool DoiMatKhau(int maNguoiDung, string matKhauMoi)
        {
            string sqlStr = string.Format("update NguoiDung set matKhau = '{0}' " +
                                         "where maNguoiDung = {1}", 
                                         matKhauMoi.Replace("'", "''"), maNguoiDung);
            
            return ketNoi.ExecuteNonQuery(sqlStr) > 0;
        }
    }
}