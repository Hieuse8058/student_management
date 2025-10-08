using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QLSV.BLL;

namespace QLSV.GUI
{
    public partial class GV_Diem : Form
    {
        private BLL_Diem bllDiem;
        private string maSinhVienDuocChon = "";
        private string tenHocKyDuocChon = "";
        private string tenNamHocDuocChon = "";

        public GV_Diem()
        {
            InitializeComponent();
            bllDiem = new BLL_Diem();
        }

        private void GV_Diem_Load(object sender, EventArgs e)
        {
            try
            {
                TaiDanhSachHocKyVaNamHoc();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu");
            }
        }


        private void TaiDanhSachHocKyVaNamHoc()
        {
            var dtKy = bllDiem.LayDanhSachTenHocKy();
            cbbHocKy.DataSource = dtKy;
            cbbHocKy.DisplayMember = "tenHocKy";
            cbbHocKy.ValueMember = "tenHocKy";
            if (cbbHocKy.Items.Count > 0) cbbHocKy.SelectedIndex = 0;

            var dtNam = bllDiem.LayDanhSachNamHoc();
            cbbNamHoc.DataSource = dtNam;
            cbbNamHoc.DisplayMember = "tenNamHoc";
            cbbNamHoc.ValueMember = "tenNamHoc";
            if (cbbNamHoc.Items.Count > 0) cbbNamHoc.SelectedIndex = 0;
        }

        private void btnChon_Click(object sender, EventArgs e)
        {
            if (cbbHocKy.SelectedValue == null || cbbNamHoc.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn học kỳ và năm học!");
                return;
            }

            tenHocKyDuocChon = cbbHocKy.SelectedValue.ToString();
            tenNamHocDuocChon = cbbNamHoc.SelectedValue.ToString();

            TaiDanhSachSinhVien();
        }

        private void TaiDanhSachSinhVien()
        {
            var dt = bllDiem.LayBangDiemTheoKyVaNam(tenHocKyDuocChon, tenNamHocDuocChon);
            dgvDiem.DataSource = dt;

            // Sử dụng cấu hình bình thường
            CauHinhDataGridViewThuong();
            // Reset màu về mặc định
            DatLaiMauCacDong();
        }

        private void CauHinhDataGridViewThuong()
        {
            if (dgvDiem.Columns.Count > 0)
            {
                dgvDiem.Columns["maSinhVien"].HeaderText = "MSSV";
                dgvDiem.Columns["tenSinhVien"].HeaderText = "Tên sinh viên";
                dgvDiem.Columns["diemTong"].HeaderText = "Điểm tổng kết";
                
                // Hiển thị hệ 4 và kết quả cho form bình thường
                if (dgvDiem.Columns.Contains("he4"))
                {
                    dgvDiem.Columns["he4"].HeaderText = "Hệ 4";
                    dgvDiem.Columns["he4"].Visible = true;
                    dgvDiem.Columns["he4"].ReadOnly = true;
                }
                
                if (dgvDiem.Columns.Contains("ketQua"))
                {
                    dgvDiem.Columns["ketQua"].HeaderText = "Kết quả";
                    dgvDiem.Columns["ketQua"].Visible = true;
                    dgvDiem.Columns["ketQua"].ReadOnly = true;
                }
                
                dgvDiem.Columns["diemRenLuyen"].HeaderText = "Điểm rèn luyện";

                // Ẩn các cột không cần thiết
                if (dgvDiem.Columns.Contains("email"))
                    dgvDiem.Columns["email"].Visible = false;
                    
                // Ẩn các cột học bổng nếu có
                if (dgvDiem.Columns.Contains("loaiHocBong"))
                    dgvDiem.Columns["loaiHocBong"].Visible = false;
                if (dgvDiem.Columns.Contains("soTienHocBong"))
                    dgvDiem.Columns["soTienHocBong"].Visible = false;
                if (dgvDiem.Columns.Contains("tongHocPhi"))
                    dgvDiem.Columns["tongHocPhi"].Visible = false;

                // Chỉ cho phép chỉnh sửa cột điểm rèn luyện
                foreach (DataGridViewColumn col in dgvDiem.Columns)
                {
                    if (col.Name == "diemRenLuyen")
                        col.ReadOnly = false;
                    else
                        col.ReadOnly = true;
                }
            }
        }

