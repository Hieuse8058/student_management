using System;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Mail;
using QLSV.DAL;

namespace QLSV.BLL
{
    public class BLL_Diem
    {
        private DAL_Diem dal;

        public BLL_Diem()
        {
            dal = new DAL_Diem();
        }

        public DataTable LayDanhSachTenHocKy()
        {
            return dal.LayDanhSachTenHocKy();
        }

        public DataTable LayDanhSachNamHoc()
        {
            return dal.LayDanhSachTenNamHoc();
        }

        // Lấy danh sách sinh viên đủ điều kiện học bổng với thông tin chi tiết (cho nút học bổng)
        public DataTable LayDanhSachSinhVienHocBong(string tenHocKy, string tenNamHoc)
        {
            if (string.IsNullOrWhiteSpace(tenHocKy) || string.IsNullOrWhiteSpace(tenNamHoc))
            {
                return new DataTable();
            }

            // Trả về trực tiếp dữ liệu từ DAL mà không thêm cột hệ 4 và kết quả
            var danhSachSinhVien = dal.LayDanhSachSinhVienHocBongChiTiet(tenHocKy, tenNamHoc);

            return danhSachSinhVien;
        }

        // Khôi phục phương thức LayBangDiemTheoKyVaNam với logic hệ 4 và kết quả
        public DataTable LayBangDiemTheoKyVaNam(string tenHocKy, string tenNamHoc)
        {
            var bangDiem = dal.LayBangDiemTheoKyVaNam(tenHocKy, tenNamHoc);

            // Thêm cột hệ 4 và kết quả cho form bình thường
            if (!bangDiem.Columns.Contains("he4"))
                bangDiem.Columns.Add("he4", typeof(double));
            if (!bangDiem.Columns.Contains("ketQua"))
                bangDiem.Columns.Add("ketQua", typeof(string));

            foreach (DataRow dong in bangDiem.Rows)
            {
                if (dong["diemTong"] == DBNull.Value)
                {
                    dong["he4"] = DBNull.Value;
                    dong["ketQua"] = "";
                    continue;
                }

                double diemTong = Convert.ToDouble(dong["diemTong"]);
                double diemHe4 = TinhHe4(diemTong);
                string ketQuaXepLoai = XepLoaiTheoHe4(diemHe4);

                dong["he4"] = diemHe4;
                dong["ketQua"] = ketQuaXepLoai;
            }

            return bangDiem;
        }

        // Cập nhật điểm rèn luyện cho sinh viên
        public bool CapNhatDiemRenLuyen(string maSinhVien, string tenHocKy, string tenNamHoc, object diemRenLuyen)
        {
            // Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrWhiteSpace(maSinhVien) || 
                string.IsNullOrWhiteSpace(tenHocKy) || 
                string.IsNullOrWhiteSpace(tenNamHoc))
            {
                return false;
            }

            // Kiểm tra điểm rèn luyện hợp lệ nếu không phải NULL
            if (diemRenLuyen != null && diemRenLuyen != DBNull.Value)
            {
                if (!int.TryParse(diemRenLuyen.ToString(), out int diem))
                {
                    return false;
                }
                if (diem < 0 || diem > 100)
                {
                    return false;
                }
            }

            return dal.CapNhatDiemRenLuyen(maSinhVien, tenHocKy, tenNamHoc, diemRenLuyen);
        }


        // Lấy danh sách môn học bị rớt
        public DataTable LayDanhSachMonHocRot(string tenHocKy, string tenNamHoc)
        {
            if (string.IsNullOrWhiteSpace(tenHocKy) || string.IsNullOrWhiteSpace(tenNamHoc))
            {
                return new DataTable();
            }

            // Trả về dữ liệu từ DAL mà không thêm cột systemd và kết quả
            var danhSachMonRot = dal.LayDanhSachMonHocRot(tenHocKy, tenNamHoc);
            return danhSachMonRot;
        }

