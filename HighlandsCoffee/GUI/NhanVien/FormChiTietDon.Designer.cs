namespace HighlandsBanHang.Forms
{
    partial class FormChiTietDon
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
            this.lblMa = new System.Windows.Forms.Label();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.lblThongTin = new System.Windows.Forms.Label();
            this.dgvDong = new System.Windows.Forms.DataGridView();
            this.colMon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSl = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTamTinhNhan = new System.Windows.Forms.Label();
            this.lblTamTinh = new System.Windows.Forms.Label();
            this.lblGiamNhan = new System.Windows.Forms.Label();
            this.lblGiam = new System.Windows.Forms.Label();
            this.lblTongNhan = new System.Windows.Forms.Label();
            this.lblTong = new System.Windows.Forms.Label();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.btnInLai = new HighlandsBanHang.Forms.NutBam();
            this.btnDong = new HighlandsBanHang.Forms.NutBam();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDong)).BeginInit();
            this.dgvDong.SuspendLayout();
            this.SuspendLayout();
            //
            // lblMa
            //
            this.lblMa.Name = "lblMa";
            this.lblMa.AutoSize = false;
            this.lblMa.Location = new System.Drawing.Point(24, 20);
            this.lblMa.Size = new System.Drawing.Size(300, 32);
            this.lblMa.TabIndex = 0;
            this.lblMa.Text = "Đơn #0";
            this.lblMa.BackColor = System.Drawing.Color.Transparent;
            this.lblMa.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblMa.ForeColor = System.Drawing.Color.FromArgb(179, 0, 0);
            //
            // lblTrangThai
            //
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.AutoSize = false;
            this.lblTrangThai.Location = new System.Drawing.Point(330, 24);
            this.lblTrangThai.Size = new System.Drawing.Size(206, 26);
            this.lblTrangThai.TabIndex = 0;
            this.lblTrangThai.Text = "";
            this.lblTrangThai.BackColor = System.Drawing.Color.Transparent;
            this.lblTrangThai.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTrangThai.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.lblTrangThai.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblThongTin
            //
            this.lblThongTin.Name = "lblThongTin";
            this.lblThongTin.AutoSize = false;
            this.lblThongTin.Location = new System.Drawing.Point(24, 62);
            this.lblThongTin.Size = new System.Drawing.Size(512, 112);
            this.lblThongTin.TabIndex = 0;
            this.lblThongTin.Text = "";
            this.lblThongTin.BackColor = System.Drawing.Color.Transparent;
            this.lblThongTin.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblThongTin.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            //
            // dgvDong
            //
            this.dgvDong.Name = "dgvDong";
            this.dgvDong.AllowUserToAddRows = false;
            this.dgvDong.AllowUserToDeleteRows = false;
            this.dgvDong.AllowUserToResizeRows = false;
            this.dgvDong.AllowUserToResizeColumns = false;
            this.dgvDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDong.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.dgvDong.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvDong.Location = new System.Drawing.Point(24, 182);
            this.dgvDong.MultiSelect = false;
            this.dgvDong.ReadOnly = true;
            this.dgvDong.RowHeadersVisible = false;
            this.dgvDong.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDong.Size = new System.Drawing.Size(512, 230);
            this.dgvDong.TabIndex = 1;
            this.dgvDong.ShowCellToolTips = false;
            this.dgvDong.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMon,
            this.colSl,
            this.colGia,
            this.colTien});
            //
            // colMon
            //
            this.colMon.Name = "colMon";
            this.colMon.HeaderText = "Món";
            this.colMon.ReadOnly = true;
            this.colMon.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colMon.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colMon.MinimumWidth = 230;
            //
            // colSl
            //
            this.colSl.Name = "colSl";
            this.colSl.HeaderText = "SL";
            this.colSl.ReadOnly = true;
            this.colSl.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colSl.Width = 44;
            this.colSl.DefaultCellStyle = dgvStyleRight;
            //
            // colGia
            //
            this.colGia.Name = "colGia";
            this.colGia.HeaderText = "Đơn giá";
            this.colGia.ReadOnly = true;
            this.colGia.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colGia.Width = 100;
            this.colGia.DefaultCellStyle = dgvStyleRight;
            //
            // colTien
            //
            this.colTien.Name = "colTien";
            this.colTien.HeaderText = "Thành tiền";
            this.colTien.ReadOnly = true;
            this.colTien.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colTien.Width = 110;
            this.colTien.DefaultCellStyle = dgvStyleRight;
            //
            // lblTamTinhNhan
            //
            this.lblTamTinhNhan.Name = "lblTamTinhNhan";
            this.lblTamTinhNhan.AutoSize = false;
            this.lblTamTinhNhan.Location = new System.Drawing.Point(300, 424);
            this.lblTamTinhNhan.Size = new System.Drawing.Size(110, 20);
            this.lblTamTinhNhan.TabIndex = 0;
            this.lblTamTinhNhan.Text = "Tạm tính";
            this.lblTamTinhNhan.BackColor = System.Drawing.Color.Transparent;
            this.lblTamTinhNhan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTamTinhNhan.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblTamTinhNhan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            //
            // lblTamTinh
            //
            this.lblTamTinh.Name = "lblTamTinh";
            this.lblTamTinh.AutoSize = false;
            this.lblTamTinh.Location = new System.Drawing.Point(410, 424);
            this.lblTamTinh.Size = new System.Drawing.Size(126, 20);
            this.lblTamTinh.TabIndex = 0;
            this.lblTamTinh.Text = "0đ";
            this.lblTamTinh.BackColor = System.Drawing.Color.Transparent;
            this.lblTamTinh.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTamTinh.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblTamTinh.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblTamTinh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            //
            // lblGiamNhan
            //
            this.lblGiamNhan.Name = "lblGiamNhan";
            this.lblGiamNhan.AutoSize = false;
            this.lblGiamNhan.Location = new System.Drawing.Point(300, 448);
            this.lblGiamNhan.Size = new System.Drawing.Size(110, 20);
            this.lblGiamNhan.TabIndex = 0;
            this.lblGiamNhan.Text = "Giảm giá";
            this.lblGiamNhan.BackColor = System.Drawing.Color.Transparent;
            this.lblGiamNhan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblGiamNhan.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblGiamNhan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            //
            // lblGiam
            //
            this.lblGiam.Name = "lblGiam";
            this.lblGiam.AutoSize = false;
            this.lblGiam.Location = new System.Drawing.Point(410, 448);
            this.lblGiam.Size = new System.Drawing.Size(126, 20);
            this.lblGiam.TabIndex = 0;
            this.lblGiam.Text = "0đ";
            this.lblGiam.BackColor = System.Drawing.Color.Transparent;
            this.lblGiam.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblGiam.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblGiam.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblGiam.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            //
            // lblTongNhan
            //
            this.lblTongNhan.Name = "lblTongNhan";
            this.lblTongNhan.AutoSize = false;
            this.lblTongNhan.Location = new System.Drawing.Point(270, 474);
            this.lblTongNhan.Size = new System.Drawing.Size(130, 28);
            this.lblTongNhan.TabIndex = 0;
            this.lblTongNhan.Text = "TỔNG CỘNG";
            this.lblTongNhan.BackColor = System.Drawing.Color.Transparent;
            this.lblTongNhan.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTongNhan.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblTongNhan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTongNhan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            //
            // lblTong
            //
            this.lblTong.Name = "lblTong";
            this.lblTong.AutoSize = false;
            this.lblTong.Location = new System.Drawing.Point(400, 470);
            this.lblTong.Size = new System.Drawing.Size(136, 32);
            this.lblTong.TabIndex = 0;
            this.lblTong.Text = "0đ";
            this.lblTong.BackColor = System.Drawing.Color.Transparent;
            this.lblTong.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTong.ForeColor = System.Drawing.Color.FromArgb(179, 0, 0);
            this.lblTong.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblTong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            //
            // lblGhiChu
            //
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.AutoSize = false;
            this.lblGhiChu.Location = new System.Drawing.Point(24, 424);
            this.lblGhiChu.Size = new System.Drawing.Size(250, 80);
            this.lblGhiChu.TabIndex = 0;
            this.lblGhiChu.Text = "";
            this.lblGhiChu.BackColor = System.Drawing.Color.Transparent;
            this.lblGhiChu.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGhiChu.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblGhiChu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            //
            // btnInLai
            //
            this.btnInLai.Name = "btnInLai";
            this.btnInLai.Location = new System.Drawing.Point(24, 516);
            this.btnInLai.Size = new System.Drawing.Size(150, 42);
            this.btnInLai.TabIndex = 2;
            this.btnInLai.Text = "In hóa đơn";
            this.btnInLai.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnInLai.Click += new System.EventHandler(this.btnInLai_Click);
            //
            // btnDong
            //
            this.btnDong.Name = "btnDong";
            this.btnDong.Location = new System.Drawing.Point(416, 516);
            this.btnDong.Size = new System.Drawing.Size(120, 42);
            this.btnDong.TabIndex = 3;
            this.btnDong.Text = "Đóng";
            this.btnDong.Kieu = HighlandsBanHang.Forms.KieuNut.Chinh;
            this.btnDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDong.DialogResult = System.Windows.Forms.DialogResult.OK;
            //
            // FormChiTietDon
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.ClientSize = new System.Drawing.Size(560, 580);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FormChiTietDon";
            this.Text = "Chi tiết đơn hàng";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MinimumSize = new System.Drawing.Size(560, 580);
            this.ShowInTaskbar = false;
            this.CancelButton = this.btnDong;
            this.Controls.Add(this.lblMa);
            this.Controls.Add(this.lblTrangThai);
            this.Controls.Add(this.lblThongTin);
            this.Controls.Add(this.dgvDong);
            this.Controls.Add(this.lblTamTinhNhan);
            this.Controls.Add(this.lblTamTinh);
            this.Controls.Add(this.lblGiamNhan);
            this.Controls.Add(this.lblGiam);
            this.Controls.Add(this.lblTongNhan);
            this.Controls.Add(this.lblTong);
            this.Controls.Add(this.lblGhiChu);
            this.Controls.Add(this.btnInLai);
            this.Controls.Add(this.btnDong);
            this.dgvDong.ResumeLayout(false);
            this.dgvDong.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDong)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblMa;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.Label lblThongTin;
        private System.Windows.Forms.DataGridView dgvDong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSl;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTien;
        private System.Windows.Forms.Label lblTamTinhNhan;
        private System.Windows.Forms.Label lblTamTinh;
        private System.Windows.Forms.Label lblGiamNhan;
        private System.Windows.Forms.Label lblGiam;
        private System.Windows.Forms.Label lblTongNhan;
        private System.Windows.Forms.Label lblTong;
        private System.Windows.Forms.Label lblGhiChu;
        private NutBam btnInLai;
        private NutBam btnDong;
    }
}
