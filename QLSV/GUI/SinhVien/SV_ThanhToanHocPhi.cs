using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QLSV.BLL;
using ZXing;
using ZXing.Common;
using ZXing.QrCode;
using ZXing.QrCode.Internal;
using QLSV.Utilities;

namespace QLSV.GUI.SinhVien
{
    public partial class SV_ThanhToanHocPhi : Form
    {
        private BLL_HocKyNamHoc bllHocKyNamHoc;
        private BLL_SinhVien bllSinhVien;
        private BLL_HocPhi bllHocPhi;
        private int maNguoiDung;
        private string maSinhVien = "";
        private bool isLoading = false;
        private string hoTenSinhVien = "";
        private string maLop = "";

        public SV_ThanhToanHocPhi(int maNguoiDung)
        {
            InitializeComponent();
            this.maNguoiDung = maNguoiDung;
            bllHocKyNamHoc = new BLL_HocKyNamHoc();
            bllSinhVien = new BLL_SinhVien();
            bllHocPhi = new BLL_HocPhi();
        }

        public SV_ThanhToanHocPhi()
        {
            InitializeComponent();
            bllHocKyNamHoc = new BLL_HocKyNamHoc();
            bllSinhVien = new BLL_SinhVien();
            bllHocPhi = new BLL_HocPhi();
        }

        private void SV_ThanhToanHocPhi_Load(object sender, EventArgs e)
        {
            try
            {
                isLoading = true;

                // Lấy thông tin sinh viên
                if (maNguoiDung > 0)
                {
                    LayThongTinSinhVien();
                }

                LoadDanhSachHocKyNamHoc();
                ConfigureDataGridView();
                
                picQRCode.Visible = false;

                    cbbNamHoc.SelectedIndex = 0;
      

                isLoading = false;
                
                // Load dữ liệu học phí và kiểm tra trạng thái
                LoadDanhSachHocPhi();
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
                    hoTenSinhVien = dt.Rows[0]["hoTen"].ToString();
                    maLop = dt.Rows[0]["maLop"].ToString();
                    
                    lblThongTinSV.Text = $"MSSV: {maSinhVien} - Họ tên: {hoTenSinhVien} - Lớp: {maLop}";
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
            dgvHocPhi.AutoGenerateColumns = false;
            dgvHocPhi.AllowUserToAddRows = false;
            dgvHocPhi.AllowUserToDeleteRows = false;
            dgvHocPhi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHocPhi.MultiSelect = false;
            dgvHocPhi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHocPhi.ReadOnly = true;

            dgvHocPhi.Columns.Clear();

            dgvHocPhi.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colSTT",
                HeaderText = "STT",
                FillWeight = 10,
                ReadOnly = true
            });

