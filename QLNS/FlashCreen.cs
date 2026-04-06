using QLNS;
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
    public partial class FlashCreen : Form
    {
        public FlashCreen()
        {
            InitializeComponent();
        }

        private void FlashCreen_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (progressBar1.Value < 100)
            {
                progressBar1.Value += 10;

                // Cập nhật phần trăm trên labStart
                labStart.Text = progressBar1.Value.ToString() + "%";
            }
            else
            {
                timer1.Stop(); // Dừng Timer khi ProgressBar đầy
                this.Hide();
                Form1 formMain = new Form1();  // form chính FluentForm
                formMain.ShowDialog();
            }
        }
    }
}
