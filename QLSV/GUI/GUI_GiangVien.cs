using System;
using System.Data;
using System.Windows.Forms;
using QLSV.BLL;
using QLSV.DTO;

namespace QLSV.GUI
{
    public partial class GUI_GiangVien : Form
    {
        private BLL_HocKyNamHoc bllHocKyNamHoc;
        private BLL_DiemGiangVien bllDiemGiangVien;
        private int maGiangVien = 0;
        private string tenGiangVien = "";
        private int maNguoiDung = 0; // Thêm biến lưu mã người dùng
        private bool isDanhSachHocPhanMode = true; // true: hiển thị học phần, false: hiển thị điểm sinh viên
        private int currentMaHocPhan = 0; 

        public GUI_GiangVien(int maNguoiDung)
        {
            InitializeComponent();
            this.maNguoiDung = maNguoiDung; 
            bllHocKyNamHoc = new BLL_HocKyNamHoc();
            bllDiemGiangVien = new BLL_DiemGiangVien();

            LayThongTinGiangVien(maNguoiDung);
        }

        public GUI_GiangVien()
        {
            InitializeComponent();
            bllHocKyNamHoc = new BLL_HocKyNamHoc();
            bllDiemGiangVien = new BLL_DiemGiangVien();
        }

        private void GUI_GiangVien_Load(object sender, EventArgs e)
        {
            try
            {
                lbTenGiangVien.Text = tenGiangVien;

                LoadDanhSachHocKyNamHoc();

                ConfigureDataGridViewForHocPhan();

                HienAnCacNutCRUD(false);

                // Ẩn nút Xem danh sách và Quay lại ban đầu
                btnXemDanhSach.Visible = false;
                btnQuayLai.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LayThongTinGiangVien(int maNguoiDung)
        {
            DataTable dt = bllDiemGiangVien.LayThongTinGiangVien(maNguoiDung);
            if (dt.Rows.Count > 0)
            {
                maGiangVien = Convert.ToInt32(dt.Rows[0]["maGiangVien"]);
                tenGiangVien = dt.Rows[0]["hoTen"].ToString();
            }
            else
            {
                MessageBox.Show("Không tìm thấy thông tin giảng viên!", "Lỗi",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        private void LoadDanhSachHocKyNamHoc()
        {
            try
            {
                // Load học kỳ
                var dtHocKy = bllHocKyNamHoc.LayDanhSachHocKy();
                cbbHocKy.DataSource = dtHocKy;
                cbbHocKy.DisplayMember = "tenHocKy";
                cbbHocKy.ValueMember = "tenHocKy";

                // Load năm học
                var dtNamHoc = bllHocKyNamHoc.LayDanhSachNamHoc();
                cbbNamHoc.DataSource = dtNamHoc;
                cbbNamHoc.DisplayMember = "tenNamHoc";
                cbbNamHoc.ValueMember = "tenNamHoc";

                // Reset DataGridView
                dgvDiem.DataSource = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureDataGridViewForHocPhan()
        {
            dgvDiem.AutoGenerateColumns = false;
            dgvDiem.ReadOnly = true;
            dgvDiem.AllowUserToAddRows = false;
            dgvDiem.AllowUserToDeleteRows = false;
            dgvDiem.AllowUserToResizeRows = false;
            dgvDiem.MultiSelect = false;
            dgvDiem.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDiem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Xóa tất cả cột
            dgvDiem.Columns.Clear();


            // Thêm cột mã môn học
            dgvDiem.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colMaMonHoc",
                DataPropertyName = "maMonHoc",
                HeaderText = "Mã môn học",
                ReadOnly = true,
                FillWeight = 20
            });

            // Thêm cột tên môn học
            dgvDiem.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTenMonHoc",
                DataPropertyName = "tenMonHoc",
                HeaderText = "Tên môn học",
                ReadOnly = true,
                FillWeight = 35
            });

            // Thêm cột phòng học
            dgvDiem.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colPhongHoc",
                DataPropertyName = "phongHoc",
                HeaderText = "Phòng học",
                ReadOnly = true,
                FillWeight = 15
            });

            // Thêm cột thứ
            dgvDiem.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colThu",
                HeaderText = "Thứ",
                ReadOnly = true,
                FillWeight = 15
            });

