using QLSV.GUI.SinhVien;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLSV.GUI
{
    public partial class GUI_SinhVien : Form
    {
        private int maNguoiDung;

        public GUI_SinhVien(int maNguoiDung)
        {
            InitializeComponent();
            this.maNguoiDung = maNguoiDung;
            panel_body.Enabled = true;
            
            // Đảm bảo form hiển thị đầy đủ ngay từ đầu
            InitializeFormSize();
            
        }

        public GUI_SinhVien()
        {
            InitializeComponent();
            panel_body.Enabled = true;
            InitializeFormSize();
        }

        private void InitializeFormSize()
        {
            int minFormWidth = 800;
            int minFormHeight = 600;
            
            this.MinimumSize = new Size(minFormWidth, minFormHeight);
            
            if (this.Width < minFormWidth || this.Height < minFormHeight)
            {
                this.Size = new Size(
                    Math.Max(this.Width, minFormWidth),
                    Math.Max(this.Height, minFormHeight)
                );
            }
        }

        private Form currentFormChild;

        private void OpenChildForm(Form childForm)
        {
            try
            {
                // Đóng form con cũ nếu có
                if (currentFormChild != null)
                {
                    currentFormChild.Close();
                    panel_body.Controls.Clear();
                }

                panel_body.Enabled = true;
                panel_body.Visible = true;

                currentFormChild = childForm;
                childForm.TopLevel = false;
                childForm.FormBorderStyle = FormBorderStyle.None;
                childForm.Dock = DockStyle.Fill;

                childForm.Enabled = true;
                childForm.Visible = true;

                // Điều chỉnh kích thước panel_body và form chính theo form con
                AdjustPanelAndFormSize(childForm);

                panel_body.Controls.Add(childForm);
                panel_body.Tag = childForm;

                childForm.Show();
                childForm.Focus();
                childForm.BringToFront();

                KichHoatTatCaControls(childForm);

                panel_body.Refresh();
                this.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở form con: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AdjustPanelAndFormSize(Form childForm)
        {
            int requiredPanelWidth = Math.Max(childForm.Width, 600);
            int requiredPanelHeight = Math.Max(childForm.Height, 600);

            panel_body.Size = new Size(requiredPanelWidth, requiredPanelHeight);

            int formWidth = panel_body.Left + requiredPanelWidth + 10;
            int formHeight = panel_body.Top + requiredPanelHeight + 10;

            formWidth = Math.Max(formWidth, this.MinimumSize.Width);
            formHeight = Math.Max(formHeight, this.MinimumSize.Height);

            this.Size = new Size(formWidth, formHeight);

            // Kiểm tra giới hạn màn hình
            Screen currentScreen = Screen.FromControl(this);
            int maxWidth = currentScreen.WorkingArea.Width - 50;
            int maxHeight = currentScreen.WorkingArea.Height - 50;

            if (this.Width > maxWidth)
            {
                this.Width = maxWidth;
                this.AutoScroll = true;
            }

            if (this.Height > maxHeight)
            {
                this.Height = maxHeight;
                this.AutoScroll = true;
            }
        }

        private void KichHoatTatCaControls(Control control)
        {
            control.Enabled = true;

            foreach (Control childControl in control.Controls)
            {
                childControl.Enabled = true;

                if (childControl.HasChildren)
                {
                    KichHoatTatCaControls(childControl);
                }
            }
        }

        private void btnDangkyMonHoc_Click(object sender, EventArgs e)
        {
            OpenChildForm(new SV_DangKyMonHoc(maNguoiDung));
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnTKB_Click(object sender, EventArgs e)
        {
            OpenChildForm(new SV_XemThoiKhoaBieu(maNguoiDung));
        }

        private void btnHocPhi_Click(object sender, EventArgs e)
        {
            OpenChildForm(new SV_ThanhToanHocPhi(maNguoiDung));
        }

        private void btnDiem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new SV_Diem(maNguoiDung));
        }

        private void btnThongTin_Click(object sender, EventArgs e)
        {
            try
            {
                GUI_ThongTinChiTiet formThongTin = new GUI_ThongTinChiTiet(maNguoiDung);
                formThongTin.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi mở form thông tin: {ex.Message}", "Lỗi", 
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            try
            {
                GUI_DoiMatKhau formDoiMatKhau = new GUI_DoiMatKhau(maNguoiDung);
                formDoiMatKhau.Show(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi mở form đổi mật khẩu: {ex.Message}", "Lỗi", 
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
