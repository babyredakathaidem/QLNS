using BUS;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    public partial class frmBaoCaoLuong : Form
    {
        public frmBaoCaoLuong()
        {
            InitializeComponent();
        }
        private void frmBaoCaoLuong_Load(object sender, EventArgs e)
        {
            // Tháng
            for (int i = 1; i <= 12; i++)
                cboThang.Items.Add(i);
            cboThang.SelectedItem = DateTime.Now.Month;

            // Năm
            for (int i = DateTime.Now.Year - 3; i <= DateTime.Now.Year + 1; i++)
                cboNam.Items.Add(i);
            cboNam.SelectedItem = DateTime.Now.Year;

            // Chức vụ
            cboChucVu.Items.Add(""); // Tùy chọn xem tất cả
            cboChucVu.Items.Add("Nhân viên");
            cboChucVu.Items.Add("Quản lý");

            cboChucVu.SelectedIndex = 0;
        }

        private void btnXemBC_Click(object sender, EventArgs e)
        {
            int thang = (int)cboThang.SelectedItem;
            int nam = (int)cboNam.SelectedItem;
            string chucVu = cboChucVu.SelectedItem?.ToString();

            var dt = BangLuong_DAO.TinhLuongTheoThang(thang, nam);

            List<BangLuong_DTO> ds = new List<BangLuong_DTO>();
            foreach (DataRow row in dt.Rows)
            {
                ds.Add(new BangLuong_DTO
                {
                    MaLuong = row["MaLuong"].ToString(),
                    MaNhanVien = row["MaNhanVien"].ToString(),
                    HoTen = row["HoTen"].ToString(),
                    GioiTinh = row["GioiTinh"].ToString(),
                    TenChucVu = row["TenChucVu"].ToString(),
                    SoNgayLam = Convert.ToInt32(row["SoNgayLam"]),
                    SoNgayNghi = Convert.ToInt32(row["SoNgayNghi"]),
                    LuongCoBan = Convert.ToDecimal(row["LuongCoBan"]),
                    Thuong = Convert.ToDecimal(row["Thuong"]),
                    KhauTru = Convert.ToDecimal(row["KhauTru"]),
                    LuongThucNhan = Convert.ToDecimal(row["LuongThucNhan"]),
                });
            }

            var rpt = new rptLuongTheoThang(ds);
            rpt.Parameters["Thang"].Value = thang;
            rpt.Parameters["Nam"].Value = nam;
            rpt.Parameters["ChucVu"].Value = chucVu;

            new frmXemBaoCao(rpt).ShowDialog();
        }

    }
}
