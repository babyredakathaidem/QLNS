// rptLuongTheoThang.cs
using DevExpress.XtraReports.UI;
using DevExpress.XtraReports.Parameters;
using DevExpress.XtraCharts;
using DevExpress.XtraPrinting.BarCode;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using DTO;

namespace GUI
{
    public partial class rptLuongTheoThang : XtraReport
    {
        public rptLuongTheoThang(List<BangLuong_DTO> data)
        {
            InitializeComponent();

            // ========== GÁN NGUỒN DỮ LIỆU ==========
            this.DataSource = data;

            // ========== GÁN THAM SỐ ==========
            Parameter pThang = new Parameter { Name = "Thang", Type = typeof(int), Value = DateTime.Now.Month };
            Parameter pNam = new Parameter { Name = "Nam", Type = typeof(int), Value = DateTime.Now.Year };
            Parameter pChucVu = new Parameter
            {
                Name = "ChucVu",
                Type = typeof(string),
                Value = "",
                Description = "Chức vụ"
            };
            this.Parameters.AddRange(new Parameter[] { pThang, pNam, pChucVu });
            this.RequestParameters = false;

            string selectedChucVu = pChucVu.Value?.ToString();
            var filteredData = string.IsNullOrEmpty(selectedChucVu) ? data : data.Where(d => d.TenChucVu == selectedChucVu).ToList();
            this.DataSource = filteredData;

            // ========== GÁN DỮ LIỆU VÀO CÁC CELL ==========
            xrTableCell_STT.ExpressionBindings.Add(
                new ExpressionBinding("BeforePrint", "Text", "RowNumber()"));
            xrTableCell_MaNV.DataBindings.Add("Text", this.DataSource, "MaNhanVien");
            xrTableCell_HoTen.DataBindings.Add("Text", this.DataSource, "HoTen");
            xrTableCell_GioiTinh.DataBindings.Add("Text", this.DataSource, "GioiTinh");
            xrTableCell_TenChucVu.DataBindings.Add("Text", this.DataSource, "TenChucVu");
            xrTableCell_SNL.DataBindings.Add("Text", this.DataSource, "SoNgayLam");
            xrTableCell_SNN.DataBindings.Add("Text", this.DataSource, "SoNgayNghi");
            xrTableCell_LCB.DataBindings.Add("Text", this.DataSource, "LuongCoBan", "{0:n0}");
            xrTableCell_Thuong.DataBindings.Add("Text", this.DataSource, "Thuong", "{0:n0}");
            xrTableCell_KhauTru.DataBindings.Add("Text", this.DataSource, "KhauTru", "{0:n0}");
            xrTableCell_Luong.DataBindings.Add("Text", this.DataSource, "LuongThucNhan", "{0:n0}");

            // ========== QR CODE ==========
            string qrContent = $"Luong_{DateTime.Now:yyyyMM}";
            XRBarCode qrCode = new XRBarCode()
            {
                Symbology = new QRCodeGenerator()
                {
                    CompactionMode = QRCodeCompactionMode.Byte,
                    ErrorCorrectionLevel = QRCodeErrorCorrectionLevel.H
                },
                Text = qrContent,
                AutoModule = true,
                ShowText = false,
                WidthF = 100F,
                HeightF = 100F,
                LocationF = new PointF(this.PageWidth - this.Margins.Left - this.Margins.Right - 110F, 0F)
            };
            this.ReportHeader.Controls.Add(qrCode);

            // ========== BIỂU ĐỒ ==========
            XRChart chart = new XRChart();
            chart.HeightF = 300f;
            chart.WidthF = this.PageWidth - this.Margins.Left - this.Margins.Right;
            chart.DataSource = filteredData;
            chart.LocationF = new PointF(0F, 10F);

            Series series = new Series("Lương", ViewType.Bar);
            series.ArgumentDataMember = "HoTen";
            series.ValueDataMembers.AddRange("LuongThucNhan");
            chart.Series.Add(series);
            this.ReportFooter.Controls.Add(chart);

            // ========== CHỮ KÝ ==========
            float baseY = 320F + chart.HeightF + 20F;
            float labelWidth = 300F;

            XRLabel lblNgayNguoiLap = new XRLabel()
            {
                Text = $"Ngày {DateTime.Now.Day} tháng {DateTime.Now.Month} năm {DateTime.Now.Year}",
                Font = new System.Drawing.Font("Times New Roman", 11F, FontStyle.Italic),
                TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter,
                WidthF = labelWidth,
                LocationF = new DevExpress.Utils.PointFloat(50F, baseY)
            };

            XRLabel lblNguoiLap = new XRLabel()
            {
                Text = "Người lập báo cáo",
                Font = new System.Drawing.Font("Times New Roman", 12F, FontStyle.Bold),
                TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter,
                WidthF = labelWidth,
                LocationF = new DevExpress.Utils.PointFloat(50F, baseY + 25F)
            };

            XRLabel lblGhiChuNguoiLap = new XRLabel()
            {
                Text = "(Ký, ghi rõ họ tên)",
                Font = new System.Drawing.Font("Times New Roman", 10F, FontStyle.Italic),
                TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter,
                WidthF = labelWidth,
                LocationF = new DevExpress.Utils.PointFloat(50F, baseY + 45F)
            };

            XRLabel lblNgayGiamDoc = new XRLabel()
            {
                Text = $"Ngày {DateTime.Now.Day} tháng {DateTime.Now.Month} năm {DateTime.Now.Year}",
                Font = new System.Drawing.Font("Times New Roman", 11F, FontStyle.Italic),
                TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter,
                WidthF = labelWidth,
                LocationF = new DevExpress.Utils.PointFloat(400F, baseY)
            };

            XRLabel lblGiamDoc = new XRLabel()
            {
                Text = "Giám đốc",
                Font = new System.Drawing.Font("Times New Roman", 12F, FontStyle.Bold),
                TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter,
                WidthF = labelWidth,
                LocationF = new DevExpress.Utils.PointFloat(400F, baseY + 25F)
            };

            XRLabel lblGhiChuGiamDoc = new XRLabel()
            {
                Text = "(Ký, ghi rõ họ tên)",
                Font = new System.Drawing.Font("Times New Roman", 10F, FontStyle.Italic),
                TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter,
                WidthF = labelWidth,
                LocationF = new DevExpress.Utils.PointFloat(400F, baseY + 45F)
            };

            // Thêm tất cả vào ReportFooter
            this.ReportFooter.Controls.AddRange(new XRControl[] {
                lblNgayNguoiLap, lblNguoiLap, lblGhiChuNguoiLap,
                lblNgayGiamDoc, lblGiamDoc, lblGhiChuGiamDoc
            });

        }

    }
}
