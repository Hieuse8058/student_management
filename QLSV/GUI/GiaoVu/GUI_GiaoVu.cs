using QLSV.GUI;
using QLSV.GUI.GiaoVu;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLSV
{
    public partial class GUI_GiaoVu : Form
    {
        public GUI_GiaoVu()
        {
            InitializeComponent();
            panel_body.Enabled = true;
        }
        
        private Form currentFormChild;
        
        private void OpenChildForm(Form childForm)
        {
            try
            {
                // Đảm bảo panel_body được kích hoạt
                panel_body.Enabled = true;
                panel_body.Visible = true;
                
                // Thiết lập form con mới
                currentFormChild = childForm;
                childForm.TopLevel = false;
                childForm.FormBorderStyle = FormBorderStyle.None;
                childForm.Dock = DockStyle.Fill;
                
                // Đảm bảo form con được kích hoạt
                childForm.Enabled = true;
                childForm.Visible = true;

                //// Điều chỉnh kích thước form chính
                DieuChinhKichThuocFormChinh(childForm);

                // Thêm form con vào panel_body
                panel_body.Controls.Add(childForm);
                panel_body.Tag = childForm;
                
                // Hiển thị form con
                childForm.Show();
                
                // Đảm bảo form con nhận được focus
                childForm.Focus();
                childForm.BringToFront();
                
                // Kích hoạt tất cả controls trong form con
                KichHoatTatCaControls(childForm);
                
                // Cập nhật giao diện
                panel_body.Refresh();
                this.Refresh();
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở form con: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
        
        private void DieuChinhKichThuocFormChinh(Form childForm)
        {
            int minWidth = panel_body.Left + childForm.PreferredSize.Width + 50;
            int minHeight = panel_body.Top + childForm.PreferredSize.Height + 50;
            
            // Đảm bảo form chính đủ lớn để hiển thị form con
            if (this.ClientSize.Width < minWidth || this.ClientSize.Height < minHeight)
            {
                this.ClientSize = new Size(
                    Math.Max(this.ClientSize.Width, minWidth),
                    Math.Max(this.ClientSize.Height, minHeight)
                );
            }
        }

        private void btnSinhVien_Click(object sender, EventArgs e)
        {
            OpenChildForm(new GV_SinhVien());
        }

        private void btnDiem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new GV_Diem());

        }

        private void btnGiangVien_Click(object sender, EventArgs e)
        {
            OpenChildForm(new GV_GiangVien());

        }

        private void btnHocPhan_Click(object sender, EventArgs e)
        {
            OpenChildForm(new GV_HocPhan());

        }

        private void btnLopHoc_Click(object sender, EventArgs e)
        {
            OpenChildForm(new GV_Lop());

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (currentFormChild != null)
            {
                currentFormChild.Close();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnKhoaNganh_Click(object sender, EventArgs e)
        {
            OpenChildForm(new GV_KhoaNganh());

        }
    }
}
