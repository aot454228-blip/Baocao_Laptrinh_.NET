namespace HighlandsBanHang.Forms
{
    partial class FormTaiKhoan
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
            this.lblHoTen = new System.Windows.Forms.Label();
            this.oHoTen = new HighlandsBanHang.Forms.OBo();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.lblTk = new System.Windows.Forms.Label();
            this.oTk = new HighlandsBanHang.Forms.OBo();
            this.txtTaiKhoan = new System.Windows.Forms.TextBox();
            this.lblMk = new System.Windows.Forms.Label();
            this.oMk = new HighlandsBanHang.Forms.OBo();
            this.txtMatKhau = new System.Windows.Forms.TextBox();
            this.lblMk2 = new System.Windows.Forms.Label();
            this.oMk2 = new HighlandsBanHang.Forms.OBo();
            this.txtMatKhau2 = new System.Windows.Forms.TextBox();
            this.lblVaiTro = new System.Windows.Forms.Label();
            this.cboVaiTro = new System.Windows.Forms.ComboBox();
            this.lblLoi = new System.Windows.Forms.Label();
            this.btnHuy = new HighlandsBanHang.Forms.NutBam();
            this.btnTao = new HighlandsBanHang.Forms.NutBam();
            this.oHoTen.SuspendLayout();
            this.oTk.SuspendLayout();
            this.oMk.SuspendLayout();
            this.oMk2.SuspendLayout();
            this.SuspendLayout();
            //
            // lblTieuDe
            //
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.AutoSize = false;
            this.lblTieuDe.Location = new System.Drawing.Point(32, 28);
            this.lblTieuDe.Size = new System.Drawing.Size(396, 36);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Tạo tài khoản";
            this.lblTieuDe.BackColor = System.Drawing.Color.Transparent;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(179, 0, 0);
            //
            // lblPhu
            //
            this.lblPhu.Name = "lblPhu";
            this.lblPhu.AutoSize = false;
            this.lblPhu.Location = new System.Drawing.Point(32, 68);
            this.lblPhu.Size = new System.Drawing.Size(396, 36);
            this.lblPhu.TabIndex = 0;
            this.lblPhu.Text = "";
            this.lblPhu.BackColor = System.Drawing.Color.Transparent;
            this.lblPhu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPhu.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            //
            // lblHoTen
            //
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.AutoSize = false;
            this.lblHoTen.Location = new System.Drawing.Point(32, 116);
            this.lblHoTen.Size = new System.Drawing.Size(396, 18);
            this.lblHoTen.TabIndex = 0;
            this.lblHoTen.Text = "Họ và tên";
            this.lblHoTen.BackColor = System.Drawing.Color.Transparent;
            this.lblHoTen.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblHoTen.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            //
            // oHoTen
            //
            this.oHoTen.Name = "oHoTen";
            this.oHoTen.Location = new System.Drawing.Point(32, 136);
            this.oHoTen.Size = new System.Drawing.Size(396, 40);
            this.oHoTen.TabIndex = 1;
            this.oHoTen.BackColor = System.Drawing.Color.White;
            this.oHoTen.Controls.Add(this.txtHoTen);
            //
            // txtHoTen
            //
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtHoTen.Location = new System.Drawing.Point(14, 10);
            this.txtHoTen.Size = new System.Drawing.Size(368, 20);
            this.txtHoTen.MaxLength = 100;
            this.txtHoTen.TabIndex = 0;
            this.txtHoTen.Font = new System.Drawing.Font("Segoe UI", 11F);
            //
            // lblTk
            //
            this.lblTk.Name = "lblTk";
            this.lblTk.AutoSize = false;
            this.lblTk.Location = new System.Drawing.Point(32, 188);
            this.lblTk.Size = new System.Drawing.Size(396, 18);
            this.lblTk.TabIndex = 0;
            this.lblTk.Text = "Tên đăng nhập";
            this.lblTk.BackColor = System.Drawing.Color.Transparent;
            this.lblTk.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTk.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            //
            // oTk
            //
            this.oTk.Name = "oTk";
            this.oTk.Location = new System.Drawing.Point(32, 208);
            this.oTk.Size = new System.Drawing.Size(396, 40);
            this.oTk.TabIndex = 3;
            this.oTk.BackColor = System.Drawing.Color.White;
            this.oTk.Controls.Add(this.txtTaiKhoan);
            //
            // txtTaiKhoan
            //
            this.txtTaiKhoan.Name = "txtTaiKhoan";
            this.txtTaiKhoan.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTaiKhoan.Location = new System.Drawing.Point(14, 10);
            this.txtTaiKhoan.Size = new System.Drawing.Size(368, 20);
            this.txtTaiKhoan.MaxLength = 100;
            this.txtTaiKhoan.TabIndex = 0;
            this.txtTaiKhoan.Font = new System.Drawing.Font("Segoe UI", 11F);
            //
            // lblMk
            //
            this.lblMk.Name = "lblMk";
            this.lblMk.AutoSize = false;
            this.lblMk.Location = new System.Drawing.Point(32, 260);
            this.lblMk.Size = new System.Drawing.Size(396, 18);
            this.lblMk.TabIndex = 0;
            this.lblMk.Text = "Mật khẩu (tối thiểu 6 ký tự)";
            this.lblMk.BackColor = System.Drawing.Color.Transparent;
            this.lblMk.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMk.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            //
            // oMk
            //
            this.oMk.Name = "oMk";
            this.oMk.Location = new System.Drawing.Point(32, 280);
            this.oMk.Size = new System.Drawing.Size(396, 40);
            this.oMk.TabIndex = 5;
            this.oMk.BackColor = System.Drawing.Color.White;
            this.oMk.Controls.Add(this.txtMatKhau);
            //
            // txtMatKhau
            //
            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMatKhau.Location = new System.Drawing.Point(14, 10);
            this.txtMatKhau.Size = new System.Drawing.Size(368, 20);
            this.txtMatKhau.MaxLength = 100;
            this.txtMatKhau.TabIndex = 0;
            this.txtMatKhau.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtMatKhau.UseSystemPasswordChar = true;
            //
            // lblMk2
            //
            this.lblMk2.Name = "lblMk2";
            this.lblMk2.AutoSize = false;
            this.lblMk2.Location = new System.Drawing.Point(32, 332);
            this.lblMk2.Size = new System.Drawing.Size(396, 18);
            this.lblMk2.TabIndex = 0;
            this.lblMk2.Text = "Nhập lại mật khẩu";
            this.lblMk2.BackColor = System.Drawing.Color.Transparent;
            this.lblMk2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMk2.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            //
            // oMk2
            //
            this.oMk2.Name = "oMk2";
            this.oMk2.Location = new System.Drawing.Point(32, 352);
            this.oMk2.Size = new System.Drawing.Size(396, 40);
            this.oMk2.TabIndex = 7;
            this.oMk2.BackColor = System.Drawing.Color.White;
            this.oMk2.Controls.Add(this.txtMatKhau2);
            //
            // txtMatKhau2
            //
            this.txtMatKhau2.Name = "txtMatKhau2";
            this.txtMatKhau2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMatKhau2.Location = new System.Drawing.Point(14, 10);
            this.txtMatKhau2.Size = new System.Drawing.Size(368, 20);
            this.txtMatKhau2.MaxLength = 100;
            this.txtMatKhau2.TabIndex = 0;
            this.txtMatKhau2.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtMatKhau2.UseSystemPasswordChar = true;
            //
            // lblVaiTro
            //
            this.lblVaiTro.Name = "lblVaiTro";
            this.lblVaiTro.AutoSize = false;
            this.lblVaiTro.Location = new System.Drawing.Point(32, 404);
            this.lblVaiTro.Size = new System.Drawing.Size(100, 18);
            this.lblVaiTro.TabIndex = 0;
            this.lblVaiTro.Text = "Vai trò";
            this.lblVaiTro.BackColor = System.Drawing.Color.Transparent;
            this.lblVaiTro.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblVaiTro.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            //
            // cboVaiTro
            //
            this.cboVaiTro.Name = "cboVaiTro";
            this.cboVaiTro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboVaiTro.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboVaiTro.Location = new System.Drawing.Point(32, 424);
            this.cboVaiTro.Size = new System.Drawing.Size(396, 28);
            this.cboVaiTro.TabIndex = 9;
            //
            // lblLoi
            //
            this.lblLoi.Name = "lblLoi";
            this.lblLoi.AutoSize = false;
            this.lblLoi.Location = new System.Drawing.Point(32, 462);
            this.lblLoi.Size = new System.Drawing.Size(396, 36);
            this.lblLoi.TabIndex = 0;
            this.lblLoi.Text = "";
            this.lblLoi.BackColor = System.Drawing.Color.Transparent;
            this.lblLoi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLoi.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            //
            // btnHuy
            //
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Location = new System.Drawing.Point(144, 508);
            this.btnHuy.Size = new System.Drawing.Size(134, 42);
            this.btnHuy.TabIndex = 10;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            //
            // btnTao
            //
            this.btnTao.Name = "btnTao";
            this.btnTao.Location = new System.Drawing.Point(286, 508);
            this.btnTao.Size = new System.Drawing.Size(142, 42);
            this.btnTao.TabIndex = 11;
            this.btnTao.Text = "Tạo tài khoản";
            this.btnTao.Kieu = HighlandsBanHang.Forms.KieuNut.Chinh;
            this.btnTao.Click += new System.EventHandler(this.btnTao_Click);
            //
            // FormTaiKhoan
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.ClientSize = new System.Drawing.Size(460, 570);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FormTaiKhoan";
            this.Text = "Tạo tài khoản";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.AcceptButton = this.btnTao;
            this.CancelButton = this.btnHuy;
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.lblPhu);
            this.Controls.Add(this.lblHoTen);
            this.Controls.Add(this.oHoTen);
            this.Controls.Add(this.lblTk);
            this.Controls.Add(this.oTk);
            this.Controls.Add(this.lblMk);
            this.Controls.Add(this.oMk);
            this.Controls.Add(this.lblMk2);
            this.Controls.Add(this.oMk2);
            this.Controls.Add(this.lblVaiTro);
            this.Controls.Add(this.cboVaiTro);
            this.Controls.Add(this.lblLoi);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnTao);
            this.oHoTen.ResumeLayout(false);
            this.oHoTen.PerformLayout();
            this.oTk.ResumeLayout(false);
            this.oTk.PerformLayout();
            this.oMk.ResumeLayout(false);
            this.oMk.PerformLayout();
            this.oMk2.ResumeLayout(false);
            this.oMk2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblPhu;
        private System.Windows.Forms.Label lblHoTen;
        private OBo oHoTen;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label lblTk;
        private OBo oTk;
        private System.Windows.Forms.TextBox txtTaiKhoan;
        private System.Windows.Forms.Label lblMk;
        private OBo oMk;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.Label lblMk2;
        private OBo oMk2;
        private System.Windows.Forms.TextBox txtMatKhau2;
        private System.Windows.Forms.Label lblVaiTro;
        private System.Windows.Forms.ComboBox cboVaiTro;
        private System.Windows.Forms.Label lblLoi;
        private NutBam btnHuy;
        private NutBam btnTao;
    }
}