            dgvHocPhi.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colMaMonHoc",
                DataPropertyName = "maMonHoc",
                HeaderText = "Mã môn học",
                FillWeight = 20,
                ReadOnly = true
            });

            dgvHocPhi.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTenMonHoc",
                DataPropertyName = "tenMonHoc",
                HeaderText = "Tên môn học",
                FillWeight = 40,
                ReadOnly = true
            });

            dgvHocPhi.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colSoTinChi",
                DataPropertyName = "soTinChi",
                HeaderText = "Số tín chỉ",
                FillWeight = 15,
                ReadOnly = true
            });

            dgvHocPhi.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colSoTien",
                HeaderText = "Số tiền",
                FillWeight = 25,
                ReadOnly = true
            });
        }

        private void ComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoading) return;
            LoadDanhSachHocPhi();
        }

        private void LoadDanhSachHocPhi()
        {
            try
            {
                if (cbbHocKy.SelectedValue == null || cbbNamHoc.SelectedValue == null || string.IsNullOrEmpty(maSinhVien))
                    return;

                string tenHocKy = cbbHocKy.SelectedValue.ToString();
                string tenNamHoc = cbbNamHoc.SelectedValue.ToString();

                int maHocKy = bllHocKyNamHoc.LayMaHocKy(tenHocKy, tenNamHoc);
                if (maHocKy == 0) return;

                var dtMonHocDaDangKy = bllSinhVien.LayHocPhanDaDangKy(maSinhVien, maHocKy);
                
                if (dtMonHocDaDangKy.Rows.Count == 0)
                {
                    dgvHocPhi.Rows.Clear();
                    btnThanhToan.Enabled = false;
                    lblTrangThai.Visible = false;
                    btnDatLai.Enabled = false;
                    return;
                }

                dgvHocPhi.Rows.Clear();
                decimal tongHocPhi = 0;
                
                for (int i = 0; i < dtMonHocDaDangKy.Rows.Count; i++)
                {
                    DataRow row = dtMonHocDaDangKy.Rows[i];
                    int soTinChi = Convert.ToInt32(row["soTinChi"]);
                    
                    // Tính học phí: 850K cho môn 4 tín chỉ, 700K cho các môn khác
                    decimal hocPhiMotTinChi = (soTinChi == 4) ? 850000 : 700000;
                    decimal hocPhiMon = soTinChi * hocPhiMotTinChi;
                    tongHocPhi += hocPhiMon;
                    
                    dgvHocPhi.Rows.Add(
                        i + 1,
                        row["maMonHoc"],
                        row["tenMonHoc"],
                        soTinChi,
                        string.Format("{0:N0} VNĐ", hocPhiMon)
                    );
                }
                
                // Thêm dòng tổng cộng
                dgvHocPhi.Rows.Add(null, null, "TỔNG CỘNG:", null, string.Format("{0:N0} VNĐ", tongHocPhi));
                
                int lastRowIndex = dgvHocPhi.Rows.Count - 1;
                dgvHocPhi.Rows[lastRowIndex].DefaultCellStyle.Font = new Font(dgvHocPhi.Font, FontStyle.Bold);
                dgvHocPhi.Rows[lastRowIndex].DefaultCellStyle.ForeColor = Color.Red;
                
                // Kiểm tra trạng thái thanh toán từ database
                bool daThanhtoan = bllHocPhi.KiemTraDaThanhToan(maSinhVien, maHocKy);
                
                CapNhatTrangThaiHienThi(daThanhtoan);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu học phí: {ex.Message}", "Lỗi", 
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CapNhatTrangThaiHienThi(bool daThanhtoan)
        {
            if (daThanhtoan)
            {
                lblTrangThai.Text = "ĐÃ THANH TOÁN";
                lblTrangThai.ForeColor = Color.Green;
                lblTrangThai.Visible = true;
                btnThanhToan.Enabled = false;
                btnDatLai.Enabled = true;
                picQRCode.Visible = false;
            }
            else
            {
                lblTrangThai.Text = "CHƯA THANH TOÁN";
                lblTrangThai.ForeColor = Color.Red;
                lblTrangThai.Visible = true;
                btnThanhToan.Enabled = true;
                btnDatLai.Enabled = false;
                picQRCode.Visible = false;
            }
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvHocPhi.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu học phí để thanh toán!", "Thông báo", 
                          MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                string tenHocKy = cbbHocKy.SelectedValue.ToString();
                string tenNamHoc = cbbNamHoc.SelectedValue.ToString();
                int maHocKy = bllHocKyNamHoc.LayMaHocKy(tenHocKy, tenNamHoc);
                
                // Lấy dòng tổng học phí
                int lastRowIndex = dgvHocPhi.Rows.Count - 1;
                string tongHocPhiText = dgvHocPhi.Rows[lastRowIndex].Cells["colSoTien"].Value.ToString();
                
                // Chuyển đổi số tiền
                decimal soTien = decimal.Parse(
                    tongHocPhiText.Replace("VNĐ", "").Replace(",", "").Trim(), 
                    System.Globalization.NumberStyles.Number
                );
                
                // Tạo mã giao dịch
                string maGiaoDich = ThanhToanQRService.TaoMaGiaoDich();
                
                // Nội dung thanh toán
                string noiDung = $"Hoc phi SV {maSinhVien} {tenHocKy} {tenNamHoc}";
                
                // Khởi tạo service
                var qrService = new ThanhToanQRService(
                    "19035052681019", 
                    "TRUONG DAI HOC MO", 
                    "AGRIBANK"
                );
                
                // Hiển thị trạng thái
                lblTrangThai.Text = "ĐANG XỬ LÝ...";
                lblTrangThai.ForeColor = Color.Blue;
                btnThanhToan.Enabled = false;
                
                // Tạo QR chuyển khoản
                var ketQua = qrService.TaoQRChuyenKhoan(maGiaoDich, soTien, noiDung);
                
                if (ketQua.ThanhCong)
                {
                    // Hiển thị QR code
                    picQRCode.Image = ketQua.MaQR;
                    picQRCode.Visible = true;
                    
                    lblTrangThai.Text = "QUÉT MÃ QR ĐỂ THANH TOÁN";
                    lblTrangThai.ForeColor = Color.Blue;
                    
                    // Hiển thị hướng dẫn thanh toán
                    HienThiHuongDanThanhToan(ketQua.NoiDungQR, maHocKy);
                }
                else
                {
                    lblTrangThai.Text = "LỖI TẠO MÃ QR";
                    lblTrangThai.ForeColor = Color.Red;
                    btnThanhToan.Enabled = true;
                    
                    MessageBox.Show(ketQua.ThongBao, "Lỗi", 
                          MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi thanh toán: {ex.Message}", "Lỗi", 
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnThanhToan.Enabled = true;
            }
        }

        // Hiển thị hướng dẫn thanh toán
        private void HienThiHuongDanThanhToan(string noiDungChuyenKhoan, int maHocKy)
        {
            Form huongDanForm = new Form
            {
                Text = "Hướng dẫn thanh toán",
                Width = 500,
                Height = 450,
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };
            
            Label lblTitle = new Label
            {
                Text = "HƯỚNG DẪN THANH TOÁN",
                Font = new Font("Arial", 14, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 40
            };
            
            Label lblHuongDan = new Label
            {
                Text = "1. Quét mã QR bằng ứng dụng ngân hàng\n" +
                      "2. Xác nhận thông tin chuyển khoản\n" +
                      "3. Hoàn tất thanh toán trong ứng dụng ngân hàng\n" +
                      "4. Nhấn nút Xác nhận bên dưới",
                Font = new Font("Arial", 11),
                Location = new Point(20, 50),
                Size = new Size(460, 100)
            };
            
            TextBox txtNoiDung = new TextBox
            {
                Text = noiDungChuyenKhoan,
                ReadOnly = true,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Location = new Point(20, 150),
                Size = new Size(460, 150)
            };
            
            Button btnXacNhan = new Button
            {
                Text = "Xác nhận đã thanh toán",
                Location = new Point(160, 320),
                Size = new Size(180, 35),
                BackColor = Color.FromArgb(0, 122, 204),
                ForeColor = Color.White,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            
            Button btnDong = new Button
            {
                Text = "Đóng",
                Location = new Point(200, 370),
                Size = new Size(100, 30)
            };
            
            btnXacNhan.Click += (s, e) => 
            {
                // Lưu trạng thái thanh toán vào database
                bool capNhat = bllHocPhi.CapNhatThanhToanHocPhi(maSinhVien, maHocKy);
                
                if (capNhat)
                {
                    MessageBox.Show("Thanh toán học phí thành công!", "Thông báo", 
                                   MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    // Cập nhật trạng thái hiển thị
                    CapNhatTrangThaiHienThi(true);
                    
                    huongDanForm.Close();
                }
                else
                {
                    MessageBox.Show("Không thể cập nhật trạng thái thanh toán!", "Lỗi", 
                                   MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            
            btnDong.Click += (s, e) => 
            {
                huongDanForm.Close();
                // Quay lại trạng thái ban đầu nếu chưa xác nhận
                LoadDanhSachHocPhi();
            };
            
            huongDanForm.Controls.Add(lblTitle);
            huongDanForm.Controls.Add(lblHuongDan);
            huongDanForm.Controls.Add(txtNoiDung);
            huongDanForm.Controls.Add(btnXacNhan);
            huongDanForm.Controls.Add(btnDong);
            
            huongDanForm.ShowDialog();
        }

        private void btnDatLai_Click(object sender, EventArgs e)
        {
            try
            {

                {
                    string tenHocKy = cbbHocKy.SelectedValue.ToString();
                    string tenNamHoc = cbbNamHoc.SelectedValue.ToString();
                    int maHocKy = bllHocKyNamHoc.LayMaHocKy(tenHocKy, tenNamHoc);
                    
                    // Xóa trạng thái thanh toán trong database
                    bool huyThanhCong = bllHocPhi.HuyThanhToanHocPhi(maSinhVien, maHocKy);
                    
                    if (huyThanhCong)
                    {
                        MessageBox.Show("Đã đặt lại trạng thái thanh toán!", "Thông báo", 
                                       MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        // Cập nhật trạng thái hiển thị
                        CapNhatTrangThaiHienThi(false);
                    }
                    else
                    {
                        MessageBox.Show("Không thể đặt lại trạng thái thanh toán!", "Lỗi", 
                                       MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi đặt lại trạng thái: {ex.Message}", "Lỗi", 
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
