using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BUS;
using DTO;
using GUI.Common;

namespace GUI
{
    public partial class frmChamCong : Form
    {
        private bool daSua = false;
        private DateTime ngayCu; // ngày được chọn trước khi đổi

        public frmChamCong()
        {
            InitializeComponent();
        }

        private void frmChamCong_Load(object sender, EventArgs e)
        {
            dtNgayCC.MaxDate = DateTime.Today; // Không cho chọn ngày tương lai
            dtNgayCC.Value = DateTime.Today;
            ngayCu = dtNgayCC.Value; // lưu ngày hiện tại
            LoadChamCong();
        }

        private void LoadChamCong()
        {
            dgvCC.AutoGenerateColumns = false;
            DataTable dt;

            if (GlobalConfig.CurrentRole == "NhanVien")
            {
                // Chỉ hiển thị chính nhân viên đó
                dt = ChamCong_BUS.LayChamCongTheoNhanVien(GlobalConfig.MaNhanVien, dtNgayCC.Value);
                btnLuu.Enabled = dtNgayCC.Value.Date == DateTime.Today;
            }
            else if (GlobalConfig.CurrentRole == "QuanLy")
            {
                // Lấy toàn bộ nhân viên + chính quản lý
                dt = ChamCong_BUS.LayChamCongChoQuanLy(GlobalConfig.MaNhanVien, dtNgayCC.Value);
                btnLuu.Enabled = true;
            }
            else // Admin
            {
                dt = ChamCong_BUS.LayChamCongTheoNgay(dtNgayCC.Value);
                btnLuu.Enabled = true;
            }

            dgvCC.DataSource = dt;
            dgvCC.Refresh();

            daSua = false;

            XuLyCotDiemDanhReadOnly();
        }

        private void dtNgayCC_ValueChanged(object sender, EventArgs e)
        {
            if (dtNgayCC.Value.Date > DateTime.Today.Date)
            {
                MessageBox.Show("Không thể chấm công cho ngày tương lai.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtNgayCC.Value = DateTime.Today;
                return;
            }

            if (daSua)
            {
                DialogResult r = MessageBox.Show("Bạn chưa lưu. Lưu lại trước khi đổi ngày?", "Xác nhận", MessageBoxButtons.YesNo);
                if (r == DialogResult.Yes)
                {
                    LuuChamCong(ngayCu); // dùng ngày cũ để lưu
                }
            }

            LoadChamCong();
            ngayCu = dtNgayCC.Value; // cập nhật lại ngày sau khi đã xử lý
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            LuuChamCong(dtNgayCC.Value);
            LoadChamCong();
        }

        private void dgvCC_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvCC.Columns.Contains("DiemDanh") && e.ColumnIndex == dgvCC.Columns["DiemDanh"].Index)
                daSua = true;
        }

        // Sửa lại để truyền ngày muốn lưu
        private void LuuChamCong(DateTime ngayChamCong)
        {
            foreach (DataGridViewRow row in dgvCC.Rows)
            {
                if (row.IsNewRow) continue;

                string maNV = row.Cells["MaNhanVien"].Value?.ToString();
                bool diemDanh = Convert.ToBoolean(row.Cells["DiemDanh"].Value);

                var chamCong = new ChamCong_DTO
                {
                    MaChamCong = ChamCong_BUS.TaoMaChamCong(),
                    MaNhanVien = maNV,
                    NgayLam = ngayChamCong,
                    DiemDanh = diemDanh
                };

                if (ChamCong_BUS.KiemTraChamCong(maNV, ngayChamCong))
                {
                    ChamCong_BUS.CapNhatChamCong(chamCong);
                }
                else
                {
                    ChamCong_BUS.LuuChamCong(chamCong);
                }
            }

            daSua = false;
            MessageBox.Show("Đã lưu chấm công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void XuLyCotDiemDanhReadOnly()
        {
            foreach (DataGridViewRow row in dgvCC.Rows)
            {
                string maNV = row.Cells["MaNhanVien"].Value?.ToString();
                bool isQuanLy = maNV.StartsWith("QL");

                // ✅ Nếu là Nhân viên → chỉ được sửa hôm nay
                if (GlobalConfig.CurrentRole == "NhanVien")
                {
                    if (dtNgayCC.Value.Date != DateTime.Today)
                    {
                        row.Cells["DiemDanh"].ReadOnly = true;
                        row.DefaultCellStyle.BackColor = Color.LightGray;
                    }
                    else
                    {
                        row.Cells["DiemDanh"].ReadOnly = false;
                        row.DefaultCellStyle.BackColor = Color.White;
                    }
                }

                // ✅ Nếu là Quản lý → không được sửa điểm danh của chính mình khi KHÔNG phải hôm nay
                else if (GlobalConfig.CurrentRole == "QuanLy" && isQuanLy && dtNgayCC.Value.Date != DateTime.Today)
                {
                    row.Cells["DiemDanh"].ReadOnly = true;
                    row.DefaultCellStyle.BackColor = Color.LightGray;
                }

                // ✅ Còn lại (Admin, hoặc quản lý điểm danh nhân viên) → cho phép
                else
                {
                    row.Cells["DiemDanh"].ReadOnly = false;
                    row.DefaultCellStyle.BackColor = Color.White;
                }
            }
        }
    }
}
