namespace GUI
{
    partial class frmDangNhap
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDangNhap));
            DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions windowsuiButtonImageOptions1 = new DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions();
            labQuenmatkhau = new System.Windows.Forms.Label();
            txtMatKhau = new System.Windows.Forms.TextBox();
            txtTaiKhoan = new System.Windows.Forms.TextBox();
            panel1 = new System.Windows.Forms.Panel();
            checkHienmk = new System.Windows.Forms.CheckBox();
            label1 = new System.Windows.Forms.Label();
            btnDangNhap = new System.Windows.Forms.Button();
            pictureBox1 = new System.Windows.Forms.PictureBox();
            btnThoat = new DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // labQuenmatkhau
            // 
            labQuenmatkhau.AutoSize = true;
            labQuenmatkhau.Cursor = System.Windows.Forms.Cursors.Hand;
            labQuenmatkhau.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, 0);
            labQuenmatkhau.ForeColor = System.Drawing.Color.Brown;
            labQuenmatkhau.Location = new System.Drawing.Point(122, 243);
            labQuenmatkhau.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            labQuenmatkhau.Name = "labQuenmatkhau";
            labQuenmatkhau.Size = new System.Drawing.Size(88, 13);
            labQuenmatkhau.TabIndex = 2;
            labQuenmatkhau.Text = "Quên Mật Khẩu?";
            labQuenmatkhau.Click += QuenMatKhau;
            // 
            // txtMatKhau
            // 
            txtMatKhau.Cursor = System.Windows.Forms.Cursors.IBeam;
            txtMatKhau.Location = new System.Drawing.Point(34, 123);
            txtMatKhau.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new System.Drawing.Size(266, 23);
            txtMatKhau.TabIndex = 0;
            txtMatKhau.Text = "123";
            // 
            // txtTaiKhoan
            // 
            txtTaiKhoan.Cursor = System.Windows.Forms.Cursors.IBeam;
            txtTaiKhoan.Location = new System.Drawing.Point(34, 80);
            txtTaiKhoan.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            txtTaiKhoan.Name = "txtTaiKhoan";
            txtTaiKhoan.Size = new System.Drawing.Size(266, 23);
            txtTaiKhoan.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.BackColor = System.Drawing.Color.Gainsboro;
            panel1.Controls.Add(checkHienmk);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(labQuenmatkhau);
            panel1.Controls.Add(txtTaiKhoan);
            panel1.Controls.Add(btnDangNhap);
            panel1.Controls.Add(txtMatKhau);
            panel1.Location = new System.Drawing.Point(517, 136);
            panel1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            panel1.Name = "panel1";
            panel1.Size = new System.Drawing.Size(321, 280);
            panel1.TabIndex = 3;
            // 
            // checkHienmk
            // 
            checkHienmk.AutoSize = true;
            checkHienmk.Location = new System.Drawing.Point(34, 159);
            checkHienmk.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            checkHienmk.Name = "checkHienmk";
            checkHienmk.Size = new System.Drawing.Size(105, 19);
            checkHienmk.TabIndex = 3;
            checkHienmk.Text = "Hiện Mật Khẩu";
            checkHienmk.UseVisualStyleBackColor = true;
            checkHienmk.CheckedChanged += checkHienmk_CheckedChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            label1.ForeColor = System.Drawing.Color.Black;
            label1.Location = new System.Drawing.Point(40, 35);
            label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(213, 20);
            label1.TabIndex = 2;
            label1.Text = "THÔNG TIN ĐĂNG NHẬP";
            // 
            // btnDangNhap
            // 
            btnDangNhap.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnDangNhap.BackgroundImage");
            btnDangNhap.Cursor = System.Windows.Forms.Cursors.Hand;
            btnDangNhap.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnDangNhap.ForeColor = System.Drawing.Color.White;
            btnDangNhap.Location = new System.Drawing.Point(33, 184);
            btnDangNhap.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.Size = new System.Drawing.Size(267, 39);
            btnDangNhap.TabIndex = 1;
            btnDangNhap.Text = "Đăng Nhập";
            btnDangNhap.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            pictureBox1.Image = (System.Drawing.Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new System.Drawing.Point(0, 0);
            pictureBox1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new System.Drawing.Size(933, 519);
            pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // btnThoat
            // 
            windowsuiButtonImageOptions1.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("windowsuiButtonImageOptions1.SvgImage");
            btnThoat.Buttons.AddRange(new DevExpress.XtraEditors.ButtonPanel.IBaseButton[] { new DevExpress.XtraBars.Docking2010.WindowsUIButton("Thoát", true, windowsuiButtonImageOptions1, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, true, null, true, false, true, null, -1, false), new DevExpress.XtraBars.Docking2010.WindowsUIButton() });
            btnThoat.Location = new System.Drawing.Point(639, 422);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new System.Drawing.Size(75, 59);
            btnThoat.TabIndex = 4;
            btnThoat.Text = "Thoát";
            btnThoat.Click += Thoat;
            // 
            // frmDangNhap
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.White;
            BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            ClientSize = new System.Drawing.Size(933, 519);
            Controls.Add(btnThoat);
            Controls.Add(panel1);
            Controls.Add(pictureBox1);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            Name = "frmDangNhap";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "frmDangNhap";
            Load += frmDangNhap_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label labQuenmatkhau;
        private System.Windows.Forms.Button btnDangNhap;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.TextBox txtTaiKhoan;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.CheckBox checkHienmk;
        private System.Windows.Forms.Label label1;
        private DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel btnThoat;
    }
}