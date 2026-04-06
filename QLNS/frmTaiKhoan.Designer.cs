namespace GUI
{
    partial class frmTaiKhoan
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTaiKhoan));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            tabPage2 = new System.Windows.Forms.TabPage();
            dgvTK = new System.Windows.Forms.DataGridView();
            MaNhanVien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            TenDangNhap = new System.Windows.Forms.DataGridViewTextBoxColumn();
            MatKhau = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Quyen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            label4 = new System.Windows.Forms.Label();
            panel1 = new System.Windows.Forms.Panel();
            panel = new System.Windows.Forms.GroupBox();
            cbQuyen = new System.Windows.Forms.ComboBox();
            label6 = new System.Windows.Forms.Label();
            txtMatkhau = new System.Windows.Forms.TextBox();
            label5 = new System.Windows.Forms.Label();
            txtTentaikhoan = new System.Windows.Forms.TextBox();
            label2 = new System.Windows.Forms.Label();
            btnHuy = new System.Windows.Forms.Button();
            btnSua = new System.Windows.Forms.Button();
            btnXoa = new System.Windows.Forms.Button();
            btnLuu = new System.Windows.Forms.Button();
            label1 = new System.Windows.Forms.Label();
            tabPage1 = new System.Windows.Forms.TabPage();
            dgvTK1 = new System.Windows.Forms.DataGridView();
            dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            HoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            panel2 = new System.Windows.Forms.Panel();
            btnTim = new System.Windows.Forms.Button();
            txtTim = new System.Windows.Forms.TextBox();
            label13 = new System.Windows.Forms.Label();
            tabControl1 = new System.Windows.Forms.TabControl();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTK).BeginInit();
            panel1.SuspendLayout();
            panel.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTK1).BeginInit();
            panel2.SuspendLayout();
            tabControl1.SuspendLayout();
            SuspendLayout();
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(dgvTK);
            tabPage2.Controls.Add(label4);
            tabPage2.Controls.Add(panel1);
            tabPage2.Controls.Add(label1);
            tabPage2.Location = new System.Drawing.Point(4, 24);
            tabPage2.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tabPage2.Size = new System.Drawing.Size(925, 491);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Cập Nhật Tài Khoản";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvTK
            // 
            dgvTK.AllowUserToAddRows = false;
            dgvTK.AllowUserToDeleteRows = false;
            dgvTK.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvTK.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTK.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { MaNhanVien, TenDangNhap, MatKhau, Quyen });
            dgvTK.Cursor = System.Windows.Forms.Cursors.IBeam;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Maroon;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dgvTK.DefaultCellStyle = dataGridViewCellStyle1;
            dgvTK.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvTK.Location = new System.Drawing.Point(4, 372);
            dgvTK.Margin = new System.Windows.Forms.Padding(1);
            dgvTK.Name = "dgvTK";
            dgvTK.ReadOnly = true;
            dgvTK.RowHeadersWidth = 102;
            dgvTK.RowTemplate.Height = 40;
            dgvTK.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvTK.Size = new System.Drawing.Size(917, 116);
            dgvTK.TabIndex = 10;
            dgvTK.SelectionChanged += dgvTK_SelectionChanged;
            // 
            // MaNhanVien
            // 
            MaNhanVien.DataPropertyName = "MaNhanVien";
            MaNhanVien.HeaderText = "Mã Nhân Viên";
            MaNhanVien.MinimumWidth = 6;
            MaNhanVien.Name = "MaNhanVien";
            MaNhanVien.ReadOnly = true;
            // 
            // TenDangNhap
            // 
            TenDangNhap.DataPropertyName = "TenDangNhap";
            TenDangNhap.HeaderText = "Tên Đăng Nhập";
            TenDangNhap.MinimumWidth = 6;
            TenDangNhap.Name = "TenDangNhap";
            TenDangNhap.ReadOnly = true;
            // 
            // MatKhau
            // 
            MatKhau.DataPropertyName = "MatKhau";
            MatKhau.HeaderText = "Mật Khẩu";
            MatKhau.MinimumWidth = 6;
            MatKhau.Name = "MatKhau";
            MatKhau.ReadOnly = true;
            // 
            // Quyen
            // 
            Quyen.DataPropertyName = "Quyen";
            Quyen.HeaderText = "Quyền Truy Cập";
            Quyen.MinimumWidth = 6;
            Quyen.Name = "Quyen";
            Quyen.ReadOnly = true;
            // 
            // label4
            // 
            label4.Dock = System.Windows.Forms.DockStyle.Top;
            label4.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            label4.ForeColor = System.Drawing.Color.White;
            label4.Image = (System.Drawing.Image)resources.GetObject("label4.Image");
            label4.Location = new System.Drawing.Point(4, 307);
            label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(917, 65);
            label4.TabIndex = 9;
            label4.Text = "DANH SÁCH TÀI KHOẢN";
            label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            panel1.Controls.Add(panel);
            panel1.Controls.Add(btnHuy);
            panel1.Controls.Add(btnSua);
            panel1.Controls.Add(btnXoa);
            panel1.Controls.Add(btnLuu);
            panel1.Dock = System.Windows.Forms.DockStyle.Top;
            panel1.Location = new System.Drawing.Point(4, 46);
            panel1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            panel1.Name = "panel1";
            panel1.Size = new System.Drawing.Size(917, 261);
            panel1.TabIndex = 3;
            // 
            // panel
            // 
            panel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            panel.Controls.Add(cbQuyen);
            panel.Controls.Add(label6);
            panel.Controls.Add(txtMatkhau);
            panel.Controls.Add(label5);
            panel.Controls.Add(txtTentaikhoan);
            panel.Controls.Add(label2);
            panel.ForeColor = System.Drawing.Color.Black;
            panel.Location = new System.Drawing.Point(140, 29);
            panel.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            panel.Name = "panel";
            panel.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            panel.Size = new System.Drawing.Size(642, 162);
            panel.TabIndex = 34;
            panel.TabStop = false;
            panel.Text = "Thông Tin Chi Tiết Tài Khoản";
            // 
            // cbQuyen
            // 
            cbQuyen.FormattingEnabled = true;
            cbQuyen.Items.AddRange(new object[] { "Quản Lý", "Nhân Viên" });
            cbQuyen.Location = new System.Drawing.Point(318, 117);
            cbQuyen.Margin = new System.Windows.Forms.Padding(2);
            cbQuyen.Name = "cbQuyen";
            cbQuyen.Size = new System.Drawing.Size(123, 23);
            cbQuyen.TabIndex = 59;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new System.Drawing.Point(195, 120);
            label6.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            label6.Name = "label6";
            label6.Size = new System.Drawing.Size(92, 15);
            label6.TabIndex = 36;
            label6.Text = "Quyền Truy Cập";
            // 
            // txtMatkhau
            // 
            txtMatkhau.Location = new System.Drawing.Point(318, 68);
            txtMatkhau.Margin = new System.Windows.Forms.Padding(1);
            txtMatkhau.Name = "txtMatkhau";
            txtMatkhau.Size = new System.Drawing.Size(123, 23);
            txtMatkhau.TabIndex = 49;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = System.Drawing.Color.Black;
            label5.Location = new System.Drawing.Point(195, 71);
            label5.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(58, 15);
            label5.TabIndex = 36;
            label5.Text = "Mật Khẩu";
            // 
            // txtTentaikhoan
            // 
            txtTentaikhoan.Location = new System.Drawing.Point(318, 29);
            txtTentaikhoan.Margin = new System.Windows.Forms.Padding(1);
            txtTentaikhoan.Name = "txtTentaikhoan";
            txtTentaikhoan.Size = new System.Drawing.Size(123, 23);
            txtTentaikhoan.TabIndex = 44;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = System.Drawing.Color.Black;
            label2.Location = new System.Drawing.Point(195, 33);
            label2.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(81, 15);
            label2.TabIndex = 33;
            label2.Text = "Tên Tài Khoản";
            // 
            // btnHuy
            // 
            btnHuy.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnHuy.Image = (System.Drawing.Image)resources.GetObject("btnHuy.Image");
            btnHuy.Location = new System.Drawing.Point(824, 209);
            btnHuy.Margin = new System.Windows.Forms.Padding(1);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new System.Drawing.Size(75, 33);
            btnHuy.TabIndex = 27;
            btnHuy.Text = "Hủy";
            btnHuy.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // btnSua
            // 
            btnSua.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnSua.Image = (System.Drawing.Image)resources.GetObject("btnSua.Image");
            btnSua.Location = new System.Drawing.Point(586, 209);
            btnSua.Margin = new System.Windows.Forms.Padding(1);
            btnSua.Name = "btnSua";
            btnSua.Size = new System.Drawing.Size(77, 33);
            btnSua.TabIndex = 57;
            btnSua.Text = "Sửa";
            btnSua.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnXoa.Image = (System.Drawing.Image)resources.GetObject("btnXoa.Image");
            btnXoa.Location = new System.Drawing.Point(665, 209);
            btnXoa.Margin = new System.Windows.Forms.Padding(1);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new System.Drawing.Size(77, 33);
            btnXoa.TabIndex = 56;
            btnXoa.Text = "Xóa";
            btnXoa.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLuu
            // 
            btnLuu.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnLuu.Image = (System.Drawing.Image)resources.GetObject("btnLuu.Image");
            btnLuu.Location = new System.Drawing.Point(744, 209);
            btnLuu.Margin = new System.Windows.Forms.Padding(1);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new System.Drawing.Size(77, 33);
            btnLuu.TabIndex = 28;
            btnLuu.Text = "Lưu";
            btnLuu.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // label1
            // 
            label1.Dock = System.Windows.Forms.DockStyle.Top;
            label1.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            label1.ForeColor = System.Drawing.Color.White;
            label1.Image = (System.Drawing.Image)resources.GetObject("label1.Image");
            label1.Location = new System.Drawing.Point(4, 3);
            label1.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(917, 43);
            label1.TabIndex = 2;
            label1.Text = "TÀI KHOẢN ĐĂNG NHẬP";
            label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(dgvTK1);
            tabPage1.Controls.Add(panel2);
            tabPage1.Controls.Add(label13);
            tabPage1.Location = new System.Drawing.Point(4, 24);
            tabPage1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tabPage1.Size = new System.Drawing.Size(925, 491);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Danh Sách Tài Khoản";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // dgvTK1
            // 
            dgvTK1.AllowUserToAddRows = false;
            dgvTK1.AllowUserToDeleteRows = false;
            dgvTK1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvTK1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTK1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { dataGridViewTextBoxColumn1, HoTen, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5 });
            dgvTK1.Cursor = System.Windows.Forms.Cursors.IBeam;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Maroon;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dgvTK1.DefaultCellStyle = dataGridViewCellStyle2;
            dgvTK1.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvTK1.Location = new System.Drawing.Point(4, 90);
            dgvTK1.Margin = new System.Windows.Forms.Padding(1);
            dgvTK1.Name = "dgvTK1";
            dgvTK1.ReadOnly = true;
            dgvTK1.RowHeadersWidth = 102;
            dgvTK1.RowTemplate.Height = 40;
            dgvTK1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvTK1.Size = new System.Drawing.Size(917, 398);
            dgvTK1.TabIndex = 14;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.DataPropertyName = "MaNhanVien";
            dataGridViewTextBoxColumn1.HeaderText = "Mã Nhân Viên";
            dataGridViewTextBoxColumn1.MinimumWidth = 6;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // HoTen
            // 
            HoTen.DataPropertyName = "HoTen";
            HoTen.HeaderText = "Họ Tên";
            HoTen.Name = "HoTen";
            HoTen.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.DataPropertyName = "TenDangNhap";
            dataGridViewTextBoxColumn3.HeaderText = "Tên Đăng Nhập";
            dataGridViewTextBoxColumn3.MinimumWidth = 6;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.DataPropertyName = "MatKhau";
            dataGridViewTextBoxColumn4.HeaderText = "Mật Khẩu";
            dataGridViewTextBoxColumn4.MinimumWidth = 6;
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.DataPropertyName = "Quyen";
            dataGridViewTextBoxColumn5.HeaderText = "Quyền Truy Cập";
            dataGridViewTextBoxColumn5.MinimumWidth = 6;
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // panel2
            // 
            panel2.Controls.Add(btnTim);
            panel2.Controls.Add(txtTim);
            panel2.Dock = System.Windows.Forms.DockStyle.Top;
            panel2.Location = new System.Drawing.Point(4, 48);
            panel2.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            panel2.Name = "panel2";
            panel2.Size = new System.Drawing.Size(917, 42);
            panel2.TabIndex = 13;
            // 
            // btnTim
            // 
            btnTim.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnTim.Image = (System.Drawing.Image)resources.GetObject("btnTim.Image");
            btnTim.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnTim.Location = new System.Drawing.Point(834, 5);
            btnTim.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnTim.Name = "btnTim";
            btnTim.Size = new System.Drawing.Size(77, 33);
            btnTim.TabIndex = 13;
            btnTim.Text = "Tìm";
            btnTim.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            btnTim.UseVisualStyleBackColor = true;
            // 
            // txtTim
            // 
            txtTim.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            txtTim.Location = new System.Drawing.Point(590, 10);
            txtTim.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            txtTim.Name = "txtTim";
            txtTim.Size = new System.Drawing.Size(233, 23);
            txtTim.TabIndex = 12;
            // 
            // label13
            // 
            label13.Dock = System.Windows.Forms.DockStyle.Top;
            label13.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            label13.ForeColor = System.Drawing.Color.White;
            label13.Image = (System.Drawing.Image)resources.GetObject("label13.Image");
            label13.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            label13.Location = new System.Drawing.Point(4, 3);
            label13.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            label13.Name = "label13";
            label13.Size = new System.Drawing.Size(917, 45);
            label13.TabIndex = 12;
            label13.Text = "DANH SÁCH TÀI KHOẢN";
            label13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            tabControl1.Location = new System.Drawing.Point(0, 0);
            tabControl1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new System.Drawing.Size(933, 519);
            tabControl1.TabIndex = 0;
            // 
            // frmTaiKhoan
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(933, 519);
            Controls.Add(tabControl1);
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            Name = "frmTaiKhoan";
            Text = "frmTaiKhoan";
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTK).EndInit();
            panel1.ResumeLayout(false);
            panel.ResumeLayout(false);
            panel.PerformLayout();
            tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTK1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            tabControl1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox panel;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtMatkhau;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtTentaikhoan;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvTK;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.TextBox txtTim;
        private System.Windows.Forms.DataGridView dgvTK1;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaNhanVien;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenDangNhap;
        private System.Windows.Forms.DataGridViewTextBoxColumn MatKhau;
        private System.Windows.Forms.DataGridViewTextBoxColumn Quyen;
        private System.Windows.Forms.ComboBox cbQuyen;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn HoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
    }
}