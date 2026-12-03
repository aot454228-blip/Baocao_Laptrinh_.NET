namespace HighlandsWinForms.Forms
{
    partial class FormThemSuaDanhMuc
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
            this.flow = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlTen = new System.Windows.Forms.Panel();
            this.lblTen = new System.Windows.Forms.Label();
            this.txtTen = new System.Windows.Forms.TextBox();
            this.pnlFoot = new System.Windows.Forms.Panel();
            this.lblLoi = new System.Windows.Forms.Label();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.flow.SuspendLayout();
            this.pnlTen.SuspendLayout();
            this.pnlFoot.SuspendLayout();
            this.SuspendLayout();
            //
            // flow
            //
            this.flow.Controls.Add(this.pnlTen);
            this.flow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flow.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flow.Name = "flow";
            this.flow.Padding = new System.Windows.Forms.Padding(22, 0, 22, 0);
            this.flow.TabIndex = 0;
            this.flow.WrapContents = false;
            this.flow.AutoScroll = true;
            //
            // pnlTen
            //
            this.pnlTen.Controls.Add(this.lblTen);
            this.pnlTen.Controls.Add(this.txtTen);
            this.pnlTen.Margin = new System.Windows.Forms.Padding(0);
            this.pnlTen.Name = "pnlTen";
            this.pnlTen.Size = new System.Drawing.Size(396, 70);
            this.pnlTen.TabIndex = 0;
            //
            // lblTen
            //
            this.lblTen.AutoSize = true;
            this.lblTen.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblTen.Location = new System.Drawing.Point(0, 0);
            this.lblTen.Name = "lblTen";
            this.lblTen.TabIndex = 0;
            this.lblTen.Text = "Tên danh mục";
            //
            // txtTen
            //
            this.txtTen.Location = new System.Drawing.Point(0, 22);
            this.txtTen.MaxLength = 100;
            this.txtTen.Name = "txtTen";
            this.txtTen.Size = new System.Drawing.Size(396, 27);
            this.txtTen.TabIndex = 1;
            //
            // pnlFoot
            //
            this.pnlFoot.Controls.Add(this.lblLoi);
            this.pnlFoot.Controls.Add(this.btnHuy);
            this.pnlFoot.Controls.Add(this.btnLuu);
            this.pnlFoot.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFoot.Name = "pnlFoot";
            this.pnlFoot.Size = new System.Drawing.Size(440, 80);
            this.pnlFoot.TabIndex = 1;
            //
            // lblLoi
            //
            this.lblLoi.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblLoi.Location = new System.Drawing.Point(22, 10);
            this.lblLoi.Name = "lblLoi";
            this.lblLoi.Size = new System.Drawing.Size(174, 60);
            this.lblLoi.TabIndex = 0;
            this.lblLoi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnHuy
            //
            this.btnHuy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHuy.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnHuy.Location = new System.Drawing.Point(204, 21);
            this.btnHuy.BackColor = System.Drawing.Color.White;
            this.btnHuy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHuy.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(209, 213, 219);
            this.btnHuy.FlatAppearance.BorderSize = 1;
            this.btnHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuy.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.btnHuy.UseVisualStyleBackColor = false;
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(90, 38);
            this.btnHuy.TabIndex = 1;
            this.btnHuy.Text = "Hủy";
            //
            // btnLuu
            //
            this.btnLuu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLuu.Location = new System.Drawing.Point(302, 21);
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(179, 0, 0);
            this.btnLuu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuu.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(179, 0, 0);
            this.btnLuu.FlatAppearance.BorderSize = 1;
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(116, 38);
            this.btnLuu.TabIndex = 2;
            this.btnLuu.Text = "Thêm";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            //
            // lblTieuDe
            //
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Padding = new System.Windows.Forms.Padding(22, 18, 0, 0);
            this.lblTieuDe.Size = new System.Drawing.Size(440, 70);
            this.lblTieuDe.TabIndex = 2;
            this.lblTieuDe.Text = "Thêm danh mục";
            //
            // FormThemSuaDanhMuc
            //
            this.AcceptButton = this.btnLuu;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(440, 220);
            this.Controls.Add(this.flow);
            this.Controls.Add(this.pnlFoot);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormThemSuaDanhMuc";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thêm / sửa danh mục";
            this.Load += new System.EventHandler(this.FormThemSuaDanhMuc_Load);
            this.flow.ResumeLayout(false);
            this.pnlTen.ResumeLayout(false);
            this.pnlTen.PerformLayout();
            this.pnlFoot.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flow;
        private System.Windows.Forms.Panel pnlTen;
        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.TextBox txtTen;
        private System.Windows.Forms.Panel pnlFoot;
        private System.Windows.Forms.Label lblLoi;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Label lblTieuDe;
    }
}
