using System;
using System.Data;
using System.Text.RegularExpressions;
using QLSV.DAL;
using QLSV.DTO;

namespace QLSV.BLL
{
    public class BLL_GiangVien
    {
        private DAL_GiangVien dalGiangVien;

        public BLL_GiangVien()
        {
            dalGiangVien = new DAL_GiangVien();
        }

        // Short names
        public DataTable LayGiangVien() => dalGiangVien.LayTatCaGiangVien_DonGian();
        public DataTable LayGiangVienTheoKhoa(string maKhoa) =>
            string.IsNullOrWhiteSpace(maKhoa) ? LayGiangVien() : dalGiangVien.LayGiangVienTheoMaKhoa_DonGian(maKhoa);
        public DataTable LayKhoa() => dalGiangVien.LayDanhSachKhoa();

        
        public bool ThemGiangVien(DTO_GiangVien giangVien)
        {
            // Only required: HoTen, MaKhoa
            if (string.IsNullOrWhiteSpace(giangVien.HoTen) ||
                string.IsNullOrWhiteSpace(giangVien.MaKhoa))
            {
                return false;
            }

            // Generate email if missing
            if (string.IsNullOrWhiteSpace(giangVien.Email))
            {
                giangVien.Email = GenerateUniqueEmailFromName(giangVien.HoTen);
            }
            else
            {
                // Normalize email spaces
                giangVien.Email = giangVien.Email.Trim();
                // If exists, fail early
                if (dalGiangVien.KiemTraEmailTonTai(giangVien.Email))
                    return false;
            }

            try
            {
                // Create login account with this email
                int maNguoiDung = dalGiangVien.TaoTaiKhoanGiangVien(giangVien.HoTen, giangVien.Email);
                if (maNguoiDung > 0)
                {
                    giangVien.MaNguoiDung = maNguoiDung;
                    return dalGiangVien.ThemGiangVien(giangVien);
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public bool CapNhatGiangVien(DTO_GiangVien giangVien)
        {
            if (giangVien.MaGiangVien <= 0 ||
                string.IsNullOrWhiteSpace(giangVien.HoTen) ||
                string.IsNullOrWhiteSpace(giangVien.MaKhoa))
            {
                return false;
            }

            // If email empty -> generate a unique one
            if (string.IsNullOrWhiteSpace(giangVien.Email))
            {
                giangVien.Email = GenerateUniqueEmailFromName(giangVien.HoTen, giangVien.MaGiangVien);
            }
            else
            {
                // Email duplicate check excluding current
                if (dalGiangVien.KiemTraEmailTonTai(giangVien.Email.Trim(), giangVien.MaGiangVien))
                {
                    // Try a unique variant based on name
                    giangVien.Email = GenerateUniqueEmailFromName(giangVien.HoTen, giangVien.MaGiangVien);
                }
            }

            return dalGiangVien.CapNhatGiangVien(giangVien);
        }

        public bool XoaGiangVien(int maGiangVien) => dalGiangVien.XoaGiangVien(maGiangVien);
  
        // Ensure unique by appending a number if needed (gvd@gmail.com, gvd1@gmail.com, ...)
        private string GenerateUniqueEmailFromName(string hoTen, int? excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(hoTen)) return "gv@gmail.com";

            var noDiacritics = ChuyenKhongDau(hoTen).Trim().ToLower();
            // split by whitespace
            var parts = Regex.Split(noDiacritics, "\\s+");
            var last = parts.Length > 0 ? parts[parts.Length - 1] : noDiacritics;
            // remove non-alphanumeric
            last = Regex.Replace(last, "[^a-z0-9]", "");
            if (string.IsNullOrEmpty(last)) last = "gv";

            var baseUser = "gv" + last; // e.g., "nguyễn mạnh an" -> "gvan"
            var email = baseUser + "@gmail.com";

            // Uniqueness check
            if (!dalGiangVien.KiemTraEmailTonTai(email, excludeId)) return email;

            int i = 1;
            while (true)
            {
                var candidate = baseUser + i + "@gmail.com";
                if (!dalGiangVien.KiemTraEmailTonTai(candidate, excludeId))
                    return candidate;
                i++;
            }
        }

        // Existing no-diacritics helper
        private static string ChuyenKhongDau(string text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            string[] arr1 = new string[] {
                "á","à","ả","ã","ạ","ă","ắ","ằ","ẳ","ẵ","ặ","â","ấ","ầ","ẩ","ẫ","ậ",
                "đ",
                "é","è","ẻ","ẽ","ẹ","ê","ế","ề","ể","ễ","ệ",
                "í","ì","ỉ","ĩ","ị",
                "ó","ò","ỏ","õ","ọ","ô","ố","ồ","ổ","ỗ","ộ","ơ","ớ","ờ","ở","ỡ","ợ",
                "ú","ù","ủ","ũ","ụ","ư","ứ","ừ","ử","ữ","ự",
                "ý","ỳ","ỷ","ỹ","ỵ"
            };
            string[] arr2 = new string[] {
                "a","a","a","a","a","a","a","a","a","a","a","a","a","a","a","a","a",
                "d",
                "e","e","e","e","e","e","e","e","e","e","e",
                "i","i","i","i","i",
                "o","o","o","o","o","o","o","o","o","o","o","o","o","o","o","o","o",
                "u","u","u","u","u","u","u","u","u","u","u",
                "y","y","y","y","y"
            };
            for (int i = 0; i < arr1.Length; i++)
            {
                text = text.Replace(arr1[i], arr2[i]);
                text = text.Replace(arr1[i].ToUpper(), arr2[i].ToUpper());
            }
            return text;
        }
    }
}