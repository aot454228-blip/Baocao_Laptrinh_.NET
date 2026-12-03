namespace HighlandsBanHang.Forms
{
    partial class FormNhanVien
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
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblPhu = new System.Windows.Forms.Label();
            this.dgvNv = new System.Windows.Forms.DataGridView();
            this.colHoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTk = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVaiTro = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLanCuoi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnThem = new HighlandsBanHang.Forms.NutBam();
            this.btnDatLai = new HighlandsBanHang.Forms.NutBam();
            this.btnKhoa = new HighlandsBanHang.Forms.NutBam();
            this.btnDong = new HighlandsBanHang.Forms.NutBam();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNv)).BeginInit();
            this.dgvNv.SuspendLayout();
            this.SuspendLayout();
            //
            // lblTieuDe
            //
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.AutoSize = false;
            this.lblTieuDe.Location = new System.Drawing.Point(24, 20);
            this.lblTieuDe.Size = new System.Drawing.Size(400, 32);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Quản lý nhân viên";
            this.lblTieuDe.BackColor = System.Drawing.Color.Transparent;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(179, 0, 0);
            //
            // lblPhu
            //
            this.lblPhu.Name = "lblPhu";
            this.lblPhu.AutoSize = false;
            this.lblPhu.Location = new System.Drawing.Point(24, 56);
            this.lblPhu.Size = new System.Drawing.Size(672, 20);
            this.lblPhu.TabIndex = 0;
            this.lblPhu.Text = "Tạo tài khoản, khóa / mở khóa và đặt lại mật khẩu. Chỉ Quản lý ca dùng được màn này.";
            this.lblPhu.BackColor = System.Drawing.Color.Transparent;
            this.lblPhu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPhu.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            //
            // dgvNv
            //
            this.dgvNv.Name = "dgvNv";
            this.dgvNv.AllowUserToAddRows = false;
            this.dgvNv.AllowUserToDeleteRows = false;
            this.dgvNv.AllowUserToResizeRows = false;
            this.dgvNv.AllowUserToResizeColumns = false;
            this.dgvNv.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvNv.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.dgvNv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvNv.Location = new System.Drawing.Point(24, 88);
            this.dgvNv.MultiSelect = false;
            this.dgvNv.ReadOnly = true;
            this.dgvNv.RowHeadersVisible = false;
            this.dgvNv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvNv.Size = new System.Drawing.Size(672, 330);
            this.dgvNv.TabIndex = 0;
            this.dgvNv.ShowCellToolTips = false;
            this.dgvNv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colHoTen,
            this.colTk,
            this.colVaiTro,
            this.colTrangThai,
            this.colLanCuoi});
            this.dgvNv.SelectionChanged += new System.EventHandler(this.dgvNv_SelectionChanged);
            //
            // colHoTen
            //
            this.colHoTen.Name = "colHoTen";
            this.colHoTen.HeaderText = "Họ tên";
            this.colHoTen.ReadOnly = true;
            this.colHoTen.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colHoTen.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colHoTen.MinimumWidth = 180;
            //
            // colTk
            //
            this.colTk.Name = "colTk";
            this.colTk.HeaderText = "Tên đăng nhập";
            this.colTk.ReadOnly = true;
            this.colTk.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colTk.Width = 110;
            //
            // colVaiTro
            //
            this.colVaiTro.Name = "colVaiTro";
            this.colVaiTro.HeaderText = "Vai trò";
            this.colVaiTro.ReadOnly = true;
            this.colVaiTro.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colVaiTro.Width = 100;
            //
            // colTrangThai
            //
            this.colTrangThai.Name = "colTrangThai";
            this.colTrangThai.HeaderText = "Trạng thái";
            this.colTrangThai.ReadOnly = true;
            this.colTrangThai.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colTrangThai.Width = 125;
            //
            // colLanCuoi
            //
            this.colLanCuoi.Name = "colLanCuoi";
            this.colLanCuoi.HeaderText = "Đăng nhập gần nhất";
            this.colLanCuoi.ReadOnly = true;
            this.colLanCuoi.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colLanCuoi.Width = 135;
            //
            // btnThem
            //
            this.btnThem.Name = "btnThem";
            this.btnThem.Location = new System.Drawing.Point(24, 432);
            this.btnThem.Size = new System.Drawing.Size(156, 42);
            this.btnThem.TabIndex = 1;
            this.btnThem.Text = "Thêm tài khoản";
            this.btnThem.Kieu = HighlandsBanHang.Forms.KieuNut.Chinh;
            this.btnThem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            //
            // btnDatLai
            //
            this.btnDatLai.Name = "btnDatLai";
            this.btnDatLai.Location = new System.Drawing.Point(196, 432);
            this.btnDatLai.Size = new System.Drawing.Size(156, 42);
            this.btnDatLai.TabIndex = 2;
            this.btnDatLai.Text = "Đặt lại mật khẩu";
            this.btnDatLai.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDatLai.Click += new System.EventHandler(this.btnDatLai_Click);
            //
            // btnKhoa
            //
            this.btnKhoa.Name = "btnKhoa";
            this.btnKhoa.Location = new System.Drawing.Point(368, 432);
            this.btnKhoa.Size = new System.Drawing.Size(156, 42);
            this.btnKhoa.TabIndex = 3;
            this.btnKhoa.Text = "Khóa tài khoản";
            this.btnKhoa.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnKhoa.Click += new System.EventHandler(this.btnKhoa_Click);
            //
            // btnDong
            //
            this.btnDong.Name = "btnDong";
            this.btnDong.Location = new System.Drawing.Point(540, 432);
            this.btnDong.Size = new System.Drawing.Size(156, 42);
            this.btnDong.TabIndex = 4;
            this.btnDong.Text = "Đóng";
            this.btnDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDong.DialogResult = System.Windows.Forms.DialogResult.OK;
            //
            // FormNhanVien
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.ClientSize = new System.Drawing.Size(720, 500);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FormNhanVien";
            this.Text = "Quản lý nhân viên";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MinimumSize = new System.Drawing.Size(720, 500);
            this.ShowInTaskbar = false;
            this.CancelButton = this.btnDong;
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.lblPhu);
            this.Controls.Add(this.dgvNv);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.btnDatLai);
            this.Controls.Add(this.btnKhoa);
            this.Controls.Add(this.btnDong);
            this.Load += new System.EventHandler(this.FormNhanVien_Load);
            this.dgvNv.ResumeLayout(false);
            this.dgvNv.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblPhu;
        private System.Windows.Forms.DataGridView dgvNv;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTk;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVaiTro;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrangThai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLanCuoi;
        private NutBam btnThem;
        private NutBam btnDatLai;
        private NutBam btnKhoa;
        private NutBam btnDong;
    }
}
