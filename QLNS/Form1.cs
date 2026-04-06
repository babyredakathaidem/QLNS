using DevExpress.XtraBars;
using GUI;
using System;
using System.Windows.Controls;
using System.Windows.Forms;
using BUS;
using GUI.Common;
using DevExpress.XtraPrinting.Preview;
using System.Collections.Generic;
using DTO;
namespace QLNS
{
    public partial class Form1 : DevExpress.XtraBars.FluentDesignSystem.FluentDesignForm
    {
        public Form1()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            openChildForm(new frmThongBao());
            txtAccountCurrent.Enabled = false;
            txtAccountCurrent.Text = GlobalConfig.HoTen;
            txtQuyen.Enabled = false;
            txtQuyen.Text = GlobalConfig.CurrentRole;
            if (GlobalConfig.CurrentRole == "NhanVien")
            {
                accordionControlElement4.Enabled = adcDuLiu.Enabled = adcTKNV.Enabled = adcKhoiPhuc.Enabled = false;
            }

        }

        private Form activeForm;

        private void openChildForm(Form childForm)
        {
            try
            {
                if (activeForm != null)
                    activeForm.Close();

                activeForm = childForm;
                childForm.TopLevel = false;
                childForm.FormBorderStyle = FormBorderStyle.None;
                childForm.Dock = DockStyle.Fill;
                panelControl1.Controls.Add(childForm);
                panelControl1.Tag = childForm;
                childForm.BringToFront();
                childForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void adcNotify_Click(object sender, EventArgs e)
        {
            openChildForm(new frmThongBao());
        }

        private void adcHSNV_Click(object sender, EventArgs e)
        {
            openChildForm(new frmNhanSu());
        }

        private void adcTKNV_Click(object sender, EventArgs e)
        {
            openChildForm(new frmTaiKhoan());
        }

        private void adclogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmDangNhap f = new frmDangNhap();
            f.ShowDialog();
        }

        private void adcDMK_Click(object sender, EventArgs e)
        {
            openChildForm(new frmDoiMatKhau());
        }

        private void adcLLnCC_Click(object sender, EventArgs e)
        {
            openChildForm(new frmChamCong());
        }

        private void adcLuong_Click(object sender, EventArgs e)
        {
            openChildForm(new frmBangLuong());
        }

        private void adcSaoLuu_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Backup files (*.bak)|*.bak";
                sfd.FileName = "QLNS_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".bak";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        HeThong_BUS.Backup(sfd.FileName);
                        MessageBox.Show("Sao lưu thành công!", "Thông báo");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi sao lưu: " + ex.Message);
                    }
                }
            }
        }

        private void adcKhoiPhuc_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Backup files (*.bak)|*.bak";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        HeThong_BUS.Restore(ofd.FileName);
                        MessageBox.Show("Khôi phục thành công!\nHệ thống sẽ tự động đóng.", "Thông báo");
                        Application.Exit(); // Có thể restart app
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khôi phục: " + ex.Message);
                    }
                }
            }
        }

        private void adcExcel_Click(object sender, EventArgs e)
        {
            openChildForm(new frmBaoCaoNhanSu());
        }

        private void adcWord_Click(object sender, EventArgs e)
        {
            openChildForm(new frmBaoCaoLuong());
        }

        private void accordionControlElement3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Tính Năng chưa cập nhật :((","Sadness",MessageBoxButtons.OK );
            MessageBox.Show("Thiệt tình muốn biết thì liên hệ zalo:0366566303","Wow",MessageBoxButtons.OK, MessageBoxIcon.Question );

        }
    }
}