            // Thêm cột buổi
            dgvDiem.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colBuoi",
                HeaderText = "Buổi",
                ReadOnly = true,
                FillWeight = 15
            });

            isDanhSachHocPhanMode = true;
        }

        private void ConfigureDataGridViewForDiem()
        {
            dgvDiem.AutoGenerateColumns = false;
            dgvDiem.ReadOnly = false;
            dgvDiem.AllowUserToAddRows = false;
            dgvDiem.AllowUserToDeleteRows = false;
            dgvDiem.AllowUserToResizeRows = false;
            dgvDiem.MultiSelect = false;
            dgvDiem.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDiem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Xóa tất cả cột
            dgvDiem.Columns.Clear();

            // Thêm cột mã sinh viên
            dgvDiem.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colMaSinhVien",
                DataPropertyName = "maSinhVien",
                HeaderText = "Mã sinh viên",
                ReadOnly = true,
                FillWeight = 15
            });

            // Thêm cột mã đăng ký (ẩn)
            dgvDiem.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colMaDangKy",
                DataPropertyName = "maDangKy",
                HeaderText = "Mã đăng ký",
                Visible = false
            });

            // Thêm cột tên sinh viên
            dgvDiem.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colHoTen",
                DataPropertyName = "hoTen",
                HeaderText = "Họ tên sinh viên",
                ReadOnly = true,
                FillWeight = 25
            });

            // Thêm cột thời gian
            dgvDiem.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colThoiGian",
                DataPropertyName = "thoiGian",
                HeaderText = "Thời gian",
                ReadOnly = true,
                FillWeight = 15
            });

            // Thêm cột phòng học
            dgvDiem.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colPhongHoc",
                DataPropertyName = "phongHoc",
                HeaderText = "Phòng học",
                ReadOnly = true,
                FillWeight = 10
            });

            // Thêm cột điểm quá trình
            dgvDiem.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDiemQT",
                DataPropertyName = "diemQT",
                HeaderText = "Điểm quá trình",
                ReadOnly = false,
                FillWeight = 10
            });

            // Thêm cột điểm thi
            dgvDiem.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDiemThi",
                DataPropertyName = "diemThi",
                HeaderText = "Điểm thi",
                ReadOnly = false,
                FillWeight = 10
            });

            // Thêm cột điểm tổng
            dgvDiem.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDiemTong",
                DataPropertyName = "diemTong",
                HeaderText = "Điểm tổng",
                ReadOnly = true,
                FillWeight = 10
            });

            isDanhSachHocPhanMode = false;
        }

        private void HienAnCacNutCRUD(bool hienThi)
        {
            btnLuu.Visible = hienThi;
            btnXoa.Visible = hienThi;
        }

        // Hàm tách thời gian thành thứ và buổi
        private void TachThoiGianChoDataGridView(DataTable dataTable)
        {
            foreach (DataRow row in dataTable.Rows)
            {
                string thoiGian = row["thoiGian"]?.ToString() ?? "";
                
                string thu = "";
                string buoi = "";
                
                if (!string.IsNullOrEmpty(thoiGian))
                {
                    // "Thứ 2 - Sáng" hoặc "Thứ 2, tiết 1-3"
                    if (thoiGian.Contains(" - "))
                    {
                        string[] parts = thoiGian.Split(new[] { " - " }, StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length >= 2)
                        {
                            thu = parts[0].Trim();
                            buoi = parts[1].Trim();
                        }
                    }
                    else if (thoiGian.Contains(","))
                    {
                        string[] parts = thoiGian.Split(',');
                        if (parts.Length >= 1)
                        {
                            thu = parts[0].Trim();
                            // Xử lý phần tiết thành buổi
                            if (parts.Length > 1)
                            {
                                string tiet = parts[1].Trim().ToLower();
                                if (tiet.Contains("1") || tiet.Contains("2") || tiet.Contains("3") || tiet.Contains("4") || tiet.Contains("5"))
                                    buoi = "Sáng";
                                else if (tiet.Contains("6") || tiet.Contains("7") || tiet.Contains("8") || tiet.Contains("9") || tiet.Contains("10"))
                                    buoi = "Chiều";
                                else
                                    buoi = "Tối";
                            }
                        }
                    }
                    else
                    {
                        thu = thoiGian;
                        buoi = "";
                    }
                }
                
                if (!dataTable.Columns.Contains("thu"))
                    dataTable.Columns.Add("thu", typeof(string));
                if (!dataTable.Columns.Contains("buoi"))
                    dataTable.Columns.Add("buoi", typeof(string));
                
                row["thu"] = thu;
                row["buoi"] = buoi;
            }
        }

        private void btnChon_Click(object sender, EventArgs e)
        {
            try
            {
                if (cbbHocKy.SelectedValue == null || cbbNamHoc.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn học kỳ và năm học!", "Thông báo",
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }


                string tenHocKy = cbbHocKy.SelectedValue.ToString();
                string tenNamHoc = cbbNamHoc.SelectedValue.ToString();

                // Lấy danh sách học phần của giảng viên trong học kỳ, năm học
                var dtHocPhan = bllDiemGiangVien.LayHocPhanTheoGiangVien(maGiangVien, tenHocKy, tenNamHoc);

                if (dtHocPhan == null || dtHocPhan.Rows.Count == 0)
                {
                    MessageBox.Show("Không có học phần nào trong học kỳ này!", "Thông báo",
                                   MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgvDiem.DataSource = null;
                    btnXemDanhSach.Visible = false;
                    btnQuayLai.Visible = false;
                    return;
                }

                ConfigureDataGridViewForHocPhan();

                TachThoiGianChoDataGridView(dtHocPhan);

                dgvDiem.DataSource = dtHocPhan;

                // Cập nhật dữ liệu cho cột thứ và buổi
                foreach (DataGridViewRow row in dgvDiem.Rows)
                {
                    if (row.DataBoundItem is DataRowView drv)
                    {
                        row.Cells["colThu"].Value = drv["thu"];
                        row.Cells["colBuoi"].Value = drv["buoi"];
                    }
                }

                // Ẩn các nút CRUD
                HienAnCacNutCRUD(false);

                btnXemDanhSach.Visible = true;
                btnQuayLai.Visible = false;

                // Reset mã học phần hiện tại
                currentMaHocPhan = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXemDanhSach_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvDiem.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn một học phần để xem danh sách sinh viên!");
                    return;
                }

                var row = dgvDiem.CurrentRow;
                
                if (row.DataBoundItem is DataRowView drv && drv.Row.Table.Columns.Contains("maHocPhan"))
                {
                    int maHocPhan = Convert.ToInt32(drv["maHocPhan"]);
                    currentMaHocPhan = maHocPhan; // Lưu mã học phần hiện tại

                    // Lấy danh sách sinh viên đăng ký học phần kèm điểm
                    var dtSinhVien = bllDiemGiangVien.LaySinhVienTheoHocPhan(maHocPhan);

                    if (dtSinhVien == null || dtSinhVien.Rows.Count == 0)
                    {
                        MessageBox.Show("Không có sinh viên nào đăng ký học phần này!", "Thông báo",
                                       MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    ConfigureDataGridViewForDiem();
                    dgvDiem.DataSource = dtSinhVien;

                    // Hiện các nút CRUD và nút Quay lại, ẩn nút Xem danh sách
                    HienAnCacNutCRUD(true);
                    btnXemDanhSach.Visible = false;
                    btnQuayLai.Visible = true;
                }
                else
                {
                    MessageBox.Show("Không tìm thấy thông tin học phần!", "Lỗi",
                                   MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            // Gọi lại hàm hiển thị học phần
            btnChon_Click(null, null);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                if (isDanhSachHocPhanMode)
                {
                    MessageBox.Show("Vui lòng chọn một học phần để nhập điểm!", "Thông báo",
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (dgvDiem.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để lưu!", "Thông báo",
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int soLuuThanhCong = 0;
                int tongSoSinhVien = dgvDiem.Rows.Count;

                foreach (DataGridViewRow row in dgvDiem.Rows)
                {
                    if (row.Cells["colMaDangKy"].Value == null) continue;

                    int maDangKy = Convert.ToInt32(row.Cells["colMaDangKy"].Value);

                    // Lấy giá trị điểm quá trình
                    decimal? diemQT = null;
                    if (row.Cells["colDiemQT"].Value != null && row.Cells["colDiemQT"].Value != DBNull.Value)
                    {
                        string diemQTStr = row.Cells["colDiemQT"].Value.ToString().Trim();
                        if (!string.IsNullOrEmpty(diemQTStr) && decimal.TryParse(diemQTStr, out decimal dqt))
                            diemQT = dqt;
                    }

                    // Lấy giá trị điểm thi
                    decimal? diemThi = null;
                    if (row.Cells["colDiemThi"].Value != null && row.Cells["colDiemThi"].Value != DBNull.Value)
                    {
                        string diemThiStr = row.Cells["colDiemThi"].Value.ToString().Trim();
                        if (!string.IsNullOrEmpty(diemThiStr) && decimal.TryParse(diemThiStr, out decimal dt))
                            diemThi = dt;
                    }

                    // Cập nhật điểm vào database
                    if (bllDiemGiangVien.CapNhatDiemSinhVien(maDangKy, diemQT, diemThi))
                        soLuuThanhCong++;
                }

                MessageBox.Show($"lưu thành công");

                // Tải lại dữ liệu sinh viên mà không quay về học phần
                ReloadCurrentStudentData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (isDanhSachHocPhanMode)
            {
                MessageBox.Show("Vui lòng chọn một học phần để cập nhật điểm!", "Thông báo",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ReloadCurrentStudentData();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (isDanhSachHocPhanMode)
                {
                    MessageBox.Show("Vui lòng chọn một học phần để xóa điểm!", "Thông báo",
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (dgvDiem.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn sinh viên cần xóa điểm!", "Thông báo",
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var row = dgvDiem.CurrentRow;
                string tenSinhVien = row.Cells["colHoTen"].Value?.ToString() ?? "sinh viên này";

                int maDangKy = Convert.ToInt32(row.Cells["colMaDangKy"].Value);

                if (bllDiemGiangVien.CapNhatDiemSinhVien(maDangKy, null, null))
                {
                    MessageBox.Show("Xóa điểm thành công!", "Thông báo",
                                   MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ReloadCurrentStudentData();
                }
                else
                {
                    MessageBox.Show("Xóa điểm thất bại!", "Lỗi",
                                   MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Tải lại dữ liệu sinh viên hiện tại
        private void ReloadCurrentStudentData()
        {
            if (currentMaHocPhan > 0)
            {
                // Lấy danh sách sinh viên đăng ký học phần kèm điểm mới nhất
                var dtSinhVien = bllDiemGiangVien.LaySinhVienTheoHocPhan(currentMaHocPhan);
                dgvDiem.DataSource = dtSinhVien;
            }
        }

        private void dgvDiem_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (isDanhSachHocPhanMode) return;

            // Kiểm tra điểm hợp lệ (0-10)
            if (dgvDiem.Columns.Contains("colDiemQT") && dgvDiem.Columns.Contains("colDiemThi") &&
                (e.ColumnIndex == dgvDiem.Columns["colDiemQT"].Index ||
                 e.ColumnIndex == dgvDiem.Columns["colDiemThi"].Index))
            {
                if (string.IsNullOrWhiteSpace(e.FormattedValue.ToString()))
                    return;

                if (!decimal.TryParse(e.FormattedValue.ToString(), out decimal diem) ||
                    diem < 0 || diem > 10)
                {
                    e.Cancel = true;
                    MessageBox.Show("Điểm phải là số từ 0 đến 10!", "Lỗi",
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void thôngTinChiTiếtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                GUI_ThongTinChiTiet formThongTin = new GUI_ThongTinChiTiet(maNguoiDung);
                formThongTin.Show(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi mở form thông tin: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void đổiMậtKhẩuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                GUI_DoiMatKhau formDoiMatKhau = new GUI_DoiMatKhau(maNguoiDung);
                formDoiMatKhau.Show(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi mở form đổi mật khẩu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}