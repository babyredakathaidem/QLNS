namespace GUI
{
    partial class frmNhanSu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmNhanSu));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            tabControl1 = new System.Windows.Forms.TabControl();
            tabpageDSNS = new System.Windows.Forms.TabPage();
            panel2 = new System.Windows.Forms.Panel();
            dgvNS12 = new System.Windows.Forms.DataGridView();
            MaNhanVien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            HoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            GioiTinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            NgaySinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            SoDienThoai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Email = new System.Windows.Forms.DataGridViewTextBoxColumn();
            DiaChi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            TenChucVu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            NgayVaoLam = new System.Windows.Forms.DataGridViewTextBoxColumn();
            panel1 = new System.Windows.Forms.Panel();
            btnTimKiem = new System.Windows.Forms.Button();
            txtTimKiem = new System.Windows.Forms.TextBox();
            label13 = new System.Windows.Forms.Label();
            tabpageCNNS = new System.Windows.Forms.TabPage();
            panel4 = new System.Windows.Forms.Panel();
            dgvNS1 = new System.Windows.Forms.DataGridView();
            dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            btnTimKiem2 = new System.Windows.Forms.Button();
            txtTimKiem2 = new System.Windows.Forms.TextBox();
            label15 = new System.Windows.Forms.Label();
            panel3 = new System.Windows.Forms.Panel();
            panel = new System.Windows.Forms.GroupBox();
            btnCV = new System.Windows.Forms.Button();
            cbMachucvu = new System.Windows.Forms.ComboBox();
            cbHuyen = new System.Windows.Forms.ComboBox();
            cbTinh = new System.Windows.Forms.ComboBox();
            dtNgayvaolam = new System.Windows.Forms.DateTimePicker();
            dtNgaysinh = new System.Windows.Forms.DateTimePicker();
            radNu = new System.Windows.Forms.RadioButton();
            radNam = new System.Windows.Forms.RadioButton();
            label12 = new System.Windows.Forms.Label();
            label11 = new System.Windows.Forms.Label();
            txtChitiet = new System.Windows.Forms.TextBox();
            label9 = new System.Windows.Forms.Label();
            label8 = new System.Windows.Forms.Label();
            label7 = new System.Windows.Forms.Label();
            txtEmail = new System.Windows.Forms.TextBox();
            label6 = new System.Windows.Forms.Label();
            txtSdt = new System.Windows.Forms.TextBox();
            label5 = new System.Windows.Forms.Label();
            label4 = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            txtHoTen = new System.Windows.Forms.TextBox();
            label2 = new System.Windows.Forms.Label();
            txtMaNhanVien = new System.Windows.Forms.TextBox();
            label1 = new System.Windows.Forms.Label();
            btnThem = new System.Windows.Forms.Button();
            btnSua = new System.Windows.Forms.Button();
            btnXoa = new System.Windows.Forms.Button();
            btnHuy = new System.Windows.Forms.Button();
            btnLuu = new System.Windows.Forms.Button();
            label14 = new System.Windows.Forms.Label();
            tabControl1.SuspendLayout();
            tabpageDSNS.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNS12).BeginInit();
            panel1.SuspendLayout();
            tabpageCNNS.SuspendLayout();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNS1).BeginInit();
            panel3.SuspendLayout();
            panel.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabpageDSNS);
            tabControl1.Controls.Add(tabpageCNNS);
            tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            tabControl1.Location = new System.Drawing.Point(0, 0);
            tabControl1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new System.Drawing.Size(951, 498);
            tabControl1.TabIndex = 0;
            // 
            // tabpageDSNS
            // 
            tabpageDSNS.Controls.Add(panel2);
            tabpageDSNS.Controls.Add(panel1);
            tabpageDSNS.Controls.Add(label13);
            tabpageDSNS.Location = new System.Drawing.Point(4, 24);
            tabpageDSNS.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tabpageDSNS.Name = "tabpageDSNS";
            tabpageDSNS.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tabpageDSNS.Size = new System.Drawing.Size(943, 470);
            tabpageDSNS.TabIndex = 0;
            tabpageDSNS.Text = "Danh Sách Nhân Sự";
            tabpageDSNS.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            panel2.Controls.Add(dgvNS12);
            panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            panel2.Location = new System.Drawing.Point(4, 100);
            panel2.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            panel2.Name = "panel2";
            panel2.Size = new System.Drawing.Size(935, 367);
            panel2.TabIndex = 12;
            // 
            // dgvNS12
            // 
            dgvNS12.AllowUserToAddRows = false;
            dgvNS12.AllowUserToDeleteRows = false;
            dgvNS12.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvNS12.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNS12.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { MaNhanVien, HoTen, GioiTinh, NgaySinh, SoDienThoai, Email, DiaChi, TenChucVu, NgayVaoLam });
            dgvNS12.Cursor = System.Windows.Forms.Cursors.IBeam;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Maroon;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dgvNS12.DefaultCellStyle = dataGridViewCellStyle1;
            dgvNS12.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvNS12.GridColor = System.Drawing.Color.White;
            dgvNS12.Location = new System.Drawing.Point(0, 0);
            dgvNS12.Margin = new System.Windows.Forms.Padding(1);
            dgvNS12.Name = "dgvNS12";
            dgvNS12.ReadOnly = true;
            dgvNS12.RowHeadersWidth = 102;
            dgvNS12.RowTemplate.Height = 40;
            dgvNS12.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvNS12.Size = new System.Drawing.Size(935, 367);
            dgvNS12.TabIndex = 6;
            // 
            // MaNhanVien
            // 
            MaNhanVien.DataPropertyName = "MaNhanVien";
            MaNhanVien.HeaderText = "Mã Nhân Viên";
            MaNhanVien.MinimumWidth = 12;
            MaNhanVien.Name = "MaNhanVien";
            MaNhanVien.ReadOnly = true;
            // 
            // HoTen
            // 
            HoTen.DataPropertyName = "HoTen";
            HoTen.HeaderText = "Họ Tên";
            HoTen.MinimumWidth = 12;
            HoTen.Name = "HoTen";
            HoTen.ReadOnly = true;
            // 
            // GioiTinh
            // 
            GioiTinh.DataPropertyName = "GioiTinh";
            GioiTinh.HeaderText = "Giới Tính";
            GioiTinh.MinimumWidth = 12;
            GioiTinh.Name = "GioiTinh";
            GioiTinh.ReadOnly = true;
            // 
            // NgaySinh
            // 
            NgaySinh.DataPropertyName = "NgaySinh";
            NgaySinh.HeaderText = "Ngày Sinh";
            NgaySinh.MinimumWidth = 12;
            NgaySinh.Name = "NgaySinh";
            NgaySinh.ReadOnly = true;
            // 
            // SoDienThoai
            // 
            SoDienThoai.DataPropertyName = "SoDienThoai";
            SoDienThoai.HeaderText = "Số Điện Thoại";
            SoDienThoai.MinimumWidth = 12;
            SoDienThoai.Name = "SoDienThoai";
            SoDienThoai.ReadOnly = true;
            // 
            // Email
            // 
            Email.DataPropertyName = "Email";
            Email.HeaderText = "Email";
            Email.MinimumWidth = 12;
            Email.Name = "Email";
            Email.ReadOnly = true;
            // 
            // DiaChi
            // 
            DiaChi.DataPropertyName = "DiaChi";
            DiaChi.HeaderText = "Địa Chỉ";
            DiaChi.MinimumWidth = 12;
            DiaChi.Name = "DiaChi";
            DiaChi.ReadOnly = true;
            // 
            // TenChucVu
            // 
            TenChucVu.DataPropertyName = "TenChucVu";
            TenChucVu.HeaderText = "Tên Chức Vụ";
            TenChucVu.MinimumWidth = 12;
            TenChucVu.Name = "TenChucVu";
            TenChucVu.ReadOnly = true;
            // 
            // NgayVaoLam
            // 
            NgayVaoLam.DataPropertyName = "NgayVaoLam";
            NgayVaoLam.HeaderText = "Ngày Vào Làm";
            NgayVaoLam.MinimumWidth = 12;
            NgayVaoLam.Name = "NgayVaoLam";
            NgayVaoLam.ReadOnly = true;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnTimKiem);
            panel1.Controls.Add(txtTimKiem);
            panel1.Dock = System.Windows.Forms.DockStyle.Top;
            panel1.Location = new System.Drawing.Point(4, 48);
            panel1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            panel1.Name = "panel1";
            panel1.Size = new System.Drawing.Size(935, 52);
            panel1.TabIndex = 11;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Image = (System.Drawing.Image)resources.GetObject("btnTimKiem.Image");
            btnTimKiem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnTimKiem.Location = new System.Drawing.Point(6, 9);
            btnTimKiem.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new System.Drawing.Size(77, 33);
            btnTimKiem.TabIndex = 13;
            btnTimKiem.Text = "Tìm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new System.Drawing.Point(90, 15);
            txtTimKiem.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new System.Drawing.Size(233, 23);
            txtTimKiem.TabIndex = 12;
            // 
            // label13
            // 
            label13.BackColor = System.Drawing.Color.White;
            label13.Dock = System.Windows.Forms.DockStyle.Top;
            label13.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            label13.ForeColor = System.Drawing.Color.White;
            label13.Image = (System.Drawing.Image)resources.GetObject("label13.Image");
            label13.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            label13.Location = new System.Drawing.Point(4, 3);
            label13.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            label13.Name = "label13";
            label13.Size = new System.Drawing.Size(935, 45);
            label13.TabIndex = 10;
            label13.Text = "DANH SÁCH NHÂN SỰ";
            label13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabpageCNNS
            // 
            tabpageCNNS.Controls.Add(panel4);
            tabpageCNNS.Controls.Add(btnTimKiem2);
            tabpageCNNS.Controls.Add(txtTimKiem2);
            tabpageCNNS.Controls.Add(label15);
            tabpageCNNS.Controls.Add(panel3);
            tabpageCNNS.Controls.Add(label14);
            tabpageCNNS.Location = new System.Drawing.Point(4, 24);
            tabpageCNNS.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tabpageCNNS.Name = "tabpageCNNS";
            tabpageCNNS.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tabpageCNNS.Size = new System.Drawing.Size(943, 470);
            tabpageCNNS.TabIndex = 1;
            tabpageCNNS.Text = "Cập Nhật Nhân Sự";
            tabpageCNNS.UseVisualStyleBackColor = true;
            // 
            // panel4
            // 
            panel4.Controls.Add(dgvNS1);
            panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            panel4.Location = new System.Drawing.Point(4, 384);
            panel4.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            panel4.Name = "panel4";
            panel4.Size = new System.Drawing.Size(935, 83);
            panel4.TabIndex = 38;
            // 
            // dgvNS1
            // 
            dgvNS1.AllowUserToAddRows = false;
            dgvNS1.AllowUserToDeleteRows = false;
            dgvNS1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvNS1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNS1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5, dataGridViewTextBoxColumn6, dataGridViewTextBoxColumn7, dataGridViewTextBoxColumn8, dataGridViewTextBoxColumn9 });
            dgvNS1.Cursor = System.Windows.Forms.Cursors.IBeam;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Maroon;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dgvNS1.DefaultCellStyle = dataGridViewCellStyle2;
            dgvNS1.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvNS1.GridColor = System.Drawing.Color.White;
            dgvNS1.Location = new System.Drawing.Point(0, 0);
            dgvNS1.Margin = new System.Windows.Forms.Padding(1);
            dgvNS1.Name = "dgvNS1";
            dgvNS1.ReadOnly = true;
            dgvNS1.RowHeadersWidth = 102;
            dgvNS1.RowTemplate.Height = 40;
            dgvNS1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvNS1.Size = new System.Drawing.Size(935, 83);
            dgvNS1.TabIndex = 7;
            dgvNS1.SelectionChanged += dgvNS1_SelectionChanged;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.DataPropertyName = "MaNhanVien";
            dataGridViewTextBoxColumn1.HeaderText = "Mã Nhân Viên";
            dataGridViewTextBoxColumn1.MinimumWidth = 12;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.DataPropertyName = "HoTen";
            dataGridViewTextBoxColumn2.HeaderText = "Họ Tên";
            dataGridViewTextBoxColumn2.MinimumWidth = 12;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.DataPropertyName = "GioiTinh";
            dataGridViewTextBoxColumn3.HeaderText = "Giới Tính";
            dataGridViewTextBoxColumn3.MinimumWidth = 12;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.DataPropertyName = "NgaySinh";
            dataGridViewTextBoxColumn4.HeaderText = "Ngày Sinh";
            dataGridViewTextBoxColumn4.MinimumWidth = 12;
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.DataPropertyName = "SoDienThoai";
            dataGridViewTextBoxColumn5.HeaderText = "Số Điện Thoại";
            dataGridViewTextBoxColumn5.MinimumWidth = 12;
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn6
            // 
            dataGridViewTextBoxColumn6.DataPropertyName = "Email";
            dataGridViewTextBoxColumn6.HeaderText = "Email";
            dataGridViewTextBoxColumn6.MinimumWidth = 12;
            dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            dataGridViewTextBoxColumn6.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn7
            // 
            dataGridViewTextBoxColumn7.DataPropertyName = "DiaChi";
            dataGridViewTextBoxColumn7.HeaderText = "Địa Chỉ";
            dataGridViewTextBoxColumn7.MinimumWidth = 12;
            dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            dataGridViewTextBoxColumn7.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn8
            // 
            dataGridViewTextBoxColumn8.DataPropertyName = "TenChucVu";
            dataGridViewTextBoxColumn8.HeaderText = "Tên Chức Vụ";
            dataGridViewTextBoxColumn8.MinimumWidth = 12;
            dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            dataGridViewTextBoxColumn8.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn9
            // 
            dataGridViewTextBoxColumn9.DataPropertyName = "NgayVaoLam";
            dataGridViewTextBoxColumn9.HeaderText = "Ngày Vào Làm";
            dataGridViewTextBoxColumn9.MinimumWidth = 12;
            dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            dataGridViewTextBoxColumn9.ReadOnly = true;
            // 
            // btnTimKiem2
            // 
            btnTimKiem2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnTimKiem2.Location = new System.Drawing.Point(849, 346);
            btnTimKiem2.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnTimKiem2.Name = "btnTimKiem2";
            btnTimKiem2.Size = new System.Drawing.Size(77, 33);
            btnTimKiem2.TabIndex = 37;
            btnTimKiem2.Text = "Tìm";
            btnTimKiem2.UseVisualStyleBackColor = true;
            btnTimKiem2.Click += btnTimKiem2_Click;
            // 
            // txtTimKiem2
            // 
            txtTimKiem2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            txtTimKiem2.Location = new System.Drawing.Point(609, 352);
            txtTimKiem2.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            txtTimKiem2.Name = "txtTimKiem2";
            txtTimKiem2.Size = new System.Drawing.Size(233, 23);
            txtTimKiem2.TabIndex = 36;
            // 
            // label15
            // 
            label15.Dock = System.Windows.Forms.DockStyle.Top;
            label15.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            label15.ForeColor = System.Drawing.Color.White;
            label15.Image = (System.Drawing.Image)resources.GetObject("label15.Image");
            label15.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            label15.Location = new System.Drawing.Point(4, 339);
            label15.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            label15.Name = "label15";
            label15.Size = new System.Drawing.Size(935, 45);
            label15.TabIndex = 35;
            label15.Text = "DANH SÁCH NHÂN SỰ";
            label15.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel3
            // 
            panel3.Controls.Add(panel);
            panel3.Controls.Add(btnThem);
            panel3.Controls.Add(btnSua);
            panel3.Controls.Add(btnXoa);
            panel3.Controls.Add(btnHuy);
            panel3.Controls.Add(btnLuu);
            panel3.Dock = System.Windows.Forms.DockStyle.Top;
            panel3.Location = new System.Drawing.Point(4, 40);
            panel3.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            panel3.Name = "panel3";
            panel3.Size = new System.Drawing.Size(935, 299);
            panel3.TabIndex = 34;
            // 
            // panel
            // 
            panel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            panel.Controls.Add(btnCV);
            panel.Controls.Add(cbMachucvu);
            panel.Controls.Add(cbHuyen);
            panel.Controls.Add(cbTinh);
            panel.Controls.Add(dtNgayvaolam);
            panel.Controls.Add(dtNgaysinh);
            panel.Controls.Add(radNu);
            panel.Controls.Add(radNam);
            panel.Controls.Add(label12);
            panel.Controls.Add(label11);
            panel.Controls.Add(txtChitiet);
            panel.Controls.Add(label9);
            panel.Controls.Add(label8);
            panel.Controls.Add(label7);
            panel.Controls.Add(txtEmail);
            panel.Controls.Add(label6);
            panel.Controls.Add(txtSdt);
            panel.Controls.Add(label5);
            panel.Controls.Add(label4);
            panel.Controls.Add(label3);
            panel.Controls.Add(txtHoTen);
            panel.Controls.Add(label2);
            panel.Controls.Add(txtMaNhanVien);
            panel.Controls.Add(label1);
            panel.Location = new System.Drawing.Point(70, 21);
            panel.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            panel.Name = "panel";
            panel.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            panel.Size = new System.Drawing.Size(813, 217);
            panel.TabIndex = 59;
            panel.TabStop = false;
            panel.Text = "Thông Tin Chi Tiết Nhân Sự";
            // 
            // btnCV
            // 
            btnCV.BackColor = System.Drawing.Color.White;
            btnCV.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            btnCV.Image = (System.Drawing.Image)resources.GetObject("btnCV.Image");
            btnCV.Location = new System.Drawing.Point(741, 39);
            btnCV.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnCV.Name = "btnCV";
            btnCV.Size = new System.Drawing.Size(40, 24);
            btnCV.TabIndex = 66;
            btnCV.UseVisualStyleBackColor = false;
            // 
            // cbMachucvu
            // 
            cbMachucvu.FormattingEnabled = true;
            cbMachucvu.Location = new System.Drawing.Point(609, 39);
            cbMachucvu.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            cbMachucvu.Name = "cbMachucvu";
            cbMachucvu.Size = new System.Drawing.Size(123, 23);
            cbMachucvu.TabIndex = 65;
            cbMachucvu.SelectedIndexChanged += cbMachucvu_SelectedIndexChanged;
            // 
            // cbHuyen
            // 
            cbHuyen.FormattingEnabled = true;
            cbHuyen.Location = new System.Drawing.Point(362, 142);
            cbHuyen.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            cbHuyen.Name = "cbHuyen";
            cbHuyen.Size = new System.Drawing.Size(123, 23);
            cbHuyen.TabIndex = 63;
            // 
            // cbTinh
            // 
            cbTinh.FormattingEnabled = true;
            cbTinh.Items.AddRange(new object[] { "aa" });
            cbTinh.Location = new System.Drawing.Point(362, 105);
            cbTinh.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            cbTinh.Name = "cbTinh";
            cbTinh.Size = new System.Drawing.Size(123, 23);
            cbTinh.TabIndex = 62;
            cbTinh.SelectedIndexChanged += cbTinh_SelectedIndexChanged;
            // 
            // dtNgayvaolam
            // 
            dtNgayvaolam.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtNgayvaolam.Location = new System.Drawing.Point(609, 73);
            dtNgayvaolam.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            dtNgayvaolam.Name = "dtNgayvaolam";
            dtNgayvaolam.Size = new System.Drawing.Size(123, 23);
            dtNgayvaolam.TabIndex = 61;
            // 
            // dtNgaysinh
            // 
            dtNgaysinh.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtNgaysinh.Location = new System.Drawing.Point(113, 150);
            dtNgaysinh.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            dtNgaysinh.Name = "dtNgaysinh";
            dtNgaysinh.Size = new System.Drawing.Size(131, 23);
            dtNgaysinh.TabIndex = 61;
            // 
            // radNu
            // 
            radNu.AutoSize = true;
            radNu.Location = new System.Drawing.Point(176, 112);
            radNu.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            radNu.Name = "radNu";
            radNu.Size = new System.Drawing.Size(41, 19);
            radNu.TabIndex = 60;
            radNu.TabStop = true;
            radNu.Text = "Nữ";
            radNu.UseVisualStyleBackColor = true;
            // 
            // radNam
            // 
            radNam.AutoSize = true;
            radNam.Location = new System.Drawing.Point(113, 112);
            radNam.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            radNam.Name = "radNam";
            radNam.Size = new System.Drawing.Size(51, 19);
            radNam.TabIndex = 59;
            radNam.TabStop = true;
            radNam.Text = "Nam";
            radNam.UseVisualStyleBackColor = true;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new System.Drawing.Point(512, 78);
            label12.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            label12.Name = "label12";
            label12.Size = new System.Drawing.Size(83, 15);
            label12.TabIndex = 43;
            label12.Text = "Ngày Vào Làm";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new System.Drawing.Point(512, 38);
            label11.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            label11.Name = "label11";
            label11.Size = new System.Drawing.Size(72, 15);
            label11.TabIndex = 42;
            label11.Text = "Mã Chức Vụ";
            // 
            // txtChitiet
            // 
            txtChitiet.Location = new System.Drawing.Point(362, 177);
            txtChitiet.Margin = new System.Windows.Forms.Padding(1);
            txtChitiet.Name = "txtChitiet";
            txtChitiet.Size = new System.Drawing.Size(123, 23);
            txtChitiet.TabIndex = 54;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new System.Drawing.Point(267, 178);
            label9.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            label9.Name = "label9";
            label9.Size = new System.Drawing.Size(48, 15);
            label9.TabIndex = 39;
            label9.Text = "Chi Tiết";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new System.Drawing.Point(267, 142);
            label8.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            label8.Name = "label8";
            label8.Size = new System.Drawing.Size(42, 15);
            label8.TabIndex = 32;
            label8.Text = "Huyện";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new System.Drawing.Point(267, 105);
            label7.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            label7.Name = "label7";
            label7.Size = new System.Drawing.Size(31, 15);
            label7.TabIndex = 38;
            label7.Text = "Tỉnh";
            // 
            // txtEmail
            // 
            txtEmail.Location = new System.Drawing.Point(362, 68);
            txtEmail.Margin = new System.Windows.Forms.Padding(1);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new System.Drawing.Size(123, 23);
            txtEmail.TabIndex = 55;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new System.Drawing.Point(267, 68);
            label6.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            label6.Name = "label6";
            label6.Size = new System.Drawing.Size(36, 15);
            label6.TabIndex = 37;
            label6.Text = "Email";
            // 
            // txtSdt
            // 
            txtSdt.Location = new System.Drawing.Point(362, 33);
            txtSdt.Margin = new System.Windows.Forms.Padding(1);
            txtSdt.Name = "txtSdt";
            txtSdt.Size = new System.Drawing.Size(123, 23);
            txtSdt.TabIndex = 49;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new System.Drawing.Point(267, 35);
            label5.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(80, 15);
            label5.TabIndex = 36;
            label5.Text = "Số Điện Thoại";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(22, 150);
            label4.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(61, 15);
            label4.TabIndex = 35;
            label4.Text = "Ngày Sinh";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(22, 114);
            label3.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(55, 15);
            label3.TabIndex = 34;
            label3.Text = "Giới Tính";
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new System.Drawing.Point(113, 69);
            txtHoTen.Margin = new System.Windows.Forms.Padding(1);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new System.Drawing.Size(123, 23);
            txtHoTen.TabIndex = 44;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(22, 75);
            label2.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(45, 15);
            label2.TabIndex = 33;
            label2.Text = "Họ Tên";
            // 
            // txtMaNhanVien
            // 
            txtMaNhanVien.Location = new System.Drawing.Point(113, 33);
            txtMaNhanVien.Margin = new System.Windows.Forms.Padding(1);
            txtMaNhanVien.Name = "txtMaNhanVien";
            txtMaNhanVien.Size = new System.Drawing.Size(123, 23);
            txtMaNhanVien.TabIndex = 51;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(22, 38);
            label1.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(82, 15);
            label1.TabIndex = 41;
            label1.Text = "Mã Nhân Viên";
            // 
            // btnThem
            // 
            btnThem.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnThem.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            btnThem.Image = (System.Drawing.Image)resources.GetObject("btnThem.Image");
            btnThem.Location = new System.Drawing.Point(539, 254);
            btnThem.Margin = new System.Windows.Forms.Padding(1);
            btnThem.Name = "btnThem";
            btnThem.Size = new System.Drawing.Size(77, 33);
            btnThem.TabIndex = 58;
            btnThem.Text = "Thêm";
            btnThem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            btnThem.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnSua.Image = (System.Drawing.Image)resources.GetObject("btnSua.Image");
            btnSua.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnSua.Location = new System.Drawing.Point(617, 254);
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
            btnXoa.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            btnXoa.Image = (System.Drawing.Image)resources.GetObject("btnXoa.Image");
            btnXoa.Location = new System.Drawing.Point(696, 254);
            btnXoa.Margin = new System.Windows.Forms.Padding(1);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new System.Drawing.Size(77, 33);
            btnXoa.TabIndex = 56;
            btnXoa.Text = "Xóa";
            btnXoa.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnHuy
            // 
            btnHuy.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnHuy.Image = (System.Drawing.Image)resources.GetObject("btnHuy.Image");
            btnHuy.Location = new System.Drawing.Point(777, 254);
            btnHuy.Margin = new System.Windows.Forms.Padding(1);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new System.Drawing.Size(75, 33);
            btnHuy.TabIndex = 27;
            btnHuy.Text = "Hủy";
            btnHuy.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // btnLuu
            // 
            btnLuu.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnLuu.Image = (System.Drawing.Image)resources.GetObject("btnLuu.Image");
            btnLuu.Location = new System.Drawing.Point(854, 254);
            btnLuu.Margin = new System.Windows.Forms.Padding(1);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new System.Drawing.Size(77, 33);
            btnLuu.TabIndex = 28;
            btnLuu.Text = "Lưu";
            btnLuu.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // label14
            // 
            label14.Dock = System.Windows.Forms.DockStyle.Top;
            label14.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            label14.ForeColor = System.Drawing.Color.White;
            label14.Image = (System.Drawing.Image)resources.GetObject("label14.Image");
            label14.Location = new System.Drawing.Point(4, 3);
            label14.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label14.Name = "label14";
            label14.Size = new System.Drawing.Size(935, 37);
            label14.TabIndex = 33;
            label14.Text = "NHÂN SỰ";
            label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // frmNhanSu
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(951, 498);
            Controls.Add(tabControl1);
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            Name = "frmNhanSu";
            Text = "frmNhanSu";
            Load += frmNhanSu_Load;
            tabControl1.ResumeLayout(false);
            tabpageDSNS.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvNS12).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tabpageCNNS.ResumeLayout(false);
            tabpageCNNS.PerformLayout();
            panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvNS1).EndInit();
            panel3.ResumeLayout(false);
            panel.ResumeLayout(false);
            panel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabpageDSNS;
        private System.Windows.Forms.TabPage tabpageCNNS;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView dgvNS12;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button btnTimKiem2;
        private System.Windows.Forms.TextBox txtTimKiem2;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.GroupBox panel;
        private System.Windows.Forms.Button btnCV;
        private System.Windows.Forms.ComboBox cbMachucvu;
        private System.Windows.Forms.ComboBox cbHuyen;
        private System.Windows.Forms.ComboBox cbTinh;
        private System.Windows.Forms.DateTimePicker dtNgayvaolam;
        private System.Windows.Forms.DateTimePicker dtNgaysinh;
        private System.Windows.Forms.RadioButton radNu;
        private System.Windows.Forms.RadioButton radNam;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtChitiet;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtSdt;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtMaNhanVien;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaNhanVien;
        private System.Windows.Forms.DataGridViewTextBoxColumn HoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn GioiTinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn NgaySinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn SoDienThoai;
        private System.Windows.Forms.DataGridViewTextBoxColumn Email;
        private System.Windows.Forms.DataGridViewTextBoxColumn DiaChi;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenChucVu;
        private System.Windows.Forms.DataGridViewTextBoxColumn NgayVaoLam;
        private System.Windows.Forms.DataGridView dgvNS1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
    }
}