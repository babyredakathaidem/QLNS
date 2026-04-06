namespace GUI
{
    partial class frmChamCong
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmChamCong));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            tabControl1 = new System.Windows.Forms.TabControl();
            tcChamCong = new System.Windows.Forms.TabPage();
            panel2 = new System.Windows.Forms.Panel();
            dgvCC = new System.Windows.Forms.DataGridView();
            MaChamCong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            MaNhanVien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            HoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            NgayLam = new System.Windows.Forms.DataGridViewTextBoxColumn();
            DiemDanh = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            panel1 = new System.Windows.Forms.Panel();
            label3 = new System.Windows.Forms.Label();
            btnLuu = new System.Windows.Forms.Button();
            dtNgayCC = new System.Windows.Forms.DateTimePicker();
            btnTim = new System.Windows.Forms.Button();
            txtTim = new System.Windows.Forms.TextBox();
            label13 = new System.Windows.Forms.Label();
            tcLichLam = new System.Windows.Forms.TabPage();
            panel4 = new System.Windows.Forms.Panel();
            panel5 = new System.Windows.Forms.Panel();
            dgvBL = new System.Windows.Forms.DataGridView();
            MaLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            LuongCoBan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            SoNgayLam = new System.Windows.Forms.DataGridViewTextBoxColumn();
            SoNgayNghi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Thuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            KhauTru = new System.Windows.Forms.DataGridViewTextBoxColumn();
            LuongNhanThucTe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            panel3 = new System.Windows.Forms.Panel();
            btnSua = new System.Windows.Forms.Button();
            btnXoa = new System.Windows.Forms.Button();
            btnHuy = new System.Windows.Forms.Button();
            panel7 = new System.Windows.Forms.Panel();
            label1 = new System.Windows.Forms.Label();
            dtpEnd = new System.Windows.Forms.DateTimePicker();
            panel6 = new System.Windows.Forms.Panel();
            dtpStart = new System.Windows.Forms.DateTimePicker();
            label2 = new System.Windows.Forms.Label();
            btnSave = new System.Windows.Forms.Button();
            btnTimBL = new System.Windows.Forms.Button();
            txtTimBL = new System.Windows.Forms.TextBox();
            button2 = new System.Windows.Forms.Button();
            textBox1 = new System.Windows.Forms.TextBox();
            label15 = new System.Windows.Forms.Label();
            tabControl1.SuspendLayout();
            tcChamCong.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCC).BeginInit();
            panel1.SuspendLayout();
            tcLichLam.SuspendLayout();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBL).BeginInit();
            panel3.SuspendLayout();
            panel7.SuspendLayout();
            panel6.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tcChamCong);
            tabControl1.Controls.Add(tcLichLam);
            tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            tabControl1.Location = new System.Drawing.Point(0, 0);
            tabControl1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new System.Drawing.Size(933, 519);
            tabControl1.TabIndex = 1;
            tabControl1.Tag = "";
            // 
            // tcChamCong
            // 
            tcChamCong.BackColor = System.Drawing.Color.LightGray;
            tcChamCong.Controls.Add(panel2);
            tcChamCong.Controls.Add(panel1);
            tcChamCong.Controls.Add(label13);
            tcChamCong.Location = new System.Drawing.Point(4, 24);
            tcChamCong.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tcChamCong.Name = "tcChamCong";
            tcChamCong.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tcChamCong.Size = new System.Drawing.Size(925, 491);
            tcChamCong.TabIndex = 0;
            tcChamCong.Text = "Chấm Công";
            // 
            // panel2
            // 
            panel2.Controls.Add(dgvCC);
            panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            panel2.Location = new System.Drawing.Point(4, 135);
            panel2.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            panel2.Name = "panel2";
            panel2.Size = new System.Drawing.Size(917, 353);
            panel2.TabIndex = 12;
            // 
            // dgvCC
            // 
            dgvCC.AllowUserToAddRows = false;
            dgvCC.AllowUserToOrderColumns = true;
            dgvCC.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvCC.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCC.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { MaChamCong, MaNhanVien, HoTen, NgayLam, DiemDanh });
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Maroon;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dgvCC.DefaultCellStyle = dataGridViewCellStyle1;
            dgvCC.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvCC.Location = new System.Drawing.Point(0, 0);
            dgvCC.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            dgvCC.Name = "dgvCC";
            dgvCC.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvCC.Size = new System.Drawing.Size(917, 353);
            dgvCC.TabIndex = 45;
            dgvCC.CellValueChanged += dgvCC_CellValueChanged;
            // 
            // MaChamCong
            // 
            MaChamCong.DataPropertyName = "MaChamCong";
            MaChamCong.HeaderText = "Mã Chấm Công";
            MaChamCong.Name = "MaChamCong";
            // 
            // MaNhanVien
            // 
            MaNhanVien.DataPropertyName = "MaNhanVien";
            MaNhanVien.HeaderText = "Mã Nhân Viên";
            MaNhanVien.Name = "MaNhanVien";
            MaNhanVien.ReadOnly = true;
            // 
            // HoTen
            // 
            HoTen.DataPropertyName = "HoTen";
            HoTen.HeaderText = "Tên Nhân Viên";
            HoTen.Name = "HoTen";
            HoTen.ReadOnly = true;
            // 
            // NgayLam
            // 
            NgayLam.DataPropertyName = "NgayLam";
            NgayLam.HeaderText = "Ngày Làm";
            NgayLam.Name = "NgayLam";
            NgayLam.ReadOnly = true;
            // 
            // DiemDanh
            // 
            DiemDanh.DataPropertyName = "DiemDanh";
            DiemDanh.HeaderText = "Điểm Danh";
            DiemDanh.Name = "DiemDanh";
            DiemDanh.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            DiemDanh.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // panel1
            // 
            panel1.Controls.Add(label3);
            panel1.Controls.Add(btnLuu);
            panel1.Controls.Add(dtNgayCC);
            panel1.Controls.Add(btnTim);
            panel1.Controls.Add(txtTim);
            panel1.Dock = System.Windows.Forms.DockStyle.Top;
            panel1.Location = new System.Drawing.Point(4, 48);
            panel1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            panel1.Name = "panel1";
            panel1.Size = new System.Drawing.Size(917, 87);
            panel1.TabIndex = 11;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            label3.Location = new System.Drawing.Point(7, 46);
            label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(127, 16);
            label3.TabIndex = 47;
            label3.Text = "Ngày Chấm Công";
            // 
            // btnLuu
            // 
            btnLuu.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnLuu.Image = (System.Drawing.Image)resources.GetObject("btnLuu.Image");
            btnLuu.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnLuu.Location = new System.Drawing.Point(832, 9);
            btnLuu.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new System.Drawing.Size(79, 33);
            btnLuu.TabIndex = 46;
            btnLuu.Text = "Lưu";
            btnLuu.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // dtNgayCC
            // 
            dtNgayCC.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            dtNgayCC.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtNgayCC.Location = new System.Drawing.Point(162, 42);
            dtNgayCC.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            dtNgayCC.Name = "dtNgayCC";
            dtNgayCC.Size = new System.Drawing.Size(177, 20);
            dtNgayCC.TabIndex = 45;
            dtNgayCC.ValueChanged += dtNgayCC_ValueChanged;
            // 
            // btnTim
            // 
            btnTim.Image = (System.Drawing.Image)resources.GetObject("btnTim.Image");
            btnTim.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnTim.Location = new System.Drawing.Point(10, 9);
            btnTim.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnTim.Name = "btnTim";
            btnTim.Size = new System.Drawing.Size(77, 33);
            btnTim.TabIndex = 13;
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = true;
            // 
            // txtTim
            // 
            txtTim.Location = new System.Drawing.Point(106, 15);
            txtTim.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            txtTim.Name = "txtTim";
            txtTim.Size = new System.Drawing.Size(233, 23);
            txtTim.TabIndex = 12;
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
            label13.Size = new System.Drawing.Size(917, 45);
            label13.TabIndex = 10;
            label13.Text = "CHÂM CÔNG";
            label13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tcLichLam
            // 
            tcLichLam.BackColor = System.Drawing.Color.LightGray;
            tcLichLam.Controls.Add(panel4);
            tcLichLam.Controls.Add(button2);
            tcLichLam.Controls.Add(textBox1);
            tcLichLam.Controls.Add(label15);
            tcLichLam.Location = new System.Drawing.Point(4, 24);
            tcLichLam.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tcLichLam.Name = "tcLichLam";
            tcLichLam.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tcLichLam.Size = new System.Drawing.Size(925, 491);
            tcLichLam.TabIndex = 1;
            tcLichLam.Text = "Lịch Làm";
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
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dgvBL.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvBL.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBL.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { MaLuong, LuongCoBan, SoNgayLam, SoNgayNghi, Thuong, KhauTru, LuongNhanThucTe });
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Maroon;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dgvBL.DefaultCellStyle = dataGridViewCellStyle3;
            dgvBL.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvBL.Location = new System.Drawing.Point(0, 0);
            dgvBL.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            dgvBL.Name = "dgvBL";
            dgvBL.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvBL.Size = new System.Drawing.Size(917, 185);
            dgvBL.TabIndex = 45;
            // 
            // MaLuong
            // 
            MaLuong.DataPropertyName = "MaLuong";
            MaLuong.HeaderText = "Mã Lương";
            MaLuong.Name = "MaLuong";
            // 
            // LuongCoBan
            // 
            LuongCoBan.DataPropertyName = "LuongCoBan";
            LuongCoBan.HeaderText = "Lương Cơ  Bản";
            LuongCoBan.Name = "LuongCoBan";
            LuongCoBan.ReadOnly = true;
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
            // LuongNhanThucTe
            // 
            LuongNhanThucTe.DataPropertyName = "LuongNhanThucTe";
            LuongNhanThucTe.HeaderText = "Lương Thực Nhận";
            LuongNhanThucTe.Name = "LuongNhanThucTe";
            LuongNhanThucTe.ReadOnly = true;
            // 
            // panel3
            // 
            panel3.Controls.Add(btnSua);
            panel3.Controls.Add(btnXoa);
            panel3.Controls.Add(btnHuy);
            panel3.Controls.Add(panel7);
            panel3.Controls.Add(panel6);
            panel3.Controls.Add(btnSave);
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
            // btnSave
            // 
            btnSave.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btnSave.Image = (System.Drawing.Image)resources.GetObject("btnSave.Image");
            btnSave.Location = new System.Drawing.Point(834, 181);
            btnSave.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnSave.Name = "btnSave";
            btnSave.Size = new System.Drawing.Size(72, 33);
            btnSave.TabIndex = 57;
            btnSave.Text = "Lưu";
            btnSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            btnSave.UseVisualStyleBackColor = true;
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
            label15.Text = "LỊCH LÀM";
            label15.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // frmChamCong
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(933, 519);
            Controls.Add(tabControl1);
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            Name = "frmChamCong";
            Text = "Chấm Công";
            Load += frmChamCong_Load;
            tabControl1.ResumeLayout(false);
            tcChamCong.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCC).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tcLichLam.ResumeLayout(false);
            tcLichLam.PerformLayout();
            panel4.ResumeLayout(false);
            panel5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBL).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tcChamCong;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TabPage tcLichLam;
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
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.DateTimePicker dtNgayCC;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.TextBox txtTim;
        private System.Windows.Forms.DataGridView dgvCC;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn LuongCoBan;
        private System.Windows.Forms.DataGridViewTextBoxColumn SoNgayLam;
        private System.Windows.Forms.DataGridViewTextBoxColumn SoNgayNghi;
        private System.Windows.Forms.DataGridViewTextBoxColumn Thuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn KhauTru;
        private System.Windows.Forms.DataGridViewTextBoxColumn LuongNhanThucTe;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaChamCong;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaNhanVien;
        private System.Windows.Forms.DataGridViewTextBoxColumn HoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn NgayLam;
        private System.Windows.Forms.DataGridViewCheckBoxColumn DiemDanh;
    }
}