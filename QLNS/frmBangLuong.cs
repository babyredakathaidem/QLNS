using System;
using System.Data;
using System.Windows.Forms;
using BUS;
using DTO;
using GUI.Common;

namespace GUI
{
    public partial class frmBangLuong : Form
    {
        public frmBangLuong()
        {
            InitializeComponent();
        }

        private void frmBangLuong_Load(object sender, EventArgs e)
        {
            dtpStart.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpEnd.Value = DateTime.Today;

            // Tạo lương nếu chưa có
            SinhTuDongBangLuong();

            LoadBangLuong();
        }

        private void SinhTuDongBangLuong()
        {
            int thang = dtpStart.Value.Month;
            int nam = dtpStart.Value.Year;
            var dt = BangLuong_BUS.TinhLuongTheoChamCong(thang, nam);

            foreach (DataRow row in dt.Rows)
            {
                string maNV = row["MaNhanVien"].ToString();

                // ✅ Không tạo trùng lương
                if (BangLuong_BUS.DaCoBangLuong(maNV, dtpStart.Value, dtpEnd.Value))
                    continue;

                decimal luongCB = Convert.ToDecimal(row["LuongCoBan"]);
                int soNgayLam = Convert.ToInt32(row["SoNgayLam"]);
                int soNgayNghi = Convert.ToInt32(row["SoNgayNghi"]);
                decimal luongThucNhan = Convert.ToDecimal(row["LuongThucNhan"]);

                string maLuong = "ML" + DateTime.Now.ToString("yyMMddHHmmssfff") + maNV.Substring(maNV.Length - 2);

                var dto = new BangLuong_DTO
                {
                    MaLuong = maLuong,
                    MaNhanVien = maNV,
                    TuNgay = dtpStart.Value,
                    DenNgay = dtpEnd.Value,
                    LuongCoBan = luongCB,
                    SoNgayLam = soNgayLam,
                    SoNgayNghi = soNgayNghi,
                    Thuong = 0,
                    KhauTru = 0,
                    LuongThucNhan = luongThucNhan
                };

                BangLuong_BUS.LuuLuong(dto);
            }
        }

        private void LoadBangLuong()
        {
            int thang = dtpStart.Value.Month;
            int nam = dtpStart.Value.Year;
            dgvBL.AutoGenerateColumns = false;
            DataTable dt = BangLuong_BUS.TinhLuongTheoThang(thang, nam);

            // ✅ Lọc dữ liệu theo quyền
            if (GlobalConfig.CurrentRole == "NhanVien")
            {
                dt = dt.Select($"MaNhanVien = '{GlobalConfig.MaNhanVien}'").CopyToDataTable();
                btnLuu.Enabled = false;
            }
            else if (GlobalConfig.CurrentRole == "QuanLy")
            {
                dt = dt.Select($"Quyen = 'NhanVien' OR MaNhanVien = '{GlobalConfig.MaNhanVien}'").CopyToDataTable();
            }

            dgvBL.DataSource = dt;

            // Format tiền
            foreach (string col in new[] { "LuongCoBan", "Thuong", "KhauTru", "LuongThucNhan" })
            {
                if (dgvBL.Columns.Contains(col))
                    dgvBL.Columns[col].DefaultCellStyle.Format = "#,##0 'đ'";
            }

            if (dgvBL.Columns.Contains("MaNhanVien"))
                dgvBL.Columns["MaNhanVien"].Visible = false;
        }

        private void dgvBL_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvBL.Rows[e.RowIndex];

            txtMaLuong.Text = row.Cells["MaLuong"].Value?.ToString();
            txtMaNV.Text = row.Cells["MaNhanVien"].Value?.ToString();
            txtThuong.Text = row.Cells["Thuong"].Value?.ToString() ?? "0";
            txtKhautru.Text = row.Cells["KhauTru"].Value?.ToString() ?? "0";
            txtLuongThucNhan.Text = row.Cells["LuongThucNhan"].Value?.ToString() ?? "0";

            KiemTraPhanQuyen(txtMaNV.Text);
        }

        private void KiemTraPhanQuyen(string maNV)
        {
            // Nhân viên không được sửa
            if (GlobalConfig.CurrentRole == "NhanVien")
            {
                txtThuong.Enabled = false;
                txtKhautru.Enabled = false;
                btnLuu.Enabled = false;
                return;
            }

            // Quản lý không được sửa lương của chính mình
            if (GlobalConfig.CurrentRole == "QuanLy" && maNV == GlobalConfig.MaNhanVien)
            {
                txtThuong.Enabled = false;
                txtKhautru.Enabled = false;
                btnLuu.Enabled = false;
                return;
            }

            // Admin hoặc Quản lý sửa nhân viên
            txtThuong.Enabled = true;
            txtKhautru.Enabled = true;
            btnLuu.Enabled = true;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNV.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên.", "Thông báo");
                return;
            }

            decimal luongCoBan = BangLuong_BUS.LayLuongCoBan(txtMaNV.Text);
            int soNgayLam = BangLuong_BUS.DemSoNgayLam(txtMaNV.Text, dtpStart.Value, dtpEnd.Value);
            int soNgayNghi = BangLuong_BUS.DemSoNgayNghi(txtMaNV.Text, dtpStart.Value, dtpEnd.Value);

            if (string.IsNullOrEmpty(txtMaLuong.Text))
                txtMaLuong.Text = "ML" + DateTime.Now.ToString("yyMMddHHmmssfff");

            decimal thuong = decimal.TryParse(txtThuong.Text.Replace("đ", "").Trim(), out var t) ? t : 0;
            decimal khauTru = decimal.TryParse(txtKhautru.Text.Replace("đ", "").Trim(), out var k) ? k : 0;
            decimal luongThucNhan = (luongCoBan / 30 * soNgayLam) + thuong - khauTru;

            txtLuongThucNhan.Text = luongThucNhan.ToString("#,##0") + " đ";

            var dto = new BangLuong_DTO
            {
                MaLuong = txtMaLuong.Text,
                MaNhanVien = txtMaNV.Text,
                TuNgay = dtpStart.Value,
                DenNgay = dtpEnd.Value,
                LuongCoBan = luongCoBan,
                SoNgayLam = soNgayLam,
                SoNgayNghi = soNgayNghi,
                Thuong = thuong,
                KhauTru = khauTru,
                LuongThucNhan = luongThucNhan
            };

            if (BangLuong_BUS.LuuLuong(dto))
            {
                MessageBox.Show("Lưu thành công!", "Thông báo");
                LoadBangLuong();
                ChonDongVuaLuu();
            }
            else
            {
                MessageBox.Show("Lưu thất bại!", "Lỗi");
            }
        }

        private void ChonDongVuaLuu()
        {
            foreach (DataGridViewRow row in dgvBL.Rows)
            {
                if (row.Cells["MaLuong"].Value?.ToString() == txtMaLuong.Text)
                {
                    row.Selected = true;
                    dgvBL.FirstDisplayedScrollingRowIndex = row.Index;
                    break;
                }
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            txtMaLuong.Clear();
            txtMaNV.Clear();
            txtThuong.Clear();
            txtKhautru.Clear();
            txtLuongThucNhan.Clear();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            LoadBangLuong();
        }
    }
}
