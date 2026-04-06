using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using BUS;

using DTO;

namespace GUI
{
    public partial class frmThongBao : Form
    {
        private ThongBaoBUS bll = new ThongBaoBUS();
        private int? selectedId = null;

        public frmThongBao()
        {
            InitializeComponent();
        }

        private void frmThongBao_Load(object sender, EventArgs e)
        {
            LoadThongBao();
            DisableControls();
        }

        private void LoadThongBao()
        {
            List<ThongBaoDTO> list = bll.GetAll();
            dgvTB.DataSource = list;

            ClearBindings();

            if (list.Count > 0)
            {
                txtNoidungthongbao.DataBindings.Add("Text", list, "NoiDung", false, DataSourceUpdateMode.Never);
            }
        }

        private void ClearBindings()
        {
            txtNoidungthongbao.DataBindings.Clear();
            txtNoidungthongbao.Text = "";
            pictureAnh.Image = null;
        }

        private void EnableControls()
        {
            foreach (Control ctrl in panel1.Controls)
            {
                if (ctrl is TextBox || ctrl is ComboBox || ctrl is DateTimePicker)
                {
                    ctrl.Enabled = true;
                    ctrl.BackColor = Color.White;
                    ctrl.ForeColor = Color.Black;
                }
            }

            btnThem.Enabled = false;
            btnSua.Enabled = false;
            btnHuy.Enabled = true;
            btnLuu.Enabled = true;
        }

        private void DisableControls()
        {
            foreach (Control ctrl in panel1.Controls)
            {
                if (ctrl is TextBox || ctrl is ComboBox || ctrl is DateTimePicker)
                {
                    ctrl.Enabled = false;
                    ctrl.BackColor = Color.LightGray;
                    ctrl.ForeColor = Color.DimGray;
                }
            }

            btnThem.Enabled = true;
            btnSua.Enabled = true;
            btnHuy.Enabled = false;
            btnLuu.Enabled = false;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            selectedId = null;
            ClearBindings();
            EnableControls();
            txtNoidungthongbao.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvTB.SelectedRows.Count > 0)
            {
                selectedId = Convert.ToInt32(dgvTB.SelectedRows[0].Cells["Id"].Value);
                EnableControls();
                txtNoidungthongbao.Focus();
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNoidungthongbao.Text))
            {
                MessageBox.Show("Nội dung không được để trống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNoidungthongbao.Focus();
                return;
            }

            ThongBaoDTO tb = new ThongBaoDTO
            {
                Id = selectedId ?? 0,
                NoiDung = txtNoidungthongbao.Text,
                ThoiGian = DateTime.Now,
                Anh = pictureAnh.Image != null ? ImageToByteArray(pictureAnh.Image) : null
            };

            if (selectedId == null)
                bll.Add(tb);
            else
                bll.Update(tb);

            MessageBox.Show("Lưu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadThongBao();
            DisableControls();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvTB.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn dòng để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgvTB.SelectedRows[0].Cells["Id"].Value);
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                bll.Delete(id);
                LoadThongBao();
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            DisableControls();
            LoadThongBao();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnThemanh_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                pictureAnh.Image = Image.FromFile(openFileDialog.FileName);
            }
        }

        private void dgvTB_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvTB.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvTB.SelectedRows[0];
                txtNoidungthongbao.Text = row.Cells["NoiDung"].Value?.ToString();
                selectedId = Convert.ToInt32(row.Cells["Id"].Value);

                if (row.Cells["Anh"].Value is byte[] imgData)
                {
                    using (MemoryStream ms = new MemoryStream(imgData))
                    {
                        pictureAnh.Image = Image.FromStream(ms);
                    }
                }
                else
                {
                    pictureAnh.Image = null;
                }
            }
        }

        private byte[] ImageToByteArray(Image image)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                image.Save(ms, image.RawFormat);
                return ms.ToArray();
            }
        }
    }
}
