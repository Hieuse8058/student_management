using System;
using System.Data;
using System.Windows.Forms;
using QLSV.BLL;
using QLSV.DTO;

namespace QLSV.GUI.GiaoVu
{
    public partial class GV_KhoaNganh : Form
    {
        private readonly BLL_KhoaNganh _bll = new BLL_KhoaNganh();
        private const string ColKhoaComboName = "colTenKhoa";

        public GV_KhoaNganh()
        {
            InitializeComponent();
        }

        private void GV_KhoaNganh_Load(object sender, EventArgs e)
        {
            try
            {
                CaiDatGrid();
                LoadTheoMode();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CaiDatGrid()
        {
            dgvKhoaNganh.AutoGenerateColumns = true;
        }

        private void btnChon_Click(object sender, EventArgs e)
        {
            LoadTheoMode();
        }

        private void LoadTheoMode()
        {
            if (rdoKhoa != null && rdoKhoa.Checked)
                LoadKhoa();
            else
                LoadNganh();
        }

        private void LoadKhoa()
        {
            try
            {
                RemoveKhoaComboColumn();
                var dt = _bll.LayKhoa();
                dgvKhoaNganh.DataSource = null;
                dgvKhoaNganh.Columns.Clear();
                dgvKhoaNganh.DataSource = dt;

                if (dgvKhoaNganh.Columns.Contains("maKhoa"))
                {
                    var c = dgvKhoaNganh.Columns["maKhoa"];
                    c.HeaderText = "Mã khoa";
                    c.Visible = true;
                    c.ReadOnly = false; 
                }
                if (dgvKhoaNganh.Columns.Contains("tenKhoa"))
                {
                    var c = dgvKhoaNganh.Columns["tenKhoa"];
                    c.HeaderText = "Tên khoa";
                    c.Visible = true;
                    c.ReadOnly = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load khoa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadNganh()
        {
            try
            {
                var dt = _bll.LayNganh();
                dgvKhoaNganh.DataSource = null;
                dgvKhoaNganh.Columns.Clear();
                dgvKhoaNganh.DataSource = dt;

                if (dgvKhoaNganh.Columns.Contains("maKhoa"))
                    dgvKhoaNganh.Columns["maKhoa"].Visible = false;
                if (dgvKhoaNganh.Columns.Contains("tenKhoa"))
                    dgvKhoaNganh.Columns["tenKhoa"].Visible = false;

                if (dgvKhoaNganh.Columns.Contains("maNganh"))
                {
                    dgvKhoaNganh.Columns["maNganh"].HeaderText = "Mã ngành";
                    dgvKhoaNganh.Columns["maNganh"].ReadOnly = false; 
                }
                if (dgvKhoaNganh.Columns.Contains("tenNganh"))
                {
                    dgvKhoaNganh.Columns["tenNganh"].HeaderText = "Tên ngành";
                    dgvKhoaNganh.Columns["tenNganh"].ReadOnly = false;
                }

                AddOrRebindKhoaComboColumn();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load ngành: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddOrRebindKhoaComboColumn()
        {
            RemoveKhoaComboColumn();

            var dtKhoa = _bll.LayDanhSachKhoa();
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
            dgvKhoaNganh.Columns.Add(col);
        }

        private void RemoveKhoaComboColumn()
        {
            if (dgvKhoaNganh.Columns.Contains(ColKhoaComboName))
                dgvKhoaNganh.Columns.Remove(ColKhoaComboName);
        }

        private static string GetCellStr(DataGridViewRow row, string col)
        {
            if (!row.DataGridView.Columns.Contains(col)) return "";
            var v = row.Cells[col].Value;
            return v == null || v == DBNull.Value ? "" : v.ToString().Trim();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvKhoaNganh.CurrentRow == null) return;
                var row = dgvKhoaNganh.CurrentRow;

                if (rdoKhoa != null && rdoKhoa.Checked)
                {
                    string maKhoa = GetCellStr(row, "maKhoa");
                    string tenKhoa = GetCellStr(row, "tenKhoa");

                    if (string.IsNullOrWhiteSpace(maKhoa) || string.IsNullOrWhiteSpace(tenKhoa))
                    {
                        MessageBox.Show("Vui lòng nhập Mã khoa và Tên khoa.", "Thiếu thông tin",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var ok = _bll.ThemKhoa(new DTO_Khoa
                    {
                        MaKhoa = maKhoa.Trim(),
                        TenKhoa = tenKhoa.Trim()
                    });

                    MessageBox.Show(ok ? "Thêm khoa thành công." : "Thêm khoa thất bại (mã có thể đã tồn tại).",
                        "Kết quả", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                }
                else
                {
                    string maNganh = GetCellStr(row, "maNganh");
                    string tenNganh = GetCellStr(row, "tenNganh");

                    string maKhoa = "";
                    if (dgvKhoaNganh.Columns.Contains(ColKhoaComboName))
                    {
                        var v = row.Cells[ColKhoaComboName].Value;
                        maKhoa = v == null || v == DBNull.Value ? "" : v.ToString();
                    }

                    if (string.IsNullOrWhiteSpace(maNganh) ||
                        string.IsNullOrWhiteSpace(tenNganh) ||
                        string.IsNullOrWhiteSpace(maKhoa))
                    {
                        MessageBox.Show("Vui lòng nhập Mã ngành, Tên ngành và chọn Khoa.", "Thiếu thông tin",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var ok = _bll.ThemNganh(new DTO_Nganh
                    {
                        MaNganh = maNganh.Trim(),
                        TenNganh = tenNganh.Trim(),
                        MaKhoa = maKhoa.Trim()
                    });

                    MessageBox.Show(ok ? "Thêm ngành thành công." : "Thêm ngành thất bại (mã có thể đã tồn tại).",
                        "Kết quả", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                LoadTheoMode();
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvKhoaNganh.CurrentRow == null) return;
                var row = dgvKhoaNganh.CurrentRow;

                if (rdoKhoa != null && rdoKhoa.Checked)
                {
                    string maKhoa = GetCellStr(row, "maKhoa");
                    string tenKhoa = GetCellStr(row, "tenKhoa");

                    if (string.IsNullOrWhiteSpace(maKhoa) || string.IsNullOrWhiteSpace(tenKhoa))
                    {
                        MessageBox.Show("Vui lòng nhập Mã khoa và Tên khoa.", "Thiếu thông tin",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var ok = _bll.CapNhatKhoa(new DTO_Khoa
                    {
                        MaKhoa = maKhoa.Trim(),
                        TenKhoa = tenKhoa.Trim()
                    });

                    MessageBox.Show(ok ? "Cập nhật khoa thành công." : "Cập nhật khoa thất bại.",
                        "Kết quả", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                }
                else
                {
                    string maNganh = GetCellStr(row, "maNganh");
                    string tenNganh = GetCellStr(row, "tenNganh");
                    string maKhoa = "";
                    if (dgvKhoaNganh.Columns.Contains(ColKhoaComboName))
                    {
                        var v = row.Cells[ColKhoaComboName].Value;
                        maKhoa = v == null || v == DBNull.Value ? "" : v.ToString();
                    }

                    if (string.IsNullOrWhiteSpace(maNganh) ||
                        string.IsNullOrWhiteSpace(tenNganh) ||
                        string.IsNullOrWhiteSpace(maKhoa))
                    {
                        MessageBox.Show("Vui lòng nhập Mã ngành, Tên ngành và chọn Khoa.", "Thiếu thông tin",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var ok = _bll.CapNhatNganh(new DTO_Nganh
                    {
                        MaNganh = maNganh.Trim(),
                        TenNganh = tenNganh.Trim(),
                        MaKhoa = maKhoa.Trim()
                    });

                    MessageBox.Show(ok ? "Cập nhật ngành thành công." : "Cập nhật ngành thất bại.",
                        "Kết quả", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                LoadTheoMode();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvKhoaNganh.CurrentRow == null) return;
                var row = dgvKhoaNganh.CurrentRow;

                if (rdoKhoa != null && rdoKhoa.Checked)
                {
                    string maKhoa = GetCellStr(row, "maKhoa");
                    if (string.IsNullOrWhiteSpace(maKhoa))
                    {
                        MessageBox.Show("Vui lòng chọn khoa để xóa.", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var ok = _bll.XoaKhoa(maKhoa.Trim());
                    MessageBox.Show(ok ? "Xóa khoa thành công." : "Không thể xóa khoa (đang có ngành liên quan).",
                        "Kết quả", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                }
                else
                {
                    string maNganh = GetCellStr(row, "maNganh");
                    if (string.IsNullOrWhiteSpace(maNganh))
                    {
                        MessageBox.Show("Vui lòng chọn ngành để xóa.", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }


                    var ok = _bll.XoaNganh(maNganh.Trim());
                    MessageBox.Show(ok ? "Xóa ngành thành công." : "Không thể xóa ngành (đang có lớp liên quan).",
                        "Kết quả", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                LoadTheoMode();
            }
        }
    }
}
