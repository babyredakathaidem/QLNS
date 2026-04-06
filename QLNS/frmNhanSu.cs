using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Net.Http;
using BUS;
using Newtonsoft.Json;
using GUI.Common;
using DTO;

namespace GUI
{
    public partial class frmNhanSu : Form
    {
        private List<Province> allProvinces = new List<Province>();
        private bool isThemMoi = false;
        public frmNhanSu()
        {
            InitializeComponent();
        }
        private void LoadChucVuTheoQuyen()
        {
            DataTable dtChucVu = ChucVu_BUS.LayTatCa();


            if (GlobalConfig.CurrentRole == "QuanLy")
            {
                // Tạo bảng mới có cùng cấu trúc
                DataTable dtLoc = dtChucVu.Clone();

                foreach (DataRow row in dtChucVu.Rows)
                {
                    string tenChucVu = row["TenChucVu"].ToString().Trim().ToLower();
                    if (tenChucVu != "quản lý") // so sánh không phân biệt hoa thường
                    {
                        dtLoc.ImportRow(row);
                    }
                }

                cbMachucvu.DataSource = dtLoc;
            }
            else
            {
                cbMachucvu.DataSource = dtChucVu;
            }

            cbMachucvu.DisplayMember = "TenChucVu";
            cbMachucvu.ValueMember = "MaChucVu";

            if (cbMachucvu.Items.Count > 0)
                cbMachucvu.SelectedIndex = 0;

        }

        private async void frmNhanSu_Load(object sender, EventArgs e)
        {

            if (GlobalConfig.CurrentRole == "NhanVien")
            {
                tabpageCNNS.Enabled = false;
            }
            
            LoadChucVuTheoQuyen();
            await LoadTinhVaHuyen();
            //LoadChucVu();
            LoadNhanVien();
            dgvNS1.SelectionChanged += dgvNS1_SelectionChanged;
        }

        private void LoadNhanVien()
        {
            dgvNS12.AutoGenerateColumns = false;
            dgvNS12.DataSource = NhanVienBUS.LayDanhSach(); // gọi BUS → DAO → DB

            dgvNS1.AutoGenerateColumns = false;
            dgvNS1.DataSource = NhanVienBUS.LayDanhSach();
        }
        private void LoadChucVu()
        {
            var chucvu = NhanVienBUS.LayDanhSachChucVu();
            cbMachucvu.DataSource = chucvu;
            cbMachucvu.DisplayMember = "TenChucVu";
            cbMachucvu.ValueMember = "MaChucVu";
            cbMachucvu.SelectedIndex = 0;
            cbMachucvu.SelectedIndexChanged += cbMachucvu_SelectedIndexChanged;

        }
        private void HienThiThongTinNhanVien()
        {
            if (dgvNS1.SelectedRows.Count == 0) return;

            var row = dgvNS1.SelectedRows[0];

            txtMaNhanVien.Text = row.Cells[0].Value?.ToString();
            txtHoTen.Text = row.Cells[1].Value?.ToString();
            txtSdt.Text = row.Cells[4].Value?.ToString();
            txtEmail.Text = row.Cells[5].Value?.ToString();
            cbMachucvu.Text = row.Cells[7].Value?.ToString();
            dtNgaysinh.Value = Convert.ToDateTime(row.Cells[3].Value);
            dtNgayvaolam.Value = Convert.ToDateTime(row.Cells[8].Value);

            string gioiTinh = row.Cells[2].Value?.ToString();
            radNam.Checked = gioiTinh == "Nam";
            radNu.Checked = gioiTinh == "Nữ";

            string diaChi = row.Cells[6].Value?.ToString();
            if (!string.IsNullOrEmpty(diaChi))
            {
                string[] parts = diaChi.Split(',');
                cbTinh.Text = parts.Length > 0 ? parts[0].Trim() : "";
                cbHuyen.Text = parts.Length > 1 ? parts[1].Trim() : "";
                txtChitiet.Text = parts.Length > 2 ? parts[2].Trim() : "";
            }
        }
        private void dgvNS1_SelectionChanged(object sender, EventArgs e)
        {
            HienThiThongTinNhanVien();
        }

