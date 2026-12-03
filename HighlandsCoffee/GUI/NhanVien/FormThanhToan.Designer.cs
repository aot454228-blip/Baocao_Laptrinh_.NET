namespace HighlandsBanHang.Forms
{
    partial class FormThanhToan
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
            this.lblTamTinhNhan = new System.Windows.Forms.Label();
            this.lblTamTinh = new System.Windows.Forms.Label();
            this.lblGiamNhan = new System.Windows.Forms.Label();
            this.lblGiam = new System.Windows.Forms.Label();
            this.lblTongNhan = new System.Windows.Forms.Label();
            this.lblTong = new System.Windows.Forms.Label();
            this.lblPhuongThuc = new System.Windows.Forms.Label();
            this.rdoTienMat = new System.Windows.Forms.RadioButton();
            this.rdoChuyenKhoan = new System.Windows.Forms.RadioButton();
            this.pnlTienMat = new System.Windows.Forms.Panel();
            this.lblKhachDua = new System.Windows.Forms.Label();
            this.txtKhachDua = new System.Windows.Forms.TextBox();
            this.btnDuTien = new HighlandsBanHang.Forms.NutBam();
            this.btn50 = new HighlandsBanHang.Forms.NutBam();
            this.btn100 = new HighlandsBanHang.Forms.NutBam();
            this.btn200 = new HighlandsBanHang.Forms.NutBam();
            this.btn500 = new HighlandsBanHang.Forms.NutBam();
            this.lblThoiNhan = new System.Windows.Forms.Label();
            this.lblThoi = new System.Windows.Forms.Label();
            this.lblGhiChuTt = new System.Windows.Forms.Label();
            this.lblLoi = new System.Windows.Forms.Label();
            this.btnHuy = new HighlandsBanHang.Forms.NutBam();
            this.btnXacNhan = new HighlandsBanHang.Forms.NutBam();
            this.pnlTienMat.SuspendLayout();
            this.SuspendLayout();
            //
            // lblTieuDe
            //
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(179, 0, 0);
            this.lblTieuDe.Location = new System.Drawing.Point(24, 20);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(100, 25);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Thanh toán";
            //
            // lblTamTinhNhan
            //
            this.lblTamTinhNhan.AutoSize = true;
            this.lblTamTinhNhan.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblTamTinhNhan.Location = new System.Drawing.Point(24, 60);
            this.lblTamTinhNhan.Name = "lblTamTinhNhan";
            this.lblTamTinhNhan.Size = new System.Drawing.Size(54, 15);
            this.lblTamTinhNhan.TabIndex = 1;
            this.lblTamTinhNhan.Text = "Tạm tính";
            //
            // lblTamTinh
            //
            this.lblTamTinh.Location = new System.Drawing.Point(216, 58);
            this.lblTamTinh.Name = "lblTamTinh";
            this.lblTamTinh.Size = new System.Drawing.Size(200, 20);
            this.lblTamTinh.TabIndex = 2;
            this.lblTamTinh.Text = "0đ";
            this.lblTamTinh.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblGiamNhan
            //
            this.lblGiamNhan.AutoSize = true;
            this.lblGiamNhan.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblGiamNhan.Location = new System.Drawing.Point(24, 86);
            this.lblGiamNhan.Name = "lblGiamNhan";
            this.lblGiamNhan.Size = new System.Drawing.Size(49, 15);
            this.lblGiamNhan.TabIndex = 3;
            this.lblGiamNhan.Text = "Giảm giá";
            //
            // lblGiam
            //
            this.lblGiam.Location = new System.Drawing.Point(150, 84);
            this.lblGiam.Name = "lblGiam";
            this.lblGiam.Size = new System.Drawing.Size(266, 20);
            this.lblGiam.TabIndex = 4;
            this.lblGiam.Text = "0đ";
            this.lblGiam.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblTongNhan
            //
            this.lblTongNhan.AutoSize = true;
            this.lblTongNhan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTongNhan.Location = new System.Drawing.Point(24, 124);
            this.lblTongNhan.Name = "lblTongNhan";
            this.lblTongNhan.Size = new System.Drawing.Size(111, 19);
            this.lblTongNhan.TabIndex = 5;
            this.lblTongNhan.Text = "CẦN THANH TOÁN";
            //
            // lblTong
            //
            this.lblTong.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTong.ForeColor = System.Drawing.Color.FromArgb(179, 0, 0);
            this.lblTong.Location = new System.Drawing.Point(160, 116);
            this.lblTong.Name = "lblTong";
            this.lblTong.Size = new System.Drawing.Size(256, 34);
            this.lblTong.TabIndex = 6;
            this.lblTong.Text = "0đ";
            this.lblTong.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblPhuongThuc
            //
            this.lblPhuongThuc.AutoSize = true;
            this.lblPhuongThuc.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPhuongThuc.Location = new System.Drawing.Point(24, 172);
            this.lblPhuongThuc.Name = "lblPhuongThuc";
            this.lblPhuongThuc.Size = new System.Drawing.Size(122, 15);
            this.lblPhuongThuc.TabIndex = 7;
            this.lblPhuongThuc.Text = "Phương thức thanh toán";
            //
            // rdoTienMat
            //
            this.rdoTienMat.AutoSize = true;
            this.rdoTienMat.Checked = true;
            this.rdoTienMat.Location = new System.Drawing.Point(24, 196);
            this.rdoTienMat.Name = "rdoTienMat";
            this.rdoTienMat.Size = new System.Drawing.Size(71, 19);
            this.rdoTienMat.TabIndex = 8;
            this.rdoTienMat.TabStop = true;
            this.rdoTienMat.Text = "Tiền mặt";
            this.rdoTienMat.UseVisualStyleBackColor = true;
            this.rdoTienMat.CheckedChanged += new System.EventHandler(this.rdoPhuongThuc_CheckedChanged);
            //
            // rdoChuyenKhoan
            //
            this.rdoChuyenKhoan.AutoSize = true;
            this.rdoChuyenKhoan.Location = new System.Drawing.Point(150, 196);
            this.rdoChuyenKhoan.Name = "rdoChuyenKhoan";
            this.rdoChuyenKhoan.Size = new System.Drawing.Size(95, 19);
            this.rdoChuyenKhoan.TabIndex = 9;
            this.rdoChuyenKhoan.Text = "Chuyển khoản";
            this.rdoChuyenKhoan.UseVisualStyleBackColor = true;
            this.rdoChuyenKhoan.CheckedChanged += new System.EventHandler(this.rdoPhuongThuc_CheckedChanged);
            //
            // pnlTienMat
            //
            this.pnlTienMat.Controls.Add(this.lblThoi);
            this.pnlTienMat.Controls.Add(this.lblThoiNhan);
            this.pnlTienMat.Controls.Add(this.btn500);
            this.pnlTienMat.Controls.Add(this.btn200);
            this.pnlTienMat.Controls.Add(this.btn100);
            this.pnlTienMat.Controls.Add(this.btn50);
            this.pnlTienMat.Controls.Add(this.btnDuTien);
            this.pnlTienMat.Controls.Add(this.txtKhachDua);
            this.pnlTienMat.Controls.Add(this.lblKhachDua);
            this.pnlTienMat.Location = new System.Drawing.Point(24, 228);
            this.pnlTienMat.Name = "pnlTienMat";
            this.pnlTienMat.Size = new System.Drawing.Size(392, 150);
            this.pnlTienMat.TabIndex = 11;
            //
            // lblKhachDua
            //
            this.lblKhachDua.AutoSize = true;
            this.lblKhachDua.Location = new System.Drawing.Point(0, 4);
            this.lblKhachDua.Name = "lblKhachDua";
            this.lblKhachDua.Size = new System.Drawing.Size(61, 15);
            this.lblKhachDua.TabIndex = 0;
            this.lblKhachDua.Text = "Khách đưa";
            //
            // txtKhachDua
            //
            this.txtKhachDua.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.txtKhachDua.Location = new System.Drawing.Point(0, 24);
            this.txtKhachDua.MaxLength = 14;
            this.txtKhachDua.Name = "txtKhachDua";
            this.txtKhachDua.Size = new System.Drawing.Size(392, 32);
            this.txtKhachDua.TabIndex = 1;
            this.txtKhachDua.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtKhachDua.TextChanged += new System.EventHandler(this.txtKhachDua_TextChanged);
            //
            // btnDuTien
            //
            this.btnDuTien.Location = new System.Drawing.Point(0, 66);
            this.btnDuTien.Name = "btnDuTien";
            this.btnDuTien.Size = new System.Drawing.Size(72, 34);
            this.btnDuTien.TabIndex = 2;
            this.btnDuTien.Text = "Đủ tiền";
            this.btnDuTien.Click += new System.EventHandler(this.btnNhanh_Click);
            //
            // btn50
            //
            this.btn50.Location = new System.Drawing.Point(80, 66);
            this.btn50.Name = "btn50";
            this.btn50.Size = new System.Drawing.Size(72, 34);
            this.btn50.TabIndex = 3;
            this.btn50.Tag = "50000";
            this.btn50.Text = "50.000";
            this.btn50.Click += new System.EventHandler(this.btnNhanh_Click);
            //
            // btn100
            //
            this.btn100.Location = new System.Drawing.Point(160, 66);
            this.btn100.Name = "btn100";
            this.btn100.Size = new System.Drawing.Size(72, 34);
            this.btn100.TabIndex = 4;
            this.btn100.Tag = "100000";
            this.btn100.Text = "100.000";
            this.btn100.Click += new System.EventHandler(this.btnNhanh_Click);
            //
            // btn200
            //
            this.btn200.Location = new System.Drawing.Point(240, 66);
            this.btn200.Name = "btn200";
            this.btn200.Size = new System.Drawing.Size(72, 34);
            this.btn200.TabIndex = 5;
            this.btn200.Tag = "200000";
            this.btn200.Text = "200.000";
            this.btn200.Click += new System.EventHandler(this.btnNhanh_Click);
            //
            // btn500
            //
            this.btn500.Location = new System.Drawing.Point(320, 66);
            this.btn500.Name = "btn500";
            this.btn500.Size = new System.Drawing.Size(72, 34);
            this.btn500.TabIndex = 6;
            this.btn500.Tag = "500000";
            this.btn500.Text = "500.000";
            this.btn500.Click += new System.EventHandler(this.btnNhanh_Click);
            //
            // lblThoiNhan
            //
            this.lblThoiNhan.AutoSize = true;
            this.lblThoiNhan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblThoiNhan.Location = new System.Drawing.Point(0, 116);
            this.lblThoiNhan.Name = "lblThoiNhan";
            this.lblThoiNhan.Size = new System.Drawing.Size(66, 19);
            this.lblThoiNhan.TabIndex = 7;
            this.lblThoiNhan.Text = "Tiền thừa";
            //
            // lblThoi
            //
            this.lblThoi.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblThoi.ForeColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.lblThoi.Location = new System.Drawing.Point(130, 110);
            this.lblThoi.Name = "lblThoi";
            this.lblThoi.Size = new System.Drawing.Size(262, 30);
            this.lblThoi.TabIndex = 8;
            this.lblThoi.Text = "0đ";
            this.lblThoi.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblGhiChuTt
            //
            this.lblGhiChuTt.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblGhiChuTt.Location = new System.Drawing.Point(24, 234);
            this.lblGhiChuTt.Name = "lblGhiChuTt";
            this.lblGhiChuTt.Size = new System.Drawing.Size(392, 60);
            this.lblGhiChuTt.TabIndex = 12;
            this.lblGhiChuTt.Text = "Chỉ bấm xác nhận khi đã nhận được đủ số tiền chuyển khoản trên tài khoản cửa hàng.";
            this.lblGhiChuTt.Visible = false;
            //
            // lblLoi
            //
            this.lblLoi.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblLoi.Location = new System.Drawing.Point(24, 388);
            this.lblLoi.Name = "lblLoi";
            this.lblLoi.Size = new System.Drawing.Size(392, 44);
            this.lblLoi.TabIndex = 13;
            //
            // btnHuy
            //
            this.btnHuy.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnHuy.Location = new System.Drawing.Point(24, 440);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(128, 40);
            this.btnHuy.TabIndex = 14;
            this.btnHuy.Text = "Quay lại";
            //
            // btnXacNhan
            //
            this.btnXacNhan.Kieu = HighlandsBanHang.Forms.KieuNut.Chinh;
            this.btnXacNhan.Location = new System.Drawing.Point(160, 440);
            this.btnXacNhan.Name = "btnXacNhan";
            this.btnXacNhan.Size = new System.Drawing.Size(256, 40);
            this.btnXacNhan.TabIndex = 15;
            this.btnXacNhan.Text = "Xác nhận đã thu tiền";
            this.btnXacNhan.Click += new System.EventHandler(this.btnXacNhan_Click);
            //
            // FormThanhToan
            //
            this.AcceptButton = this.btnXacNhan;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(440, 500);
            this.Controls.Add(this.btnXacNhan);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.lblLoi);
            this.Controls.Add(this.lblGhiChuTt);
            this.Controls.Add(this.pnlTienMat);
            this.Controls.Add(this.rdoChuyenKhoan);
            this.Controls.Add(this.rdoTienMat);
            this.Controls.Add(this.lblPhuongThuc);
            this.Controls.Add(this.lblTong);
            this.Controls.Add(this.lblTongNhan);
            this.Controls.Add(this.lblGiam);
            this.Controls.Add(this.lblGiamNhan);
            this.Controls.Add(this.lblTamTinh);
            this.Controls.Add(this.lblTamTinhNhan);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormThanhToan";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thanh toán";
            this.pnlTienMat.ResumeLayout(false);
            this.pnlTienMat.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblTamTinhNhan;
        private System.Windows.Forms.Label lblTamTinh;
        private System.Windows.Forms.Label lblGiamNhan;
        private System.Windows.Forms.Label lblGiam;
        private System.Windows.Forms.Label lblTongNhan;
        private System.Windows.Forms.Label lblTong;
        private System.Windows.Forms.Label lblPhuongThuc;
        private System.Windows.Forms.RadioButton rdoTienMat;
        private System.Windows.Forms.RadioButton rdoChuyenKhoan;
        private System.Windows.Forms.Panel pnlTienMat;
        private System.Windows.Forms.Label lblKhachDua;
        private System.Windows.Forms.TextBox txtKhachDua;
        private NutBam btnDuTien;
        private NutBam btn50;
        private NutBam btn100;
        private NutBam btn200;
        private NutBam btn500;
        private System.Windows.Forms.Label lblThoiNhan;
        private System.Windows.Forms.Label lblThoi;
        private System.Windows.Forms.Label lblGhiChuTt;
        private System.Windows.Forms.Label lblLoi;
        private NutBam btnHuy;
        private NutBam btnXacNhan;
    }
}
