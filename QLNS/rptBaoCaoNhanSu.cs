using DevExpress.XtraReports.UI;
using DTO;
using System.Collections.Generic;
using System;
using System.Drawing;
using DevExpress.XtraPrinting.BarCode;


namespace GUI
{
    public partial class rptBaoCaoNhanSu : DevExpress.XtraReports.UI.XtraReport
    {
        public rptBaoCaoNhanSu(List<NhanVienDTO> danhSachNV, string nguoiIn)
        {
            InitializeComponent();

            this.DataSource = danhSachNV;
            lblNgayIn.Text = "Ngày in: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            lblNguoiIn.Text =  nguoiIn;
            // Tô màu dòng chẵn lẻ
            xrTable2.EvenStyleName = "EvenStyle";
            xrTable2.OddStyleName = "OddStyle";

            // Khai báo style
            XRControlStyle evenStyle = new XRControlStyle
            {
                Name = "EvenStyle",
                BackColor = System.Drawing.Color.FromArgb(240, 240, 240) // Màu dòng chẵn
            };

            XRControlStyle oddStyle = new XRControlStyle
            {
                Name = "OddStyle",
                BackColor = System.Drawing.Color.White // Màu dòng lẻ
            };

            // Thêm vào report
            this.StyleSheet.AddRange(new XRControlStyle[] { evenStyle, oddStyle });
            // ====== Phần chữ ký cuối báo cáo (2 cột) ======
            float footerY = 25F;
            float labelWidth = 300F;

            XRLabel lblNgayNguoiLap = new XRLabel()
            {
                Text = $"Ngày {DateTime.Now.Day} tháng {DateTime.Now.Month} năm {DateTime.Now.Year}",
                Font = new System.Drawing.Font("Times New Roman", 11F, FontStyle.Italic),
                TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter,
                WidthF = labelWidth,
                LocationF = new DevExpress.Utils.PointFloat(50F, footerY)
            };

            XRLabel lblNguoiLap = new XRLabel()
            {
                Text = "Người lập báo cáo",
                Font = new System.Drawing.Font("Times New Roman", 12F, FontStyle.Bold),
                TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter,
                WidthF = labelWidth,
                LocationF = new DevExpress.Utils.PointFloat(50F, footerY + 25F)
            };

            XRLabel lblGhiChuNguoiLap = new XRLabel()
            {
                Text = "(Ký, ghi rõ họ tên)",
                Font = new System.Drawing.Font("Times New Roman", 10F, FontStyle.Italic),
                TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter,
                WidthF = labelWidth,
                LocationF = new DevExpress.Utils.PointFloat(50F, footerY + 45F)
            };

            XRLabel lblNgayGiamDoc = new XRLabel()
            {
                Text = $"Ngày {DateTime.Now.Day} tháng {DateTime.Now.Month} năm {DateTime.Now.Year}",
                Font = new System.Drawing.Font("Times New Roman", 11F, FontStyle.Italic),
                TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter,
                WidthF = labelWidth,
                LocationF = new DevExpress.Utils.PointFloat(400F, footerY)
            };

            XRLabel lblGiamDoc = new XRLabel()
            {
                Text = "Giám đốc",
                Font = new System.Drawing.Font("Times New Roman", 12F, FontStyle.Bold),
                TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter,
                WidthF = labelWidth,
                LocationF = new DevExpress.Utils.PointFloat(400F, footerY + 25F)
            };

            XRLabel lblGhiChuGiamDoc = new XRLabel()
            {
                Text = "(Ký, ghi rõ họ tên)",
                Font = new System.Drawing.Font("Times New Roman", 10F, FontStyle.Italic),
                TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter,
                WidthF = labelWidth,
                LocationF = new DevExpress.Utils.PointFloat(400F, footerY + 45F)
            };

            // Thêm tất cả vào ReportFooter
            this.ReportFooter.Controls.AddRange(new XRControl[] {
    lblNgayNguoiLap, lblNguoiLap, lblGhiChuNguoiLap,
    lblNgayGiamDoc, lblGiamDoc, lblGhiChuGiamDoc
});

            this.DataSource = danhSachNV;

            // Gán binding cho các cột
            xrTableCell_MaNV.DataBindings.Add("Text", null, "MaNhanVien");
            xrTableCell_HoTen.DataBindings.Add("Text", null, "HoTen");
            xrTableCell_GioiTinh.DataBindings.Add("Text", null, "GioiTinh");
            xrTableCell_NgaySinh.DataBindings.Add("Text", null, "NgaySinh", "{0:dd/MM/yyyy}");
            xrTableCell_DienThoai.DataBindings.Add("Text", null, "SoDienThoai");
            xrTableCell_Email.DataBindings.Add("Text", null, "Email");
            xrTableCell_DiaChi.DataBindings.Add("Text", null, "DiaChi");
            xrTableCell_ChucVu.DataBindings.Add("Text", null, "TenChucVu");
            xrTableCell_NgayVaoLam.DataBindings.Add("Text", null, "NgayVaoLam", "{0:dd/MM/yyyy}");


            string qrContent = $"Báo cáo nhân sự - Người in: {nguoiIn} - Ngày in: {DateTime.Now:dd/MM/yyyy HH:mm}/n Trương Minh Quốc Thái đẹp trai siu cấp";

            // Tạo mã QR
            XRBarCode qrCode = new XRBarCode
            {
                Symbology = new QRCodeGenerator()
                {
                    CompactionMode = QRCodeCompactionMode.Byte,
                    ErrorCorrectionLevel = QRCodeErrorCorrectionLevel.H
                },
                Text = qrContent,
                AutoModule = true,
                ShowText = false, // Ẩn text dưới QR
                WidthF = 100F,
                HeightF = 100F,
                LocationF = new DevExpress.Utils.PointFloat(650F, 10F) // Góc trên bên phải
            };


            this.ReportFooter.Controls.Add(qrCode);
        }

    }
}