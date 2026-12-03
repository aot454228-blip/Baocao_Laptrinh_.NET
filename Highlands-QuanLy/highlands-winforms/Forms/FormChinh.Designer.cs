namespace HighlandsWinForms.Forms
{
    partial class FormChinh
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
            this.pnlNoiDung = new System.Windows.Forms.Panel();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnMenuKhuyenMai = new System.Windows.Forms.Button();
            this.btnMenuSanPham = new System.Windows.Forms.Button();
            this.btnMenuThongKe = new System.Windows.Forms.Button();
            this.pnlMe = new System.Windows.Forms.Panel();
            this.lblMePhu = new System.Windows.Forms.Label();
            this.lblMeTen = new System.Windows.Forms.Label();
            this.pnlAvatar = new System.Windows.Forms.Panel();
            this.pnlLogo = new System.Windows.Forms.Panel();
            this.lblLogoPhu = new System.Windows.Forms.Label();
            this.lblLogoTen = new System.Windows.Forms.Label();
            this.pnlDot = new System.Windows.Forms.Panel();
            this.pnlTopbar = new System.Windows.Forms.Panel();
            this.lblTopbar = new System.Windows.Forms.Label();
            this.pnlSidebar.SuspendLayout();
            this.pnlMe.SuspendLayout();
            this.pnlLogo.SuspendLayout();
            this.pnlTopbar.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlNoiDung
            //
            this.pnlNoiDung.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.pnlNoiDung.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNoiDung.Name = "pnlNoiDung";
            this.pnlNoiDung.Padding = new System.Windows.Forms.Padding(24);
            this.pnlNoiDung.TabIndex = 0;
            //
            // pnlSidebar
            //
            this.pnlSidebar.BackColor = System.Drawing.Color.White;
            this.pnlSidebar.Controls.Add(this.btnMenuKhuyenMai);
            this.pnlSidebar.Controls.Add(this.btnMenuSanPham);
            this.pnlSidebar.Controls.Add(this.btnMenuThongKe);
            this.pnlSidebar.Controls.Add(this.pnlMe);
            this.pnlSidebar.Controls.Add(this.pnlLogo);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(230, 656);
            this.pnlSidebar.TabIndex = 1;
            this.pnlSidebar.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlSidebar_Paint);
            //
            // btnMenuThongKe
            //
            this.btnMenuThongKe.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMenuThongKe.Location = new System.Drawing.Point(14, 84);
            this.btnMenuThongKe.BackColor = System.Drawing.Color.White;
            this.btnMenuThongKe.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuThongKe.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnMenuThongKe.FlatAppearance.BorderSize = 0;
            this.btnMenuThongKe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuThongKe.ForeColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.btnMenuThongKe.UseVisualStyleBackColor = false;
            this.btnMenuThongKe.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnMenuThongKe.UseMnemonic = false;
            this.btnMenuThongKe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMenuThongKe.Name = "btnMenuThongKe";
            this.btnMenuThongKe.Size = new System.Drawing.Size(200, 42);
            this.btnMenuThongKe.TabIndex = 0;
            this.btnMenuThongKe.Text = "Thống kê";
            this.btnMenuThongKe.Click += new System.EventHandler(this.btnMenuThongKe_Click);
            //
            // btnMenuSanPham
            //
            this.btnMenuSanPham.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMenuSanPham.Location = new System.Drawing.Point(14, 132);
            this.btnMenuSanPham.BackColor = System.Drawing.Color.White;
            this.btnMenuSanPham.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuSanPham.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnMenuSanPham.FlatAppearance.BorderSize = 0;
            this.btnMenuSanPham.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuSanPham.ForeColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.btnMenuSanPham.UseVisualStyleBackColor = false;
            this.btnMenuSanPham.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnMenuSanPham.UseMnemonic = false;
            this.btnMenuSanPham.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMenuSanPham.Name = "btnMenuSanPham";
            this.btnMenuSanPham.Size = new System.Drawing.Size(200, 42);
            this.btnMenuSanPham.TabIndex = 1;
            this.btnMenuSanPham.Text = "Sản phẩm & Menu";
            this.btnMenuSanPham.Click += new System.EventHandler(this.btnMenuSanPham_Click);
            //
            // btnMenuKhuyenMai
            //
            this.btnMenuKhuyenMai.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMenuKhuyenMai.Location = new System.Drawing.Point(14, 180);
            this.btnMenuKhuyenMai.BackColor = System.Drawing.Color.FromArgb(179, 0, 0);
            this.btnMenuKhuyenMai.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuKhuyenMai.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(179, 0, 0);
            this.btnMenuKhuyenMai.FlatAppearance.BorderSize = 0;
            this.btnMenuKhuyenMai.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuKhuyenMai.ForeColor = System.Drawing.Color.White;
            this.btnMenuKhuyenMai.UseVisualStyleBackColor = false;
            this.btnMenuKhuyenMai.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnMenuKhuyenMai.UseMnemonic = false;
            this.btnMenuKhuyenMai.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMenuKhuyenMai.Name = "btnMenuKhuyenMai";
            this.btnMenuKhuyenMai.Size = new System.Drawing.Size(200, 42);
            this.btnMenuKhuyenMai.TabIndex = 2;
            this.btnMenuKhuyenMai.Text = "Khuyến mãi";
            this.btnMenuKhuyenMai.Click += new System.EventHandler(this.btnMenuKhuyenMai_Click);
            //
            // pnlMe
            //
            this.pnlMe.Controls.Add(this.lblMePhu);
            this.pnlMe.Controls.Add(this.lblMeTen);
            this.pnlMe.Controls.Add(this.pnlAvatar);
            this.pnlMe.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlMe.Name = "pnlMe";
            this.pnlMe.Size = new System.Drawing.Size(230, 64);
            this.pnlMe.TabIndex = 3;
            this.pnlMe.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlMe_Paint);
            //
            // pnlAvatar
            //
            this.pnlAvatar.Location = new System.Drawing.Point(22, 17);
            this.pnlAvatar.Name = "pnlAvatar";
            this.pnlAvatar.Size = new System.Drawing.Size(31, 31);
            this.pnlAvatar.TabIndex = 0;
            this.pnlAvatar.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlAvatar_Paint);
            //
            // lblMeTen
            //
            this.lblMeTen.AutoSize = true;
            this.lblMeTen.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMeTen.Location = new System.Drawing.Point(62, 15);
            this.lblMeTen.Name = "lblMeTen";
            this.lblMeTen.TabIndex = 1;
            this.lblMeTen.Text = "Quản lý";
            //
            // lblMePhu
            //
            this.lblMePhu.AutoSize = true;
            this.lblMePhu.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblMePhu.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblMePhu.Location = new System.Drawing.Point(62, 34);
            this.lblMePhu.Name = "lblMePhu";
            this.lblMePhu.TabIndex = 2;
            this.lblMePhu.Text = "Quản lý cửa hàng";
            //
            // pnlLogo
            //
            this.pnlLogo.Controls.Add(this.lblLogoPhu);
            this.pnlLogo.Controls.Add(this.lblLogoTen);
            this.pnlLogo.Controls.Add(this.pnlDot);
            this.pnlLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLogo.Name = "pnlLogo";
            this.pnlLogo.Size = new System.Drawing.Size(230, 72);
            this.pnlLogo.TabIndex = 4;
            //
            // pnlDot
            //
            this.pnlDot.Location = new System.Drawing.Point(22, 16);
            this.pnlDot.Name = "pnlDot";
            this.pnlDot.Size = new System.Drawing.Size(35, 35);
            this.pnlDot.TabIndex = 0;
            this.pnlDot.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlDot_Paint);
            //
            // lblLogoTen
            //
            this.lblLogoTen.AutoSize = true;
            this.lblLogoTen.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblLogoTen.ForeColor = System.Drawing.Color.FromArgb(179, 0, 0);
            this.lblLogoTen.Location = new System.Drawing.Point(64, 13);
            this.lblLogoTen.Name = "lblLogoTen";
            this.lblLogoTen.TabIndex = 1;
            this.lblLogoTen.Text = "Highlands";
            //
            // lblLogoPhu
            //
            this.lblLogoPhu.AutoSize = true;
            this.lblLogoPhu.Font = new System.Drawing.Font("Segoe UI", 6.75F);
            this.lblLogoPhu.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblLogoPhu.Location = new System.Drawing.Point(65, 36);
            this.lblLogoPhu.Name = "lblLogoPhu";
            this.lblLogoPhu.TabIndex = 2;
            this.lblLogoPhu.Text = "ADMIN PANEL";
            //
            // pnlTopbar
            //
            this.pnlTopbar.BackColor = System.Drawing.Color.FromArgb(166, 25, 46);
            this.pnlTopbar.Controls.Add(this.lblTopbar);
            this.pnlTopbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopbar.Name = "pnlTopbar";
            this.pnlTopbar.Size = new System.Drawing.Size(1280, 64);
            this.pnlTopbar.TabIndex = 2;
            //
            // lblTopbar
            //
            this.lblTopbar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTopbar.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTopbar.ForeColor = System.Drawing.Color.White;
            this.lblTopbar.Name = "lblTopbar";
            this.lblTopbar.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.lblTopbar.TabIndex = 0;
            this.lblTopbar.Text = "Highlands - Quản lý khuyến mãi";
            this.lblTopbar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // FormChinh
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.pnlNoiDung);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlTopbar);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.MinimumSize = new System.Drawing.Size(960, 640);
            this.Name = "FormChinh";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Highlands Coffee - Quản lý";
            this.Load += new System.EventHandler(this.FormChinh_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlMe.ResumeLayout(false);
            this.pnlMe.PerformLayout();
            this.pnlLogo.ResumeLayout(false);
            this.pnlLogo.PerformLayout();
            this.pnlTopbar.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlNoiDung;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Button btnMenuKhuyenMai;
        private System.Windows.Forms.Button btnMenuSanPham;
        private System.Windows.Forms.Button btnMenuThongKe;
        private System.Windows.Forms.Panel pnlMe;
        private System.Windows.Forms.Label lblMePhu;
        private System.Windows.Forms.Label lblMeTen;
        private System.Windows.Forms.Panel pnlAvatar;
        private System.Windows.Forms.Panel pnlLogo;
        private System.Windows.Forms.Label lblLogoPhu;
        private System.Windows.Forms.Label lblLogoTen;
        private System.Windows.Forms.Panel pnlDot;
        private System.Windows.Forms.Panel pnlTopbar;
        private System.Windows.Forms.Label lblTopbar;
    }
}
