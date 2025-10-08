using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using QLSV.BLL;
using QLSV.DTO;

namespace QLSV.GUI
{
    public partial class GV_Lop : Form
    {
        private BLL_Lop bllLop;
        private const string ColKhoaComboName = "colTenKhoaLop";
        private const string ColNganhComboName = "colTenNganhLop";

        public GV_Lop()
        {
            InitializeComponent();
            bllLop = new BLL_Lop();
        }

        private void GV_Lop_Load(object sender, EventArgs e)
        {
            try
            {
                TaiDanhSachKhoa();
                CaiDatComboBoxNganh();
                TaiTatCaLop();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void dgvLop_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvLop.IsCurrentCellDirty)
            {
                dgvLop.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgvLop_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;

                if (dgvLop.Columns[e.ColumnIndex].Name == ColKhoaComboName)
                {
                    var row = dgvLop.Rows[e.RowIndex];
                    var v = row.Cells[ColKhoaComboName].Value;
                    string maKhoa = v == null || v == DBNull.Value ? "" : v.ToString();

                    DataTable dtNganh = string.IsNullOrEmpty(maKhoa)
                        ? bllLop.LayDanhSachNganh()
                        : bllLop.LayDanhSachNganhTheoKhoa(maKhoa);

                    var nganhCell = row.Cells[ColNganhComboName] as DataGridViewComboBoxCell;
                    if (nganhCell != null)
                    {
                        nganhCell.DataSource = dtNganh;
                        nganhCell.DisplayMember = "tenNganh";
                        nganhCell.ValueMember = "maNganh";

                        if (nganhCell.Value != null && nganhCell.Value != DBNull.Value)
                        {
                            string currentMaNganh = nganhCell.Value.ToString();
                            if (dtNganh.Select($"maNganh = '{currentMaNganh.Replace("'", "''")}'").Length == 0)
                            {
                                nganhCell.Value = null;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi : " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvLop_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            try
            {
                foreach (DataGridViewRow row in dgvLop.Rows)
                {
                    bool isExisting = row.Cells["maLop"] != null &&
                                      row.Cells["maLop"].Value != null &&
                                      row.Cells["maLop"].Value != DBNull.Value &&
                                      !string.IsNullOrWhiteSpace(row.Cells["maLop"].Value.ToString());

                    if (dgvLop.Columns.Contains("maLop"))
                        dgvLop.Columns["maLop"].ReadOnly = true; 


                    if (row.Cells[ColNganhComboName] is DataGridViewComboBoxCell nganhCell)
                    {
                        nganhCell.ReadOnly = isExisting;
                    }
                }
            }
            catch {}
        }

        private void TaiDanhSachKhoa()
        {
            var dt = bllLop.LayDanhSachKhoa();
            cbbKhoa.DataSource = dt;
            cbbKhoa.DisplayMember = "tenKhoa";
            cbbKhoa.ValueMember = "maKhoa";
            if (cbbKhoa.Items.Count > 0) cbbKhoa.SelectedIndex = 0;
        }

        private void CaiDatComboBoxNganh()
        {
            if (cbbKhoa.SelectedValue == null) return;
            var dt = bllLop.LayDanhSachNganhTheoKhoa(cbbKhoa.SelectedValue.ToString());
            cbbNganh.DataSource = dt;
            cbbNganh.DisplayMember = "tenNganh";
            cbbNganh.ValueMember = "maNganh";
            if (cbbNganh.Items.Count > 0) cbbNganh.SelectedIndex = 0;
        }

        private void cbbKhoa_SelectedIndexChanged(object sender, EventArgs e)
        {
            CaiDatComboBoxNganh();
        }

        private void TaiTatCaLop()
        {
            var dt = bllLop.LayDanhSachLop();
            dgvLop.DataSource = dt;
            CauHinhCot();
            BuildOrRebindComboColumns();
        }

        private void CauHinhCot()
        {
            if (dgvLop.Columns.Count == 0) return;

            if (dgvLop.Columns.Contains("maLop"))
                dgvLop.Columns["maLop"].HeaderText = "Mã lớp";
            if (dgvLop.Columns.Contains("tenLop"))
                dgvLop.Columns["tenLop"].HeaderText = "Tên lớp";

            // Ẩn cột nguồn, sẽ thay bằng 2 cột combobox
            if (dgvLop.Columns.Contains("maKhoa"))
                dgvLop.Columns["maKhoa"].Visible = false;
            if (dgvLop.Columns.Contains("tenKhoa"))
                dgvLop.Columns["tenKhoa"].Visible = false;
            if (dgvLop.Columns.Contains("tenNganh"))
                dgvLop.Columns["tenNganh"].Visible = false;
            if (dgvLop.Columns.Contains("maNganh"))
                dgvLop.Columns["maNganh"].Visible = false;
        }

        private void BuildOrRebindComboColumns()
        {
            // Khoa
            if (dgvLop.Columns.Contains(ColKhoaComboName))
                dgvLop.Columns.Remove(ColKhoaComboName);

            var dtKhoa = bllLop.LayDanhSachKhoa();
            var colKhoa = new DataGridViewComboBoxColumn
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
            dgvLop.Columns.Add(colKhoa);

            // Ngành
            if (dgvLop.Columns.Contains(ColNganhComboName))
                dgvLop.Columns.Remove(ColNganhComboName);

            // Default: tất cả ngành, sẽ filter theo từng dòng khi đổi Khoa
            var dtNganhAll = bllLop.LayDanhSachNganh();
            var colNganh = new DataGridViewComboBoxColumn
            {
                Name = ColNganhComboName,
                HeaderText = "Ngành",
                DataSource = dtNganhAll,
                DisplayMember = "tenNganh",
                ValueMember = "maNganh",
                DataPropertyName = "maNganh",
                DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton,
                FlatStyle = FlatStyle.Standard
            };
            dgvLop.Columns.Add(colNganh);

            if (dgvLop.Columns.Contains("maLop")) dgvLop.Columns["maLop"].DisplayIndex = 0;
            if (dgvLop.Columns.Contains("tenLop")) dgvLop.Columns["tenLop"].DisplayIndex = 1;
            dgvLop.Columns[ColKhoaComboName].DisplayIndex = 2;
            dgvLop.Columns[ColNganhComboName].DisplayIndex = 3;
        }

        private static string GetCellStr(DataGridViewRow row, string col)
        {
            if (!row.DataGridView.Columns.Contains(col)) return "";
            var v = row.Cells[col].Value;
            return v == null || v == DBNull.Value ? "" : v.ToString().Trim();
        }

        private void btnThemLop_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvLop.CurrentRow == null) return;
                var r = dgvLop.CurrentRow;

                string maLop = GetCellStr(r, "maLop");
                string tenLop = GetCellStr(r, "tenLop");
                if (string.IsNullOrWhiteSpace(tenLop)) tenLop = maLop;

                // lấy từ combo
                string maKhoa = r.Cells[ColKhoaComboName].Value?.ToString();
                string maNganh = r.Cells[ColNganhComboName].Value?.ToString();

                if (string.IsNullOrWhiteSpace(maLop) || string.IsNullOrWhiteSpace(maKhoa) || string.IsNullOrWhiteSpace(maNganh))
                {
                    MessageBox.Show("Cần nhập Mã lớp, chọn Khoa và Ngành.", "Thiếu thông tin",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (bllLop.KiemTraMaLopTonTai(maLop))
                {
                    MessageBox.Show("Mã lớp đã tồn tại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var dto = new DTO_Lop { MaLop = maLop.Trim(), TenLop = tenLop.Trim(), MaNganh = maNganh.Trim() };
                bool ok = bllLop.ThemLop(dto);

                MessageBox.Show(ok ? "Thêm lớp thành công." : "Thêm lớp thất bại.",
                    "Kết quả", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);

                TaiDanhSachKhoa();
                CaiDatComboBoxNganh();
                TaiTatCaLop();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm lớp: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvLop.CurrentRow == null) return;
                var r = dgvLop.CurrentRow;

                string maLop = GetCellStr(r, "maLop");
                if (string.IsNullOrWhiteSpace(maLop))
                {
                    MessageBox.Show("Cần có Mã lớp để cập nhật.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maNganh = r.Cells["maNganh"] != null && r.Cells["maNganh"].Value != null
                    ? r.Cells["maNganh"].Value.ToString()
                    : r.Cells[ColNganhComboName].Value?.ToString();

                string tenLop = GetCellStr(r, "tenLop");
                if (string.IsNullOrWhiteSpace(tenLop)) tenLop = maLop;

                if (string.IsNullOrWhiteSpace(maNganh))
                {
                    MessageBox.Show("Không được sửa mã ngành của lớp đã tồn tại.", "Cảnh báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    TaiTatCaLop();
                    return;
                }

                var dto = new DTO_Lop { MaLop = maLop.Trim(), TenLop = tenLop.Trim(), MaNganh = maNganh.Trim() };
                bool ok = bllLop.CapNhatLop(dto);

                MessageBox.Show(ok ? "Cập nhật lớp thành công." : "Cập nhật lớp thất bại.",
                    "Kết quả", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);

                TaiDanhSachKhoa();
                CaiDatComboBoxNganh();
                TaiTatCaLop();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật lớp: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvLop.CurrentRow == null) return;
                var r = dgvLop.CurrentRow;
                string maLop = GetCellStr(r, "maLop");
                if (string.IsNullOrWhiteSpace(maLop))
                {
                    MessageBox.Show("Dòng này chưa có Mã lớp để xóa.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                bool ok = bllLop.XoaLop(maLop);
                MessageBox.Show(ok ? "Xóa lớp thành công." : "Không thể xóa lớp (có thể đã có sinh viên).",
                    "Kết quả", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);

                TaiDanhSachKhoa();
                CaiDatComboBoxNganh();
                TaiTatCaLop();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa lớp: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            try
            {
                string maKhoa = cbbKhoa.SelectedValue?.ToString() ?? "";

                string keepMaNganh = cbbNganh.SelectedValue?.ToString();
                var dtNganh = bllLop.LayDanhSachNganhTheoKhoa(maKhoa);
                cbbNganh.DataSource = dtNganh;
                cbbNganh.DisplayMember = "tenNganh";
                cbbNganh.ValueMember = "maNganh";

                if (!string.IsNullOrEmpty(keepMaNganh) &&
                    dtNganh.Select($"maNganh = '{keepMaNganh.Replace("'", "''")}'").Any())
                    cbbNganh.SelectedValue = keepMaNganh;
                else if (cbbNganh.Items.Count > 0)
                    cbbNganh.SelectedIndex = 0;

                string maNganh = cbbNganh.SelectedValue?.ToString() ?? "";

                var dt = bllLop.TimLopTheoKhoaVaNganh(maKhoa, maNganh);
                dgvLop.DataSource = dt;
                CauHinhCot();
                BuildOrRebindComboColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm lớp: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
