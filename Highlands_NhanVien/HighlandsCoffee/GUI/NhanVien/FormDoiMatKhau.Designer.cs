namespace HighlandsBanHang.Forms
{
    partial class FormDoiMatKhau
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
            this.lblCu = new System.Windows.Forms.Label();
            this.oCu = new HighlandsBanHang.Forms.OBo();
            this.txtCu = new System.Windows.Forms.TextBox();
            this.lblMoi = new System.Windows.Forms.Label();
            this.oMoi = new HighlandsBanHang.Forms.OBo();
            this.txtMoi = new System.Windows.Forms.TextBox();
            this.lblMoi2 = new System.Windows.Forms.Label();
            this.oMoi2 = new HighlandsBanHang.Forms.OBo();
            this.txtMoi2 = new System.Windows.Forms.TextBox();
            this.lblLoi = new System.Windows.Forms.Label();
            this.btnHuy = new HighlandsBanHang.Forms.NutBam();
            this.btnLuu = new HighlandsBanHang.Forms.NutBam();
            this.oCu.SuspendLayout();
            this.oMoi.SuspendLayout();
            this.oMoi2.SuspendLayout();
            this.SuspendLayout();
            //
            // lblTieuDe
            //
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.AutoSize = false;
            this.lblTieuDe.Location = new System.Drawing.Point(28, 24);
            this.lblTieuDe.Size = new System.Drawing.Size(372, 34);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Đổi mật khẩu";
            this.lblTieuDe.BackColor = System.Drawing.Color.Transparent;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(179, 0, 0);
            //
            // lblPhu
            //
            this.lblPhu.Name = "lblPhu";
            this.lblPhu.AutoSize = false;
            this.lblPhu.Location = new System.Drawing.Point(28, 60);
            this.lblPhu.Size = new System.Drawing.Size(372, 34);
            this.lblPhu.TabIndex = 0;
            this.lblPhu.Text = "";
            this.lblPhu.BackColor = System.Drawing.Color.Transparent;
            this.lblPhu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPhu.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            //
            // lblCu
            //
            this.lblCu.Name = "lblCu";
            this.lblCu.AutoSize = false;
            this.lblCu.Location = new System.Drawing.Point(28, 104);
            this.lblCu.Size = new System.Drawing.Size(372, 18);
            this.lblCu.TabIndex = 0;
            this.lblCu.Text = "Mật khẩu hiện tại";
            this.lblCu.BackColor = System.Drawing.Color.Transparent;
            this.lblCu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCu.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            //
            // oCu
            //
            this.oCu.Name = "oCu";
            this.oCu.Location = new System.Drawing.Point(28, 124);
            this.oCu.Size = new System.Drawing.Size(372, 40);
            this.oCu.TabIndex = 1;
            this.oCu.BackColor = System.Drawing.Color.White;
            this.oCu.Controls.Add(this.txtCu);
            //
            // txtCu
            //
            this.txtCu.Name = "txtCu";
            this.txtCu.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCu.Location = new System.Drawing.Point(14, 10);
            this.txtCu.Size = new System.Drawing.Size(344, 20);
            this.txtCu.MaxLength = 100;
            this.txtCu.TabIndex = 0;
            this.txtCu.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtCu.UseSystemPasswordChar = true;
            //
            // lblMoi
            //
            this.lblMoi.Name = "lblMoi";
            this.lblMoi.AutoSize = false;
            this.lblMoi.Location = new System.Drawing.Point(28, 176);
            this.lblMoi.Size = new System.Drawing.Size(372, 18);
            this.lblMoi.TabIndex = 0;
            this.lblMoi.Text = "Mật khẩu mới (tối thiểu 6 ký tự)";
            this.lblMoi.BackColor = System.Drawing.Color.Transparent;
            this.lblMoi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMoi.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            //
            // oMoi
            //
            this.oMoi.Name = "oMoi";
            this.oMoi.Location = new System.Drawing.Point(28, 196);
            this.oMoi.Size = new System.Drawing.Size(372, 40);
            this.oMoi.TabIndex = 3;
            this.oMoi.BackColor = System.Drawing.Color.White;
            this.oMoi.Controls.Add(this.txtMoi);
            //
            // txtMoi
            //
            this.txtMoi.Name = "txtMoi";
            this.txtMoi.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMoi.Location = new System.Drawing.Point(14, 10);
            this.txtMoi.Size = new System.Drawing.Size(344, 20);
            this.txtMoi.MaxLength = 100;
            this.txtMoi.TabIndex = 0;
            this.txtMoi.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtMoi.UseSystemPasswordChar = true;
            //
            // lblMoi2
            //
            this.lblMoi2.Name = "lblMoi2";
            this.lblMoi2.AutoSize = false;
            this.lblMoi2.Location = new System.Drawing.Point(28, 248);
            this.lblMoi2.Size = new System.Drawing.Size(372, 18);
            this.lblMoi2.TabIndex = 0;
            this.lblMoi2.Text = "Nhập lại mật khẩu mới";
            this.lblMoi2.BackColor = System.Drawing.Color.Transparent;
            this.lblMoi2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMoi2.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            //
            // oMoi2
            //
            this.oMoi2.Name = "oMoi2";
            this.oMoi2.Location = new System.Drawing.Point(28, 268);
            this.oMoi2.Size = new System.Drawing.Size(372, 40);
            this.oMoi2.TabIndex = 5;
            this.oMoi2.BackColor = System.Drawing.Color.White;
            this.oMoi2.Controls.Add(this.txtMoi2);
            //
            // txtMoi2
            //
            this.txtMoi2.Name = "txtMoi2";
            this.txtMoi2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMoi2.Location = new System.Drawing.Point(14, 10);
            this.txtMoi2.Size = new System.Drawing.Size(344, 20);
            this.txtMoi2.MaxLength = 100;
            this.txtMoi2.TabIndex = 0;
            this.txtMoi2.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtMoi2.UseSystemPasswordChar = true;
            //
            // lblLoi
            //
            this.lblLoi.Name = "lblLoi";
            this.lblLoi.AutoSize = false;
            this.lblLoi.Location = new System.Drawing.Point(28, 316);
            this.lblLoi.Size = new System.Drawing.Size(372, 34);
            this.lblLoi.TabIndex = 0;
            this.lblLoi.Text = "";
            this.lblLoi.BackColor = System.Drawing.Color.Transparent;
            this.lblLoi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLoi.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            //
            // btnHuy
            //
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Location = new System.Drawing.Point(152, 360);
            this.btnHuy.Size = new System.Drawing.Size(120, 42);
            this.btnHuy.TabIndex = 7;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            //
            // btnLuu
            //
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Location = new System.Drawing.Point(280, 360);
            this.btnLuu.Size = new System.Drawing.Size(120, 42);
            this.btnLuu.TabIndex = 8;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Kieu = HighlandsBanHang.Forms.KieuNut.Chinh;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            //
            // FormDoiMatKhau
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.ClientSize = new System.Drawing.Size(428, 424);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FormDoiMatKhau";
            this.Text = "Đổi mật khẩu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.AcceptButton = this.btnLuu;
            this.CancelButton = this.btnHuy;
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.lblPhu);
            this.Controls.Add(this.lblCu);
            this.Controls.Add(this.oCu);
            this.Controls.Add(this.lblMoi);
            this.Controls.Add(this.oMoi);
            this.Controls.Add(this.lblMoi2);
            this.Controls.Add(this.oMoi2);
            this.Controls.Add(this.lblLoi);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnLuu);
            this.oCu.ResumeLayout(false);
            this.oCu.PerformLayout();
            this.oMoi.ResumeLayout(false);
            this.oMoi.PerformLayout();
            this.oMoi2.ResumeLayout(false);
            this.oMoi2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblPhu;
        private System.Windows.Forms.Label lblCu;
        private OBo oCu;
        private System.Windows.Forms.TextBox txtCu;
        private System.Windows.Forms.Label lblMoi;
        private OBo oMoi;
        private System.Windows.Forms.TextBox txtMoi;
        private System.Windows.Forms.Label lblMoi2;
        private OBo oMoi2;
        private System.Windows.Forms.TextBox txtMoi2;
        private System.Windows.Forms.Label lblLoi;
        private NutBam btnHuy;
        private NutBam btnLuu;
    }
}
