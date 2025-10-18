namespace KTGK
{
    partial class Form1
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.chứcNăngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSapXep = new System.Windows.Forms.ToolStripMenuItem();
            this.f1ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNhomNguyCo = new System.Windows.Forms.ToolStripMenuItem();
            this.f2ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBaoCao = new System.Windows.Forms.ToolStripMenuItem();
            this.ctrlRToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnCapNhat = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.cmbTrangThai = new System.Windows.Forms.ComboBox();
            this.txtSoCa = new System.Windows.Forms.TextBox();
            this.txtTenDP = new System.Windows.Forms.TextBox();
            this.txtMaDP = new System.Windows.Forms.TextBox();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.lblSoCa = new System.Windows.Forms.Label();
            this.lblTenDP = new System.Windows.Forms.Label();
            this.lblMaDP = new System.Windows.Forms.Label();
            this.dgvTinhHinh = new System.Windows.Forms.DataGridView();
            this.label5 = new System.Windows.Forms.Label();
            this.MaDP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenDP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SoCaNhiemMoi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenTT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.menuStrip1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTinhHinh)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.chứcNăngToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1466, 33);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // chứcNăngToolStripMenuItem
            // 
            this.chứcNăngToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuSapXep,
            this.mnuNhomNguyCo,
            this.mnuBaoCao});
            this.chứcNăngToolStripMenuItem.Name = "chứcNăngToolStripMenuItem";
            this.chứcNăngToolStripMenuItem.Size = new System.Drawing.Size(113, 29);
            this.chứcNăngToolStripMenuItem.Text = "Chức năng";
            // 
            // mnuSapXep
            // 
            this.mnuSapXep.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.f1ToolStripMenuItem});
            this.mnuSapXep.Name = "mnuSapXep";
            this.mnuSapXep.Size = new System.Drawing.Size(394, 34);
            this.mnuSapXep.Text = "Sắp xếp theo số ca nhiễm   F1";
            this.mnuSapXep.Click += new System.EventHandler(this.mnuSapXep_Click);
            // 
            // f1ToolStripMenuItem
            // 
            this.f1ToolStripMenuItem.Name = "f1ToolStripMenuItem";
            this.f1ToolStripMenuItem.Size = new System.Drawing.Size(133, 34);
            this.f1ToolStripMenuItem.Text = "F1";
            // 
            // mnuNhomNguyCo
            // 
            this.mnuNhomNguyCo.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.f2ToolStripMenuItem});
            this.mnuNhomNguyCo.Name = "mnuNhomNguyCo";
            this.mnuNhomNguyCo.Size = new System.Drawing.Size(394, 34);
            this.mnuNhomNguyCo.Text = "Các địa phuong nhóm nguy cơ   F2";
            this.mnuNhomNguyCo.Click += new System.EventHandler(this.mnuNhomNguyCo_Click);
            // 
            // f2ToolStripMenuItem
            // 
            this.f2ToolStripMenuItem.Name = "f2ToolStripMenuItem";
            this.f2ToolStripMenuItem.Size = new System.Drawing.Size(164, 34);
            this.f2ToolStripMenuItem.Text = "F2";
            // 
            // mnuBaoCao
            // 
            this.mnuBaoCao.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ctrlRToolStripMenuItem1});
            this.mnuBaoCao.Name = "mnuBaoCao";
            this.mnuBaoCao.Size = new System.Drawing.Size(394, 34);
            this.mnuBaoCao.Text = "Xuất báo cáo   Ctrl+R";
            // 
            // ctrlRToolStripMenuItem1
            // 
            this.ctrlRToolStripMenuItem1.Name = "ctrlRToolStripMenuItem1";
            this.ctrlRToolStripMenuItem1.Size = new System.Drawing.Size(164, 34);
            this.ctrlRToolStripMenuItem1.Text = "Ctrl+R";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnCapNhat);
            this.groupBox1.Controls.Add(this.btnThem);
            this.groupBox1.Controls.Add(this.cmbTrangThai);
            this.groupBox1.Controls.Add(this.txtSoCa);
            this.groupBox1.Controls.Add(this.txtTenDP);
            this.groupBox1.Controls.Add(this.txtMaDP);
            this.groupBox1.Controls.Add(this.lblTrangThai);
            this.groupBox1.Controls.Add(this.lblSoCa);
            this.groupBox1.Controls.Add(this.lblTenDP);
            this.groupBox1.Controls.Add(this.lblMaDP);
            this.groupBox1.Location = new System.Drawing.Point(54, 144);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(475, 413);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông tin địa phuong";
            // 
            // btnCapNhat
            // 
            this.btnCapNhat.Location = new System.Drawing.Point(329, 304);
            this.btnCapNhat.Name = "btnCapNhat";
            this.btnCapNhat.Size = new System.Drawing.Size(123, 47);
            this.btnCapNhat.TabIndex = 4;
            this.btnCapNhat.Text = "Cập nhật";
            this.btnCapNhat.UseVisualStyleBackColor = true;
            this.btnCapNhat.Click += new System.EventHandler(this.btnCapNhat_Click);
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(148, 304);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(123, 47);
            this.btnThem.TabIndex = 4;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // cmbTrangThai
            // 
            this.cmbTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTrangThai.FormattingEnabled = true;
            this.cmbTrangThai.Location = new System.Drawing.Point(195, 222);
            this.cmbTrangThai.Name = "cmbTrangThai";
            this.cmbTrangThai.Size = new System.Drawing.Size(200, 28);
            this.cmbTrangThai.TabIndex = 3;
            // 
            // txtSoCa
            // 
            this.txtSoCa.Location = new System.Drawing.Point(195, 171);
            this.txtSoCa.Name = "txtSoCa";
            this.txtSoCa.Size = new System.Drawing.Size(168, 26);
            this.txtSoCa.TabIndex = 2;
            // 
            // txtTenDP
            // 
            this.txtTenDP.Location = new System.Drawing.Point(195, 113);
            this.txtTenDP.Name = "txtTenDP";
            this.txtTenDP.Size = new System.Drawing.Size(242, 26);
            this.txtTenDP.TabIndex = 2;
            // 
            // txtMaDP
            // 
            this.txtMaDP.Location = new System.Drawing.Point(195, 50);
            this.txtMaDP.Name = "txtMaDP";
            this.txtMaDP.Size = new System.Drawing.Size(221, 26);
            this.txtMaDP.TabIndex = 1;
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Location = new System.Drawing.Point(22, 230);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(84, 20);
            this.lblTrangThai.TabIndex = 0;
            this.lblTrangThai.Text = "Trạng Thái";
            // 
            // lblSoCa
            // 
            this.lblSoCa.AutoSize = true;
            this.lblSoCa.Location = new System.Drawing.Point(22, 174);
            this.lblSoCa.Name = "lblSoCa";
            this.lblSoCa.Size = new System.Drawing.Size(126, 20);
            this.lblSoCa.TabIndex = 0;
            this.lblSoCa.Text = "Số ca nhiễm mới";
            // 
            // lblTenDP
            // 
            this.lblTenDP.AutoSize = true;
            this.lblTenDP.Location = new System.Drawing.Point(22, 113);
            this.lblTenDP.Name = "lblTenDP";
            this.lblTenDP.Size = new System.Drawing.Size(123, 20);
            this.lblTenDP.TabIndex = 0;
            this.lblTenDP.Text = "Tên Địa Phương";
            // 
            // lblMaDP
            // 
            this.lblMaDP.AutoSize = true;
            this.lblMaDP.Location = new System.Drawing.Point(22, 50);
            this.lblMaDP.Name = "lblMaDP";
            this.lblMaDP.Size = new System.Drawing.Size(118, 20);
            this.lblMaDP.TabIndex = 0;
            this.lblMaDP.Text = "Mã Địa Phương";
            // 
            // dgvTinhHinh
            // 
            this.dgvTinhHinh.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTinhHinh.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.MaDP,
            this.TenDP,
            this.SoCaNhiemMoi,
            this.TenTT});
            this.dgvTinhHinh.Location = new System.Drawing.Point(583, 113);
            this.dgvTinhHinh.Name = "dgvTinhHinh";
            this.dgvTinhHinh.RowHeadersWidth = 62;
            this.dgvTinhHinh.RowTemplate.Height = 28;
            this.dgvTinhHinh.Size = new System.Drawing.Size(786, 461);
            this.dgvTinhHinh.TabIndex = 2;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label5.Location = new System.Drawing.Point(446, 36);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(440, 48);
            this.label5.TabIndex = 3;
            this.label5.Text = "Tình hình dịch COVID-19";
            // 
            // MaDP
            // 
            this.MaDP.DataPropertyName = "MaDP";
            this.MaDP.FillWeight = 18F;
            this.MaDP.HeaderText = "MDP";
            this.MaDP.MinimumWidth = 8;
            this.MaDP.Name = "MaDP";
            this.MaDP.ReadOnly = true;
            this.MaDP.Width = 150;
            // 
            // TenDP
            // 
            this.TenDP.DataPropertyName = "TenDP";
            this.TenDP.FillWeight = 42F;
            this.TenDP.HeaderText = "Tên ĐP";
            this.TenDP.MinimumWidth = 8;
            this.TenDP.Name = "TenDP";
            this.TenDP.ReadOnly = true;
            this.TenDP.Width = 150;
            // 
            // SoCaNhiemMoi
            // 
            this.SoCaNhiemMoi.DataPropertyName = "SoCaNhiemMoi";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.SoCaNhiemMoi.DefaultCellStyle = dataGridViewCellStyle2;
            this.SoCaNhiemMoi.FillWeight = 20F;
            this.SoCaNhiemMoi.HeaderText = "Ca nhiễm";
            this.SoCaNhiemMoi.MinimumWidth = 8;
            this.SoCaNhiemMoi.Name = "SoCaNhiemMoi";
            this.SoCaNhiemMoi.Width = 150;
            // 
            // TenTT
            // 
            this.TenTT.DataPropertyName = "TenTT";
            this.TenTT.FillWeight = 30F;
            this.TenTT.HeaderText = "Trạng Thái";
            this.TenTT.MinimumWidth = 8;
            this.TenTT.Name = "TenTT";
            this.TenTT.ReadOnly = true;
            this.TenTT.Width = 150;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1466, 630);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.dgvTinhHinh);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Thông tin địa phương";
            this.Load += new System.EventHandler(this.Form1_Load_1);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTinhHinh)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem chứcNăngToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mnuSapXep;
        private System.Windows.Forms.ToolStripMenuItem mnuNhomNguyCo;
        private System.Windows.Forms.ToolStripMenuItem mnuBaoCao;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnCapNhat;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.ComboBox cmbTrangThai;
        private System.Windows.Forms.TextBox txtSoCa;
        private System.Windows.Forms.TextBox txtTenDP;
        private System.Windows.Forms.TextBox txtMaDP;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.Label lblSoCa;
        private System.Windows.Forms.Label lblTenDP;
        private System.Windows.Forms.Label lblMaDP;
        private System.Windows.Forms.DataGridView dgvTinhHinh;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ToolStripMenuItem f1ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem f2ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ctrlRToolStripMenuItem1;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaDP;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenDP;
        private System.Windows.Forms.DataGridViewTextBoxColumn SoCaNhiemMoi;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenTT;
    }
}

