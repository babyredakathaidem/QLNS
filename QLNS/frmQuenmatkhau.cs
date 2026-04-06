using System;
using System.Windows.Forms;
using BUS;


namespace GUI
{
    public partial class frmQuenmatkhau : Form
    {
        public frmQuenmatkhau()
        {
            InitializeComponent();
        }

        private void btnGui_Click_1(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();

            try
            {
                bool result = TaiKhoan_BUS.QuenMatKhau(email);
                if (result)
                {
                    MessageBox.Show("Đã gửi mật khẩu mới đến email của bạn!", "Thành công",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}