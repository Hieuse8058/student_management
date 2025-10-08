using System;
using System.Data;
using System.Windows.Forms;
using QLSV.BLL;
using QLSV.DTO;

namespace QLSV.GUI
{
    public partial class GV_HocPhan : Form
    {
        private BLL_HocPhan bllHocPhan;
        private bool laCheDoMonHoc = false; // Mặc định là chế độ học phần
        private const string TenCotMonHocCombo = "cbbTenMonHoc";
        private const string TenCotGiangVienCombo = "cbbTenGiangVien";
        private const string TenCotThuCombo = "cbbThu";
        private const string TenCotBuoiCombo = "cbbBuoi";

        public GV_HocPhan()
        {
            InitializeComponent();
            bllHocPhan = new BLL_HocPhan();
        }

        private void GV_HocPhan_Load(object sender, EventArgs e)
        {
            try
            {
                TaiDanhSachHocKyVaNamHoc();
                
                TaiTatCaHocPhan();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TaiDanhSachHocKyVaNamHoc()
        {
            try
            {
                var dtHocKy = bllHocPhan.LayDanhSachHocKy();
                if (dtHocKy != null && dtHocKy.Rows.Count > 0)
                {
                    cbbHocKy.DataSource = dtHocKy;
                    cbbHocKy.DisplayMember = "tenHocKy";
                    cbbHocKy.ValueMember = "tenHocKy";
                    cbbHocKy.SelectedIndex = 0;
                }

                var dtNamHoc = bllHocPhan.LayDanhSachNamHoc();
                if (dtNamHoc != null && dtNamHoc.Rows.Count > 0)
                {
                    cbbNamHoc.DataSource = dtNamHoc;
                    cbbNamHoc.DisplayMember = "tenNamHoc";
                    cbbNamHoc.ValueMember = "tenNamHoc";
                    cbbNamHoc.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải học kỳ/năm học: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void TaiTatCaHocPhan()
        {
            laCheDoMonHoc = false; // Chuyển về chế độ học phần
            var dt = bllHocPhan.LayTatCaHocPhan();
            dgvHocPhan.DataSource = dt;
            CauHinhCotChoHocPhan();
        }

        private void btnMonHoc_Click(object sender, EventArgs e)
        {
            try
            {
                laCheDoMonHoc = true;
                var dt = bllHocPhan.LayMonHoc();
                dgvHocPhan.DataSource = dt;
                CauHinhCotChoMonHoc();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải môn học: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

                laCheDoMonHoc = false;
                string tenHocKy = cbbHocKy.SelectedValue.ToString();
                string tenNamHoc = cbbNamHoc.SelectedValue.ToString();

                // Chỉ lọc học phần theo học kỳ,năm học khi nhấn nút Chọn
                var dt = bllHocPhan.LayHocPhanTheoKyVaNam(tenHocKy, tenNamHoc);
                dgvHocPhan.DataSource = dt;
                CauHinhCotChoHocPhan();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải học phần: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CauHinhCotChoMonHoc()
        {
            XoaCacCotComboBoxCu();
            if (dgvHocPhan.Columns.Count == 0) return;

            if (dgvHocPhan.Columns.Contains("maMonHoc"))
            {
                dgvHocPhan.Columns["maMonHoc"].HeaderText = "Mã môn học";
                dgvHocPhan.Columns["maMonHoc"].ReadOnly = false;
                dgvHocPhan.Columns["maMonHoc"].Visible = true;
            }
            if (dgvHocPhan.Columns.Contains("tenMonHoc"))
            {
                dgvHocPhan.Columns["tenMonHoc"].HeaderText = "Tên môn học";
                dgvHocPhan.Columns["tenMonHoc"].Visible = true;
            }
            if (dgvHocPhan.Columns.Contains("soTinChi"))
            {
                dgvHocPhan.Columns["soTinChi"].HeaderText = "Số tín chỉ";
                dgvHocPhan.Columns["soTinChi"].Visible = true;
            }
        }

        private void CauHinhCotChoHocPhan()
        {
            XoaCacCotComboBoxCu();
            if (dgvHocPhan.Columns.Count == 0) return;

            var anCot = new[] { "maMonHoc", "maGiangVien", "tenMonHoc", "tenGiangVien", "thoiGian", "maHocKy" };
            foreach (string ten in anCot)
            {
                if (dgvHocPhan.Columns.Contains(ten))
                    dgvHocPhan.Columns[ten].Visible = false;
            }

            if (dgvHocPhan.Columns.Contains("maHocPhan"))
                dgvHocPhan.Columns["maHocPhan"].Visible = false;

            if (dgvHocPhan.Columns.Contains("phongHoc"))
                dgvHocPhan.Columns["phongHoc"].HeaderText = "Phòng học";

            ThemCacCotComboBoxChoHocPhan();
        }

        private void XoaCacCotComboBoxCu()
        {
            var xoaCot = new[] { TenCotMonHocCombo, TenCotGiangVienCombo, TenCotThuCombo, TenCotBuoiCombo };
            foreach (string ten in xoaCot)
            {
                if (dgvHocPhan.Columns.Contains(ten))
                    dgvHocPhan.Columns.Remove(ten);
            }
        }

        private void ThemCacCotComboBoxChoHocPhan()
        {
            // ComboBox Môn học
            var dtMonHoc = bllHocPhan.LayMonHoc();
            var cotMonHoc = new DataGridViewComboBoxColumn
            {
                Name = TenCotMonHocCombo,
                HeaderText = "Môn học",
                DataSource = dtMonHoc,
                DisplayMember = "tenMonHoc",
                ValueMember = "maMonHoc",
                DataPropertyName = "maMonHoc"
            };
            dgvHocPhan.Columns.Insert(0, cotMonHoc);

            // ComboBox Giảng viên
            var dtGiangVien = bllHocPhan.LayDanhSachGiangVien();
            var cotGiangVien = new DataGridViewComboBoxColumn
            {
                Name = TenCotGiangVienCombo,
                HeaderText = "Giảng viên",
                DataSource = dtGiangVien,
                DisplayMember = "hoTen",
                ValueMember = "maGiangVien",
                DataPropertyName = "maGiangVien"
            };
            dgvHocPhan.Columns.Insert(1, cotGiangVien);

            // ComboBox Thứ
            var cotThu = new DataGridViewComboBoxColumn
            {
                Name = TenCotThuCombo,
                HeaderText = "Thứ"
            };
            cotThu.Items.AddRange("Thứ 2", "Thứ 3", "Thứ 4", "Thứ 5", "Thứ 6", "Thứ 7", "Chủ nhật");
            dgvHocPhan.Columns.Insert(3, cotThu);

            // ComboBox Buổi
            var cotBuoi = new DataGridViewComboBoxColumn
            {
                Name = TenCotBuoiCombo,
                HeaderText = "Buổi"
            };
            cotBuoi.Items.AddRange("Sáng", "Chiều");
            dgvHocPhan.Columns.Insert(4, cotBuoi);

            TachThoiGianChoGrid();

            // Sắp xếp thứ tự cột
            dgvHocPhan.Columns[TenCotMonHocCombo].DisplayIndex = 0;
            dgvHocPhan.Columns[TenCotGiangVienCombo].DisplayIndex = 1;
            dgvHocPhan.Columns["phongHoc"].DisplayIndex = 2;
            dgvHocPhan.Columns[TenCotThuCombo].DisplayIndex = 3;
            dgvHocPhan.Columns[TenCotBuoiCombo].DisplayIndex = 4;
        }

        private void TachThoiGianChoGrid()
        {
            foreach (DataGridViewRow dong in dgvHocPhan.Rows)
            {
                if (dong.IsNewRow) continue;

                var thoiGian = dong.Cells["thoiGian"]?.Value?.ToString();
                if (!string.IsNullOrWhiteSpace(thoiGian))
                {
                    var parts = thoiGian.Split(new[] { " - " }, StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length >= 2)
                    {
                        dong.Cells[TenCotThuCombo].Value = parts[0].Trim();
                        dong.Cells[TenCotBuoiCombo].Value = parts[1].Trim();
                    }
                }
            }
        }

        // CRUD
        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvHocPhan.CurrentRow == null) return;
                var dong = dgvHocPhan.CurrentRow;

                if (laCheDoMonHoc)
                {
                    // Thêm môn học
                    string maMonHoc = LayGiaTri(dong, "maMonHoc");
                    string tenMonHoc = LayGiaTri(dong, "tenMonHoc");
                    string soTinChiStr = LayGiaTri(dong, "soTinChi");

                    if (string.IsNullOrWhiteSpace(maMonHoc) || 
                        string.IsNullOrWhiteSpace(tenMonHoc) ||
                        !int.TryParse(soTinChiStr, out int soTinChi) || soTinChi <= 0)
                    {
                        MessageBox.Show("Vui lòng nhập đầy đủ thông tin môn học!", "Thông báo",
                                       MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var monHoc = new DTO_MonHoc(maMonHoc, tenMonHoc, soTinChi);
                    bool ketQua = bllHocPhan.ThemMonHoc(monHoc);

                    MessageBox.Show(ketQua ? "Thêm môn học thành công!" : "Thêm môn học thất bại!",
                                   "Kết quả", MessageBoxButtons.OK, ketQua ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                }
                else
                {
                    // Thêm học phần
                    if (cbbHocKy.SelectedValue == null || cbbNamHoc.SelectedValue == null)
                    {
                        MessageBox.Show("Vui lòng chọn học kỳ và năm học!", "Thông báo",
                                       MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string maMonHoc = dong.Cells[TenCotMonHocCombo].Value?.ToString();
                    string maGiangVienStr = dong.Cells[TenCotGiangVienCombo].Value?.ToString();
                    string phongHoc = LayGiaTri(dong, "phongHoc");
                    string thu = dong.Cells[TenCotThuCombo].Value?.ToString();
                    string buoi = dong.Cells[TenCotBuoiCombo].Value?.ToString();

                    if (string.IsNullOrWhiteSpace(maMonHoc) ||
                        !int.TryParse(maGiangVienStr, out int maGiangVien) ||
                        string.IsNullOrWhiteSpace(phongHoc) ||
                        string.IsNullOrWhiteSpace(thu) ||
                        string.IsNullOrWhiteSpace(buoi))
                    {
                        MessageBox.Show("Vui lòng nhập đầy đủ thông tin học phần!", "Thông báo",
                                       MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var hocPhan = new DTO_HocPhan
                    {
                        MaMonHoc = maMonHoc,
                        MaGiangVien = maGiangVien,
                        PhongHoc = phongHoc,
                        ThoiGian = $"{thu} - {buoi}",
                        TenHocKy = cbbHocKy.SelectedValue.ToString(),
                        TenNamHoc = cbbNamHoc.SelectedValue.ToString()
                    };

                    bool ketQua = bllHocPhan.ThemHocPhan(hocPhan);
                    MessageBox.Show(ketQua ? "Thêm học phần thành công!" : "Thêm học phần thất bại!",
                                   "Kết quả", MessageBoxButtons.OK, ketQua ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                }

                if (laCheDoMonHoc)
                    btnMonHoc_Click(null, null);
                else
                    TaiTatCaHocPhan();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvHocPhan.CurrentRow == null) return;
                var dong = dgvHocPhan.CurrentRow;

                if (laCheDoMonHoc)
                {
                    // Cập nhật môn học
                    string maMonHoc = LayGiaTri(dong, "maMonHoc");
                    string tenMonHoc = LayGiaTri(dong, "tenMonHoc");
                    string soTinChiStr = LayGiaTri(dong, "soTinChi");

                    if (string.IsNullOrWhiteSpace(maMonHoc) ||
                        string.IsNullOrWhiteSpace(tenMonHoc) ||
                        !int.TryParse(soTinChiStr, out int soTinChi) || soTinChi <= 0)
                    {
                        MessageBox.Show("Thông tin môn học không hợp lệ!", "Thông báo",
                                       MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var monHoc = new DTO_MonHoc(maMonHoc, tenMonHoc, soTinChi);
                    bool ketQua = bllHocPhan.CapNhatMonHoc(monHoc);

                    MessageBox.Show(ketQua ? "Cập nhật môn học thành công!" : "Cập nhật môn học thất bại!",
                                   "Kết quả", MessageBoxButtons.OK, ketQua ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                }
                else
                {
                    // Cập nhật học phần
                    if (cbbHocKy.SelectedValue == null || cbbNamHoc.SelectedValue == null)
                    {
                        MessageBox.Show("Vui lòng chọn học kỳ và năm học!", "Thông báo",
                                       MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string maHocPhanStr = LayGiaTri(dong, "maHocPhan");
                    if (!int.TryParse(maHocPhanStr, out int maHocPhan) || maHocPhan <= 0)
                    {
                        MessageBox.Show("Không thể cập nhật học phần này!", "Thông báo",
                                       MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string maMonHoc = dong.Cells[TenCotMonHocCombo].Value?.ToString();
                    string maGiangVienStr = dong.Cells[TenCotGiangVienCombo].Value?.ToString();
                    string phongHoc = LayGiaTri(dong, "phongHoc");
                    string thu = dong.Cells[TenCotThuCombo].Value?.ToString();
                    string buoi = dong.Cells[TenCotBuoiCombo].Value?.ToString();

                    if (string.IsNullOrWhiteSpace(maMonHoc) ||
                        !int.TryParse(maGiangVienStr, out int maGiangVien) ||
                        string.IsNullOrWhiteSpace(phongHoc) ||
                        string.IsNullOrWhiteSpace(thu) ||
                        string.IsNullOrWhiteSpace(buoi))
                    {
                        MessageBox.Show("Vui lòng nhập đầy đủ thông tin học phần!", "Thông báo",
                                       MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var hocPhan = new DTO_HocPhan
                    {
                        MaHocPhan = maHocPhan,
                        MaMonHoc = maMonHoc,
                        MaGiangVien = maGiangVien,
                        PhongHoc = phongHoc,
                        ThoiGian = $"{thu} - {buoi}",
                        TenHocKy = cbbHocKy.SelectedValue.ToString(),
                        TenNamHoc = cbbNamHoc.SelectedValue.ToString()
                    };

                    bool ketQua = bllHocPhan.CapNhatHocPhan(hocPhan);
                    MessageBox.Show(ketQua ? "Cập nhật học phần thành công!" : "Cập nhật học phần thất bại!",
                                   "Kết quả", MessageBoxButtons.OK, ketQua ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                }

                // Reload
                if (laCheDoMonHoc)
                    btnMonHoc_Click(null, null);
                else
                    TaiTatCaHocPhan(); // Tải tất cả học phần thay vì lọc
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvHocPhan.CurrentRow == null || dgvHocPhan.CurrentRow.IsNewRow) return;
                var dong = dgvHocPhan.CurrentRow;

                if (laCheDoMonHoc)
                {
                    // Xóa môn học
                    string maMonHoc = LayGiaTri(dong, "maMonHoc");
                    if (string.IsNullOrWhiteSpace(maMonHoc)) 
                    {
                        MessageBox.Show("Không tìm thấy mã môn học để xóa!", "Thông báo",
                                       MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }


                    bool ketQua = bllHocPhan.XoaMonHoc(maMonHoc);
                    MessageBox.Show(ketQua ? "Xóa thành công!" : "Không thể xóa vì môn học này đã có học phần!",
                                   "Kết quả", MessageBoxButtons.OK, ketQua ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                }
                else
                {
                    // Xóa học phần
                    try 
                    {
                        // Lấy mã học phần từ data source
                        var rowData = (DataRowView)dong.DataBoundItem;
                        int maHocPhan = Convert.ToInt32(rowData["maHocPhan"]);
                        
                        if (MessageBox.Show($"Xóa học phần này?", "Xác nhận",
                                          MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                            return;

                        bool ketQua = bllHocPhan.XoaHocPhan(maHocPhan);
                        MessageBox.Show(ketQua ? "Xóa học phần thành công!" : "Không thể xóa vì học phần này đã có sinh viên đăng ký!",
                                       "Kết quả", MessageBoxButtons.OK, ketQua ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi xóa học phần: {ex.Message}", "Lỗi", 
                                       MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                // Reload
                if (laCheDoMonHoc)
                    btnMonHoc_Click(null, null);
                else
                    TaiTatCaHocPhan(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string LayGiaTri(DataGridViewRow dong, string tenCot)
        {
            if (!dong.DataGridView.Columns.Contains(tenCot)) return "";
            
            var giaTri = dong.Cells[tenCot].Value;
            if (giaTri == null || giaTri == DBNull.Value) return "";
            
            return giaTri.ToString().Trim();
        }
    }
}
