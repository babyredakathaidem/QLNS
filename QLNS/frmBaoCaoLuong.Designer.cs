using System.Drawing;
using System.Windows.Forms;

namespace GUI
{
    partial class frmBaoCaoLuong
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
            cboThang = new ComboBox();
            cboNam = new ComboBox();
            cboChucVu = new ComboBox();
            btnXemBC = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            groupBox1 = new GroupBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // cboThang
            // 
            cboThang.FormattingEnabled = true;
            cboThang.Location = new Point(120, 18);
            cboThang.Name = "cboThang";
            cboThang.Size = new Size(121, 25);
            cboThang.TabIndex = 0;
            // 
            // cboNam
            // 
            cboNam.FormattingEnabled = true;
            cboNam.Location = new Point(359, 18);
            cboNam.Name = "cboNam";
            cboNam.Size = new Size(121, 25);
            cboNam.TabIndex = 1;
            // 
            // cboChucVu
            // 
            cboChucVu.FormattingEnabled = true;
            cboChucVu.Location = new Point(120, 111);
            cboChucVu.Name = "cboChucVu";
            cboChucVu.Size = new Size(121, 25);
            cboChucVu.TabIndex = 2;
            // 
            // btnXemBC
            // 
            btnXemBC.Location = new Point(324, 325);
            btnXemBC.Name = "btnXemBC";
            btnXemBC.Size = new Size(121, 66);
            btnXemBC.TabIndex = 3;
            btnXemBC.Text = "Xem";
            btnXemBC.UseVisualStyleBackColor = true;
            btnXemBC.Click += btnXemBC_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(68, 21);
            label1.Name = "label1";
            label1.Size = new Size(47, 19);
            label1.TabIndex = 4;
            label1.Text = "Tháng";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(53, 117);
            label2.Name = "label2";
            label2.Size = new Size(61, 19);
            label2.TabIndex = 5;
            label2.Text = "Chức Vụ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(315, 21);
            label3.Name = "label3";
            label3.Size = new Size(38, 19);
            label3.TabIndex = 6;
            label3.Text = "Năm";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(cboChucVu);
            groupBox1.Controls.Add(cboNam);
            groupBox1.Controls.Add(cboThang);
            groupBox1.Location = new Point(121, 35);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(583, 199);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "Bộ Lộc Báo Cáo";
            // 
            // frmBaoCaoLuong
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Controls.Add(btnXemBC);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "frmBaoCaoLuong";
            Text = "frmBaoCaoLuong";
            Load += frmBaoCaoLuong_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            this.BackColor = Color.WhiteSmoke;
            this.Font = new Font("Segoe UI", 10);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            groupBox1.Text = "Bộ lọc báo cáo";
            groupBox1.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            groupBox1.Padding = new Padding(10);

            btnXemBC.Text = "📊 Xem báo cáo";
            btnXemBC.BackColor = Color.MidnightBlue;
            btnXemBC.ForeColor = Color.White;
            btnXemBC.FlatStyle = FlatStyle.Flat;
            btnXemBC.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

        }

        #endregion

        private System.Windows.Forms.ComboBox cboThang;
        private System.Windows.Forms.ComboBox cboNam;
        private System.Windows.Forms.ComboBox cboChucVu;
        private System.Windows.Forms.Button btnXemBC;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private GroupBox groupBox1;
    }
}