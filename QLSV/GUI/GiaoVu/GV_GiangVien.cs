using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QLSV.BLL;
using QLSV.DTO;

namespace QLSV.GUI
{
    public partial class GV_GiangVien : Form
    {
        private BLL_GiangVien bllGiangVien;
        private int maGiangVienDangChon = 0;
        private const string ColKhoaComboName = "colTenKhoaGV";

        public GV_GiangVien()
        {
            InitializeComponent();
            bllGiangVien = new BLL_GiangVien();
        }

        private void GV_GiangVien_Load(object sender, EventArgs e)
        {
            try
            {
                TaiDanhSachKhoa();
                TaiTatCaGiangVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu ");
            }
        }


        private void dgvGiangVien_DefaultValuesNeeded(object sender, DataGridViewRowEventArgs e)
        {
            try
            {
                if (dgvGiangVien.Columns.Contains("gioiTinh"))
                    e.Row.Cells["gioiTinh"].Value = "Nam";

                // Try set default Khoa (first row in Khoa list)
                var dtKhoa = bllGiangVien.LayKhoa();
                if (dtKhoa != null && dtKhoa.Rows.Count > 0)
                {
                    string firstMaKhoa = dtKhoa.Rows[0]["maKhoa"].ToString();
                    if (dgvGiangVien.Columns.Contains("maKhoa"))
                        e.Row.Cells["maKhoa"].Value = firstMaKhoa;
                    if (dgvGiangVien.Columns.Contains(ColKhoaComboName))
                        e.Row.Cells[ColKhoaComboName].Value = firstMaKhoa;
                }
            }
            catch { }
        }

        private void TaiDanhSachKhoa()
        {
            var dtKhoa = bllGiangVien.LayKhoa();
            if (dtKhoa == null || dtKhoa.Rows.Count == 0) return;

            if (dgvGiangVien.Columns.Contains(ColKhoaComboName))
            {
                var col = dgvGiangVien.Columns[ColKhoaComboName] as DataGridViewComboBoxColumn;
                if (col != null)
                {
                    col.DataSource = dtKhoa;
                    col.DisplayMember = "tenKhoa";
                    col.ValueMember = "maKhoa";
                }
            }

            if (cbbKhoa != null)
            {
                cbbKhoa.DataSource = dtKhoa.Copy();
                cbbKhoa.DisplayMember = "tenKhoa";
                cbbKhoa.ValueMember = "maKhoa";
                if (cbbKhoa.Items.Count > 0) cbbKhoa.SelectedIndex = 0;
            }
        }

        private void TaiTatCaGiangVien()
        {
            var dt = bllGiangVien.LayGiangVien();
            dgvGiangVien.DataSource = dt;
            CauHinhCot();
            AddOrRebindKhoaComboColumn(); 
        }

        private void TaiGiangVienTheoKhoa(string maKhoa)
        {
            var dt = bllGiangVien.LayGiangVienTheoKhoa(maKhoa);
            dgvGiangVien.DataSource = dt;
            CauHinhCot();
            AddOrRebindKhoaComboColumn();
        }

        private void CauHinhCot()
        {
            if (dgvGiangVien.Columns.Count == 0) return;

            if (dgvGiangVien.Columns.Contains("maGiangVien"))
                 dgvGiangVien.Columns["maGiangVien"].Visible = false;

            if (dgvGiangVien.Columns.Contains("hoTen"))
                dgvGiangVien.Columns["hoTen"].HeaderText = "Họ tên";
            if (dgvGiangVien.Columns.Contains("gioiTinh"))
                dgvGiangVien.Columns["gioiTinh"].HeaderText = "Giới tính";

            if (dgvGiangVien.Columns.Contains("dienThoai"))
                dgvGiangVien.Columns["dienThoai"].HeaderText = "Điện thoại";
            if (dgvGiangVien.Columns.Contains("email"))
                dgvGiangVien.Columns["email"].HeaderText = "Email";
            if (dgvGiangVien.Columns.Contains("maKhoa"))
                dgvGiangVien.Columns["maKhoa"].Visible = false; 

            if (dgvGiangVien.Columns.Contains("maNguoiDung"))
                dgvGiangVien.Columns["maNguoiDung"].Visible = false;

            if (dgvGiangVien.Columns.Contains("tenKhoa"))
                dgvGiangVien.Columns["tenKhoa"].Visible = false;
        }

        private void AddOrRebindKhoaComboColumn()
        {
            // Xóa cột nếu đã có để tránh duplicate
            if (dgvGiangVien.Columns.Contains(ColKhoaComboName))
                dgvGiangVien.Columns.Remove(ColKhoaComboName);

            var dtKhoa = bllGiangVien.LayKhoa();
            if (dtKhoa == null) return;

            var col = new DataGridViewComboBoxColumn
            {
                Name = ColKhoaComboName,
                HeaderText = "Khoa",
                DataSource = dtKhoa,
                DisplayMember = "tenKhoa",
                ValueMember = "maKhoa",
                DataPropertyName = "maKhoa",
                DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton,
                FlatStyle = FlatStyle.Standard
            };
            dgvGiangVien.Columns.Add(col);
        }

