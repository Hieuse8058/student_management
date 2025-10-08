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

namespace QLSV.GUI.SinhVien
{
    public partial class SV_DangKyMonHoc : Form
    {
        private BLL_HocKyNamHoc bllHocKyNamHoc;
        private BLL_SinhVien bllSinhVien;
        private int maNguoiDung;
        private string maSinhVien = "";
        private bool isLoading = false;
        private bool sinhVienCoDiem = false;

        public SV_DangKyMonHoc(int maNguoiDung)
        {
            InitializeComponent();
            this.maNguoiDung = maNguoiDung;
            bllHocKyNamHoc = new BLL_HocKyNamHoc();
            bllSinhVien = new BLL_SinhVien();
        }

        public SV_DangKyMonHoc()
        {
            InitializeComponent();
            bllHocKyNamHoc = new BLL_HocKyNamHoc();
            bllSinhVien = new BLL_SinhVien();
        }

        private void SV_DangKyMonHoc_Load(object sender, EventArgs e)
        {
            try
            {
                isLoading = true;

                if (maNguoiDung > 0)
                {
                    LayThongTinSinhVien();
                }

                LoadDanhSachHocKyNamHoc();
                ConfigureDataGridViews();
                AutoResizeForm();

                isLoading = false;

                if (cbbHocKy.Items.Count > 0 && cbbNamHoc.Items.Count > 0 && !string.IsNullOrEmpty(maSinhVien))
                {
                    cbbHocKy.SelectedIndex = 1;
                    cbbNamHoc.SelectedIndex = 0;
                    LoadDanhSachMonHoc();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khởi tạo form: {ex.Message}", "Lỗi", 
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LayThongTinSinhVien()
        {
            try
            {
                DataTable dt = bllSinhVien.LayThongTinSinhVien(maNguoiDung);
                if (dt.Rows.Count > 0)
                {
                    maSinhVien = dt.Rows[0]["maSinhVien"].ToString();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy thông tin sinh viên!", "Lỗi",
                                   MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi lấy thông tin sinh viên: {ex.Message}", "Lỗi",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDanhSachHocKyNamHoc()
        {
            try
            {
                var dtHocKy = bllHocKyNamHoc.LayDanhSachHocKy();
                cbbHocKy.DataSource = dtHocKy;
                cbbHocKy.DisplayMember = "tenHocKy";
                cbbHocKy.ValueMember = "tenHocKy";

                var dtNamHoc = bllHocKyNamHoc.LayDanhSachNamHoc();
                cbbNamHoc.DataSource = dtNamHoc;
                cbbNamHoc.DisplayMember = "tenNamHoc";
                cbbNamHoc.ValueMember = "tenNamHoc";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách: {ex.Message}", "Lỗi", 
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureDataGridViews()
        {
            ConfigureMonHocDataGridView();
            ConfigureDaDangKyDataGridView();
        }

        private void ConfigureMonHocDataGridView()
        {
            dgvMonHoc.AutoGenerateColumns = false;
            dgvMonHoc.AllowUserToAddRows = false;
            dgvMonHoc.AllowUserToDeleteRows = false;
            dgvMonHoc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMonHoc.MultiSelect = false;
            dgvMonHoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvMonHoc.Columns.Clear();

            dgvMonHoc.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "chkSelect",
                HeaderText = "Chọn",
                FillWeight = 8,
                ReadOnly = false
            });

            dgvMonHoc.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colMaHocPhan",
                DataPropertyName = "maHocPhan",
                HeaderText = "Mã học phần",
                Visible = false
            });

            dgvMonHoc.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colMaMonHoc",
                DataPropertyName = "maMonHoc",
                HeaderText = "Mã môn",
                FillWeight = 12,
                ReadOnly = true
            });

            dgvMonHoc.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTenMonHoc",
                DataPropertyName = "tenMonHoc",
                HeaderText = "Tên môn học",
                FillWeight = 28,
                ReadOnly = true
            });

            dgvMonHoc.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colSoTinChi",
                DataPropertyName = "soTinChi",
                HeaderText = "Tín chỉ",
                FillWeight = 9,
                ReadOnly = true
            });

