using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLSV.DAL
{
    public class DAL_HocPhi
    {
        private KetNoiCSDL ketNoi;

        public DAL_HocPhi()
        {
            ketNoi = new KetNoiCSDL();
        }

        /// Tạo bảng ThanhToanHocPhi nếu chưa tồn tại
        private void TaoBangThanhToanNeuChua()
        {
            try
            {
                // Kiểm tra bảng có tồn tại không
                string checkTableSql = @"
                    SELECT COUNT(*) 
                    FROM INFORMATION_SCHEMA.TABLES 
                    WHERE TABLE_NAME = 'ThanhToanHocPhi'";
                    
                DataTable dt = ketNoi.Excute(checkTableSql);
                int tableCount = Convert.ToInt32(dt.Rows[0][0]);
                
                if (tableCount == 0)
                {
                    // Tạo bảng mới với cột lưu danh sách môn học
                    string createTableSql = @"
                        CREATE TABLE ThanhToanHocPhi (
                            maThanhToan INT PRIMARY KEY IDENTITY(1,1),
                            maSinhVien NVARCHAR(50) NOT NULL,
                            maHocKy INT NOT NULL,
                            danhSachMonHoc NVARCHAR(MAX) NULL,
                            soTien DECIMAL(18,2) NULL,
                            ngayThanhToan DATETIME DEFAULT GETDATE(),
                            UNIQUE(maSinhVien, maHocKy),
                            FOREIGN KEY (maSinhVien) REFERENCES SinhVien(maSinhVien),
                            FOREIGN KEY (maHocKy) REFERENCES HocKy(maHocKy)
                        )";
                    
                    ketNoi.ExecuteNonQuery(createTableSql);
                }
                else
                {
                    // Kiểm tra và thêm cột mới nếu chưa có
                    string checkColumnSql = @"
                        SELECT COUNT(*) 
                        FROM INFORMATION_SCHEMA.COLUMNS 
                        WHERE TABLE_NAME = 'ThanhToanHocPhi' 
                        AND COLUMN_NAME = 'danhSachMonHoc'";
                        
                    DataTable dtColumn = ketNoi.Excute(checkColumnSql);
                    int columnCount = Convert.ToInt32(dtColumn.Rows[0][0]);
                    
                    if (columnCount == 0)
                    {
                        string addColumnSql = @"
                            ALTER TABLE ThanhToanHocPhi 
                            ADD danhSachMonHoc NVARCHAR(MAX) NULL,
                                soTien DECIMAL(18,2) NULL";
                        ketNoi.ExecuteNonQuery(addColumnSql);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi tạo/cập nhật bảng ThanhToanHocPhi: {ex.Message}");
            }
        }

        /// Kiểm tra sinh viên đã thanh toán học phí trong học kỳ hay chưa
        public bool KiemTraDaThanhToan(string maSinhVien, int maHocKy)
        {
            try
            {
                TaoBangThanhToanNeuChua();
                
                string sql = $@"
                    SELECT COUNT(*) 
                    FROM ThanhToanHocPhi 
                    WHERE maSinhVien = '{maSinhVien}' AND maHocKy = {maHocKy}";

                DataTable dt = ketNoi.Excute(sql);
                return Convert.ToInt32(dt.Rows[0][0]) > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi kiểm tra thanh toán học phí: {ex.Message}");
                return false;
            }
        }

        /// Cập nhật trạng thái đã thanh toán học phí với danh sách môn học hiện tại
        public bool CapNhatThanhToanHocPhi(string maSinhVien, int maHocKy)
        {
            try
            {
                TaoBangThanhToanNeuChua();

                // Lấy danh sách môn học hiện tại của sinh viên
                string sqlLayMonHoc = $@"
                    SELECT mh.maMonHoc, mh.soTinChi
                    FROM DangKyHocPhan dk
                    INNER JOIN HocPhan hp ON dk.maHocPhan = hp.maHocPhan
                    INNER JOIN MonHoc mh ON hp.maMonHoc = mh.maMonHoc
                    WHERE dk.maSinhVien = '{maSinhVien}' AND hp.maHocKy = {maHocKy}
                    ORDER BY mh.maMonHoc";

                DataTable dtMonHoc = ketNoi.Excute(sqlLayMonHoc);
                
                // Tạo chuỗi mã môn học để lưu trữ
                List<string> danhSachMaMonHoc = new List<string>();
                decimal tongTien = 0;
                
                foreach (DataRow row in dtMonHoc.Rows)
                {
                    danhSachMaMonHoc.Add(row["maMonHoc"].ToString());
                    
                    // Tính tiền
                    int soTinChi = Convert.ToInt32(row["soTinChi"]);
                    decimal hocPhiMotTinChi = (soTinChi == 4) ? 850000 : 700000;
                    tongTien += soTinChi * hocPhiMotTinChi;
                }
                
                string danhSachMonHocString = string.Join(",", danhSachMaMonHoc);

                // Thêm hoặc cập nhật thông tin thanh toán
                string upsertSql = $@"
                    IF EXISTS (SELECT 1 FROM ThanhToanHocPhi WHERE maSinhVien = '{maSinhVien}' AND maHocKy = {maHocKy})
                    BEGIN
                        UPDATE ThanhToanHocPhi 
                        SET ngayThanhToan = GETDATE(),
                            danhSachMonHoc = N'{danhSachMonHocString}',
                            soTien = {tongTien}
                        WHERE maSinhVien = '{maSinhVien}' AND maHocKy = {maHocKy}
                    END
                    ELSE
                    BEGIN
                        INSERT INTO ThanhToanHocPhi (maSinhVien, maHocKy, danhSachMonHoc, soTien)
                        VALUES ('{maSinhVien}', {maHocKy}, N'{danhSachMonHocString}', {tongTien})
                    END";

                return ketNoi.ExecuteNonQuery(upsertSql) >= 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi cập nhật thanh toán học phí: {ex.Message}");
                return false;
            }
        }
        
        /// Hủy trạng thái thanh toán học phí
        public bool HuyThanhToanHocPhi(string maSinhVien, int maHocKy)
        {
            try
            {
                TaoBangThanhToanNeuChua();

                string deleteSql = $@"
                    DELETE FROM ThanhToanHocPhi 
                    WHERE maSinhVien = '{maSinhVien}' AND maHocKy = {maHocKy}";

                return ketNoi.ExecuteNonQuery(deleteSql) >= 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi hủy thanh toán học phí: {ex.Message}");
                return false;
            }
        }

    }
}