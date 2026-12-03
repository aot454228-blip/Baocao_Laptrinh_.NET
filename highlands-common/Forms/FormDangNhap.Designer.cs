namespace HighlandsBanHang.Forms
{
    partial class FormDangNhap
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
            this.pnlTrai = new System.Windows.Forms.Panel();
            this.lblChaoMung = new System.Windows.Forms.Label();
            this.lblMoTa = new System.Windows.Forms.Label();
            this.pnlPhai = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblPhu = new System.Windows.Forms.Label();
            this.lblTk = new System.Windows.Forms.Label();
            this.oTk = new HighlandsBanHang.Forms.OBo();
            this.txtTaiKhoan = new System.Windows.Forms.TextBox();
            this.lblMk = new System.Windows.Forms.Label();
            this.oMk = new HighlandsBanHang.Forms.OBo();
            this.txtMatKhau = new System.Windows.Forms.TextBox();
            this.chkHien = new System.Windows.Forms.CheckBox();
            this.lblLoi = new System.Windows.Forms.Label();
            this.btnDangNhap = new HighlandsBanHang.Forms.NutBam();
            this.btnThoat = new HighlandsBanHang.Forms.NutBam();
            this.pnlTrai.SuspendLayout();
            this.pnlPhai.SuspendLayout();
            this.oTk.SuspendLayout();
            this.oMk.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlTrai
            //
            this.pnlTrai.Name = "pnlTrai";
            this.pnlTrai.BackColor = System.Drawing.Color.FromArgb(179, 0, 0);
            this.pnlTrai.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlTrai.Location = new System.Drawing.Point(0, 0);
            this.pnlTrai.Size = new System.Drawing.Size(380, 520);
            this.pnlTrai.TabIndex = 0;
            this.pnlTrai.Controls.Add(this.lblChaoMung);
            this.pnlTrai.Controls.Add(this.lblMoTa);
            //
            // lblChaoMung
            //
            this.lblChaoMung.Name = "lblChaoMung";
            this.lblChaoMung.AutoSize = false;
            this.lblChaoMung.Location = new System.Drawing.Point(40, 380);
            this.lblChaoMung.Size = new System.Drawing.Size(300, 24);
            this.lblChaoMung.TabIndex = 0;
            this.lblChaoMung.Text = "Phần mềm bán hàng";
            this.lblChaoMung.BackColor = System.Drawing.Color.Transparent;
            this.lblChaoMung.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblChaoMung.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            //
            // lblMoTa
            //
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.AutoSize = false;
            this.lblMoTa.Location = new System.Drawing.Point(40, 410);
            this.lblMoTa.Size = new System.Drawing.Size(300, 44);
            this.lblMoTa.TabIndex = 0;
            this.lblMoTa.Text = "Dành cho nhân viên cửa hàng.\nĐăng nhập để bắt đầu ca làm việc.";
            this.lblMoTa.BackColor = System.Drawing.Color.Transparent;
            this.lblMoTa.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMoTa.ForeColor = System.Drawing.Color.FromArgb(254, 226, 226);
            //
            // pnlPhai
            //
            this.pnlPhai.Name = "pnlPhai";
            this.pnlPhai.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlPhai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPhai.Location = new System.Drawing.Point(380, 0);
            this.pnlPhai.Size = new System.Drawing.Size(480, 520);
            this.pnlPhai.TabIndex = 1;
            this.pnlPhai.Controls.Add(this.lblTieuDe);
            this.pnlPhai.Controls.Add(this.lblPhu);
            this.pnlPhai.Controls.Add(this.lblTk);
            this.pnlPhai.Controls.Add(this.oTk);
            this.pnlPhai.Controls.Add(this.lblMk);
            this.pnlPhai.Controls.Add(this.oMk);
            this.pnlPhai.Controls.Add(this.chkHien);
            this.pnlPhai.Controls.Add(this.lblLoi);
            this.pnlPhai.Controls.Add(this.btnDangNhap);
            this.pnlPhai.Controls.Add(this.btnThoat);
            //
            // lblTieuDe
            //
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.AutoSize = false;
            this.lblTieuDe.Location = new System.Drawing.Point(56, 70);
            this.lblTieuDe.Size = new System.Drawing.Size(368, 40);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Đăng nhập";
            this.lblTieuDe.BackColor = System.Drawing.Color.Transparent;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(179, 0, 0);
            //
            // lblPhu
            //
            this.lblPhu.Name = "lblPhu";
            this.lblPhu.AutoSize = false;
            this.lblPhu.Location = new System.Drawing.Point(56, 114);
            this.lblPhu.Size = new System.Drawing.Size(368, 20);
            this.lblPhu.TabIndex = 0;
            this.lblPhu.Text = "Dùng tài khoản nhân viên do quản lý cấp.";
            this.lblPhu.BackColor = System.Drawing.Color.Transparent;
            this.lblPhu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPhu.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            //
            // lblTk
            //
            this.lblTk.Name = "lblTk";
            this.lblTk.AutoSize = false;
            this.lblTk.Location = new System.Drawing.Point(56, 160);
            this.lblTk.Size = new System.Drawing.Size(368, 18);
            this.lblTk.TabIndex = 0;
            this.lblTk.Text = "Tên đăng nhập";
            this.lblTk.BackColor = System.Drawing.Color.Transparent;
            this.lblTk.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTk.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            //
            // oTk
            //
            this.oTk.Name = "oTk";
            this.oTk.Location = new System.Drawing.Point(56, 182);
            this.oTk.Size = new System.Drawing.Size(368, 44);
            this.oTk.TabIndex = 1;
            this.oTk.BackColor = System.Drawing.Color.White;
            this.oTk.Controls.Add(this.txtTaiKhoan);
            //
            // txtTaiKhoan
            //
            this.txtTaiKhoan.Name = "txtTaiKhoan";
            this.txtTaiKhoan.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTaiKhoan.Location = new System.Drawing.Point(14, 12);
            this.txtTaiKhoan.Size = new System.Drawing.Size(340, 20);
            this.txtTaiKhoan.MaxLength = 100;
            this.txtTaiKhoan.TabIndex = 0;
            this.txtTaiKhoan.Font = new System.Drawing.Font("Segoe UI", 11F);
            //
            // lblMk
            //
            this.lblMk.Name = "lblMk";
            this.lblMk.AutoSize = false;
            this.lblMk.Location = new System.Drawing.Point(56, 242);
            this.lblMk.Size = new System.Drawing.Size(368, 18);
            this.lblMk.TabIndex = 0;
            this.lblMk.Text = "Mật khẩu";
            this.lblMk.BackColor = System.Drawing.Color.Transparent;
            this.lblMk.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMk.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            //
            // oMk
            //
            this.oMk.Name = "oMk";
            this.oMk.Location = new System.Drawing.Point(56, 264);
            this.oMk.Size = new System.Drawing.Size(368, 44);
            this.oMk.TabIndex = 3;
            this.oMk.BackColor = System.Drawing.Color.White;
            this.oMk.Controls.Add(this.txtMatKhau);
            //
            // txtMatKhau
            //
            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMatKhau.Location = new System.Drawing.Point(14, 12);
            this.txtMatKhau.Size = new System.Drawing.Size(340, 20);
            this.txtMatKhau.MaxLength = 100;
            this.txtMatKhau.TabIndex = 0;
            this.txtMatKhau.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtMatKhau.UseSystemPasswordChar = true;
            //
            // chkHien
            //
            this.chkHien.Name = "chkHien";
            this.chkHien.AutoSize = true;
            this.chkHien.Location = new System.Drawing.Point(56, 320);
            this.chkHien.Size = new System.Drawing.Size(115, 19);
            this.chkHien.TabIndex = 5;
            this.chkHien.Text = "Hiện mật khẩu";
            this.chkHien.UseVisualStyleBackColor = true;
            this.chkHien.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.chkHien.CheckedChanged += new System.EventHandler(this.chkHien_CheckedChanged);
            //
            // lblLoi
            //
            this.lblLoi.Name = "lblLoi";
            this.lblLoi.AutoSize = false;
            this.lblLoi.Location = new System.Drawing.Point(56, 348);
            this.lblLoi.Size = new System.Drawing.Size(368, 40);
            this.lblLoi.TabIndex = 0;
            this.lblLoi.Text = "";
            this.lblLoi.BackColor = System.Drawing.Color.Transparent;
            this.lblLoi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLoi.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            //
            // btnDangNhap
            //
            this.btnDangNhap.Name = "btnDangNhap";
            this.btnDangNhap.Location = new System.Drawing.Point(56, 396);
            this.btnDangNhap.Size = new System.Drawing.Size(368, 48);
            this.btnDangNhap.TabIndex = 6;
            this.btnDangNhap.Text = "ĐĂNG NHẬP";
            this.btnDangNhap.Kieu = HighlandsBanHang.Forms.KieuNut.Chinh;
            this.btnDangNhap.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnDangNhap.Click += new System.EventHandler(this.btnDangNhap_Click);
            //
            // btnThoat
            //
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Location = new System.Drawing.Point(56, 456);
            this.btnThoat.Size = new System.Drawing.Size(368, 40);
            this.btnThoat.TabIndex = 7;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            //
            // FormDangNhap
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.ClientSize = new System.Drawing.Size(860, 520);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FormDangNhap";
            this.Text = "Highlands Coffee - Đăng nhập";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.AcceptButton = this.btnDangNhap;
            this.CancelButton = this.btnThoat;
            this.Controls.Add(this.pnlPhai);
            this.Controls.Add(this.pnlTrai);
            this.Shown += new System.EventHandler(this.FormDangNhap_Shown);
            this.pnlTrai.ResumeLayout(false);
            this.pnlTrai.PerformLayout();
            this.pnlPhai.ResumeLayout(false);
            this.pnlPhai.PerformLayout();
            this.oTk.ResumeLayout(false);
            this.oTk.PerformLayout();
            this.oMk.ResumeLayout(false);
            this.oMk.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlTrai;
        private System.Windows.Forms.Label lblChaoMung;
        private System.Windows.Forms.Label lblMoTa;
        private System.Windows.Forms.Panel pnlPhai;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblPhu;
        private System.Windows.Forms.Label lblTk;
        private OBo oTk;
        private System.Windows.Forms.TextBox txtTaiKhoan;
        private System.Windows.Forms.Label lblMk;
        private OBo oMk;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.CheckBox chkHien;
        private System.Windows.Forms.Label lblLoi;
        private NutBam btnDangNhap;
        private NutBam btnThoat;
    }
}