        // Gửi email thông báo hoặc cảnh cáo cho sinh viên với thông tin chi tiết
        public bool GuiEmailThongBao(string tenHocKy, string tenNamHoc, string loaiThongBao)
        {
            try
            {
                if (loaiThongBao == "hocbong")
                {
                    return GuiEmailHocBong(tenHocKy, tenNamHoc);
                }
                else if (loaiThongBao == "canhcao")
                {
                    return GuiEmailCanhCao(tenHocKy, tenNamHoc);
                }
                
                return false;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Gửi email thông báo học bổng với chi tiết điểm từng môn và thông tin học bổng
        /// </summary>
        private bool GuiEmailHocBong(string tenHocKy, string tenNamHoc)
        {
            try
            {
                var dtChiTiet = dal.LayChiTietDiemSinhVienHocBong(tenHocKy, tenNamHoc);
                var dtHocBong = dal.LayDanhSachSinhVienHocBongChiTiet(tenHocKy, tenNamHoc);
                
                if (dtChiTiet.Rows.Count == 0)
                    return false;

                // Nhóm dữ liệu theo sinh viên
                var nhomTheoSinhVien = dtChiTiet.AsEnumerable()
                    .GroupBy(row => new {
                        MaSinhVien = row["maSinhVien"].ToString(),
                        HoTen = row["hoTen"].ToString(),
                        Email = row["email"].ToString(),
                        DiemTongKet = Convert.ToDouble(row["diemTongKet"]),
                        DiemRenLuyen = Convert.ToInt32(row["diemRenLuyen"])
                    });

                int soEmailDaGui = 0;
                foreach (var nhom in nhomTheoSinhVien)
                {
                    if (string.IsNullOrWhiteSpace(nhom.Key.Email))
                        continue;

                    // Lấy thông tin học bổng từ dtHocBong
                    var thongTinHocBong = dtHocBong.AsEnumerable()
                        .FirstOrDefault(row => row["maSinhVien"].ToString() == nhom.Key.MaSinhVien);

                    if (thongTinHocBong == null) continue;

                    string loaiHocBong = thongTinHocBong["loaiHocBong"].ToString();
                    decimal soTienHocBong = Convert.ToDecimal(thongTinHocBong["soTienHocBong"]);
                    decimal tongHocPhi = Convert.ToDecimal(thongTinHocBong["tongHocPhi"]);
                    
                    // Tạo danh sách môn học và điểm
                    string danhSachMonHoc = "";
                    foreach (var row in nhom)
                    {
                        string tenMonHoc = row["tenMonHoc"].ToString();
                        double diemTong = Convert.ToDouble(row["diemTong"]);
                        double diemQT = row["diemQT"] == DBNull.Value ? 0 : Convert.ToDouble(row["diemQT"]);
                        double diemThi = row["diemThi"] == DBNull.Value ? 0 : Convert.ToDouble(row["diemThi"]);
                        
                        danhSachMonHoc += $"• {tenMonHoc}: QT={diemQT:F1}, CK={diemThi:F1}, Tổng={diemTong:F1}\n";
                    }

                    // Tính phần trăm học bổng
                    decimal phanTram = 0;
                    if (nhom.Key.DiemTongKet >= 9.0) phanTram = 100;
                    else if (nhom.Key.DiemTongKet >= 8.0) phanTram = 70;
                    else if (nhom.Key.DiemTongKet >= 7.0) phanTram = 50;

                    string tieuDe = $" Thông báo học bổng {loaiHocBong.ToUpper()}";
                    string noiDung = $"Kính gửi {nhom.Key.HoTen} (MSSV: {nhom.Key.MaSinhVien}),\n\n" +
                                   $"Chúc mừng! Bạn đã đạt học bổng {loaiHocBong} với thành tích xuất sắc:\n\n" +
                                   $" THÔNG TIN HỌC BỔNG:\n" +
                                   $"• Loại học bổng: {loaiHocBong}\n" +
                                   $"• Phần trăm miễn giảm: {phanTram}%\n" +
                                   $"• Tổng học phí học kỳ: {tongHocPhi:N0} VNĐ\n" +
                                   $"• Số tiền được miễn giảm: {soTienHocBong:N0} VNĐ\n" +
                                   $"• Số tiền cần đóng: {(tongHocPhi - soTienHocBong):N0} VNĐ\n\n" +
                                   $" BẢNG ĐIỂM CHI TIẾT:\n{danhSachMonHoc}\n" +
                                   $" TỔNG KẾT:\n" +
                                   $"• Điểm trung bình tích lũy: {nhom.Key.DiemTongKet:F2}/10\n" +
                                   $"• Điểm rèn luyện: {nhom.Key.DiemRenLuyen}/100\n" +
                                   $"• Học kỳ: {tenHocKy} - {tenNamHoc}\n\n" +
                                   $" Chúc mừng thành tích học tập tuyệt vời của bạn!\n" +
                                   $"Hãy tiếp tục phát huy và duy trì thành tích này.\n\n" +
                                   $"Trân trọng,\n" +
                                   $"Phòng Quản lý đào tạo\n" +
                                   $"Trường Đại học Mở TP.HCM";

                    if (GuiEmail(nhom.Key.Email, tieuDe, noiDung))
                    {
                        soEmailDaGui++;
                    }
                }

                return soEmailDaGui > 0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Gửi email cảnh cáo học tập với chi tiết môn rớt
        /// </summary>
        private bool GuiEmailCanhCao(string tenHocKy, string tenNamHoc)
        {
            try
            {
                var dtChiTiet = dal.LayChiTietMonRotTheoSinhVien(tenHocKy, tenNamHoc);
                
                if (dtChiTiet.Rows.Count == 0)
                    return false;

                // Nhóm dữ liệu theo sinh viên
                var nhomTheoSinhVien = dtChiTiet.AsEnumerable()
                    .GroupBy(row => new {
                        MaSinhVien = row["maSinhVien"].ToString(),
                        HoTen = row["hoTen"].ToString(),
                        Email = row["email"].ToString()
                    });

                int soEmailDaGui = 0;
                foreach (var nhom in nhomTheoSinhVien)
                {
                    if (string.IsNullOrWhiteSpace(nhom.Key.Email))
                        continue;

                    // Đếm số môn rớt và tạo danh sách chi tiết
                    int soMonRot = nhom.Count();
                    string danhSachMonRot = "";
                    
                    foreach (var row in nhom)
                    {
                        string tenMonHoc = row["tenMonHoc"].ToString();
                        double diemTong = Convert.ToDouble(row["diemTong"]);
                        double diemQT = row["diemQT"] == DBNull.Value ? 0 : Convert.ToDouble(row["diemQT"]);
                        double diemThi = row["diemThi"] == DBNull.Value ? 0 : Convert.ToDouble(row["diemThi"]);
                        
                        danhSachMonRot += $"• {tenMonHoc}: QT={diemQT:F1}, CK={diemThi:F1}, Tổng={diemTong:F1} (KHÔNG ĐẠT)\n";
                    }

                    string tieuDe = " Cảnh cáo học tập - Cần cải thiện kết quả";
                    string noiDung = $"Kính gửi {nhom.Key.HoTen} (MSSV: {nhom.Key.MaSinhVien}),\n\n" +
                                   $"Phòng Quản lý đào tạo thông báo về tình hình học tập của bạn:\n\n" +
                                   $" BẠN ĐÃ KHÔNG ĐẠT {soMonRot} MÔN HỌC:\n{danhSachMonRot}\n" +
                                   $" Học kỳ: {tenHocKy} - {tenNamHoc}\n\n" + 
                                   $"Vui lòng liên hệ Phòng Quản lý đào tạo để được hỗ trợ thêm.\n\n" +
                                   $"Trân trọng,\n" +
                                   $"Phòng Quản lý đào tạo\n" +
                                   $"Trường Đại học Mở TP.HCM";

                    if (GuiEmail(nhom.Key.Email, tieuDe, noiDung))
                    {
                        soEmailDaGui++;
                    }
                }

                return soEmailDaGui > 0;
            }
            catch
            {
                return false;
            }
        }

        // Phương thức gửi email
        private bool GuiEmail(string emailNhan, string tieuDe, string noiDung)
        {
            try
            {
                // Cấu hình email server
                string emailGui = "testercsdl@gmail.com";
                string matKhauEmail = "jwnj ioev xhjq rqwd";
                string mayServerSMTP = "smtp.gmail.com";
                int congSMTP = 587;

                using (MailMessage thongDienTu = new MailMessage())
                {
                    thongDienTu.From = new MailAddress(emailGui, "Phòng Quản lý đào tạo - Trường ĐH Mở TPHCM");
                    thongDienTu.To.Add(emailNhan);
                    thongDienTu.Subject = tieuDe;
                    thongDienTu.Body = noiDung;
                    thongDienTu.IsBodyHtml = false;

                    using (SmtpClient clientSMTP = new SmtpClient(mayServerSMTP, congSMTP))
                    {
                        clientSMTP.Credentials = new NetworkCredential(emailGui, matKhauEmail);
                        clientSMTP.EnableSsl = true;
                        clientSMTP.Send(thongDienTu);
                    }
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        // Quy tắc quy đổi hệ 4 theo khoảng điểm tổng
        private double TinhHe4(double diemTong)
        {
            if (diemTong < 1.0) return 0.0;
            if (diemTong < 4.0) return 1.0;      // D
            if (diemTong < 5.0) return 1.5;      // D+
            if (diemTong < 6.5) return 2.0;      // C
            if (diemTong < 7.0) return 2.5;      // C+
            if (diemTong < 8.0) return 3.0;      // B
            if (diemTong <= 8.5) return 3.5;     // B+
            return 4.0;                          // A
        }

        private string XepLoaiTheoHe4(double diemHe4)
        {
            switch (diemHe4)
            {
                case 1.0: return "D";
                case 1.5: return "D+";
                case 2.0: return "C";
                case 2.5: return "C+";
                case 3.0: return "B";
                case 3.5: return "B+";
                case 4.0: return "A";
                default: return diemHe4 <= 0 ? "F" : "";
            }
        }

        /// <summary>
        /// Lấy điểm chi tiết theo môn học của sinh viên
        /// </summary>
        public DataTable LayDiemSinhVienTheoHocKy(string maSinhVien, int maHocKy)
        {
            if (string.IsNullOrWhiteSpace(maSinhVien) || maHocKy <= 0)
                return new DataTable();
                
            return dal.LayDiemSinhVienTheoHocKy(maSinhVien, maHocKy);
        }

    }
}