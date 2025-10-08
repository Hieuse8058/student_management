using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QLSV.BLL;

namespace QLSV.GUI
{
    public partial class GUI_ThongTinChiTiet : Form
    {
        private BLL_NguoiDung bllNguoiDung;
        private int maNguoiDung;

        public GUI_ThongTinChiTiet(int maNguoiDung)
        {
            InitializeComponent();
            this.maNguoiDung = maNguoiDung;
            bllNguoiDung = new BLL_NguoiDung();
        }

        public GUI_ThongTinChiTiet()
        {
            InitializeComponent();
            bllNguoiDung = new BLL_NguoiDung();
        }

        private void GUI_ThongTinChiTiet_Load(object sender, EventArgs e)
        {
       
            // Load dữ liệu từ database
            LoadThongTinNguoiDung();
        }


        private void LoadThongTinNguoiDung()
        {
            try
            {
                // Lấy thông tin người dùng từ database
                DataTable dt = bllNguoiDung.LayThongTinNguoiDung(maNguoiDung);
                
                if (dt.Rows.Count > 0)
                {
                    // Hiển thị tên đăng nhập
                    txtTenDangNhap.Text = dt.Rows[0]["tenDangNhap"].ToString();
                    
                    // Hiển thị loại người dùng
                    txtLoaiNguoiDung.Text = dt.Rows[0]["tenLoai"].ToString().Trim();
                    
                    // Cập nhật title form
                    this.Text = $"Thông tin tài khoản - {dt.Rows[0]["tenLoai"].ToString().Trim()}";
                }
                else
                {
                    MessageBox.Show("Không tìm thấy thông tin người dùng!", "Lỗi", 
                                   MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải thông tin: {ex.Message}", "Lỗi", 
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