            dgvMonHoc.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTenGiangVien",
                DataPropertyName = "tenGiangVien",
                HeaderText = "Giảng viên",
                FillWeight = 20,
                ReadOnly = true
            });

            dgvMonHoc.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colPhongHoc",
                DataPropertyName = "phongHoc",
                HeaderText = "Phòng",
                FillWeight = 10,
                ReadOnly = true
            });

            dgvMonHoc.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colThu",
                HeaderText = "Thứ",
                FillWeight = 7,
                ReadOnly = true
            });

            dgvMonHoc.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colBuoi",
                HeaderText = "Buổi",
                FillWeight = 7,
                ReadOnly = true
            });
        }

        private void ConfigureDaDangKyDataGridView()
        {
            dgvDaDangKy.AutoGenerateColumns = false;
            dgvDaDangKy.AllowUserToAddRows = false;
            dgvDaDangKy.AllowUserToDeleteRows = false;
            dgvDaDangKy.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDaDangKy.MultiSelect = false;
            dgvDaDangKy.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvDaDangKy.Columns.Clear();

            dgvDaDangKy.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "chkSelect",
                HeaderText = "Chọn",
                FillWeight = 8,
                ReadOnly = false
            });

            dgvDaDangKy.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colMaDangKy",
                DataPropertyName = "maDangKy",
                HeaderText = "Mã đăng ký",
                Visible = false
            });

            dgvDaDangKy.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colMaHocPhan",
                DataPropertyName = "maHocPhan",
                HeaderText = "Mã học phần",
                Visible = false
            });

            dgvDaDangKy.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colMaMonHoc",
                DataPropertyName = "maMonHoc",
                HeaderText = "Mã môn",
                FillWeight = 12,
                ReadOnly = true
            });

            dgvDaDangKy.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTenMonHoc",
                DataPropertyName = "tenMonHoc",
                HeaderText = "Tên môn học",
                FillWeight = 28,
                ReadOnly = true
            });

            dgvDaDangKy.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colSoTinChi",
                DataPropertyName = "soTinChi",
                HeaderText = "Tín chỉ",
                FillWeight = 9,
                ReadOnly = true
            });

            dgvDaDangKy.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTenGiangVien",
                DataPropertyName = "tenGiangVien",
                HeaderText = "Giảng viên",
                FillWeight = 20,
                ReadOnly = true
            });

            dgvDaDangKy.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colPhongHoc",
                DataPropertyName = "phongHoc",
                HeaderText = "Phòng",
                FillWeight = 10,
                ReadOnly = true
            });

            dgvDaDangKy.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colThu",
                HeaderText = "Thứ",
                FillWeight = 7,
                ReadOnly = true
            });

            dgvDaDangKy.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colBuoi",
                HeaderText = "Buổi",
                FillWeight = 7,
                ReadOnly = true
            });
        }

        private void AutoResizeForm()
        {
            int dgvDesiredWidth = 670;
            
            dgvMonHoc.Width = dgvDesiredWidth;
            dgvDaDangKy.Width = dgvDesiredWidth;
            
            int formWidth = dgvDesiredWidth + dgvMonHoc.Left + 180;
            int formHeight = dgvDaDangKy.Bottom + 30;
            
            this.Size = new Size(formWidth, formHeight);
            this.MinimumSize = new Size(formWidth, formHeight);
        }

        private void ComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoading) return;
            LoadDanhSachMonHoc();
        }

        private void LoadDanhSachMonHoc()
        {
            try
            {
                if (cbbHocKy.SelectedValue == null || cbbNamHoc.SelectedValue == null || string.IsNullOrEmpty(maSinhVien))
                    return;

                string tenHocKy = cbbHocKy.SelectedValue.ToString();
                string tenNamHoc = cbbNamHoc.SelectedValue.ToString();

                int maHocKy = bllHocKyNamHoc.LayMaHocKy(tenHocKy, tenNamHoc);
                if (maHocKy == 0) return;

                sinhVienCoDiem = bllSinhVien.KiemTraSinhVienCoDiem(maSinhVien, maHocKy);
                
                HienAnCheckboxVaNut(!sinhVienCoDiem);          

                var dtChuaDangKy = bllSinhVien.LayHocPhanChuaDangKy(maSinhVien, maHocKy);
                TachThoiGianChoDataGridView(dtChuaDangKy);
                dgvMonHoc.DataSource = dtChuaDangKy;
                CapNhatThoiGianChoDataGridView(dgvMonHoc, dtChuaDangKy);

                var dtDaDangKy = bllSinhVien.LayHocPhanDaDangKy(maSinhVien, maHocKy);
                TachThoiGianChoDataGridView(dtDaDangKy);
                dgvDaDangKy.DataSource = dtDaDangKy;
                CapNhatThoiGianChoDataGridView(dgvDaDangKy, dtDaDangKy);

                DieuChinhKichThuocDataGridView();
                
                // Cập nhật tín chỉ đã đăng ký
                CapNhatTinChiDaDangKy();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu: {ex.Message}", "Lỗi", 
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void CapNhatTinChiDaDangKy()
        {
            try
            {
                if (cbbHocKy.SelectedValue == null || cbbNamHoc.SelectedValue == null || string.IsNullOrEmpty(maSinhVien))
                {
                    lbTinChi.Text = "0";
                    return;
                }

                string tenHocKy = cbbHocKy.SelectedValue.ToString();
                string tenNamHoc = cbbNamHoc.SelectedValue.ToString();
                int maHocKy = bllHocKyNamHoc.LayMaHocKy(tenHocKy, tenNamHoc);

                if (maHocKy > 0)
                {
                    int soTinChiDaDangKy = bllSinhVien.TinhTongTinChiDaDangKy(maSinhVien, maHocKy);
                    lbTinChi.Text = $" {soTinChiDaDangKy}";
                }
                else
                {
                    lbTinChi.Text = "0";
                }
            }
            catch (Exception ex)
            {
                lbTinChi.Text = "Lỗi tải tín chỉ";
                Console.WriteLine($"Lỗi cập nhật tín chỉ: {ex.Message}");
            }
        }

        private bool KiemTraTrungLichHoc(List<DataGridViewRow> selectedRows)
        {
            var danhSachDaDangKy = new List<(string thu, string buoi, string tenMon)>();
            
            foreach (DataGridViewRow row in dgvDaDangKy.Rows)
            {
                if (row.DataBoundItem is DataRowView drv)
                {
                    string thuDaDangKy = row.Cells["colThu"].Value?.ToString() ?? "";
                    string buoiDaDangKy = row.Cells["colBuoi"].Value?.ToString() ?? "";
                    string tenMon = row.Cells["colTenMonHoc"].Value?.ToString() ?? "";
                    
                    if (!string.IsNullOrEmpty(thuDaDangKy))
                    {
                        danhSachDaDangKy.Add((thuDaDangKy, buoiDaDangKy, tenMon));
                    }
                }
            }
            
            var danhSachDangChon = new List<(string thu, string buoi, string tenMon)>();
            foreach (DataGridViewRow row in selectedRows)
            {
                string thuDangChon = row.Cells["colThu"].Value?.ToString() ?? "";
                string buoiDangChon = row.Cells["colBuoi"].Value?.ToString() ?? "";
                string tenMon = row.Cells["colTenMonHoc"].Value?.ToString() ?? "";
                
                if (!string.IsNullOrEmpty(thuDangChon))
                {
                    danhSachDangChon.Add((thuDangChon, buoiDangChon, tenMon));
                }
            }
            
            var thongBaoTrung = new List<string>();
            
            foreach (var monDangChon in danhSachDangChon)
            {
                foreach (var monDaDangKy in danhSachDaDangKy)
                {
                    if (monDangChon.thu.Equals(monDaDangKy.thu, StringComparison.OrdinalIgnoreCase) &&
                        monDangChon.buoi.Equals(monDaDangKy.buoi, StringComparison.OrdinalIgnoreCase))
                    {
                        thongBaoTrung.Add($"Môn '{monDangChon.tenMon}' trùng lịch với môn '{monDaDangKy.tenMon}' ({monDangChon.thu} - {monDangChon.buoi})");
                    }
                }
            }
            
            for (int i = 0; i < danhSachDangChon.Count; i++)
            {
                for (int j = i + 1; j < danhSachDangChon.Count; j++)
                {
                    var mon1 = danhSachDangChon[i];
                    var mon2 = danhSachDangChon[j];
                    
                    if (mon1.thu.Equals(mon2.thu, StringComparison.OrdinalIgnoreCase) &&
                        mon1.buoi.Equals(mon2.buoi, StringComparison.OrdinalIgnoreCase))
                    {
                        thongBaoTrung.Add($"Môn '{mon1.tenMon}' và '{mon2.tenMon}' bị trùng lịch ({mon1.thu} - {mon1.buoi})");
                    }
                }
            }
            
            if (thongBaoTrung.Count > 0)
            {
                string thongBao = "Không thể đăng ký do trùng lịch học:\n\n" + string.Join("\n", thongBaoTrung);
                MessageBox.Show(thongBao, "Lỗi trùng lịch học", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            
            return true;
        }

        private void HienAnCheckboxVaNut(bool hienThi)
        {
            if (dgvMonHoc.Columns.Contains("chkSelect"))
                dgvMonHoc.Columns["chkSelect"].Visible = hienThi;
            if (dgvDaDangKy.Columns.Contains("chkSelect"))
                dgvDaDangKy.Columns["chkSelect"].Visible = hienThi;

            btnDangKy.Visible = hienThi;
            btnHuy.Visible = hienThi;

            if (!hienThi)
            {
                label2.Text = "Các môn học theo chương trình (Chỉ xem):";
                label3.Text = "Các môn đã đăng ký (Chỉ xem):";
            }
            else
            {
                label2.Text = "Các môn học theo chương trình:";
                label3.Text = "Các môn đã đăng ký:";
            }
        }

        private void DieuChinhKichThuocDataGridView()
        {
            int dgvWidth = 670;

            if (sinhVienCoDiem)
            {
                dgvMonHoc.Width = dgvWidth - 35;
                dgvDaDangKy.Width = dgvWidth - 35;
            }
            else
            {
                dgvMonHoc.Width = dgvWidth;
                dgvDaDangKy.Width = dgvWidth;
            }
        }

        private void TachThoiGianChoDataGridView(DataTable dataTable)
        {
            foreach (DataRow row in dataTable.Rows)
            {
                string thoiGian = row["thoiGian"]?.ToString() ?? "";
                
                string thu = "";
                string buoi = "";
                
                if (!string.IsNullOrEmpty(thoiGian))
                {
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

        private void CapNhatThoiGianChoDataGridView(DataGridView dgv, DataTable dataTable)
        {
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.DataBoundItem is DataRowView drv)
                {
                    if (dgv.Columns.Contains("colThu"))
                        row.Cells["colThu"].Value = drv["thu"];
                    if (dgv.Columns.Contains("colBuoi"))
                        row.Cells["colBuoi"].Value = drv["buoi"];
                }
            }
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            try
            {

                var selectedRows = GetSelectedRows(dgvMonHoc);
                if (selectedRows.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn ít nhất một môn học để đăng ký!", "Thông báo",
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Kiểm tra trùng lịch học
                if (!KiemTraTrungLichHoc(selectedRows))
                {
                    return;
                }

                // Lấy mã học kỳ hiện tại
                string tenHocKy = cbbHocKy.SelectedValue?.ToString() ?? "";
                string tenNamHoc = cbbNamHoc.SelectedValue?.ToString() ?? "";
                int maHocKy = bllHocKyNamHoc.LayMaHocKy(tenHocKy, tenNamHoc);

                // Tính tín chỉ hiện tại đã đăng ký
                int tinChiDaDangKy = bllSinhVien.TinhTongTinChiDaDangKy(maSinhVien, maHocKy);
                
                // Tính tín chỉ mới muốn đăng ký từ DataGridView
                int tinChiMoi = 0;
                foreach (DataGridViewRow row in selectedRows)
                {
                    if (int.TryParse(row.Cells["colSoTinChi"].Value?.ToString(), out int soTinChi))
                        tinChiMoi += soTinChi;
                }

                // Tổng tín chỉ sau khi đăng ký
                int tongTinChi = tinChiDaDangKy + tinChiMoi;

                // Kiểm tra số tín chỉ hợp lệ (10-20 tín chỉ)
                if (tongTinChi < 10)
                {
                    MessageBox.Show("Số tín chỉ không đủ, tối thiểu là 10", "Kiểm tra tín chỉ", 
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                if (tongTinChi > 20)
                {
                    MessageBox.Show("Vượt tín chỉ, chỉ được đăng ký từ 20 trở xuống!", "Kiểm tra tín chỉ", 
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Thực hiện đăng ký
                int soThanhCong = 0;
                foreach (DataGridViewRow row in selectedRows)
                {
                    int maHocPhan = Convert.ToInt32(row.Cells["colMaHocPhan"].Value);
                    if (bllSinhVien.DangKyHocPhan(maSinhVien, maHocPhan))
                        soThanhCong++;
                }

                // Hiển thị kết quả
                if (soThanhCong > 0)
                {
                    MessageBox.Show("Đăng ký thành công");
                    
                    LoadDanhSachMonHoc();
                }
                else
                {
                    MessageBox.Show("Không có môn học nào được đăng ký thành công!", 
                                   "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi đăng ký: {ex.Message}", "Lỗi", 
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            try
            {

                var selectedRows = GetSelectedRows(dgvDaDangKy);
                if (selectedRows.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn ít nhất một môn học để hủy đăng ký!", "Thông báo",
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }


                int soThanhCong = 0;
                foreach (DataGridViewRow row in selectedRows)
                {
                    int maDangKy = Convert.ToInt32(row.Cells["colMaDangKy"].Value);
                    if (bllSinhVien.HuyDangKyHocPhan(maDangKy))
                        soThanhCong++;
                }

                MessageBox.Show($"Hủy đăng ký thành công");

                LoadDanhSachMonHoc();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi hủy đăng ký: {ex.Message}", "Lỗi", 
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<DataGridViewRow> GetSelectedRows(DataGridView dgv)
        {
            var selectedRows = new List<DataGridViewRow>();
            foreach (DataGridViewRow row in dgv.Rows)
            {
                var checkBoxCell = row.Cells["chkSelect"] as DataGridViewCheckBoxCell;
                if (checkBoxCell?.Value != null && (bool)checkBoxCell.Value)
                {
                    selectedRows.Add(row);
                }
            }
            return selectedRows;
        }
    }
}
