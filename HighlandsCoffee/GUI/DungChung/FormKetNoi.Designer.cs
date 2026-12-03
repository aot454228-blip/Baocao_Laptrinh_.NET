namespace HighlandsBanHang.Forms
{
    partial class FormKetNoi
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
            this.lblMoTa = new System.Windows.Forms.Label();
            this.lblMayChu = new System.Windows.Forms.Label();
            this.txtMayChu = new System.Windows.Forms.TextBox();
            this.lblCsdl = new System.Windows.Forms.Label();
            this.txtCsdl = new System.Windows.Forms.TextBox();
            this.lblXacThuc = new System.Windows.Forms.Label();
            this.cboXacThuc = new System.Windows.Forms.ComboBox();
            this.lblTaiKhoan = new System.Windows.Forms.Label();
            this.txtTaiKhoan = new System.Windows.Forms.TextBox();
            this.lblMatKhau = new System.Windows.Forms.Label();
            this.txtMatKhau = new System.Windows.Forms.TextBox();
            this.chkTinCay = new System.Windows.Forms.CheckBox();
            this.chkLuu = new System.Windows.Forms.CheckBox();
            this.lblLoi = new System.Windows.Forms.Label();
            this.btnThoat = new HighlandsBanHang.Forms.NutBam();
            this.btnKetNoi = new HighlandsBanHang.Forms.NutBam();
            this.SuspendLayout();
            //
            // lblTieuDe
            //
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(179, 0, 0);
            this.lblTieuDe.Location = new System.Drawing.Point(24, 20);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(187, 25);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Kết nối SQL Server";
            //
            // lblMoTa
            //
            this.lblMoTa.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblMoTa.Location = new System.Drawing.Point(24, 48);
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.Size = new System.Drawing.Size(392, 38);
            this.lblMoTa.TabIndex = 1;
            this.lblMoTa.Text = "Mật khẩu chỉ nằm trong bộ nhớ khi ứng dụng đang chạy, không được lưu vào file hay mã nguồn.";
            //
            // lblMayChu
            //
            this.lblMayChu.AutoSize = true;
            this.lblMayChu.Location = new System.Drawing.Point(24, 94);
            this.lblMayChu.Name = "lblMayChu";
            this.lblMayChu.Size = new System.Drawing.Size(105, 15);
            this.lblMayChu.TabIndex = 2;
            this.lblMayChu.Text = "Máy chủ (server)";
            //
            // txtMayChu
            //
            this.txtMayChu.Location = new System.Drawing.Point(24, 112);
            this.txtMayChu.Name = "txtMayChu";
            this.txtMayChu.Size = new System.Drawing.Size(392, 23);
            this.txtMayChu.TabIndex = 3;
            //
            // lblCsdl
            //
            this.lblCsdl.AutoSize = true;
            this.lblCsdl.Location = new System.Drawing.Point(24, 144);
            this.lblCsdl.Name = "lblCsdl";
            this.lblCsdl.Size = new System.Drawing.Size(80, 15);
            this.lblCsdl.TabIndex = 4;
            this.lblCsdl.Text = "Cơ sở dữ liệu";
            //
            // txtCsdl
            //
            this.txtCsdl.Location = new System.Drawing.Point(24, 162);
            this.txtCsdl.Name = "txtCsdl";
            this.txtCsdl.Size = new System.Drawing.Size(392, 23);
            this.txtCsdl.TabIndex = 5;
            //
            // lblXacThuc
            //
            this.lblXacThuc.AutoSize = true;
            this.lblXacThuc.Location = new System.Drawing.Point(24, 194);
            this.lblXacThuc.Name = "lblXacThuc";
            this.lblXacThuc.Size = new System.Drawing.Size(64, 15);
            this.lblXacThuc.TabIndex = 6;
            this.lblXacThuc.Text = "Đăng nhập";
            //
            // cboXacThuc
            //
            this.cboXacThuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboXacThuc.FormattingEnabled = true;
            this.cboXacThuc.Items.AddRange(new object[] {
            "Windows (không cần mật khẩu)",
            "SQL Server (tài khoản + mật khẩu)"});
            this.cboXacThuc.Location = new System.Drawing.Point(24, 212);
            this.cboXacThuc.Name = "cboXacThuc";
            this.cboXacThuc.Size = new System.Drawing.Size(392, 23);
            this.cboXacThuc.TabIndex = 7;
            this.cboXacThuc.SelectedIndexChanged += new System.EventHandler(this.cboXacThuc_SelectedIndexChanged);
            //
            // lblTaiKhoan
            //
            this.lblTaiKhoan.AutoSize = true;
            this.lblTaiKhoan.Location = new System.Drawing.Point(24, 244);
            this.lblTaiKhoan.Name = "lblTaiKhoan";
            this.lblTaiKhoan.Size = new System.Drawing.Size(55, 15);
            this.lblTaiKhoan.TabIndex = 8;
            this.lblTaiKhoan.Text = "Tài khoản";
            //
            // txtTaiKhoan
            //
            this.txtTaiKhoan.Location = new System.Drawing.Point(24, 262);
            this.txtTaiKhoan.Name = "txtTaiKhoan";
            this.txtTaiKhoan.Size = new System.Drawing.Size(190, 23);
            this.txtTaiKhoan.TabIndex = 9;
            //
            // lblMatKhau
            //
            this.lblMatKhau.AutoSize = true;
            this.lblMatKhau.Location = new System.Drawing.Point(226, 244);
            this.lblMatKhau.Name = "lblMatKhau";
            this.lblMatKhau.Size = new System.Drawing.Size(55, 15);
            this.lblMatKhau.TabIndex = 10;
            this.lblMatKhau.Text = "Mật khẩu";
            //
            // txtMatKhau
            //
            this.txtMatKhau.Location = new System.Drawing.Point(226, 262);
            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.Size = new System.Drawing.Size(190, 23);
            this.txtMatKhau.TabIndex = 11;
            this.txtMatKhau.UseSystemPasswordChar = true;
            //
            // chkTinCay
            //
            this.chkTinCay.AutoSize = true;
            this.chkTinCay.Checked = true;
            this.chkTinCay.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkTinCay.Location = new System.Drawing.Point(24, 300);
            this.chkTinCay.Name = "chkTinCay";
            this.chkTinCay.Size = new System.Drawing.Size(335, 19);
            this.chkTinCay.TabIndex = 12;
            this.chkTinCay.Text = "Tin cậy chứng chỉ máy chủ (SQL Server cài trên máy/nội bộ)";
            this.chkTinCay.UseVisualStyleBackColor = true;
            //
            // chkLuu
            //
            this.chkLuu.AutoSize = true;
            this.chkLuu.Checked = true;
            this.chkLuu.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkLuu.Location = new System.Drawing.Point(24, 326);
            this.chkLuu.Name = "chkLuu";
            this.chkLuu.Size = new System.Drawing.Size(300, 19);
            this.chkLuu.TabIndex = 13;
            this.chkLuu.Text = "Nhớ máy chủ và tài khoản cho lần sau (không lưu mật khẩu)";
            this.chkLuu.UseVisualStyleBackColor = true;
            //
            // lblLoi
            //
            this.lblLoi.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblLoi.Location = new System.Drawing.Point(24, 356);
            this.lblLoi.Name = "lblLoi";
            this.lblLoi.Size = new System.Drawing.Size(392, 56);
            this.lblLoi.TabIndex = 14;
            //
            // btnThoat
            //
            this.btnThoat.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnThoat.Location = new System.Drawing.Point(208, 424);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(100, 36);
            this.btnThoat.TabIndex = 15;
            this.btnThoat.Text = "Thoát";
            //
            // btnKetNoi
            //
            this.btnKetNoi.Kieu = HighlandsBanHang.Forms.KieuNut.Chinh;
            this.btnKetNoi.Location = new System.Drawing.Point(316, 424);
            this.btnKetNoi.Name = "btnKetNoi";
            this.btnKetNoi.Size = new System.Drawing.Size(100, 36);
            this.btnKetNoi.TabIndex = 16;
            this.btnKetNoi.Text = "Kết nối";
            this.btnKetNoi.Click += new System.EventHandler(this.btnKetNoi_Click);
            //
            // FormKetNoi
            //
            this.AcceptButton = this.btnKetNoi;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnThoat;
            this.ClientSize = new System.Drawing.Size(440, 478);
            this.Controls.Add(this.btnKetNoi);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.lblLoi);
            this.Controls.Add(this.chkLuu);
            this.Controls.Add(this.chkTinCay);
            this.Controls.Add(this.txtMatKhau);
            this.Controls.Add(this.lblMatKhau);
            this.Controls.Add(this.txtTaiKhoan);
            this.Controls.Add(this.lblTaiKhoan);
            this.Controls.Add(this.cboXacThuc);
            this.Controls.Add(this.lblXacThuc);
            this.Controls.Add(this.txtCsdl);
            this.Controls.Add(this.lblCsdl);
            this.Controls.Add(this.txtMayChu);
            this.Controls.Add(this.lblMayChu);
            this.Controls.Add(this.lblMoTa);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormKetNoi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Highlands - Kết nối cơ sở dữ liệu";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblMoTa;
        private System.Windows.Forms.Label lblMayChu;
        private System.Windows.Forms.TextBox txtMayChu;
        private System.Windows.Forms.Label lblCsdl;
        private System.Windows.Forms.TextBox txtCsdl;
        private System.Windows.Forms.Label lblXacThuc;
        private System.Windows.Forms.ComboBox cboXacThuc;
        private System.Windows.Forms.Label lblTaiKhoan;
        private System.Windows.Forms.TextBox txtTaiKhoan;
        private System.Windows.Forms.Label lblMatKhau;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.CheckBox chkTinCay;
        private System.Windows.Forms.CheckBox chkLuu;
        private System.Windows.Forms.Label lblLoi;
        private NutBam btnThoat;
        private NutBam btnKetNoi;
    }
}