        private async Task LoadTinhVaHuyen()
        {
            string url = "https://provinces.open-api.vn/api/?depth=2";

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    string json = await client.GetStringAsync(url);
                    allProvinces = JsonConvert.DeserializeObject<List<Province>>(json);

                    cbTinh.DataSource = allProvinces;
                    cbTinh.DisplayMember = "Name";
                    cbTinh.ValueMember = "Code";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không load được tỉnh/huyện: " + ex.Message);
                }
            }
        }
        private void cbTinh_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbTinh.SelectedItem is Province selectedProvince)
            {
                cbHuyen.DataSource = selectedProvince.Districts;
                cbHuyen.DisplayMember = "Name";
                cbHuyen.ValueMember = "Code";
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            isThemMoi = true;
            ClearInput();
            EnableInputs(true);
            txtMaNhanVien.Enabled = false; // Không cho nhập tay mã NV
            btnThem.Enabled = btnSua.Enabled = false;
            btnLuu.Enabled = btnHuy.Enabled = true;
        }


        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Chọn nhân viên để sửa.", "Thông báo");
                return;
            }
            isThemMoi = false;
            EnableInputs(true);
            txtMaNhanVien.Enabled = false;
            btnThem.Enabled = btnSua.Enabled = false;
            btnLuu.Enabled = btnHuy.Enabled = true;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string maNV = txtMaNhanVien.Text;
            if (string.IsNullOrWhiteSpace(maNV)) return;

            DialogResult result = MessageBox.Show("Bạn chắc chắn muốn xoá?", "Xác nhận", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                if (NhanVienBUS.Xoa(maNV))
                {
                    MessageBox.Show("Xoá thành công.");
                    LoadNhanVien();
                    ClearInput();
                }
                else
                {
                    MessageBox.Show("Không xoá được.");
                }
            }
        }


        private void ResetForm()
        {
            ClearInput();
            EnableInputs(false);
            btnThem.Enabled = btnSua.Enabled = true;
            btnLuu.Enabled = btnHuy.Enabled = false;
            txtMaNhanVien.Enabled = true;
        }




        private void EnableInputs(bool enable)
        {
            foreach (Control ctrl in panel.Controls)
            {
                if (ctrl is TextBox || ctrl is ComboBox || ctrl is DateTimePicker)
                    ctrl.Enabled = enable;
            }
            radNam.Enabled = radNu.Enabled = enable;
        }

        private void ClearInput()
        {
            txtMaNhanVien.Text = txtHoTen.Text = txtSdt.Text = txtEmail.Text = txtChitiet.Text = "";
            cbTinh.SelectedIndex = cbHuyen.SelectedIndex = cbMachucvu.SelectedIndex = -1;
            dtNgaysinh.Value = dtNgayvaolam.Value = DateTime.Now;
            radNam.Checked = radNu.Checked = false;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNhanVien.Text))
            {
                MessageBox.Show("Mã nhân viên không được để trống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaNhanVien.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Họ tên không được để trống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return;
            }
            if (!radNam.Checked && !radNu.Checked)
            {
                MessageBox.Show("Vui lòng chọn giới tính.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cbTinh.SelectedIndex == -1 || cbHuyen.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn đầy đủ Tỉnh và Huyện.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cbMachucvu.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn chức vụ!", "Thiếu thông tin");
                return;
            }

            string maChucVu = cbMachucvu.SelectedValue.ToString();
            string maNhanVien = isThemMoi ? NhanVienBUS.SinhMaNhanVien(maChucVu) : txtMaNhanVien.Text;

            NhanVienDTO nv = new NhanVienDTO
            {
                MaNhanVien = maNhanVien,
                HoTen = txtHoTen.Text,
                GioiTinh = radNam.Checked ? "Nam" : "Nữ",
                NgaySinh = dtNgaysinh.Value,
                SoDienThoai = txtSdt.Text,
                Email = txtEmail.Text,
                DiaChi = $"{cbTinh.Text}, {cbHuyen.Text}, {txtChitiet.Text}",
                MaChucVu = maChucVu,
                NgayVaoLam = dtNgayvaolam.Value
            };

            bool thanhCong = isThemMoi ? NhanVienBUS.Them(nv) : NhanVienBUS.CapNhat(nv);

            if (thanhCong)
            {
                MessageBox.Show("Lưu thành công!");
                LoadNhanVien();
                ResetForm();
            }
            else
            {
                MessageBox.Show("Lưu thất bại.");
            }
            if (isThemMoi)
            {
                string _maNhanVien = nv.MaNhanVien;
                string tenDangNhap = nv.MaNhanVien;
                string matKhauMacDinh = nv.SoDienThoai;
                string quyen = GetQuyenTuChucVu(nv.MaChucVu);

                TaiKhoan_BUS.ThemMoi(maNhanVien, tenDangNhap, matKhauMacDinh, quyen);
            }
        }
        private void cbMachucvu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isThemMoi && cbMachucvu.SelectedValue != null)
            {
                string maChucVu = cbMachucvu.SelectedValue.ToString();
                txtMaNhanVien.Text = NhanVienBUS.SinhMaNhanVien(maChucVu);
            }
        }


        private void btnHuy_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                LoadNhanVien();
                return;
            }
            dgvNS12.DataSource = NhanVienBUS.TimKiemNhanVien(keyword);
        }

        private void btnTimKiem2_Click(object sender, EventArgs e)
        {
            string keyw = txtTimKiem2.Text.Trim();
            if (string.IsNullOrEmpty(keyw))
            {
                LoadNhanVien();
                return;
            }
            dgvNS1.DataSource = NhanVienBUS.TimKiemNhanVien(keyw);
        }
        private string GetQuyenTuChucVu(string maChucVu)
        {
            if (maChucVu.StartsWith("QL"))8
                return "QuanLy"; // hoặc "Admin", tuỳ theo hệ thống DB

            return "NhanVien"; // mặc định
        }

    }
}
