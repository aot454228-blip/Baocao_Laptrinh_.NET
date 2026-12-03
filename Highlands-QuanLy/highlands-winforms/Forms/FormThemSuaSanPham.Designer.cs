namespace HighlandsWinForms.Forms
{
    partial class FormThemSuaSanPham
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
            this.pnlGia = new System.Windows.Forms.Panel();
            this.lblGia = new System.Windows.Forms.Label();
            this.txtGia = new System.Windows.Forms.TextBox();
            this.pnlDanhMuc = new System.Windows.Forms.Panel();
            this.lblDanhMuc = new System.Windows.Forms.Label();
            this.cboDanhMuc = new System.Windows.Forms.ComboBox();
            this.pnlAnh = new System.Windows.Forms.Panel();
            this.lblAnh = new System.Windows.Forms.Label();
            this.txtAnh = new System.Windows.Forms.TextBox();
            this.khungAnh = new HighlandsWinForms.Forms.KhungAnh();
            this.pnlFoot = new System.Windows.Forms.Panel();
            this.lblLoi = new System.Windows.Forms.Label();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.flow.SuspendLayout();
            this.pnlTen.SuspendLayout();
            this.pnlGia.SuspendLayout();
            this.pnlDanhMuc.SuspendLayout();
            this.pnlAnh.SuspendLayout();
            this.pnlFoot.SuspendLayout();
            this.SuspendLayout();
            //
            // flow
            //
            this.flow.Controls.Add(this.pnlTen);
            this.flow.Controls.Add(this.pnlGia);
            this.flow.Controls.Add(this.pnlDanhMuc);
            this.flow.Controls.Add(this.pnlAnh);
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
            this.lblTen.Text = "Tên Sản phẩm";
            //
            // txtTen
            //
            this.txtTen.Location = new System.Drawing.Point(0, 22);
            this.txtTen.MaxLength = 100;
            this.txtTen.Name = "txtTen";
            this.txtTen.Size = new System.Drawing.Size(396, 27);
            this.txtTen.TabIndex = 1;
            //
            // pnlGia
            //
            this.pnlGia.Controls.Add(this.lblGia);
            this.pnlGia.Controls.Add(this.txtGia);
            this.pnlGia.Margin = new System.Windows.Forms.Padding(0);
            this.pnlGia.Name = "pnlGia";
            this.pnlGia.Size = new System.Drawing.Size(396, 70);
            this.pnlGia.TabIndex = 1;
            //
            // lblGia
            //
            this.lblGia.AutoSize = true;
            this.lblGia.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblGia.Location = new System.Drawing.Point(0, 0);
            this.lblGia.Name = "lblGia";
            this.lblGia.TabIndex = 0;
            this.lblGia.Text = "Giá (VND)";
            //
            // txtGia
            //
            this.txtGia.Location = new System.Drawing.Point(0, 22);
            this.txtGia.MaxLength = 13;
            this.txtGia.Name = "txtGia";
            this.txtGia.Size = new System.Drawing.Size(396, 27);
            this.txtGia.TabIndex = 1;
            //
            // pnlDanhMuc
            //
            this.pnlDanhMuc.Controls.Add(this.lblDanhMuc);
            this.pnlDanhMuc.Controls.Add(this.cboDanhMuc);
            this.pnlDanhMuc.Margin = new System.Windows.Forms.Padding(0);
            this.pnlDanhMuc.Name = "pnlDanhMuc";
            this.pnlDanhMuc.Size = new System.Drawing.Size(396, 70);
            this.pnlDanhMuc.TabIndex = 2;
            //
            // lblDanhMuc
            //
            this.lblDanhMuc.AutoSize = true;
            this.lblDanhMuc.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblDanhMuc.Location = new System.Drawing.Point(0, 0);
            this.lblDanhMuc.Name = "lblDanhMuc";
            this.lblDanhMuc.TabIndex = 0;
            this.lblDanhMuc.Text = "Danh mục";
            //
            // cboDanhMuc
            //
            this.cboDanhMuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDanhMuc.FormattingEnabled = true;
            this.cboDanhMuc.Location = new System.Drawing.Point(0, 22);
            this.cboDanhMuc.Name = "cboDanhMuc";
            this.cboDanhMuc.Size = new System.Drawing.Size(396, 28);
            this.cboDanhMuc.TabIndex = 1;
            //
            // pnlAnh
            //
            this.pnlAnh.Controls.Add(this.lblAnh);
            this.pnlAnh.Controls.Add(this.txtAnh);
            this.pnlAnh.Controls.Add(this.khungAnh);
            this.pnlAnh.Margin = new System.Windows.Forms.Padding(0);
            this.pnlAnh.Name = "pnlAnh";
            this.pnlAnh.Size = new System.Drawing.Size(396, 126);
            this.pnlAnh.TabIndex = 3;
            //
            // lblAnh
            //
            this.lblAnh.AutoSize = true;
            this.lblAnh.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblAnh.Location = new System.Drawing.Point(0, 0);
            this.lblAnh.Name = "lblAnh";
            this.lblAnh.TabIndex = 0;
            this.lblAnh.Text = "Đường dẫn ảnh (VD: /images/sp-1.jpg)";
            //
            // txtAnh
            //
            this.txtAnh.Location = new System.Drawing.Point(0, 22);
            this.txtAnh.MaxLength = 500;
            this.txtAnh.Name = "txtAnh";
            this.txtAnh.Size = new System.Drawing.Size(396, 27);
            this.txtAnh.TabIndex = 1;
            this.txtAnh.TextChanged += new System.EventHandler(this.txtAnh_TextChanged);
            //
            // khungAnh
            //
            this.khungAnh.Location = new System.Drawing.Point(0, 62);
            this.khungAnh.Name = "khungAnh";
            this.khungAnh.Size = new System.Drawing.Size(52, 52);
            this.khungAnh.TabIndex = 2;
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
            this.lblTieuDe.Text = "Thêm Sản phẩm mới";
            //
            // FormThemSuaSanPham
            //
            this.AcceptButton = this.btnLuu;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(440, 486);
            this.Controls.Add(this.flow);
            this.Controls.Add(this.pnlFoot);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormThemSuaSanPham";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thêm / sửa sản phẩm";
            this.Load += new System.EventHandler(this.FormThemSuaSanPham_Load);
            this.flow.ResumeLayout(false);
            this.pnlTen.ResumeLayout(false);
            this.pnlTen.PerformLayout();
            this.pnlGia.ResumeLayout(false);
            this.pnlGia.PerformLayout();
            this.pnlDanhMuc.ResumeLayout(false);
            this.pnlDanhMuc.PerformLayout();
            this.pnlAnh.ResumeLayout(false);
            this.pnlAnh.PerformLayout();
            this.pnlFoot.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flow;
        private System.Windows.Forms.Panel pnlTen;
        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.TextBox txtTen;
        private System.Windows.Forms.Panel pnlGia;
        private System.Windows.Forms.Label lblGia;
        private System.Windows.Forms.TextBox txtGia;
        private System.Windows.Forms.Panel pnlDanhMuc;
        private System.Windows.Forms.Label lblDanhMuc;
        private System.Windows.Forms.ComboBox cboDanhMuc;
        private System.Windows.Forms.Panel pnlAnh;
        private System.Windows.Forms.Label lblAnh;
        private System.Windows.Forms.TextBox txtAnh;
        private KhungAnh khungAnh;
        private System.Windows.Forms.Panel pnlFoot;
        private System.Windows.Forms.Label lblLoi;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Label lblTieuDe;
    }
}
