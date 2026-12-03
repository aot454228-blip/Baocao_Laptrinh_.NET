namespace HighlandsBanHang.Forms
{
    partial class FormQuanLyDon
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dgvStyleRight = new System.Windows.Forms.DataGridViewCellStyle();
            dgvStyleRight.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.pnlLoc = new System.Windows.Forms.Panel();
            this.c1 = new System.Windows.Forms.Label();
            this.c2 = new System.Windows.Forms.Label();
            this.c3 = new System.Windows.Forms.Label();
            this.c4 = new System.Windows.Forms.Label();
            this.c5 = new System.Windows.Forms.Label();
            this.oTim = new HighlandsBanHang.Forms.OBo();
            this.txtTim = new System.Windows.Forms.TextBox();
            this.cboTrangThai = new System.Windows.Forms.ComboBox();
            this.cboNguon = new System.Windows.Forms.ComboBox();
            this.dtpTu = new System.Windows.Forms.DateTimePicker();
            this.dtpDen = new System.Windows.Forms.DateTimePicker();
            this.btnTim = new HighlandsBanHang.Forms.NutBam();
            this.btnDatLai = new HighlandsBanHang.Forms.NutBam();
            this.dgvDon = new System.Windows.Forms.DataGridView();
            this.colMa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThoiGian = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNguon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNhanVien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoLy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKhach = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblDem = new System.Windows.Forms.Label();
            this.lblGoiY = new System.Windows.Forms.Label();
            this.btnXem = new HighlandsBanHang.Forms.NutBam();
            this.btnMoDon = new HighlandsBanHang.Forms.NutBam();
            this.btnHuyDon = new HighlandsBanHang.Forms.NutBam();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDon)).BeginInit();
            this.pnlLoc.SuspendLayout();
            this.oTim.SuspendLayout();
            this.dgvDon.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlLoc
            //
            this.pnlLoc.Name = "pnlLoc";
            this.pnlLoc.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlLoc.Location = new System.Drawing.Point(24, 16);
            this.pnlLoc.Size = new System.Drawing.Size(1070, 84);
            this.pnlLoc.TabIndex = 0;
            this.pnlLoc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlLoc.Controls.Add(this.c1);
            this.pnlLoc.Controls.Add(this.c2);
            this.pnlLoc.Controls.Add(this.c3);
            this.pnlLoc.Controls.Add(this.c4);
            this.pnlLoc.Controls.Add(this.c5);
            this.pnlLoc.Controls.Add(this.oTim);
            this.pnlLoc.Controls.Add(this.cboTrangThai);
            this.pnlLoc.Controls.Add(this.cboNguon);
            this.pnlLoc.Controls.Add(this.dtpTu);
            this.pnlLoc.Controls.Add(this.dtpDen);
            this.pnlLoc.Controls.Add(this.btnTim);
            this.pnlLoc.Controls.Add(this.btnDatLai);
            //
            // c1
            //
            this.c1.Name = "c1";
            this.c1.AutoSize = false;
            this.c1.Location = new System.Drawing.Point(16, 8);
            this.c1.Size = new System.Drawing.Size(180, 16);
            this.c1.TabIndex = 0;
            this.c1.Text = "TÌM KIẾM";
            this.c1.BackColor = System.Drawing.Color.Transparent;
            this.c1.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.c1.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            //
            // c2
            //
            this.c2.Name = "c2";
            this.c2.AutoSize = false;
            this.c2.Location = new System.Drawing.Point(206, 8);
            this.c2.Size = new System.Drawing.Size(140, 16);
            this.c2.TabIndex = 0;
            this.c2.Text = "TRẠNG THÁI";
            this.c2.BackColor = System.Drawing.Color.Transparent;
            this.c2.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.c2.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            //
            // c3
            //
            this.c3.Name = "c3";
            this.c3.AutoSize = false;
            this.c3.Location = new System.Drawing.Point(354, 8);
            this.c3.Size = new System.Drawing.Size(100, 16);
            this.c3.TabIndex = 0;
            this.c3.Text = "NGUỒN";
            this.c3.BackColor = System.Drawing.Color.Transparent;
            this.c3.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.c3.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            //
            // c4
            //
            this.c4.Name = "c4";
            this.c4.AutoSize = false;
            this.c4.Location = new System.Drawing.Point(462, 8);
            this.c4.Size = new System.Drawing.Size(100, 16);
            this.c4.TabIndex = 0;
            this.c4.Text = "TỪ NGÀY";
            this.c4.BackColor = System.Drawing.Color.Transparent;
            this.c4.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.c4.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            //
            // c5
            //
            this.c5.Name = "c5";
            this.c5.AutoSize = false;
            this.c5.Location = new System.Drawing.Point(598, 8);
            this.c5.Size = new System.Drawing.Size(100, 16);
            this.c5.TabIndex = 0;
            this.c5.Text = "ĐẾN NGÀY";
            this.c5.BackColor = System.Drawing.Color.Transparent;
            this.c5.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.c5.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            //
            // oTim
            //
            this.oTim.Name = "oTim";
            this.oTim.Location = new System.Drawing.Point(16, 30);
            this.oTim.Size = new System.Drawing.Size(180, 40);
            this.oTim.TabIndex = 0;
            this.oTim.BackColor = System.Drawing.Color.White;
            this.oTim.Controls.Add(this.txtTim);
            //
            // txtTim
            //
            this.txtTim.Name = "txtTim";
            this.txtTim.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTim.Location = new System.Drawing.Point(12, 10);
            this.txtTim.Size = new System.Drawing.Size(156, 20);
            this.txtTim.MaxLength = 100;
            this.txtTim.TabIndex = 0;
            this.txtTim.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtTim.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTim_KeyDown);
            //
            // cboTrangThai
            //
            this.cboTrangThai.Name = "cboTrangThai";
            this.cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThai.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboTrangThai.Location = new System.Drawing.Point(206, 35);
            this.cboTrangThai.Size = new System.Drawing.Size(140, 28);
            this.cboTrangThai.TabIndex = 1;
            //
            // cboNguon
            //
            this.cboNguon.Name = "cboNguon";
            this.cboNguon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNguon.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboNguon.Location = new System.Drawing.Point(354, 35);
            this.cboNguon.Size = new System.Drawing.Size(100, 28);
            this.cboNguon.TabIndex = 2;
            //
            // dtpTu
            //
            this.dtpTu.Name = "dtpTu";
            this.dtpTu.CustomFormat = "dd/MM/yyyy";
            this.dtpTu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpTu.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTu.Location = new System.Drawing.Point(462, 36);
            this.dtpTu.ShowCheckBox = true;
            this.dtpTu.Size = new System.Drawing.Size(128, 26);
            this.dtpTu.TabIndex = 3;
            //
            // dtpDen
            //
            this.dtpDen.Name = "dtpDen";
            this.dtpDen.CustomFormat = "dd/MM/yyyy";
            this.dtpDen.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpDen.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDen.Location = new System.Drawing.Point(598, 36);
            this.dtpDen.ShowCheckBox = true;
            this.dtpDen.Size = new System.Drawing.Size(128, 26);
            this.dtpDen.TabIndex = 4;
            //
            // btnTim
            //
            this.btnTim.Name = "btnTim";
            this.btnTim.Location = new System.Drawing.Point(740, 30);
            this.btnTim.Size = new System.Drawing.Size(90, 40);
            this.btnTim.TabIndex = 5;
            this.btnTim.Text = "Tìm";
            this.btnTim.Kieu = HighlandsBanHang.Forms.KieuNut.Chinh;
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            //
            // btnDatLai
            //
            this.btnDatLai.Name = "btnDatLai";
            this.btnDatLai.Location = new System.Drawing.Point(838, 30);
            this.btnDatLai.Size = new System.Drawing.Size(90, 40);
            this.btnDatLai.TabIndex = 6;
            this.btnDatLai.Text = "Đặt lại";
            this.btnDatLai.Click += new System.EventHandler(this.btnDatLai_Click);
            //
            // dgvDon
            //
            this.dgvDon.Name = "dgvDon";
            this.dgvDon.AllowUserToAddRows = false;
            this.dgvDon.AllowUserToDeleteRows = false;
            this.dgvDon.AllowUserToResizeRows = false;
            this.dgvDon.AllowUserToResizeColumns = false;
            this.dgvDon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDon.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.dgvDon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvDon.Location = new System.Drawing.Point(24, 112);
            this.dgvDon.MultiSelect = false;
            this.dgvDon.ReadOnly = true;
            this.dgvDon.RowHeadersVisible = false;
            this.dgvDon.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDon.Size = new System.Drawing.Size(1070, 500);
            this.dgvDon.TabIndex = 7;
            this.dgvDon.ShowCellToolTips = false;
            this.dgvDon.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMa,
            this.colThoiGian,
            this.colNguon,
            this.colNhanVien,
            this.colSoLy,
            this.colTong,
            this.colTrangThai,
            this.colKhach});
            this.dgvDon.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDon_CellDoubleClick);
            this.dgvDon.SelectionChanged += new System.EventHandler(this.dgvDon_SelectionChanged);
            //
            // colMa
            //
            this.colMa.Name = "colMa";
            this.colMa.HeaderText = "Mã đơn";
            this.colMa.ReadOnly = true;
            this.colMa.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colMa.Width = 90;
            //
            // colThoiGian
            //
            this.colThoiGian.Name = "colThoiGian";
            this.colThoiGian.HeaderText = "Thời gian";
            this.colThoiGian.ReadOnly = true;
            this.colThoiGian.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colThoiGian.Width = 140;
            //
            // colNguon
            //
            this.colNguon.Name = "colNguon";
            this.colNguon.HeaderText = "Nguồn";
            this.colNguon.ReadOnly = true;
            this.colNguon.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colNguon.Width = 90;
            //
            // colNhanVien
            //
            this.colNhanVien.Name = "colNhanVien";
            this.colNhanVien.HeaderText = "Nhân viên";
            this.colNhanVien.ReadOnly = true;
            this.colNhanVien.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colNhanVien.Width = 150;
            //
            // colSoLy
            //
            this.colSoLy.Name = "colSoLy";
            this.colSoLy.HeaderText = "Số ly";
            this.colSoLy.ReadOnly = true;
            this.colSoLy.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colSoLy.Width = 60;
            this.colSoLy.DefaultCellStyle = dgvStyleRight;
            //
            // colTong
            //
            this.colTong.Name = "colTong";
            this.colTong.HeaderText = "Tổng tiền";
            this.colTong.ReadOnly = true;
            this.colTong.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colTong.Width = 120;
            this.colTong.DefaultCellStyle = dgvStyleRight;
            //
            // colTrangThai
            //
            this.colTrangThai.Name = "colTrangThai";
            this.colTrangThai.HeaderText = "Trạng thái";
            this.colTrangThai.ReadOnly = true;
            this.colTrangThai.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colTrangThai.Width = 140;
            //
            // colKhach
            //
            this.colKhach.Name = "colKhach";
            this.colKhach.HeaderText = "Khách hàng / ghi chú";
            this.colKhach.ReadOnly = true;
            this.colKhach.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colKhach.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colKhach.MinimumWidth = 140;
            //
            // lblDem
            //
            this.lblDem.Name = "lblDem";
            this.lblDem.AutoSize = false;
            this.lblDem.Location = new System.Drawing.Point(24, 624);
            this.lblDem.Size = new System.Drawing.Size(420, 20);
            this.lblDem.TabIndex = 0;
            this.lblDem.Text = "";
            this.lblDem.BackColor = System.Drawing.Color.Transparent;
            this.lblDem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDem.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblDem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            //
            // lblGoiY
            //
            this.lblGoiY.Name = "lblGoiY";
            this.lblGoiY.AutoSize = false;
            this.lblGoiY.Location = new System.Drawing.Point(24, 648);
            this.lblGoiY.Size = new System.Drawing.Size(440, 36);
            this.lblGoiY.TabIndex = 0;
            this.lblGoiY.Text = "";
            this.lblGoiY.BackColor = System.Drawing.Color.Transparent;
            this.lblGoiY.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGoiY.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblGoiY.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            //
            // btnXem
            //
            this.btnXem.Name = "btnXem";
            this.btnXem.Location = new System.Drawing.Point(624, 634);
            this.btnXem.Size = new System.Drawing.Size(140, 42);
            this.btnXem.TabIndex = 8;
            this.btnXem.Text = "Xem chi tiết";
            this.btnXem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnXem.Click += new System.EventHandler(this.btnXem_Click);
            //
            // btnMoDon
            //
            this.btnMoDon.Name = "btnMoDon";
            this.btnMoDon.Location = new System.Drawing.Point(772, 634);
            this.btnMoDon.Size = new System.Drawing.Size(170, 42);
            this.btnMoDon.TabIndex = 9;
            this.btnMoDon.Text = "Sửa / thanh toán";
            this.btnMoDon.Kieu = HighlandsBanHang.Forms.KieuNut.Chinh;
            this.btnMoDon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMoDon.Click += new System.EventHandler(this.btnMoDon_Click);
            //
            // btnHuyDon
            //
            this.btnHuyDon.Name = "btnHuyDon";
            this.btnHuyDon.Location = new System.Drawing.Point(950, 634);
            this.btnHuyDon.Size = new System.Drawing.Size(144, 42);
            this.btnHuyDon.TabIndex = 10;
            this.btnHuyDon.Text = "Hủy đơn";
            this.btnHuyDon.Kieu = HighlandsBanHang.Forms.KieuNut.Nguy;
            this.btnHuyDon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHuyDon.Click += new System.EventHandler(this.btnHuyDon_Click);
            //
            // FormQuanLyDon
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.ClientSize = new System.Drawing.Size(1118, 704);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FormQuanLyDon";
            this.Text = "Quản lý đơn hàng";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Controls.Add(this.pnlLoc);
            this.Controls.Add(this.dgvDon);
            this.Controls.Add(this.lblDem);
            this.Controls.Add(this.lblGoiY);
            this.Controls.Add(this.btnXem);
            this.Controls.Add(this.btnMoDon);
            this.Controls.Add(this.btnHuyDon);
            this.Load += new System.EventHandler(this.FormQuanLyDon_Load);
            this.pnlLoc.ResumeLayout(false);
            this.pnlLoc.PerformLayout();
            this.oTim.ResumeLayout(false);
            this.oTim.PerformLayout();
            this.dgvDon.ResumeLayout(false);
            this.dgvDon.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDon)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlLoc;
        private System.Windows.Forms.Label c1;
        private System.Windows.Forms.Label c2;
        private System.Windows.Forms.Label c3;
        private System.Windows.Forms.Label c4;
        private System.Windows.Forms.Label c5;
        private OBo oTim;
        private System.Windows.Forms.TextBox txtTim;
        private System.Windows.Forms.ComboBox cboTrangThai;
        private System.Windows.Forms.ComboBox cboNguon;
        private System.Windows.Forms.DateTimePicker dtpTu;
        private System.Windows.Forms.DateTimePicker dtpDen;
        private NutBam btnTim;
        private NutBam btnDatLai;
        private System.Windows.Forms.DataGridView dgvDon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThoiGian;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNguon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNhanVien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoLy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrangThai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKhach;
        private System.Windows.Forms.Label lblDem;
        private System.Windows.Forms.Label lblGoiY;
        private NutBam btnXem;
        private NutBam btnMoDon;
        private NutBam btnHuyDon;
    }
}
