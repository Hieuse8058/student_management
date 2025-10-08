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
using System.IO;
using System.Data.OleDb;

namespace QLSV.GUI
{
    public partial class GV_SinhVien : Form
    {
        private BLL_SinhVien bllSinhVien;
        private BLL_Lop bllLop;

        private DataTable dtSinhVienGoc;

        public GV_SinhVien()
        {
            InitializeComponent();
            
            // Khởi tạo các đối tượng BLL
            bllSinhVien = new BLL_SinhVien();
            bllLop = new BLL_Lop();
            
        }

        private void GV_SinhVien_Load(object sender, EventArgs e)
        {
            try
            {
                SetupControls();
                
                LoadDanhSachLop();
                
                LoadDanhSachSinhVien();
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupControls()
        {
            // Thiết lập các control mặc định
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.Value = DateTime.Now.AddYears(-18); // Mặc định 18 tuổi       
        }

        private void LoadDanhSachLop()
        {
            try
            {             
                DataTable dtLop = bllLop.LayDanhSachLop();
                
                if (dtLop != null && dtLop.Rows.Count > 0)
                {
                    cbbLop.DataSource = dtLop;
                    cbbLop.DisplayMember = "tenLop";
                    cbbLop.ValueMember = "maLop";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách lớp: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDanhSachSinhVien()
        {
            try
            {
                
                DataTable dtSinhVien = bllSinhVien.LayDanhSachSinhVien();
                
                if (dtSinhVien != null)
                {
                    // Lưu lại danh sách gốc để dùng cho tìm kiếm
                    dtSinhVienGoc = dtSinhVien.Copy();
                    
                    dgvSinhVien.DataSource = dtSinhVien;
                    
                    if (dgvSinhVien.Columns.Count > 0)
                    {
                        dgvSinhVien.Columns["maSinhVien"].HeaderText = "Mã SV";
                        dgvSinhVien.Columns["hoTen"].HeaderText = "Họ tên";
                        dgvSinhVien.Columns["ngaySinh"].HeaderText = "Ngày sinh";
                        dgvSinhVien.Columns["gioiTinh"].HeaderText = "Giới tính";
                        dgvSinhVien.Columns["email"].HeaderText = "Email";
                        dgvSinhVien.Columns["tenLop"].HeaderText = "Lớp";
                        
                        if (dgvSinhVien.Columns.Contains("maLop"))
                        {
                            dgvSinhVien.Columns["maLop"].Visible = false;
                        }
                    }
                    
                    // Cập nhật số lượng sinh viên
                    lbSoLuongSV.Text = dtSinhVien.Rows.Count.ToString();
                                    }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách sinh viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0 && e.RowIndex < dgvSinhVien.Rows.Count)
                {
                    DataGridViewRow row = dgvSinhVien.Rows[e.RowIndex];
                    
                    txtMaSV.Text = row.Cells["maSinhVien"].Value.ToString();
                    txtHoTen.Text = row.Cells["hoTen"].Value.ToString();
                    
                    if (row.Cells["ngaySinh"].Value != DBNull.Value)
                    {
                        dtpNgaySinh.Value = Convert.ToDateTime(row.Cells["ngaySinh"].Value);
                    }
                    
                    string gioiTinh = row.Cells["gioiTinh"].Value.ToString();
                    if (gioiTinh.Equals("Nam", StringComparison.OrdinalIgnoreCase))
                    {
                        radNam.Checked = true;
                    }
                    else if (gioiTinh.Equals("Nữ", StringComparison.OrdinalIgnoreCase))
                    {
                        radNu.Checked = true;
                    }
                    
                    txtEmail.Text = row.Cells["email"].Value.ToString();
                    
                    string maLop = row.Cells["maLop"].Value.ToString();
                    for (int i = 0; i < cbbLop.Items.Count; i++)
                    {
                        DataRowView drv = (DataRowView)cbbLop.Items[i];
                        if (drv["maLop"].ToString() == maLop)
                        {
                            cbbLop.SelectedIndex = i;
                            break;
                        }
                    }
                    
                    txtMaSV.ReadOnly = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi chọn sinh viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void RadioButton_CheckedChanged(object sender, EventArgs e)
        {
            TaoEmailTuDong(sender, e);
        }

        private void TaoEmailTuDong(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(txtMaSV.Text) && !string.IsNullOrWhiteSpace(txtHoTen.Text))
                {
                    // Tạo email từ mã sinh viên và tên
                    string email = txtMaSV.Text.Trim().ToLower();
                    
                    // Tách tên từ họ tên
                    string ten = txtHoTen.Text.Trim();
                    if (ten.Contains(" "))
                    {
                        ten = ten.Substring(ten.LastIndexOf(' ') + 1);
                    }
                    
                    // Chuẩn hóa tên (bỏ dấu, chuyển thành chữ thường)
                    ten = ChuyenKhongDau(ten).ToLower();
                    
                    // Tạo email
                    email = email + ten + "@ou.edu.vn";
                    txtEmail.Text = email;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi tạo email tự động: " + ex.Message);
            }
        }

        // Phương thức chuyển chuỗi có dấu thành không dấu
        private string ChuyenKhongDau(string text)
        {
            string[] arr1 = new string[] { "á", "à", "ả", "ã", "ạ", "â", "ấ", "ầ", "ẩ", "ẫ", "ậ", "ă", "ắ", "ằ", "ẳ", "ẵ", "ặ",
                                          "đ",
                                          "é","è","ẻ","ẽ","ẹ","ê","ế","ề","ể","ễ","ệ",
                                          "í","ì","ỉ","ĩ","ị",
                                          "ó","ò","ỏ","õ","ọ","ô","ố","ồ","ổ","ỗ","ộ","ơ","ớ","ờ","ở","ỡ","ợ",
                                          "ú","ù","ủ","ũ","ụ","ư","ứ","ừ","ử","ữ","ự",
                                          "ý","ỳ","ỷ","ỹ","ỵ",};
            string[] arr2 = new string[] { "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a",
                                          "d",
                                          "e","e","e","e","e","e","e","e","e","e","e",
                                          "i","i","i","i","i",
                                          "o","o","o","o","o","o","o","o","o","o","o","o","o","o","o","o","o",
                                          "u","u","u","u","u","u","u","u","u","u","u",
                                          "y","y","y","y","y",};
            for (int i = 0; i < arr1.Length; i++)
            {
                text = text.Replace(arr1[i], arr2[i]);
                text = text.Replace(arr1[i].ToUpper(), arr2[i].ToUpper());
            }
            return text;
        }

        private void btnXoaTT_Click(object sender, EventArgs e)
        {
            txtMaSV.Text = "";
            txtHoTen.Text = "";
            txtEmail.Text = "";
            dtpNgaySinh.Value = DateTime.Now.AddYears(-18);
            
            txtMaSV.ReadOnly = false;
            txtMaSV.Focus();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra dữ liệu đầu vào
                if (string.IsNullOrWhiteSpace(txtMaSV.Text) || 
                    string.IsNullOrWhiteSpace(txtHoTen.Text) || 
                    cbbLop.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin bắt buộc!", "Thông báo", 
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                // Kiểm tra mã sinh viên trùng
                if (bllSinhVien.KiemTraMaSinhVienTonTai(txtMaSV.Text.Trim()))
                {
                    MessageBox.Show("Mã sinh viên đã tồn tại trong hệ thống!", "Thông báo", 
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                // Kiểm tra tuổi
                int tuoi = DateTime.Now.Year - dtpNgaySinh.Value.Year;
                if (DateTime.Now.DayOfYear < dtpNgaySinh.Value.DayOfYear) tuoi--;
                
                if (tuoi < 18 || tuoi > 25)
                {
                    MessageBox.Show("Sinh viên phải trong độ tuổi từ 18-25!", "Thông báo", 
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                // Lấy giới tính từ RadioButton
                string gioiTinh = radNam.Checked ? "Nam" : "Nữ";
                
                DTO_SinhVien sinhVien = new DTO_SinhVien
                {
                    MaSinhVien = txtMaSV.Text.Trim(),
                    HoTen = txtHoTen.Text.Trim(),
                    NgaySinh = dtpNgaySinh.Value,
                    GioiTinh = gioiTinh,
                    Email = txtEmail.Text.Trim(),
                    MaLop = cbbLop.SelectedValue.ToString()
                };
                
                // Gọi BLL để thêm sinh viên
                bool ketQua = bllSinhVien.ThemSinhVien(sinhVien);
                
                if (ketQua)
                {
                    MessageBox.Show("Thêm sinh viên thành công!", "Thông báo", 
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDanhSachSinhVien();
                    btnXoaTT_Click(null, null); // Xóa trắng form
                }
                else
                {
                    MessageBox.Show("Thêm sinh viên thất bại!", "Thông báo", 
                                   MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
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
                // Kiểm tra nếu chưa chọn sinh viên
                if (string.IsNullOrWhiteSpace(txtMaSV.Text) || txtMaSV.ReadOnly == false)
                {
                    MessageBox.Show("Vui lòng chọn sinh viên cần cập nhật!", "Thông báo", 
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                // Kiểm tra dữ liệu đầu vào
                if (string.IsNullOrWhiteSpace(txtHoTen.Text) || cbbLop.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin bắt buộc!", "Thông báo", 
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                // Kiểm tra tuổi
                int tuoi = DateTime.Now.Year - dtpNgaySinh.Value.Year;
                if (DateTime.Now.DayOfYear < dtpNgaySinh.Value.DayOfYear) tuoi--;
                
                if (tuoi < 18 || tuoi > 25)
                {
                    MessageBox.Show("Sinh viên phải trong độ tuổi từ 18-25!", "Thông báo", 
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                // Lấy giới tính từ RadioButton
                string gioiTinh = radNam.Checked ? "Nam" : "Nữ";
                
                DTO_SinhVien sinhVien = new DTO_SinhVien
                {
                    MaSinhVien = txtMaSV.Text.Trim(),
                    HoTen = txtHoTen.Text.Trim(),
                    NgaySinh = dtpNgaySinh.Value,
                    GioiTinh = gioiTinh,
                    Email = txtEmail.Text.Trim(),
                    MaLop = cbbLop.SelectedValue.ToString()
                };
                
                // Gọi BLL để cập nhật sinh viên
                bool ketQua = bllSinhVien.CapNhatSinhVien(sinhVien);
                
                if (ketQua)
                {
                    MessageBox.Show("Cập nhật sinh viên thành công!", "Thông báo", 
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDanhSachSinhVien();
                }
                else
                {
                    MessageBox.Show("Cập nhật sinh viên thất bại!", "Thông báo", 
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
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
                // nếu người dùng chọn nhiều dòng trên grid -> xóa nhiều
                if (dgvSinhVien.SelectedRows != null && dgvSinhVien.SelectedRows.Count > 1)
                {
                    var dsMa = new List<string>();
                    foreach (DataGridViewRow r in dgvSinhVien.SelectedRows)
                    {
                        if (r.Cells["maSinhVien"]?.Value != null)
                        {
                            dsMa.Add(r.Cells["maSinhVien"].Value.ToString());
                        }
                    }

                    if (dsMa.Count == 0)
                    {
                        MessageBox.Show("Vui lòng chọn sinh viên để xóa!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }


                    int soDaXoa = bllSinhVien.XoaNhieuSinhVien(dsMa);
                    if (soDaXoa > 0)
                    {
                        MessageBox.Show($"Đã xóa {soDaXoa} sinh viên",
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Không xóa được.Sinh viên  đã đăng ký học phần.",
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    LoadDanhSachSinhVien();
                    btnXoaTT_Click(null, null);
                    return;
                }

                // xóa 1 sinh viên 
                if (string.IsNullOrWhiteSpace(txtMaSV.Text) || txtMaSV.ReadOnly == false)
                {
                    MessageBox.Show("Vui lòng chọn sinh viên cần xóa!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                bool ketQua = bllSinhVien.XoaSinhVien(txtMaSV.Text);
                if (ketQua)
                {
                    LoadDanhSachSinhVien();
                    btnXoaTT_Click(null, null);
                }
                else
                {
                    MessageBox.Show("Xóa thất bại! Sinh viên có thể đã đăng ký học phần.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Thêm phương thức import sinh viên từ Excel
        private void btnImport_Click(object sender, EventArgs e)
        {
            try
            {
                // Hiển thị hộp thoại chọn file
                OpenFileDialog openFileDialog = new OpenFileDialog
                {
                    Filter = "Excel Files|*.xls;*.xlsx;*.xlsm",
                    Title = "Chọn file Excel chứa danh sách sinh viên"
                };

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = openFileDialog.FileName;
                    DataTable dtExcel = DocFileExcel(filePath);
                    
                    if (dtExcel != null && dtExcel.Rows.Count > 0)
                    {
                        int soSinhVienThanhCong = 0;
                        int soSinhVienLoi = 0;
                        string thongBaoLoi = "";
                        
                        // Lặp qua từng dòng trong file Excel để thêm sinh viên
                        foreach (DataRow row in dtExcel.Rows)
                        {
                            try
                            {
                                string maSV = row["MaSinhVien"].ToString().Trim();
                                string hoTen = row["HoTen"].ToString().Trim();
                                string maLop = row["MaLop"].ToString().Trim();
                                
                                // Kiểm tra dữ liệu bắt buộc
                                if (string.IsNullOrEmpty(maSV) || string.IsNullOrEmpty(hoTen) || string.IsNullOrEmpty(maLop))
                                {
                                    soSinhVienLoi++;
                                    thongBaoLoi += $"- Dòng thiếu thông tin bắt buộc: {maSV} - {hoTen}\n";
                                    continue;
                                }
                                
                                // Kiểm tra mã sinh viên trùng
                                if (bllSinhVien.KiemTraMaSinhVienTonTai(maSV))
                                {
                                    soSinhVienLoi++;
                                    thongBaoLoi += $"- Mã sinh viên đã tồn tại: {maSV} - {hoTen}\n";
                                    continue;
                                }
                                
                                // Chuyển đổi ngày sinh
                                DateTime ngaySinh;
                                if (!DateTime.TryParse(row["NgaySinh"].ToString(), out ngaySinh))
                                {
                                    ngaySinh = DateTime.Now.AddYears(-18); // Mặc định 18 tuổi nếu không đọc được
                                }
                                
                                // Kiểm tra tuổi
                                int tuoi = DateTime.Now.Year - ngaySinh.Year;
                                if (DateTime.Now.DayOfYear < ngaySinh.DayOfYear) tuoi--;
                                
                                if (tuoi < 18 || tuoi > 25)
                                {
                                    soSinhVienLoi++;
                                    thongBaoLoi += $"- Sinh viên không đúng độ tuổi (18-25): {maSV} - {hoTen}\n";
                                    continue;
                                }
                                
                                // Xử lý giới tính
                                string gioiTinh = row["GioiTinh"].ToString().Trim();
                                if (string.IsNullOrEmpty(gioiTinh) || 
                                    (!gioiTinh.Equals("Nam", StringComparison.OrdinalIgnoreCase) && 
                                     !gioiTinh.Equals("Nữ", StringComparison.OrdinalIgnoreCase)))
                                {
                                    gioiTinh = "Nam"; // Mặc định là Nam
                                }
                                
                                // Tạo email
                                string email = maSV.ToLower();
                                string ten = hoTen;
                                if (ten.Contains(" "))
                                {
                                    ten = ten.Substring(ten.LastIndexOf(' ') + 1);
                                }
                                ten = ChuyenKhongDau(ten).ToLower();
                                email = email + ten + "@ou.edu.vn";
                                
                                DTO_SinhVien sinhVien = new DTO_SinhVien
                                {
                                    MaSinhVien = maSV,
                                    HoTen = hoTen,
                                    NgaySinh = ngaySinh,
                                    GioiTinh = gioiTinh,
                                    Email = email,
                                    MaLop = maLop
                                };
                                
                                // Thêm sinh viên vào database
                                if (bllSinhVien.ThemSinhVien(sinhVien))
                                {
                                    soSinhVienThanhCong++;
                                }
                                else
                                {
                                    soSinhVienLoi++;
                                    thongBaoLoi += $"- Lỗi khi thêm sinh viên: {maSV} - {hoTen}\n";
                                }
                            }
                            catch (Exception ex)
                            {
                                soSinhVienLoi++;
                                thongBaoLoi += $"- Lỗi: {ex.Message}\n";
                            }
                        }
                        
                        // Hiển thị kết quả
                        string thongBao = $"Đã import thành công {soSinhVienThanhCong} sinh viên.\n";
                        if (soSinhVienLoi > 0)
                        {
                            thongBao += $"Có {soSinhVienLoi} sinh viên gặp lỗi:\n{thongBaoLoi}";
                        }
                        
                        MessageBox.Show(thongBao, "Kết quả import", MessageBoxButtons.OK, 
                                       soSinhVienLoi > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
                        
                        // Cập nhật lại danh sách
                        LoadDanhSachSinhVien();
                    }
                    else
                    {
                        MessageBox.Show("Không có dữ liệu sinh viên trong file Excel hoặc định dạng không đúng!", 
                                       "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi import: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Phương thức đọc file Excel
        private DataTable DocFileExcel(string filePath)
        {
            try
            {
                string connectionString = string.Empty;
                DataTable dtResult = null;
                
                // Xác định loại file Excel
                string fileExtension = Path.GetExtension(filePath);
                if (fileExtension.ToLower() == ".xls")
                {
                    connectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + filePath + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=1\"";
                }
                else if (fileExtension.ToLower() == ".xlsx" || fileExtension.ToLower() == ".xlsm")
                {
                    connectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + filePath + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=1\"";
                }
                
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();
                    
                    // Lấy danh sách sheet
                    DataTable dtSheet = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                    
                    // Lấy tên sheet đầu tiên
                    string sheetName = dtSheet.Rows[0]["TABLE_NAME"].ToString();
                    
                    // Đọc dữ liệu từ sheet
                    OleDbCommand cmd = new OleDbCommand("SELECT * FROM [" + sheetName + "]", conn);
                    OleDbDataAdapter da = new OleDbDataAdapter(cmd);
                    
                    dtResult = new DataTable();
                    da.Fill(dtResult);
                }
                
                return dtResult;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi đọc file Excel: " + ex.Message);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                string tuKhoa = txtTimKiem.Text.Trim();
                
                if (string.IsNullOrWhiteSpace(tuKhoa))
                {
                    MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm!", "Thông báo", 
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                string tieuChi = cbbTimTheo.SelectedItem.ToString();
                
                // Thực hiện tìm kiếm
                DataTable dtKetQua = new DataTable();
                dtKetQua = dtSinhVienGoc.Clone(); // Tạo cấu trúc bảng giống với bảng gốc
                
                // Tìm kiếm theo tiêu chí
                foreach (DataRow row in dtSinhVienGoc.Rows)
                {
                    bool timThay = false;
                    
                    switch (tieuChi)
                    {
                        case "Mã sinh viên":
                            if (row["maSinhVien"].ToString().ToLower().Contains(tuKhoa.ToLower()))
                                timThay = true;
                            break;
                        case "Họ tên":
                            if (row["hoTen"].ToString().ToLower().Contains(tuKhoa.ToLower()))
                                timThay = true;
                            break;
                        case "Giới tính":
                            if (row["gioiTinh"].ToString().ToLower().Contains(tuKhoa.ToLower()))
                                timThay = true;
                            break;
                        case "Lớp":
                            if (row["tenLop"].ToString().ToLower().Contains(tuKhoa.ToLower()))
                                timThay = true;
                            break;
                        default:
                            // Tìm trong tất cả các cột
                            foreach (DataColumn col in dtSinhVienGoc.Columns)
                            {
                                if (row[col].ToString().ToLower().Contains(tuKhoa.ToLower()))
                                {
                                    timThay = true;
                                    break;
                                }
                            }
                            break;
                    }
                    
                    if (timThay)
                    {
                        dtKetQua.ImportRow(row);
                    }
                }
                
                dgvSinhVien.DataSource = dtKetQua;
                
                lbSoLuongSV.Text = dtKetQua.Rows.Count.ToString();
                
                if (dtKetQua.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy sinh viên nào phù hợp!", "Thông báo", 
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoaTimKiem_Click(object sender, EventArgs e)
        {
            txtTimKiem.Text = string.Empty;
            
            // Hiển thị lại toàn bộ danh sách
            dgvSinhVien.DataSource = dtSinhVienGoc;
            
            // Cập nhật số lượng sinh viên
            lbSoLuongSV.Text = dtSinhVienGoc.Rows.Count.ToString();
        }

    }
}
