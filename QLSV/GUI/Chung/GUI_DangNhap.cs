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
using QLSV.DTO;

namespace QLSV.GUI
{
    public partial class GUI_DangNhap : Form
    {
        private BLL_NguoiDung bllNguoiDung;

        public GUI_DangNhap()
        {
            InitializeComponent();
            bllNguoiDung = new BLL_NguoiDung();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txtUsername.Text.Trim();
            string matKhau = txtPass.Text.Trim();

            // Kiểm tra đầu vào
            if (string.IsNullOrEmpty(tenDangNhap) || string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!", "Thông báo", 
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Gọi BLL để kiểm tra đăng nhập
            DTO_NguoiDung nguoiDung = bllNguoiDung.DangNhapHeThong(tenDangNhap, matKhau);

            if (nguoiDung != null)
            {             
                // Làm sạch và chuẩn hóa chuỗi loại người dùng
                string loaiNguoiDung = nguoiDung.TenLoai.Trim().ToLower();

                // Đăng nhập thành công, mở form tương ứng với loại người dùng
                if (loaiNguoiDung.Contains("giáo vụ"))
                {
                    GUI_GiaoVu formGiaoVu = new GUI_GiaoVu();
                    this.Hide();
                    formGiaoVu.ShowDialog();
                    this.Show();
                }
                else if (loaiNguoiDung.Contains("giảng viên"))
                {
                    GUI_GiangVien formGiangVien = new GUI_GiangVien(nguoiDung.MaNguoiDung);
                    this.Hide();
                    formGiangVien.ShowDialog();
                    this.Show();
                }
                else if (loaiNguoiDung.Contains("sinh viên"))
                {
                    GUI_SinhVien formSinhVien = new GUI_SinhVien(nguoiDung.MaNguoiDung);
                    this.Hide();
                    formSinhVien.ShowDialog();
                    this.Show();
                }
                else
                {
                    MessageBox.Show($"Loại người dùng '{nguoiDung.TenLoai}' không được hỗ trợ!", 
                                   "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                // Xóa thông tin đăng nhập sau khi quay lại form đăng nhập
                txtUsername.Clear();
                txtPass.Clear();
            }
            else
            {
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", 
                               "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
