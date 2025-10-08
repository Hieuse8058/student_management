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
    public partial class SV_Diem : Form
    {
        private BLL_HocKyNamHoc bllHocKyNamHoc;
        private BLL_SinhVien bllSinhVien;
        private BLL_Diem bllDiem;
        private int maNguoiDung;
        private string maSinhVien = "";
        private bool isLoading = false;
        private string hoTenSinhVien = "";
        private string maLop = "";

        public SV_Diem(int maNguoiDung)
        {
            InitializeComponent();
            this.maNguoiDung = maNguoiDung;
            bllHocKyNamHoc = new BLL_HocKyNamHoc();
            bllSinhVien = new BLL_SinhVien();
            bllDiem = new BLL_Diem();
        }

        public SV_Diem()
        {
            InitializeComponent();
            bllHocKyNamHoc = new BLL_HocKyNamHoc();
            bllSinhVien = new BLL_SinhVien();
            bllDiem = new BLL_Diem();
        }

        private void SV_Diem_Load(object sender, EventArgs e)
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
                    cbbNamHoc.SelectedIndex = 0;


                isLoading = false;
                LoadDanhSachDiem();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", 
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
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi lấy thông tin sinh viên: {ex.Message}", "Lỗi");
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
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi");
            }
        }

        private void ConfigureDataGridView()
        {
            dgvDiem.AutoGenerateColumns = false;
            dgvDiem.AllowUserToAddRows = false;
            dgvDiem.AllowUserToDeleteRows = false;
            dgvDiem.ReadOnly = true;
            dgvDiem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvDiem.Columns.Clear();

            dgvDiem.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colMaMonHoc",
                HeaderText = "Mã môn học",
                FillWeight = 10
            });

            dgvDiem.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTenMonHoc", 
                HeaderText = "Tên môn học",
                FillWeight = 30
            });

            dgvDiem.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDiemQT",
                HeaderText = "Điểm quá trình",
                FillWeight = 12
            });

            dgvDiem.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDiemThi",
                HeaderText = "Điểm cuối kỳ", 
                FillWeight = 12
            });

            dgvDiem.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDiemTong",
                HeaderText = "Điểm trung bình",
                FillWeight = 12
            });

            dgvDiem.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDiemHe4",
                HeaderText = "Điểm hệ 4",
                FillWeight = 9
            });

            dgvDiem.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colXepLoai",
                HeaderText = "Xếp loại",
                FillWeight = 8
            });

            dgvDiem.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colKetQua",
                HeaderText = "Kết quả",
                FillWeight = 7
            });

            dgvDiem.DataError += (s, e) => { e.ThrowException = false; };
            dgvDiem.CellPainting += DgvDiem_CellPainting;
        }

        private void DgvDiem_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex == dgvDiem.Columns["colKetQua"].Index && e.RowIndex >= 0)
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.ContentForeground);

                string ketQua = e.Value?.ToString() ?? "";
                
                using (Font font = new Font("Wingdings", 10, FontStyle.Bold))
                {
                    SizeF textSize = e.Graphics.MeasureString("ü", font);
                    float x = e.CellBounds.X + (e.CellBounds.Width - textSize.Width) / 2;
                    float y = e.CellBounds.Y + (e.CellBounds.Height - textSize.Height) / 2;
                    
                    if (ketQua == "DAT")
                    {
                        using (Brush brush = new SolidBrush(Color.Green))
                        {
                            e.Graphics.DrawString("ü", font, brush, x, y);
                        }
                    }
                    else
                    {
                        using (Brush brush = new SolidBrush(Color.Red))
                        {
                            e.Graphics.DrawString("û", font, brush, x, y);
                        }
                    }
                }

                e.Handled = true;
            }
        }

        private void ComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoading) return;
            LoadDanhSachDiem();
        }

        private void LoadDanhSachDiem()
        {
            try
            {
                if (cbbHocKy.SelectedValue == null || cbbNamHoc.SelectedValue == null || string.IsNullOrEmpty(maSinhVien))
                    return;

                string tenHocKy = cbbHocKy.SelectedValue.ToString();
                string tenNamHoc = cbbNamHoc.SelectedValue.ToString();

                int maHocKy = bllHocKyNamHoc.LayMaHocKy(tenHocKy, tenNamHoc);
                if (maHocKy == 0) return;

                var dtDiem = bllDiem.LayDiemSinhVienTheoHocKy(maSinhVien, maHocKy);
                
                if (dtDiem.Rows.Count == 0)
                {
                    dgvDiem.Rows.Clear();
                    return;
                }

                dgvDiem.Rows.Clear();

                foreach (DataRow row in dtDiem.Rows)
                {
                    string maMonHoc = row["maMonHoc"].ToString();
                    string tenMonHoc = row["tenMonHoc"].ToString();
                    
                    // Điểm để trống nếu null
                    string diemQT = row["diemQT"] == DBNull.Value ? "" : 
                                   Convert.ToDecimal(row["diemQT"]).ToString("F1");
                    
                    string diemThi = row["diemThi"] == DBNull.Value ? "" : 
                                    Convert.ToDecimal(row["diemThi"]).ToString("F1");

                    string diemTong = "";
                    string diemHe4 = "";
                    string xepLoai = "";
                    string ketQua = "CHUA_CO_DIEM";
                    
                    if (row["diemTong"] != DBNull.Value && row["diemTong"] != null)
                    {
                        double dtong = Convert.ToDouble(row["diemTong"]);
                        diemTong = dtong.ToString("F1");
                        
                        DataTable tempDt = new DataTable();
                        tempDt.Columns.Add("diemTong", typeof(double));
                        DataRow tempRow = tempDt.NewRow();
                        tempRow["diemTong"] = dtong;
                        tempDt.Rows.Add(tempRow);
                        
                        // Gọi hàm BLL để tính he4 và ketQua
                        var processedDt = bllDiem.LayBangDiemTheoKyVaNam(tenHocKy, tenNamHoc);
                        if (processedDt.Rows.Count > 0)
                        {
                            // Tính trực tiếp từ điểm tổng
                            if (dtong >= 8.5) { diemHe4 = "4.0"; xepLoai = "A"; }
                            else if (dtong >= 8.0) { diemHe4 = "3.5"; xepLoai = "B+"; }
                            else if (dtong >= 7.0) { diemHe4 = "3.0"; xepLoai = "B"; }
                            else if (dtong >= 6.5) { diemHe4 = "2.5"; xepLoai = "C+"; }
                            else if (dtong >= 5.0) { diemHe4 = "2.0"; xepLoai = "C"; }
                            else if (dtong >= 4.0) { diemHe4 = "1.5"; xepLoai = "D+"; }
                            else if (dtong >= 1.0) { diemHe4 = "1.0"; xepLoai = "D"; }
                            else { diemHe4 = "0.0"; xepLoai = "F"; }
                        }
                        
                        ketQua = dtong >= 4.0 ? "DAT" : "KHONG_DAT";
                    }

                    dgvDiem.Rows.Add(maMonHoc, tenMonHoc, diemQT, diemThi, diemTong, diemHe4, xepLoai, ketQua);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi");
            }
        }
    }
}
