namespace GUI
{
    partial class frmBangLuong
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBangLuong));
            tabControl1 = new System.Windows.Forms.TabControl();
            tabPage2 = new System.Windows.Forms.TabPage();
            panel4 = new System.Windows.Forms.Panel();
            panel5 = new System.Windows.Forms.Panel();
            dgvBL = new System.Windows.Forms.DataGridView();
            panel3 = new System.Windows.Forms.Panel();
            btnSua = new System.Windows.Forms.Button();
            btnXoa = new System.Windows.Forms.Button();
            btnHuy = new System.Windows.Forms.Button();
            panel = new System.Windows.Forms.GroupBox();
            txtLuongThucNhan = new System.Windows.Forms.TextBox();
            label4 = new System.Windows.Forms.Label();
            txtKhautru = new System.Windows.Forms.TextBox();
            label6 = new System.Windows.Forms.Label();
            txtThuong = new System.Windows.Forms.TextBox();
            label5 = new System.Windows.Forms.Label();
            txtMaNV = new System.Windows.Forms.TextBox();
            label14 = new System.Windows.Forms.Label();
            txtMaLuong = new System.Windows.Forms.TextBox();
            label16 = new System.Windows.Forms.Label();
            panel7 = new System.Windows.Forms.Panel();
            label1 = new System.Windows.Forms.Label();
            dtpEnd = new System.Windows.Forms.DateTimePicker();
            panel6 = new System.Windows.Forms.Panel();
            dtpStart = new System.Windows.Forms.DateTimePicker();
            label2 = new System.Windows.Forms.Label();
            btnLuu = new System.Windows.Forms.Button();
            btnTimBL = new System.Windows.Forms.Button();
            txtTimBL = new System.Windows.Forms.TextBox();
            button2 = new System.Windows.Forms.Button();
            textBox1 = new System.Windows.Forms.TextBox();
            label15 = new System.Windows.Forms.Label();
            MaLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            HoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            LuongCoBan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            MaNhanVien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            SoNgayLam = new System.Windows.Forms.DataGridViewTextBoxColumn();
            SoNgayNghi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Thuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            KhauTru = new System.Windows.Forms.DataGridViewTextBoxColumn();
            LuongThucNhan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            tabControl1.SuspendLayout();
            tabPage2.SuspendLayout();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBL).BeginInit();
            panel3.SuspendLayout();
            panel.SuspendLayout();
            panel7.SuspendLayout();
            panel6.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            tabControl1.Location = new System.Drawing.Point(0, 0);
            tabControl1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new System.Drawing.Size(933, 519);
            tabControl1.TabIndex = 1;
            tabControl1.Tag = "";
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(panel4);
            tabPage2.Controls.Add(button2);
            tabPage2.Controls.Add(textBox1);
            tabPage2.Controls.Add(label15);
            tabPage2.Location = new System.Drawing.Point(4, 24);
            tabPage2.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tabPage2.Size = new System.Drawing.Size(925, 491);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Bảng Lương";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // panel4
            // 
            panel4.Controls.Add(panel5);
            panel4.Controls.Add(panel3);
            panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            panel4.Location = new System.Drawing.Point(4, 80);
            panel4.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            panel4.Name = "panel4";
            panel4.Size = new System.Drawing.Size(917, 408);
            panel4.TabIndex = 38;
            // 
            // panel5
            // 
            panel5.Controls.Add(dgvBL);
            panel5.Dock = System.Windows.Forms.DockStyle.Fill;
            panel5.Location = new System.Drawing.Point(0, 223);
            panel5.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            panel5.Name = "panel5";
            panel5.Size = new System.Drawing.Size(917, 185);
            panel5.TabIndex = 47;
            // 
            // dgvBL
            // 
            dgvBL.AllowUserToAddRows = false;
            dgvBL.AllowUserToOrderColumns = true;
            dgvBL.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dgvBL.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvBL.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBL.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { MaLuong, HoTen, LuongCoBan, MaNhanVien, SoNgayLam, SoNgayNghi, Thuong, KhauTru, LuongThucNhan });
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Maroon;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dgvBL.DefaultCellStyle = dataGridViewCellStyle2;
            dgvBL.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvBL.Location = new System.Drawing.Point(0, 0);
            dgvBL.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            dgvBL.Name = "dgvBL";
            dgvBL.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvBL.Size = new System.Drawing.Size(917, 185);
            dgvBL.TabIndex = 45;
            dgvBL.CellClick += dgvBL_CellClick;
            // 
            // panel3
            // 
            panel3.Controls.Add(btnSua);
            panel3.Controls.Add(btnXoa);
            panel3.Controls.Add(btnHuy);
            panel3.Controls.Add(panel);
            panel3.Controls.Add(panel7);
            panel3.Controls.Add(panel6);
            panel3.Controls.Add(btnLuu);
            panel3.Controls.Add(btnTimBL);
            panel3.Controls.Add(txtTimBL);
            panel3.Dock = System.Windows.Forms.DockStyle.Top;
            panel3.Location = new System.Drawing.Point(0, 0);
            panel3.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            panel3.Name = "panel3";
            panel3.Size = new System.Drawing.Size(917, 223);
            panel3.TabIndex = 46;
            // 
            // btnSua
            // 
            btnSua.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnSua.Image = (System.Drawing.Image)resources.GetObject("btnSua.Image");
            btnSua.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnSua.Location = new System.Drawing.Point(598, 181);
            btnSua.Margin = new System.Windows.Forms.Padding(1);
            btnSua.Name = "btnSua";
            btnSua.Size = new System.Drawing.Size(77, 33);
            btnSua.TabIndex = 63;
            btnSua.Text = "Sửa";
            btnSua.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            btnSua.UseVisualStyleBackColor = true;
            // 
            // btnXoa
            // 
            btnXoa.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnXoa.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            btnXoa.Image = (System.Drawing.Image)resources.GetObject("btnXoa.Image");
            btnXoa.Location = new System.Drawing.Point(678, 181);
            btnXoa.Margin = new System.Windows.Forms.Padding(1);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new System.Drawing.Size(77, 33);
            btnXoa.TabIndex = 62;
            btnXoa.Text = "Xóa";
            btnXoa.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            btnXoa.UseVisualStyleBackColor = true;
            // 
            // btnHuy
            // 
            btnHuy.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnHuy.Image = (System.Drawing.Image)resources.GetObject("btnHuy.Image");
            btnHuy.Location = new System.Drawing.Point(757, 181);
            btnHuy.Margin = new System.Windows.Forms.Padding(1);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new System.Drawing.Size(75, 33);
            btnHuy.TabIndex = 61;
            btnHuy.Text = "Hủy";
            btnHuy.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // panel
            // 
            panel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            panel.Controls.Add(txtLuongThucNhan);
            panel.Controls.Add(label4);
            panel.Controls.Add(txtKhautru);
            panel.Controls.Add(label6);
            panel.Controls.Add(txtThuong);
            panel.Controls.Add(label5);
            panel.Controls.Add(txtMaNV);
            panel.Controls.Add(label14);
            panel.Controls.Add(txtMaLuong);
            panel.Controls.Add(label16);
            panel.Location = new System.Drawing.Point(16, 48);
            panel.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            panel.Name = "panel";
            panel.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            panel.Size = new System.Drawing.Size(895, 127);
            panel.TabIndex = 60;
            panel.TabStop = false;
            panel.Text = "Thông Tin Chi Tiết Nhân Sự";
            // 
            // txtLuongThucNhan
            // 
            txtLuongThucNhan.Location = new System.Drawing.Point(532, 65);
            txtLuongThucNhan.Margin = new System.Windows.Forms.Padding(1);
            txtLuongThucNhan.Name = "txtLuongThucNhan";
            txtLuongThucNhan.Size = new System.Drawing.Size(240, 23);
            txtLuongThucNhan.TabIndex = 55;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(528, 37);
            label4.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(120, 15);
            label4.TabIndex = 37;
            label4.Text = "LƯƠNG THỰC NHẬN";
            // 
            // txtKhautru
            // 
            txtKhautru.Location = new System.Drawing.Point(341, 65);
            txtKhautru.Margin = new System.Windows.Forms.Padding(1);
            txtKhautru.Name = "txtKhautru";
            txtKhautru.Size = new System.Drawing.Size(123, 23);
            txtKhautru.TabIndex = 55;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new System.Drawing.Point(272, 68);
            label6.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            label6.Name = "label6";
            label6.Size = new System.Drawing.Size(54, 15);
            label6.TabIndex = 37;
            label6.Text = "Khấu Trừ";
            // 
            // txtThuong
            // 
            txtThuong.Location = new System.Drawing.Point(341, 33);
            txtThuong.Margin = new System.Windows.Forms.Padding(1);
            txtThuong.Name = "txtThuong";
            txtThuong.Size = new System.Drawing.Size(123, 23);
            txtThuong.TabIndex = 49;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new System.Drawing.Point(272, 35);
            label5.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(49, 15);
            label5.TabIndex = 36;
            label5.Text = "Thưởng";
            // 
            // txtMaNV
            // 
            txtMaNV.Location = new System.Drawing.Point(118, 69);
            txtMaNV.Margin = new System.Windows.Forms.Padding(1);
            txtMaNV.Name = "txtMaNV";
            txtMaNV.Size = new System.Drawing.Size(123, 23);
            txtMaNV.TabIndex = 44;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new System.Drawing.Point(27, 75);
            label14.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            label14.Name = "label14";
            label14.Size = new System.Drawing.Size(82, 15);
            label14.TabIndex = 33;
            label14.Text = "Mã Nhân Viên";
            // 
            // txtMaLuong
            // 
            txtMaLuong.Location = new System.Drawing.Point(118, 33);
            txtMaLuong.Margin = new System.Windows.Forms.Padding(1);
            txtMaLuong.Name = "txtMaLuong";
            txtMaLuong.Size = new System.Drawing.Size(123, 23);
            txtMaLuong.TabIndex = 51;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new System.Drawing.Point(27, 38);
            label16.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            label16.Name = "label16";
            label16.Size = new System.Drawing.Size(61, 15);
            label16.TabIndex = 41;
            label16.Text = "Mã Lương";
            // 
            // panel7
            // 
            panel7.BackgroundImage = (System.Drawing.Image)resources.GetObject("panel7.BackgroundImage");
            panel7.Controls.Add(label1);
            panel7.Controls.Add(dtpEnd);
            panel7.Location = new System.Drawing.Point(328, 12);
            panel7.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            panel7.Name = "panel7";
            panel7.Size = new System.Drawing.Size(304, 31);
            panel7.TabIndex = 58;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            label1.ForeColor = System.Drawing.Color.White;
            label1.Location = new System.Drawing.Point(4, 10);
            label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(91, 13);
            label1.TabIndex = 55;
            label1.Text = "Ngày kết thúc:";
            // 
            // dtpEnd
            // 
            dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpEnd.Location = new System.Drawing.Point(114, 5);
            dtpEnd.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            dtpEnd.Name = "dtpEnd";
            dtpEnd.Size = new System.Drawing.Size(186, 23);
            dtpEnd.TabIndex = 54;
            // 
            // panel6
            // 
            panel6.BackgroundImage = (System.Drawing.Image)resources.GetObject("panel6.BackgroundImage");
            panel6.Controls.Add(dtpStart);
            panel6.Controls.Add(label2);
            panel6.Location = new System.Drawing.Point(20, 12);
            panel6.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            panel6.Name = "panel6";
            panel6.Size = new System.Drawing.Size(304, 31);
            panel6.TabIndex = 58;
            // 
            // dtpStart
            // 
            dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpStart.Location = new System.Drawing.Point(114, 3);
            dtpStart.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            dtpStart.Name = "dtpStart";
            dtpStart.Size = new System.Drawing.Size(186, 23);
            dtpStart.TabIndex = 53;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            label2.ForeColor = System.Drawing.Color.White;
            label2.Location = new System.Drawing.Point(5, 10);
            label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(88, 13);
            label2.TabIndex = 56;
            label2.Text = "Ngày bắt đầu:";
            // 
            // btnLuu
            // 
            btnLuu.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnLuu.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btnLuu.Image = (System.Drawing.Image)resources.GetObject("btnLuu.Image");
            btnLuu.Location = new System.Drawing.Point(834, 181);
            btnLuu.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new System.Drawing.Size(72, 33);
            btnLuu.TabIndex = 57;
            btnLuu.Text = "Lưu";
            btnLuu.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnTimBL
            // 
            btnTimBL.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnTimBL.Image = (System.Drawing.Image)resources.GetObject("btnTimBL.Image");
            btnTimBL.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnTimBL.Location = new System.Drawing.Point(834, 9);
            btnTimBL.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnTimBL.Name = "btnTimBL";
            btnTimBL.Size = new System.Drawing.Size(77, 33);
            btnTimBL.TabIndex = 13;
            btnTimBL.Text = "Tìm";
            btnTimBL.UseVisualStyleBackColor = true;
            // 
            // txtTimBL
            // 
            txtTimBL.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            txtTimBL.Location = new System.Drawing.Point(639, 15);
            txtTimBL.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            txtTimBL.Name = "txtTimBL";
            txtTimBL.Size = new System.Drawing.Size(192, 23);
            txtTimBL.TabIndex = 12;
            // 
            // button2
            // 
            button2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            button2.Location = new System.Drawing.Point(842, 346);
            button2.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            button2.Name = "button2";
            button2.Size = new System.Drawing.Size(77, 33);
            button2.TabIndex = 37;
            button2.Text = "Tìm";
            button2.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            textBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            textBox1.Location = new System.Drawing.Point(602, 352);
            textBox1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            textBox1.Name = "textBox1";
            textBox1.Size = new System.Drawing.Size(233, 23);
            textBox1.TabIndex = 36;
            // 
            // label15
            // 
            label15.Dock = System.Windows.Forms.DockStyle.Top;
            label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            label15.ForeColor = System.Drawing.Color.White;
            label15.Image = (System.Drawing.Image)resources.GetObject("label15.Image");
            label15.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            label15.Location = new System.Drawing.Point(4, 3);
            label15.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            label15.Name = "label15";
            label15.Size = new System.Drawing.Size(917, 77);
            label15.TabIndex = 35;
            label15.Text = "BẢNG LƯƠNG";
            label15.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // MaLuong
            // 
            MaLuong.DataPropertyName = "MaLuong";
            MaLuong.HeaderText = "Mã Lương";
            MaLuong.Name = "MaLuong";
            // 
            // HoTen
            // 
            HoTen.DataPropertyName = "HoTen";
            HoTen.HeaderText = "Họ Tên";
            HoTen.Name = "HoTen";
            // 
            // LuongCoBan
            // 
            LuongCoBan.DataPropertyName = "LuongCoBan";
            LuongCoBan.HeaderText = "Lương Cơ  Bản";
            LuongCoBan.Name = "LuongCoBan";
            LuongCoBan.ReadOnly = true;
            // 
            // MaNhanVien
            // 
            MaNhanVien.DataPropertyName = "MaNhanVien";
            MaNhanVien.HeaderText = "Mã Nhân Viên";
            MaNhanVien.Name = "MaNhanVien";
            // 
            // SoNgayLam
            // 
            SoNgayLam.DataPropertyName = "SoNgayLam";
            SoNgayLam.HeaderText = "Số Ngày Làm Việc";
            SoNgayLam.Name = "SoNgayLam";
            SoNgayLam.ReadOnly = true;
            // 
            // SoNgayNghi
            // 
            SoNgayNghi.DataPropertyName = "SoNgayNghi";
            SoNgayNghi.HeaderText = "Số Ngày Nghỉ";
            SoNgayNghi.Name = "SoNgayNghi";
            SoNgayNghi.ReadOnly = true;
            // 
            // Thuong
            // 
            Thuong.DataPropertyName = "Thuong";
            Thuong.HeaderText = "Thưởng";
            Thuong.Name = "Thuong";
            // 
            // KhauTru
            // 
            KhauTru.DataPropertyName = "KhauTru";
            KhauTru.HeaderText = "Khấu Trừ";
            KhauTru.Name = "KhauTru";
            // 
            // LuongThucNhan
            // 
            LuongThucNhan.DataPropertyName = "LuongThucNhan";
            LuongThucNhan.HeaderText = "Lương Thực Nhận";
            LuongThucNhan.Name = "LuongThucNhan";
            LuongThucNhan.ReadOnly = true;
            // 
            // frmBangLuong
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(933, 519);
            Controls.Add(tabControl1);
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            Name = "frmBangLuong";
            Text = "frmBangLuong";
            Load += frmBangLuong_Load;
            tabControl1.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            panel4.ResumeLayout(false);
            panel5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBL).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel.ResumeLayout(false);
            panel.PerformLayout();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.DataGridView dgvBL;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpEnd;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.Button btnTimBL;
        private System.Windows.Forms.TextBox txtTimBL;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.GroupBox panel;
        private System.Windows.Forms.TextBox txtLuongThucNhan;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtKhautru;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtThuong;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtMaNV;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtMaLuong;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn HoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn LuongCoBan;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaNhanVien;
        private System.Windows.Forms.DataGridViewTextBoxColumn SoNgayLam;
        private System.Windows.Forms.DataGridViewTextBoxColumn SoNgayNghi;
        private System.Windows.Forms.DataGridViewTextBoxColumn Thuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn KhauTru;
        private System.Windows.Forms.DataGridViewTextBoxColumn LuongThucNhan;
    }
}