        // Thêm phương thức mới cho cấu hình học bổng
        private void CauHinhDataGridViewHocBong()
        {
            if (dgvDiem.Columns.Count > 0)
            {
                dgvDiem.Columns["maSinhVien"].HeaderText = "MSSV";
                dgvDiem.Columns["tenSinhVien"].HeaderText = "Tên sinh viên";
                dgvDiem.Columns["diemTong"].HeaderText = "Điểm tổng kết";
                dgvDiem.Columns["diemRenLuyen"].HeaderText = "Điểm rèn luyện";

                // Ẩn các cột không cần thiết cho học bổng
                if (dgvDiem.Columns.Contains("he4"))
                    dgvDiem.Columns["he4"].Visible = false;
                if (dgvDiem.Columns.Contains("ketQua"))
                    dgvDiem.Columns["ketQua"].Visible = false;
                if (dgvDiem.Columns.Contains("email"))
                    dgvDiem.Columns["email"].Visible = false;

                // Hiển thị và cấu hình các cột học bổng
                if (dgvDiem.Columns.Contains("loaiHocBong"))
                {
                    dgvDiem.Columns["loaiHocBong"].HeaderText = "Loại học bổng";
                    dgvDiem.Columns["loaiHocBong"].Visible = true;
                    dgvDiem.Columns["loaiHocBong"].ReadOnly = true;
                }
                
                if (dgvDiem.Columns.Contains("soTienHocBong"))
                {
                    dgvDiem.Columns["soTienHocBong"].HeaderText = "Số tiền (VNĐ)";
                    dgvDiem.Columns["soTienHocBong"].Visible = true;
                    dgvDiem.Columns["soTienHocBong"].ReadOnly = true;
                    dgvDiem.Columns["soTienHocBong"].DefaultCellStyle.Format = "N0";
                }
                
                if (dgvDiem.Columns.Contains("tongHocPhi"))
                {
                    dgvDiem.Columns["tongHocPhi"].HeaderText = "Tổng học phí (VNĐ)";
                    dgvDiem.Columns["tongHocPhi"].Visible = true;
                    dgvDiem.Columns["tongHocPhi"].ReadOnly = true;
                    dgvDiem.Columns["tongHocPhi"].DefaultCellStyle.Format = "N0";
                }

                // Chỉ cho phép chỉnh sửa cột điểm rèn luyện
                foreach (DataGridViewColumn col in dgvDiem.Columns)
                {
                    if (col.Name == "diemRenLuyen")
                        col.ReadOnly = false;
                    else
                        col.ReadOnly = true;
                }
            }
        }

        private void CauHinhDataGridViewChoMonRot()
        {
            if (dgvDiem.Columns.Count > 0)
            {
                dgvDiem.Columns["maSinhVien"].HeaderText = "Mã SV";
                dgvDiem.Columns["tenSinhVien"].HeaderText = "Tên sinh viên";
                dgvDiem.Columns["tenMonHoc"].HeaderText = "Môn học";
                dgvDiem.Columns["diemQT"].HeaderText = "Điểm QT";
                dgvDiem.Columns["diemThi"].HeaderText = "Điểm thi";
                dgvDiem.Columns["diemTong"].HeaderText = "Điểm tổng";
                dgvDiem.Columns["soTinChi"].HeaderText = "Tín chỉ";

                // Ẩn
                if (dgvDiem.Columns.Contains("email"))
                    dgvDiem.Columns["email"].Visible = false;
                if (dgvDiem.Columns.Contains("he4"))
                    dgvDiem.Columns["he4"].Visible = false;
                if (dgvDiem.Columns.Contains("ketQua"))
                    dgvDiem.Columns["ketQua"].Visible = false;

                // Tất cả cột đều readonly
                foreach (DataGridViewColumn col in dgvDiem.Columns)
                {
                    col.ReadOnly = true;
                }
            }
        }

