namespace HighlandsBanHang.Forms
{
    partial class FormHoaDon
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
            this.rtbHoaDon = new System.Windows.Forms.RichTextBox();
            this.btnIn = new HighlandsBanHang.Forms.NutBam();
            this.btnDong = new HighlandsBanHang.Forms.NutBam();
            this.SuspendLayout();
            //
            // rtbHoaDon
            //
            this.rtbHoaDon.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rtbHoaDon.BackColor = System.Drawing.Color.FromArgb(255, 253, 245);
            this.rtbHoaDon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbHoaDon.Font = new System.Drawing.Font("Consolas", 10F);
            this.rtbHoaDon.Location = new System.Drawing.Point(16, 16);
            this.rtbHoaDon.Name = "rtbHoaDon";
            this.rtbHoaDon.ReadOnly = true;
            this.rtbHoaDon.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.rtbHoaDon.Size = new System.Drawing.Size(388, 520);
            this.rtbHoaDon.TabIndex = 0;
            this.rtbHoaDon.Text = "";
            this.rtbHoaDon.WordWrap = false;
            //
            // btnIn
            //
            this.btnIn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnIn.Location = new System.Drawing.Point(16, 550);
            this.btnIn.Name = "btnIn";
            this.btnIn.Size = new System.Drawing.Size(110, 38);
            this.btnIn.TabIndex = 1;
            this.btnIn.Text = "In hóa đơn";
            this.btnIn.Click += new System.EventHandler(this.btnIn_Click);
            //
            // btnDong
            //
            this.btnDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDong.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnDong.Kieu = HighlandsBanHang.Forms.KieuNut.Chinh;
            this.btnDong.Location = new System.Drawing.Point(294, 550);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(110, 38);
            this.btnDong.TabIndex = 2;
            this.btnDong.Text = "Đơn mới";
            //
            // FormHoaDon
            //
            this.AcceptButton = this.btnDong;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnDong;
            this.ClientSize = new System.Drawing.Size(420, 604);
            this.Controls.Add(this.btnDong);
            this.Controls.Add(this.btnIn);
            this.Controls.Add(this.rtbHoaDon);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(436, 520);
            this.Name = "FormHoaDon";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Hóa đơn";
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.RichTextBox rtbHoaDon;
        private NutBam btnIn;
        private NutBam btnDong;
    }
}
