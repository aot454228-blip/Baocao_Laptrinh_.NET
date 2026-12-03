namespace HighlandsBanHang.Forms
{
    partial class FormNhapLyDo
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
            this.lblLyDo = new System.Windows.Forms.Label();
            this.txtLyDo = new System.Windows.Forms.TextBox();
            this.btnQuayLai = new HighlandsBanHang.Forms.NutBam();
            this.btnXacNhan = new HighlandsBanHang.Forms.NutBam();
            this.SuspendLayout();
            //
            // lblTieuDe
            //
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.AutoSize = false;
            this.lblTieuDe.Location = new System.Drawing.Point(24, 20);
            this.lblTieuDe.Size = new System.Drawing.Size(372, 30);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Hủy đơn";
            this.lblTieuDe.BackColor = System.Drawing.Color.Transparent;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(179, 0, 0);
            //
            // lblPhu
            //
            this.lblPhu.Name = "lblPhu";
            this.lblPhu.AutoSize = false;
            this.lblPhu.Location = new System.Drawing.Point(24, 54);
            this.lblPhu.Size = new System.Drawing.Size(372, 34);
            this.lblPhu.TabIndex = 0;
            this.lblPhu.Text = "";
            this.lblPhu.BackColor = System.Drawing.Color.Transparent;
            this.lblPhu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPhu.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            //
            // lblLyDo
            //
            this.lblLyDo.Name = "lblLyDo";
            this.lblLyDo.AutoSize = false;
            this.lblLyDo.Location = new System.Drawing.Point(24, 96);
            this.lblLyDo.Size = new System.Drawing.Size(372, 18);
            this.lblLyDo.TabIndex = 0;
            this.lblLyDo.Text = "Lý do (không bắt buộc)";
            this.lblLyDo.BackColor = System.Drawing.Color.Transparent;
            this.lblLyDo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLyDo.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            //
            // txtLyDo
            //
            this.txtLyDo.Name = "txtLyDo";
            this.txtLyDo.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtLyDo.Location = new System.Drawing.Point(24, 118);
            this.txtLyDo.MaxLength = 200;
            this.txtLyDo.Multiline = true;
            this.txtLyDo.Size = new System.Drawing.Size(372, 72);
            this.txtLyDo.TabIndex = 0;
            //
            // btnQuayLai
            //
            this.btnQuayLai.Name = "btnQuayLai";
            this.btnQuayLai.Location = new System.Drawing.Point(152, 206);
            this.btnQuayLai.Size = new System.Drawing.Size(118, 40);
            this.btnQuayLai.TabIndex = 1;
            this.btnQuayLai.Text = "Quay lại";
            this.btnQuayLai.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            //
            // btnXacNhan
            //
            this.btnXacNhan.Name = "btnXacNhan";
            this.btnXacNhan.Location = new System.Drawing.Point(278, 206);
            this.btnXacNhan.Size = new System.Drawing.Size(118, 40);
            this.btnXacNhan.TabIndex = 2;
            this.btnXacNhan.Text = "Xác nhận hủy";
            this.btnXacNhan.Kieu = HighlandsBanHang.Forms.KieuNut.Nguy;
            this.btnXacNhan.DialogResult = System.Windows.Forms.DialogResult.OK;
            //
            // FormNhapLyDo
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.ClientSize = new System.Drawing.Size(420, 266);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FormNhapLyDo";
            this.Text = "Hủy đơn";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.AcceptButton = this.btnXacNhan;
            this.CancelButton = this.btnQuayLai;
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.lblPhu);
            this.Controls.Add(this.lblLyDo);
            this.Controls.Add(this.txtLyDo);
            this.Controls.Add(this.btnQuayLai);
            this.Controls.Add(this.btnXacNhan);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblPhu;
        private System.Windows.Forms.Label lblLyDo;
        private System.Windows.Forms.TextBox txtLyDo;
        private NutBam btnQuayLai;
        private NutBam btnXacNhan;
    }
}
