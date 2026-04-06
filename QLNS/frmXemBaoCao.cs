// frmXemBaoCao.cs
using DevExpress.XtraReports.UI;
using System;
using System.Windows.Forms;

namespace GUI
{
    public partial class frmXemBaoCao : Form
    {
        public frmXemBaoCao(XtraReport report)
        {
            InitializeComponent();

            // Gán báo cáo vào viewer và render
            documentViewer1.DocumentSource = report;
            report.CreateDocument();
        }
    }
}

