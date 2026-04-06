using BUS;
using DTO;
using GUI.Common;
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
    public partial class frmBaoCaoNhanSu : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        public frmBaoCaoNhanSu()
        {
            InitializeComponent();

        }
        private void frmBaoCaoNhanSu_Load(object sender, EventArgs e)
        {
            List<NhanVienDTO> danhSachNV = NhanVienBUS.LayDanhSach();
            string nguoiIn = GlobalConfig.HoTen;
            rptBaoCaoNhanSu report = new rptBaoCaoNhanSu(danhSachNV, nguoiIn);
            documentViewer1.DocumentSource = report;
            report.CreateDocument();
        }
    }
}
