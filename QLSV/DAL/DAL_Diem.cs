using System;
using System.Data;

namespace QLSV.DAL
{
    public class DAL_Diem
    {
        private KetNoiCSDL ketNoi;

        public DAL_Diem()
        {
            ketNoi = new KetNoiCSDL();
        }

        // Lấy danh sách học kỳ (distinct)
        public DataTable LayDanhSachTenHocKy()
        {
            string sql = "select distinct tenHocKy from HocKy order by tenHocKy";
            return ketNoi.Excute(sql);
        }

        // Lấy danh sách năm học (distinct)
        public DataTable LayDanhSachTenNamHoc()
        {
            string sql = "select distinct tenNamHoc from HocKy order by tenNamHoc";
            return ketNoi.Excute(sql);
        }

        // Lấy bảng điểm theo học kỳ và năm học
        public DataTable LayBangDiemTheoKyVaNam(string tenHocKy, string tenNamHoc)
        {
            string hocKy = (tenHocKy ?? "").Replace("'", "''");
            string namHoc = (tenNamHoc ?? "").Replace("'", "''");

            string sql = string.Format(@"
                WITH DiemHocPhan AS (
                    SELECT 
                        sv.maSinhVien, sv.hoTen,
                        dk.maHocPhan,
                        d.diemTong,
                        d.diemRenLuyen,
                        mh.soTinChi
                    FROM Diem d
                    INNER JOIN DangKyHocPhan dk ON d.maDangKy = dk.maDangKy
                    INNER JOIN SinhVien sv ON dk.maSinhVien = sv.maSinhVien
                    INNER JOIN HocPhan hp ON dk.maHocPhan = hp.maHocPhan
                    INNER JOIN MonHoc mh ON hp.maMonHoc = mh.maMonHoc
                    INNER JOIN HocKy hk ON hp.maHocKy = hk.maHocKy
                    WHERE hk.tenHocKy = N'{0}' AND hk.tenNamHoc = N'{1}'
                )
                SELECT 
                    maSinhVien,
                    hoTen as tenSinhVien,
                    CAST(SUM(diemTong * soTinChi) / SUM(soTinChi) AS DECIMAL(4,2)) as diemTong,
                    CAST(AVG(CAST(diemRenLuyen AS FLOAT)) AS INT) as diemRenLuyen
                FROM DiemHocPhan
                GROUP BY maSinhVien, hoTen
                ORDER BY maSinhVien", hocKy, namHoc);

            return ketNoi.Excute(sql);
        }

        // Cập nhật điểm rèn luyện cho sinh viên
        public bool CapNhatDiemRenLuyen(string maSinhVien, string tenHocKy, string tenNamHoc, object diemRenLuyen)
        {
            string hocKy = (tenHocKy ?? "").Replace("'", "''");
            string namHoc = (tenNamHoc ?? "").Replace("'", "''");
            string maSV = (maSinhVien ?? "").Replace("'", "''");

            string giaTriDiem = "NULL";
            if (diemRenLuyen != null && diemRenLuyen != DBNull.Value)
            {
                giaTriDiem = diemRenLuyen.ToString();
            }

            string sql = string.Format(@"
                update d 
                set diemRenLuyen = {0}
                from Diem d
                inner join DangKyHocPhan dk on d.maDangKy = dk.maDangKy
                inner join HocPhan hp on dk.maHocPhan = hp.maHocPhan
                inner join HocKy hk on hp.maHocKy = hk.maHocKy
                where dk.maSinhVien = N'{1}' 
                and hk.tenHocKy = N'{2}' 
                and hk.tenNamHoc = N'{3}'", giaTriDiem, maSV, hocKy, namHoc);

            try
            {
                int soHangBiAnhHuong = ketNoi.ExecuteNonQuery(sql);
                return soHangBiAnhHuong > 0;
            }
            catch
            {
                return false;
            }
        }

        // Lấy danh sách môn học bị rớt của sinh viên
        public DataTable LayDanhSachMonHocRot(string tenHocKy, string tenNamHoc)
        {
            string hocKy = (tenHocKy ?? "").Replace("'", "''");
            string namHoc = (tenNamHoc ?? "").Replace("'", "''");

            string sql = string.Format(@"
                SELECT 
                    sv.maSinhVien,
                    sv.hoTen as tenSinhVien,
                    sv.email,
                    mh.tenMonHoc,
                    d.diemQT,
                    d.diemThi,
                    d.diemTong,
                    mh.soTinChi
                FROM Diem d
                INNER JOIN DangKyHocPhan dk ON d.maDangKy = dk.maDangKy
                INNER JOIN SinhVien sv ON dk.maSinhVien = sv.maSinhVien
                INNER JOIN HocPhan hp ON dk.maHocPhan = hp.maHocPhan
                INNER JOIN MonHoc mh ON hp.maMonHoc = mh.maMonHoc
                INNER JOIN HocKy hk ON hp.maHocKy = hk.maHocKy
                WHERE hk.tenHocKy = N'{0}' AND hk.tenNamHoc = N'{1}'
                AND d.diemTong < 4.0
                ORDER BY sv.maSinhVien, mh.tenMonHoc", hocKy, namHoc);

            return ketNoi.Excute(sql);
        }

        /// Lấy điểm chi tiết theo môn học của sinh viên
        public DataTable LayDiemSinhVienTheoHocKy(string maSinhVien, int maHocKy)
        {
            string sql = $@"
                SELECT 
                    mh.maMonHoc,
                    mh.tenMonHoc,
                    d.diemQT,
                    d.diemThi,
                    d.diemTong
                FROM DangKyHocPhan dk
                INNER JOIN HocPhan hp ON dk.maHocPhan = hp.maHocPhan
                INNER JOIN MonHoc mh ON hp.maMonHoc = mh.maMonHoc
                LEFT JOIN Diem d ON dk.maDangKy = d.maDangKy
                WHERE dk.maSinhVien = '{maSinhVien.Replace("'", "''")}' 
                  AND hp.maHocKy = {maHocKy}
                ORDER BY mh.tenMonHoc";
            
            return ketNoi.Excute(sql);
        }

        /// Lấy chi tiết điểm từng môn của sinh viên để gửi email học bổng
        public DataTable LayChiTietDiemSinhVienHocBong(string tenHocKy, string tenNamHoc)
        {
            string hocKy = (tenHocKy ?? "").Replace("'", "''");
            string namHoc = (tenNamHoc ?? "").Replace("'", "''");

            string sql = string.Format(@"
                WITH SinhVienHocBong AS (
                    SELECT 
                        sv.maSinhVien, sv.hoTen, sv.email,
                        CAST(SUM(d.diemTong * mh.soTinChi) / SUM(mh.soTinChi) AS DECIMAL(4,2)) as diemTongKet,
                        CAST(AVG(CAST(d.diemRenLuyen AS FLOAT)) AS INT) as diemRenLuyen,
                        MIN(d.diemTong) as diemThapNhat
                    FROM Diem d
                    INNER JOIN DangKyHocPhan dk ON d.maDangKy = dk.maDangKy
                    INNER JOIN SinhVien sv ON dk.maSinhVien = sv.maSinhVien
                    INNER JOIN HocPhan hp ON dk.maHocPhan = hp.maHocPhan
                    INNER JOIN MonHoc mh ON hp.maMonHoc = mh.maMonHoc
                    INNER JOIN HocKy hk ON hp.maHocKy = hk.maHocKy
                    WHERE hk.tenHocKy = N'{0}' AND hk.tenNamHoc = N'{1}'
                    GROUP BY sv.maSinhVien, sv.hoTen, sv.email
                    HAVING MIN(d.diemTong) >= 5.0 
                    AND (CAST(SUM(d.diemTong * mh.soTinChi) / SUM(mh.soTinChi) AS DECIMAL(4,2)) > 9.0 
                         OR (CAST(SUM(d.diemTong * mh.soTinChi) / SUM(mh.soTinChi) AS DECIMAL(4,2)) BETWEEN 8.0 AND 9.0 
                             AND CAST(AVG(CAST(d.diemRenLuyen AS FLOAT)) AS INT) > 79))
                )
                SELECT 
                    sv.maSinhVien, sv.hoTen, sv.email, sv.diemTongKet, sv.diemRenLuyen,
                    mh.tenMonHoc, d.diemQT, d.diemThi, d.diemTong, mh.soTinChi
                FROM SinhVienHocBong sv
                INNER JOIN Diem d ON d.maDangKy IN (
                    SELECT dk.maDangKy FROM DangKyHocPhan dk 
                    INNER JOIN HocPhan hp ON dk.maHocPhan = hp.maHocPhan
                    INNER JOIN HocKy hk ON hp.maHocKy = hk.maHocKy
                    WHERE dk.maSinhVien = sv.maSinhVien 
                    AND hk.tenHocKy = N'{0}' AND hk.tenNamHoc = N'{1}'
                )
                INNER JOIN DangKyHocPhan dk2 ON d.maDangKy = dk2.maDangKy
                INNER JOIN HocPhan hp2 ON dk2.maHocPhan = hp2.maHocPhan
                INNER JOIN MonHoc mh ON hp2.maMonHoc = mh.maMonHoc
                ORDER BY sv.maSinhVien, mh.tenMonHoc", hocKy, namHoc);

            return ketNoi.Excute(sql);
        }

        /// Lấy chi tiết môn rớt của từng sinh viên để gửi email cảnh cáo
        public DataTable LayChiTietMonRotTheoSinhVien(string tenHocKy, string tenNamHoc)
        {
            string hocKy = (tenHocKy ?? "").Replace("'", "''");
            string namHoc = (tenNamHoc ?? "").Replace("'", "''");

            string sql = string.Format(@"
                SELECT 
                    sv.maSinhVien,
                    sv.hoTen,
                    sv.email,
                    mh.tenMonHoc,
                    d.diemQT,
                    d.diemThi,
                    d.diemTong,
                    mh.soTinChi
                FROM Diem d
                INNER JOIN DangKyHocPhan dk ON d.maDangKy = dk.maDangKy
                INNER JOIN SinhVien sv ON dk.maSinhVien = sv.maSinhVien
                INNER JOIN HocPhan hp ON dk.maHocPhan = hp.maHocPhan
                INNER JOIN MonHoc mh ON hp.maMonHoc = mh.maMonHoc
                INNER JOIN HocKy hk ON hp.maHocKy = hk.maHocKy
                WHERE hk.tenHocKy = N'{0}' AND hk.tenNamHoc = N'{1}'
                AND d.diemTong < 4.0
                ORDER BY sv.maSinhVien, mh.tenMonHoc", hocKy, namHoc);

            return ketNoi.Excute(sql);
        }

        /// Lấy danh sách sinh viên học bổng với thông tin chi tiết và tính toán học phí
        public DataTable LayDanhSachSinhVienHocBongChiTiet(string tenHocKy, string tenNamHoc)
        {
            string hocKy = (tenHocKy ?? "").Replace("'", "''");
            string namHoc = (tenNamHoc ?? "").Replace("'", "''");

            string sql = string.Format(@"
                WITH DiemHocPhan AS (
                    SELECT 
                        sv.maSinhVien, sv.hoTen, sv.email,
                        dk.maHocPhan,
                        d.diemTong,
                        d.diemRenLuyen,
                        mh.soTinChi
                    FROM Diem d
                    INNER JOIN DangKyHocPhan dk ON d.maDangKy = dk.maDangKy
                    INNER JOIN SinhVien sv ON dk.maSinhVien = sv.maSinhVien
                    INNER JOIN HocPhan hp ON dk.maHocPhan = hp.maHocPhan
                    INNER JOIN MonHoc mh ON hp.maMonHoc = mh.maMonHoc
                    INNER JOIN HocKy hk ON hp.maHocKy = hk.maHocKy
                    WHERE hk.tenHocKy = N'{0}' AND hk.tenNamHoc = N'{1}'
                ), 
                HocPhiTheoSinhVien AS (
                    SELECT 
                        sv.maSinhVien,
                        SUM(CASE 
                            WHEN mh.soTinChi = 4 THEN 4 * 850000
                            ELSE mh.soTinChi * 700000 
                        END) as tongHocPhi
                    FROM DangKyHocPhan dk
                    INNER JOIN SinhVien sv ON dk.maSinhVien = sv.maSinhVien
                    INNER JOIN HocPhan hp ON dk.maHocPhan = hp.maHocPhan
                    INNER JOIN MonHoc mh ON hp.maMonHoc = mh.maMonHoc
                    INNER JOIN HocKy hk ON hp.maHocKy = hk.maHocKy
                    WHERE hk.tenHocKy = N'{0}' AND hk.tenNamHoc = N'{1}'
                    GROUP BY sv.maSinhVien
                ),
                DiemTongKet AS (
                    SELECT 
                        maSinhVien,
                        hoTen as tenSinhVien,
                        email,
                        CAST(SUM(diemTong * soTinChi) / SUM(soTinChi) AS DECIMAL(4,2)) as diemTong,
                        CAST(AVG(CAST(diemRenLuyen AS FLOAT)) AS INT) as diemRenLuyen,
                        MIN(diemTong) as diemThapNhat
                    FROM DiemHocPhan
                    GROUP BY maSinhVien, hoTen, email
                )
                SELECT 
                    dt.maSinhVien, 
                    dt.tenSinhVien, 
                    dt.diemTong, 
                    dt.diemRenLuyen,
                    dt.email,
                    hp.tongHocPhi,
                    CASE 
                        WHEN dt.diemTong >= 9.0 THEN N'Xuất sắc'
                        WHEN dt.diemTong >= 8.0 AND dt.diemTong < 9.0 THEN N'Giỏi'
                        WHEN dt.diemTong >= 7.0 AND dt.diemTong < 8.0 THEN N'Khá'
                        ELSE N'Không đủ điều kiện'
                    END as loaiHocBong,
                    CASE 
                        WHEN dt.diemTong >= 9.0 THEN hp.tongHocPhi * 1.0
                        WHEN dt.diemTong >= 8.0 AND dt.diemTong < 9.0 THEN hp.tongHocPhi * 0.7
                        WHEN dt.diemTong >= 7.0 AND dt.diemTong < 8.0 THEN hp.tongHocPhi * 0.5
                        ELSE 0
                    END as soTienHocBong
                FROM DiemTongKet dt
                INNER JOIN HocPhiTheoSinhVien hp ON dt.maSinhVien = hp.maSinhVien
                WHERE dt.diemThapNhat >= 5.0 
                AND (dt.diemTong >= 7.0 AND dt.diemRenLuyen >= 80)
                ORDER BY dt.diemTong DESC, dt.maSinhVien", hocKy, namHoc);

            return ketNoi.Excute(sql);
        }
    }
}