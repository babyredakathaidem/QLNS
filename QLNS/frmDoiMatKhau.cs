using BUS;
using Common;
using GUI.Common;
using System;
using System.Windows.Forms;

namespace GUI
{
    public partial class frmDoiMatKhau : Form
    {
        public frmDoiMatKhau()
        {
            InitializeComponent();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string tenDangNhap = GlobalConfig.CurrentUser;
            string mkCu = txtMKCurrent.Text.Trim();
            string mkMoi = txtMKNew.Text.Trim();
            string nhapLai = txtMKConfirm.Text.Trim();

            if (string.IsNullOrEmpty(mkCu) || string.IsNullOrEmpty(mkMoi) || string.IsNullOrEmpty(nhapLai))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (mkMoi != nhapLai)
            {
                MessageBox.Show("Mật khẩu mới không khớp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 🔐 Kiểm tra mật khẩu cũ với DB (dạng mã hóa)
            string mkCuMH = MaHoaHelper.MaHoaMatKhau(mkCu);
            bool mkCuDung = TaiKhoan_BUS.KiemTraMatKhauCu(tenDangNhap, mkCu);
            if (!mkCuDung)
            {
                MessageBox.Show("Mật khẩu cũ không đúng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // ✅ Đổi mật khẩu
            bool doiThanhCong = TaiKhoan_BUS.DoiMatKhau(tenDangNhap, mkMoi);
            if (doiThanhCong)
            {
                MessageBox.Show("Đổi mật khẩu thành công! Vui lòng kiểm tra email để xác nhận.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Đổi mật khẩu thất bại. Vui lòng thử lại sau.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
