using System;
using System.Drawing;
using System.Text;
using ZXing;
using ZXing.Common;
using ZXing.QrCode;

namespace QLSV.Utilities
{
    public class ThanhToanQRService
    {
        private readonly string _soTaiKhoan;
        private readonly string _tenTaiKhoan;
        private readonly string _tenNganHang;
        
        public ThanhToanQRService(string soTaiKhoan, string tenTaiKhoan, string tenNganHang)
        {
            _soTaiKhoan = soTaiKhoan;
            _tenTaiKhoan = tenTaiKhoan;
            _tenNganHang = tenNganHang;
        }
        
        /// <summary>
        /// Tạo mã QR chứa thông tin chuyển khoản
        /// </summary>
        public ThanhToanResult TaoQRChuyenKhoan(string maGiaoDich, decimal soTien, string noiDung)
        {
            try
            {
                // Tạo nội dung QR code theo chuẩn EMV QR của Napas
                // hoặc theo chuẩn đơn giản hơn chứa thông tin chuyển khoản
                string qrContent = TaoNoiDungChuyenKhoan(maGiaoDich, soTien, noiDung);
                
                // Tạo QR code
                Bitmap qrImage = TaoQRCode(qrContent, 300);
                
                return new ThanhToanResult
                {
                    ThanhCong = true,
                    MaQR = qrImage,
                    MaGiaoDich = maGiaoDich,
                    NoiDungQR = qrContent,
                    ThongBao = "Đã tạo mã QR chuyển khoản thành công"
                };
            }
            catch (Exception ex)
            {
                return new ThanhToanResult
                {
                    ThanhCong = false,
                    ThongBao = "Lỗi tạo mã QR: " + ex.Message
                };
            }
        }
        
        /// <summary>
        /// Tạo nội dung QR chuyển khoản
        /// </summary>
        private string TaoNoiDungChuyenKhoan(string maGiaoDich, decimal soTien, string noiDung)
        {
            // Format đơn giản: Thông tin chuyển khoản + số tiền + nội dung
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Ngân hàng: {_tenNganHang}");
            sb.AppendLine($"Số tài khoản: {_soTaiKhoan}");
            sb.AppendLine($"Tên tài khoản: {_tenTaiKhoan}");
            sb.AppendLine($"Số tiền: {soTien:N0} VND");
            sb.AppendLine($"Nội dung: {noiDung}");
            sb.AppendLine($"Mã giao dịch: {maGiaoDich}");
            
            return sb.ToString();
        }
        
        /// <summary>
        /// Tạo hình ảnh QR code từ nội dung
        /// </summary>
        private Bitmap TaoQRCode(string noiDung, int kichThuoc)
        {
            var barcodeWriter = new BarcodeWriter
            {
                Format = BarcodeFormat.QR_CODE,
                Options = new QrCodeEncodingOptions
                {
                    Width = kichThuoc,
                    Height = kichThuoc,
                    Margin = 1,
                    CharacterSet = "UTF-8",
                    ErrorCorrection = ZXing.QrCode.Internal.ErrorCorrectionLevel.M
                }
            };
            
            return barcodeWriter.Write(noiDung);
        }
        
        /// <summary>
        /// Tạo mã giao dịch duy nhất
        /// </summary>
        public static string TaoMaGiaoDich()
        {
            string timestamp = DateTime.Now.ToString("yyMMddHHmmss");
            string random = new Random().Next(1000, 9999).ToString();
            return $"HP{timestamp}{random}";
        }
        
        /// <summary>
        /// Giả lập xác nhận thanh toán (dùng cho demo)
        /// </summary>
        public bool GiaLapXacNhanThanhToan()
        {
            // Luôn trả về true cho mục đích demo
            return true;
        }
    }
    
    /// <summary>
    /// Kết quả tạo QR thanh toán
    /// </summary>
    public class ThanhToanResult
    {
        public bool ThanhCong { get; set; }
        public Bitmap MaQR { get; set; }
        public string MaGiaoDich { get; set; }
        public string NoiDungQR { get; set; }
        public string ThongBao { get; set; }
    }
}