        private void dgvDiem_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvDiem.Rows.Count)
            {
                DataGridViewRow row = dgvDiem.Rows[e.RowIndex];
                maSinhVienDuocChon = row.Cells["maSinhVien"].Value?.ToString() ?? "";
            }
        }

        private void dgvDiem_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            // Kiểm tra khi người dùng nhập điểm rèn luyện
            if (dgvDiem.Columns[e.ColumnIndex].Name == "diemRenLuyen")
            {
                string value = e.FormattedValue.ToString().Trim();
                
                if (string.IsNullOrEmpty(value))
                {
                    return;
                }

                // Kiểm tra nếu là số hợp lệ
                if (!int.TryParse(value, out int diem))
                {
                    MessageBox.Show("Nhập sai!");
                    e.Cancel = true;
                    return;
                }

                if (diem < 0 || diem > 100)
                {
                    MessageBox.Show("Nhập sai!");
                    e.Cancel = true;
                }
            }
        }

        private void btnLuuDiem_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(maSinhVienDuocChon))
                {
                    MessageBox.Show("Vui lòng chọn sinh viên");
                    return;
                }

                if (string.IsNullOrWhiteSpace(tenHocKyDuocChon) || string.IsNullOrWhiteSpace(tenNamHocDuocChon))
                {
                    MessageBox.Show("Vui lòng chọn học kỳ và năm học!");
                    return;
                }

                // Lấy điểm rèn luyện từ dòng được chọn
                DataGridViewRow dongDuocChon = null;
                foreach (DataGridViewRow row in dgvDiem.Rows)
                {
                    if (row.Cells["maSinhVien"].Value?.ToString() == maSinhVienDuocChon)
                    {
                        dongDuocChon = row;
                        break;
                    }
                }

                if (dongDuocChon == null)
                {
                    MessageBox.Show("Không tìm thấy sinh viên được chọn!");
                    return;
                }

                // Lấy giá trị điểm rèn luyện
                object giaTriDiemRenLuyen = dongDuocChon.Cells["diemRenLuyen"].Value;
                
                if (giaTriDiemRenLuyen == null || string.IsNullOrWhiteSpace(giaTriDiemRenLuyen.ToString()))
                {
                    giaTriDiemRenLuyen = null;
                }
                else
                {
                    // Kiểm tra giá trị hợp lệ
                    if (!int.TryParse(giaTriDiemRenLuyen.ToString(), out int diem))
                    {
                        MessageBox.Show("Điểm rèn luyện không hợp lệ!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (diem < 0 || diem > 100)
                    {
                        MessageBox.Show("Điểm rèn luyện phải từ 0 đến 100!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                // Cập nhật điểm rèn luyện
                bool ketQua = bllDiem.CapNhatDiemRenLuyen(maSinhVienDuocChon, tenHocKyDuocChon, tenNamHocDuocChon, giaTriDiemRenLuyen);

                if (ketQua)
                {
                    MessageBox.Show("Cập nhật điểm rèn luyện thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    // Refresh lại dữ liệu
                    TaiDanhSachSinhVien();
                }
                else
                {
                    MessageBox.Show("Cập nhật điểm rèn luyện thất bại!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHocBong_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tenHocKyDuocChon) || string.IsNullOrWhiteSpace(tenNamHocDuocChon))
                {
                    MessageBox.Show("Vui lòng chọn học kỳ và năm học trước!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var dt = bllDiem.LayDanhSachSinhVienHocBong(tenHocKyDuocChon, tenNamHocDuocChon);
                dgvDiem.DataSource = dt;

                CauHinhDataGridViewHocBong();

                foreach (DataGridViewRow row in dgvDiem.Rows)
                {
                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRot_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tenHocKyDuocChon) || string.IsNullOrWhiteSpace(tenNamHocDuocChon))
                {
                    MessageBox.Show("Vui lòng chọn học kỳ và năm học trước!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Lấy danh sách từng môn học bị rớt
                var dt = bllDiem.LayDanhSachMonHocRot(tenHocKyDuocChon, tenNamHocDuocChon);
                dgvDiem.DataSource = dt;

                CauHinhDataGridViewChoMonRot();

                foreach (DataGridViewRow row in dgvDiem.Rows)
                {
                    row.DefaultCellStyle.BackColor = Color.LightCoral;
                }

 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThongBao_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tenHocKyDuocChon) || string.IsNullOrWhiteSpace(tenNamHocDuocChon))
                {
                    MessageBox.Show("Vui lòng chọn học kỳ và năm học trước!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                    bool ketQua = bllDiem.GuiEmailThongBao(tenHocKyDuocChon, tenNamHocDuocChon, "hocbong");
                    
                    if (ketQua)
                    {
                        MessageBox.Show("Đã gửi thông báo học bổng thành công!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Không có sinh viên nào đủ điều kiện hoặc gửi email thất bại!", 
                                       "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
         
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi gửi email: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCanhCao_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tenHocKyDuocChon) || string.IsNullOrWhiteSpace(tenNamHocDuocChon))
                {
                    MessageBox.Show("Vui lòng chọn học kỳ và năm học trước!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                    bool ketQua = bllDiem.GuiEmailThongBao(tenHocKyDuocChon, tenNamHocDuocChon, "canhcao");

                if (ketQua)
                {
                    MessageBox.Show("Đã gửi cảnh cáo thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("gửi email thất bại!",
                                   "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi gửi email: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DatLaiMauCacDong()
        {
            // Reset màu về mặc định
            foreach (DataGridViewRow row in dgvDiem.Rows)
            {
                row.DefaultCellStyle.BackColor = Color.White;
            }
        }
    }
}
