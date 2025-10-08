using System;
using System.Data;
using System.Windows.Forms;
using QLSV.BLL;

namespace QLSV.GUI
{
    public partial class GUI_DoiMatKhau : Form
    {
        private BLL_NguoiDung bllNguoiDung;
        private int maNguoiDung;

        public GUI_DoiMatKhau(int maNguoiDung)
        {
            InitializeComponent();
            this.maNguoiDung = maNguoiDung;
            bllNguoiDung = new BLL_NguoiDung();
        }

        public GUI_DoiMatKhau()
        {
            InitializeComponent();
            bllNguoiDung = new BLL_NguoiDung();
        }

        private void GUI_DoiMatKhau_Load(object sender, EventArgs e)
        {
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            try
            {
                string matKhauCu = txtMatKhauCu.Text.Trim();
                string matKhauMoi = txtMatKhauMoi.Text.Trim();

                // Kiểm tra đầu vào
                if (string.IsNullOrEmpty(matKhauCu))
                {
                    MessageBox.Show("Vui lòng nhập mật khẩu cũ!", "Thông báo", 
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMatKhauCu.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(matKhauMoi))
                {
                    MessageBox.Show("Vui lòng nhập mật khẩu mới!", "Thông báo", 
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMatKhauMoi.Focus();
                    return;
                }

                // Kiểm tra mật khẩu mới không được giống mật khẩu cũ
                if (matKhauCu == matKhauMoi)
                {
                    MessageBox.Show("Mật khẩu mới phải khác mật khẩu cũ!", "Thông báo", 
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMatKhauMoi.Clear();
                    txtMatKhauMoi.Focus();
                    return;
                }

                // Kiểm tra mật khẩu cũ có đúng với mật khẩu trong database không
                if (!bllNguoiDung.KiemTraMatKhauCu(maNguoiDung, matKhauCu))
                {
                    MessageBox.Show("Mật khẩu cũ không đúng!", "Thông báo", 
                                   MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtMatKhauCu.Clear();
                    txtMatKhauCu.Focus();
                    return;
                }

                // Nếu mật khẩu cũ đúng, cập nhật mật khẩu mới vào database
                if (bllNguoiDung.DoiMatKhau(maNguoiDung, matKhauMoi))
                {
                    MessageBox.Show("Đổi mật khẩu thành công!", "Thành công", 
                                   MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    // Xóa các textbox
                    txtMatKhauCu.Clear();
                    txtMatKhauMoi.Clear();
                    
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Đổi mật khẩu thất bại! Vui lòng thử lại.", "Thất bại", 
                                   MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


    }
}