        private void dgvGiangVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvGiangVien.Rows.Count) return;
            var row = dgvGiangVien.Rows[e.RowIndex];
            var v = row.Cells["maGiangVien"]?.Value;
            maGiangVienDangChon = (v != null && v != DBNull.Value && int.TryParse(v.ToString(), out var id)) ? id : 0;
        }

        private static string GetCellStr(DataGridViewRow row, string col)
        {
            if (!row.DataGridView.Columns.Contains(col)) return "";
            var v = row.Cells[col].Value;
            return v == null || v == DBNull.Value ? "" : v.ToString().Trim();
        }

        private static string KiemTraBatBuoc_GV(string hoTen, string maKhoa)
        {
            if (string.IsNullOrWhiteSpace(hoTen)) return "Họ tên là bắt buộc.";
            if (string.IsNullOrWhiteSpace(maKhoa)) return "Khoa là bắt buộc.";
            return null;
        }

        private void btnChon_Click(object sender, EventArgs e)
        {
            try
            {
                if (cbbKhoa?.SelectedValue == null) { TaiTatCaGiangVien(); return; }
                var maKhoa = cbbKhoa.SelectedValue.ToString();
                TaiGiangVienTheoKhoa(maKhoa);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lọc theo khoa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThemGV_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvGiangVien.CurrentRow == null) return;
                var r = dgvGiangVien.CurrentRow;

                string hoTen = GetCellStr(r, "hoTen");
                string gioiTinh = GetCellStr(r, "gioiTinh");
                string dienThoai = GetCellStr(r, "dienThoai");
                string email = GetCellStr(r, "email");
                string maKhoa = r.Cells[ColKhoaComboName].Value == null ? "" : r.Cells[ColKhoaComboName].Value.ToString();

                string err = KiemTraBatBuoc_GV(hoTen, maKhoa);
                if (err != null)
                {
                    MessageBox.Show(err, "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var dto = new DTO_GiangVien
                {
                    HoTen = hoTen,
                    GioiTinh = string.IsNullOrWhiteSpace(gioiTinh) ? "Nam" : gioiTinh,
                    DienThoai = dienThoai,
                    Email = email, 
                    MaKhoa = maKhoa
                };

                bool ok = bllGiangVien.ThemGiangVien(dto);
                MessageBox.Show(ok ? "Thêm giảng viên thành công." : "Thêm giảng viên thất bại.", "Kết quả",
                    MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);

                TaiDanhSachKhoa();
                TaiTatCaGiangVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvGiangVien.CurrentRow == null) return;
                var r = dgvGiangVien.CurrentRow;
                var id = r.Cells["maGiangVien"]?.Value;
                if (id == null || id == DBNull.Value || !int.TryParse(id.ToString(), out int maGV))
                {
                    MessageBox.Show("Dòng này chưa có mã giảng viên để cập nhật.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string hoTen = GetCellStr(r, "hoTen");
                string gioiTinh = GetCellStr(r, "gioiTinh");
                string dienThoai = GetCellStr(r, "dienThoai");
                string email = GetCellStr(r, "email");
                string maKhoa = r.Cells[ColKhoaComboName].Value == null ? "" : r.Cells[ColKhoaComboName].Value.ToString();

                string err = KiemTraBatBuoc_GV(hoTen, maKhoa);
                if (err != null)
                {
                    MessageBox.Show(err, "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var dto = new DTO_GiangVien
                {
                    MaGiangVien = maGV,
                    HoTen = hoTen,
                    GioiTinh = string.IsNullOrWhiteSpace(gioiTinh) ? "Nam" : gioiTinh,
                    DienThoai = dienThoai,
                    Email = email, 
                    MaKhoa = maKhoa
                };

                bool ok = bllGiangVien.CapNhatGiangVien(dto);
                MessageBox.Show(ok ? "Cập nhật giảng viên thành công." : "Cập nhật giảng viên thất bại.", "Kết quả",
                    MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);

                TaiDanhSachKhoa();
                TaiTatCaGiangVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvGiangVien.CurrentRow == null) return;

                var id = dgvGiangVien.CurrentRow.Cells["maGiangVien"]?.Value;
                if (id == null || id == DBNull.Value || !int.TryParse(id.ToString(), out int maGV))
                {
                    MessageBox.Show("Dòng này chưa có mã giảng viên để xóa.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show("Xóa giảng viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                bool ok = bllGiangVien.XoaGiangVien(maGV);
                MessageBox.Show(ok ? "Xóa giảng viên thành công." : "Xóa giảng viên thất bại (có ràng buộc).", "Kết quả",
                    MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);

                TaiDanhSachKhoa();
                TaiTatCaGiangVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
