using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using DTO;
using GUI.Common;
using BUS;
using Common;
using System.Security.Cryptography;  // Thêm không gian tên này để sử dụng SHA256
using System.Text;  // Thêm để sử dụng StringBuilder

namespace GUI
{
    public partial class frmDangNhap : Form
    {
        private readonly TaiKhoan_BUS _taiKhoanBUS = new TaiKhoan_BUS();

        public frmDangNhap()
        {
            InitializeComponent();
            btnDangNhap.Click += DangNhap;
 
        }

        // Hàm mã hóa mật khẩu bằng SHA256


        private void frmDangNhap_Load(object sender, EventArgs e)
        {
            // Đặt placeholder ban đầu
            txtTaiKhoan.Text = "Tên đăng nhập";
            txtMatKhau.Text = "Mật khẩu";
            txtMatKhau.UseSystemPasswordChar = true; // Đảm bảo mật khẩu ẩn khi mới mở form

            // Gắn sự kiện Enter và Leave cho TextBox
            txtTaiKhoan.Enter += Txt_Enter;
            txtTaiKhoan.Leave += Txt_Leave;

            txtMatKhau.Enter += Txt_Enter;
            txtMatKhau.Leave += Txt_Leave;

            // Gắn sự kiện KeyDown cho cả hai TextBox
            txtTaiKhoan.KeyDown += Txt_KeyDown;
            txtMatKhau.KeyDown += Txt_KeyDown;

            // Cập nhật trạng thái checkbox khi form tải
            checkHienmk.Checked = false; // Mật khẩu sẽ được ẩn khi bắt đầu
            checkHienmk_CheckedChanged(this, EventArgs.Empty); // Gọi sự kiện để đồng bộ với trạng thái checkbox
        }

        private void Txt_Enter(object sender, EventArgs e)
        {
            // Khi TextBox được nhấp vào, xóa nội dung nếu nó là placeholder
            TextBox textBox = sender as TextBox;
            if (textBox != null && (textBox.Text == "Tên đăng nhập" || textBox.Text == "Mật khẩu"))
            {
                textBox.Text = string.Empty;
                if (textBox == txtMatKhau)
                {
                    txtMatKhau.UseSystemPasswordChar = true;
                }
            }
        }

        private void Txt_Leave(object sender, EventArgs e)
        {
            // Khi TextBox mất focus, nếu trống thì đặt lại placeholder
            TextBox textBox = sender as TextBox;
            if (textBox != null && string.IsNullOrEmpty(textBox.Text))
            {
                if (textBox == txtTaiKhoan)
                {
                    textBox.Text = "Tên đăng nhập";
                }
                else if (textBox == txtMatKhau)
                {
                    textBox.Text = "Mật khẩu";
                    //txtMatKhau.UseSystemPasswordChar = false;
                }
            }
        }

        private void Txt_KeyDown(object sender, KeyEventArgs e)
        {
            // Nếu nhấn Enter và hai ô nhập không trống, thực hiện đăng nhập
            if (e.KeyCode == Keys.Enter)
            {
                string tenDangNhap = txtTaiKhoan.Text.Trim();
                string matKhau = txtMatKhau.Text.Trim();

                if (!string.IsNullOrEmpty(tenDangNhap) && tenDangNhap != "Tên đăng nhập" &&
                    !string.IsNullOrEmpty(matKhau) && matKhau != "Mật khẩu")
                {
                    btnDangNhap.PerformClick(); // Kích hoạt nút Đăng nhập
                }
            }
        }

        private void checkHienmk_CheckedChanged(object sender, EventArgs e)
        {
            // Hiển thị hoặc ẩn mật khẩu dựa vào trạng thái của checkbox
            if (checkHienmk.Checked)
            {
                txtMatKhau.UseSystemPasswordChar = false; // Hiển thị mật khẩu
            }
            else
            {
                txtMatKhau.UseSystemPasswordChar = true; // Ẩn mật khẩu
            }
        }

        private async void DangNhap(object sender, EventArgs e)
        {
            try
            {
                string tenDangNhap = txtTaiKhoan.Text.Trim();
                string matKhau = txtMatKhau.Text.Trim();

                if (string.IsNullOrEmpty(tenDangNhap) || string.IsNullOrEmpty(matKhau))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Cảnh báo",
                                 MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }


                btnDangNhap.Enabled = false;
                TaiKhoan_DTO taiKhoan = await _taiKhoanBUS.DangNhapAsync(tenDangNhap, matKhau);

                if (taiKhoan != null)
                {
                    GlobalConfig.CurrentUser = taiKhoan.TenDangNhap;
                    GlobalConfig.CurrentRole = taiKhoan.Quyen;
                    GlobalConfig.MaNhanVien = taiKhoan.MaNhanVien;
                    GlobalConfig.HoTen = taiKhoan.HoTen;


                    FlashCreen flash = new FlashCreen();
                    this.Hide();
                    flash.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Đăng nhập thất bại!", "Lỗi",
                                 MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi hệ thống",
                             MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnDangNhap.Enabled = true;
            }
        }

        private void QuenMatKhau(object sender, EventArgs e)
        {
            new frmQuenmatkhau().ShowDialog();
        }

        private void Thoat(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
