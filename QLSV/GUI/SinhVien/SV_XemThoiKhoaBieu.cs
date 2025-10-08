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
    public partial class SV_XemThoiKhoaBieu : Form
    {
        private BLL_HocKyNamHoc bllHocKyNamHoc;
        private BLL_SinhVien bllSinhVien;
        private int maNguoiDung;
        private string maSinhVien = "";
        private bool isLoading = false;

        public SV_XemThoiKhoaBieu(int maNguoiDung)
        {
            InitializeComponent();
            this.maNguoiDung = maNguoiDung;
            bllHocKyNamHoc = new BLL_HocKyNamHoc();
            bllSinhVien = new BLL_SinhVien();
        }

        public SV_XemThoiKhoaBieu()
        {
            InitializeComponent();
            bllHocKyNamHoc = new BLL_HocKyNamHoc();
            bllSinhVien = new BLL_SinhVien();
        }

        private void SV_XemThoiKhoaBieu_Load(object sender, EventArgs e)
        {
            try
            {
                isLoading = true;

                if (maNguoiDung > 0)
                {
                    LayThongTinSinhVien();
                }

                LoadDanhSachHocKyNamHoc();
                ConfigureDataGridView();
                
                AutoResizeForm();

                isLoading = false;

                // Tự động chọn Học kỳ 2 
                if (cbbHocKy.Items.Count > 0 && cbbNamHoc.Items.Count > 0 && !string.IsNullOrEmpty(maSinhVien))
                {
                    for (int i = 0; i < cbbHocKy.Items.Count; i++)
                    {
                        DataRowView row = (DataRowView)cbbHocKy.Items[i];
                        if (row["tenHocKy"].ToString().Contains("2"))
                        {
                            cbbHocKy.SelectedIndex = i;
                            break;
                        }
                    }
                    
                    if (cbbHocKy.SelectedIndex == -1)
                        cbbHocKy.SelectedIndex = 0;
                    
                    cbbNamHoc.SelectedIndex = 0;
                    LoadThoiKhoaBieu();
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

        private void ConfigureDataGridView()
        {
            dgvThoiKhoaBieu.AutoGenerateColumns = false;
            dgvThoiKhoaBieu.ColumnHeadersHeight = 35;
            dgvThoiKhoaBieu.RowTemplate.Height = 120;

            dgvThoiKhoaBieu.Columns.Clear();

            // Cột chứa tên buổi (Sáng/Chiều)
            dgvThoiKhoaBieu.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colBuoi",
                HeaderText = "Buổi",
                Width = 50,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter,
                    Font = new Font(dgvThoiKhoaBieu.Font, FontStyle.Bold)
                }
            });

            string[] cacNgay = new string[] { "Thứ 2", "Thứ 3", "Thứ 4", "Thứ 5", "Thứ 6", "Thứ 7", "Chủ nhật" };
            int columnWidth = 135; 
            
            foreach (string ngay in cacNgay)
            {
                dgvThoiKhoaBieu.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "col" + ngay.Replace(" ", ""),
                    HeaderText = ngay,
                    Width = columnWidth,
                    SortMode = DataGridViewColumnSortMode.NotSortable
                });
            }

            dgvThoiKhoaBieu.Rows.Add("Sáng");
            dgvThoiKhoaBieu.Rows.Add("Chiều");

            // Định dạng màu cho header
            dgvThoiKhoaBieu.ColumnHeadersDefaultCellStyle.BackColor = Color.LightBlue;
            dgvThoiKhoaBieu.ColumnHeadersDefaultCellStyle.ForeColor = Color.Navy;

            // Định dạng dòng cột buổi học
            dgvThoiKhoaBieu.Rows[0].Cells[0].Style.BackColor = Color.LightYellow;
            dgvThoiKhoaBieu.Rows[1].Cells[0].Style.BackColor = Color.LightYellow;
        }

        private void AutoResizeForm()
        {
            try
            {
                int totalColumnWidth = 0;
                foreach (DataGridViewColumn column in dgvThoiKhoaBieu.Columns)
                {
                    totalColumnWidth += column.Width;
                }

                int widthBuffer = 10;
                
                int dgvHeight = dgvThoiKhoaBieu.ColumnHeadersHeight + 
                              (dgvThoiKhoaBieu.Rows.Count * dgvThoiKhoaBieu.RowTemplate.Height);
                
                int heightBuffer = 10; 
                
                dgvThoiKhoaBieu.Width = totalColumnWidth + widthBuffer;
                dgvThoiKhoaBieu.Height = dgvHeight + heightBuffer;
                
                int formWidth = dgvThoiKhoaBieu.Left + dgvThoiKhoaBieu.Width + 30;
                int formHeight = dgvThoiKhoaBieu.Top + dgvThoiKhoaBieu.Height + 30;
                
                // Đặt kích thước form để ôm trọn DataGridView
                this.ClientSize = new Size(formWidth, formHeight);
                
                // Vị trí tiêu đề ở giữa form
                lblTitle.Left = (this.ClientSize.Width - lblTitle.Width) / 2;
                
                this.MinimumSize = new Size(formWidth, formHeight);
                
                // Cập nhật giao diện
                this.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi điều chỉnh kích thước: {ex.Message}", "Lỗi", 
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoading) return;
            LoadThoiKhoaBieu();
        }

        private void LoadThoiKhoaBieu()
        {
            try
            {
                if (cbbHocKy.SelectedValue == null || cbbNamHoc.SelectedValue == null || string.IsNullOrEmpty(maSinhVien))
                    return;

                string tenHocKy = cbbHocKy.SelectedValue.ToString();
                string tenNamHoc = cbbNamHoc.SelectedValue.ToString();

                int maHocKy = bllHocKyNamHoc.LayMaHocKy(tenHocKy, tenNamHoc);
                if (maHocKy == 0) return;

                var dtDaDangKy = bllSinhVien.LayHocPhanDaDangKy(maSinhVien, maHocKy);
                
                XoaDuLieuThoiKhoaBieu();
                
                DienDuLieuVaoThoiKhoaBieu(dtDaDangKy);
                
                AutoResizeForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải thời khóa biểu: {ex.Message}", "Lỗi", 
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void XoaDuLieuThoiKhoaBieu()
        {
            for (int row = 0; row < dgvThoiKhoaBieu.Rows.Count; row++)
            {
                for (int col = 1; col < dgvThoiKhoaBieu.Columns.Count; col++)
                {
                    dgvThoiKhoaBieu.Rows[row].Cells[col].Value = "";
                    dgvThoiKhoaBieu.Rows[row].Cells[col].Style.BackColor = Color.White;
                }
            }
        }

        private void DienDuLieuVaoThoiKhoaBieu(DataTable dtDaDangKy)
        {
            try
            {
                var monHocTheoThuVaBuoi = new Dictionary<string, Dictionary<string, List<DataRow>>>();

                string[] cacThu = new string[] { "Thứ 2", "Thứ 3", "Thứ 4", "Thứ 5", "Thứ 6", "Thứ 7", "Chủ nhật" };
                string[] cacBuoi = new string[] { "Sáng", "Chiều" };

                foreach (string thu in cacThu)
                {
                    monHocTheoThuVaBuoi[thu] = new Dictionary<string, List<DataRow>>();
                    foreach (string buoi in cacBuoi)
                    {
                        monHocTheoThuVaBuoi[thu][buoi] = new List<DataRow>();
                    }
                }

                // Duyệt qua từng môn học đã đăng ký
                foreach (DataRow row in dtDaDangKy.Rows)
                {
                    string thoiGian = row["thoiGian"]?.ToString() ?? "";
                    string thu = "";
                    string buoi = "";

                    // Phân tích thời gian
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
                            buoi = "Sáng"; // Mặc định là buổi sáng nếu không xác định
                        }
                    }

                    if (buoi == "Tối")
                        buoi = "Chiều";

                    // Thêm môn học vào nhóm tương ứng nếu có thông tin thứ và buổi
                    if (!string.IsNullOrEmpty(thu) && !string.IsNullOrEmpty(buoi) && monHocTheoThuVaBuoi.ContainsKey(thu) && monHocTheoThuVaBuoi[thu].ContainsKey(buoi))
                    {
                        monHocTheoThuVaBuoi[thu][buoi].Add(row);
                    }
                }

                // Điền dữ liệu vào DataGridView
                for (int col = 1; col < dgvThoiKhoaBieu.Columns.Count; col++)
                {
                    string thu = dgvThoiKhoaBieu.Columns[col].HeaderText;
                    
                    // Dòng 0 là buổi sáng, dòng 1 là buổi chiều
                    DienMonHocVaoO(monHocTheoThuVaBuoi, thu, "Sáng", 0, col);
                    DienMonHocVaoO(monHocTheoThuVaBuoi, thu, "Chiều", 1, col);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi điền dữ liệu: {ex.Message}", "Lỗi", 
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DienMonHocVaoO(Dictionary<string, Dictionary<string, List<DataRow>>> monHocTheoThuVaBuoi, string thu, string buoi, int rowIndex, int colIndex)
        {
            // Kiểm tra xem có môn học nào trong thứ và buổi này không
            if (monHocTheoThuVaBuoi.ContainsKey(thu) && monHocTheoThuVaBuoi[thu].ContainsKey(buoi) && monHocTheoThuVaBuoi[thu][buoi].Count > 0)
            {
                StringBuilder sb = new StringBuilder();
                Random rnd = new Random();
                Color cellColor = Color.FromArgb(rnd.Next(220, 256), rnd.Next(220, 256), rnd.Next(220, 256));

                // Kết hợp thông tin tất cả các môn học cùng thứ và buổi
                foreach (var row in monHocTheoThuVaBuoi[thu][buoi])
                {
                    string maMonHoc = row["maMonHoc"]?.ToString() ?? "";
                    string tenMonHoc = row["tenMonHoc"]?.ToString() ?? "";
                    string tenGiangVien = row["tenGiangVien"]?.ToString() ?? "";
                    string phongHoc = row["phongHoc"]?.ToString() ?? "";

                    if (sb.Length > 0)
                        sb.AppendLine("-----");

                    sb.AppendLine($"Mã: {maMonHoc}");
                    sb.AppendLine($"Môn: {tenMonHoc}");
                    sb.AppendLine($"GV: {tenGiangVien}");
                    sb.Append($"Phòng: {phongHoc}");
                }

                dgvThoiKhoaBieu.Rows[rowIndex].Cells[colIndex].Value = sb.ToString();
                dgvThoiKhoaBieu.Rows[rowIndex].Cells[colIndex].Style.BackColor = cellColor;
            }
        }
    }
}
