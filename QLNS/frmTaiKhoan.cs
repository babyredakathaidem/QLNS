// GUI - frmTaiKhoan.cs (quản lý tài khoản: thêm, sửa, xóa, đổi mật khẩu)
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using BUS;
using DAO;
using DTO;


namespace GUI
{
    public partial class frmTaiKhoan : Form
    {
        public frmTaiKhoan()
        {
            InitializeComponent();
            LoadDanhSachTaiKhoan();
        }

        private void LoadDanhSachTaiKhoan()
        {
            dgvTK.DataSource = TaiKhoan_BUS.LayTatCa();
            dgvTK.AutoGenerateColumns = false;

            dgvTK1.DataSource = TaiKhoan_BUS.LayTatCa();
            dgvTK1.AutoGenerateColumns = false;
        }


        private void btnSua_Click(object sender, EventArgs e)
        {
            TaiKhoan_DTO tk = new TaiKhoan_DTO
            {
                TenDangNhap = txtTentaikhoan.Text.Trim(),
                MatKhau = txtMatkhau.Text.Trim(),
                Quyen = cbQuyen.Text
            };

            if (TaiKhoan_BUS.CapNhatTaiKhoan(tk))
            {
                MessageBox.Show("Cập nhật thành công");
                LoadDanhSachTaiKhoan();
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string ten = txtTentaikhoan.Text.Trim();
            if (string.IsNullOrEmpty(ten)) return;

            DialogResult r = MessageBox.Show("Xác nhận xóa tài khoản?", "Xóa", MessageBoxButtons.YesNo);
            if (r == DialogResult.Yes)
            {
                if (TaiKhoan_BUS.XoaTaiKhoan(ten))
                {
                    MessageBox.Show("Đã xóa");
                    LoadDanhSachTaiKhoan();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại");
                }
            }
        }

        private void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            string ten = txtTentaikhoan.Text.Trim();
            string mkMoi = txtMatkhau.Text.Trim();

            if (TaiKhoan_BUS.DoiMatKhau(ten, mkMoi))
            {
                MessageBox.Show("Đổi mật khẩu thành công");
            }
            else
            {
                MessageBox.Show("Đổi mật khẩu thất bại");
            }
        }

        private void dgvTK_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvTK.SelectedRows.Count > 0)
            {
                var row = dgvTK.SelectedRows[0];
                txtTentaikhoan.Text = row.Cells["TenDangNhap"].Value?.ToString();
                txtMatkhau.Text = row.Cells["MatKhau"].Value?.ToString();
                cbQuyen.Text = row.Cells["Quyen"].Value?.ToString();
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            ResetForm();
        }
        private void ClearInputs()
        {
            txtTentaikhoan.Text = txtMatkhau.Text = "";
            cbQuyen.SelectedIndex = -1;
        }

        private void EnableInputs(bool enable)
        {
            txtTentaikhoan.Enabled = enable;
            txtMatkhau.Enabled = enable;
            cbQuyen.Enabled = enable;
            btnLuu.Enabled = btnHuy.Enabled = enable;
        }

        private void ResetForm()
        {
            ClearInputs();
            EnableInputs(false);
            dgvTK.ClearSelection();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string ten = txtTentaikhoan.Text.Trim();
            string mk = txtMatkhau.Text.Trim();
            string quyen = cbQuyen.Text;

            if (string.IsNullOrEmpty(ten) || string.IsNullOrEmpty(mk))
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần sửa.");
                return;
            }

            TaiKhoan_DTO tk = new TaiKhoan_DTO
            {

                TenDangNhap = ten,
                MatKhau = mk,
                Quyen = quyen
            };

            if (TaiKhoan_BUS.CapNhatTaiKhoan(tk))
            {
                MessageBox.Show("Cập nhật thành công");
                LoadDanhSachTaiKhoan();
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại");
            }

        }
    }
}
