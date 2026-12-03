namespace HighlandsBanHang.Forms
{
    partial class FormKhung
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
            this.components = new System.ComponentModel.Container();
            this.pnlNoiDung = new System.Windows.Forms.Panel();
            this.pnlTrang = new System.Windows.Forms.Panel();
            this.pnlDau = new System.Windows.Forms.Panel();
            this.lblTieuDeTrang = new System.Windows.Forms.Label();
            this.lblGio = new System.Windows.Forms.Label();
            this.lblThongBao = new System.Windows.Forms.Label();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pnlLogo = new System.Windows.Forms.Panel();
            this.nmBanHang = new HighlandsBanHang.Forms.NutMenu();
            this.nmOnline = new HighlandsBanHang.Forms.NutMenu();
            this.nmDonHang = new HighlandsBanHang.Forms.NutMenu();
            this.nmLichSu = new HighlandsBanHang.Forms.NutMenu();
            this.pnlNguoiDung = new System.Windows.Forms.Panel();
            this.lblTenNv = new System.Windows.Forms.Label();
            this.lblVaiTro = new System.Windows.Forms.Label();
            this.nmDangXuat = new HighlandsBanHang.Forms.NutMenu();
            this.tmrGio = new System.Windows.Forms.Timer(this.components);
            this.tmrOnline = new System.Windows.Forms.Timer(this.components);
            this.ctxTaiKhoan = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.miDoiMatKhau = new System.Windows.Forms.ToolStripMenuItem();
            this.miNhanVien = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlNoiDung.SuspendLayout();
            this.pnlDau.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.pnlNguoiDung.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlNoiDung
            //
            this.pnlNoiDung.Name = "pnlNoiDung";
            this.pnlNoiDung.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.pnlNoiDung.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNoiDung.Location = new System.Drawing.Point(248, 0);
            this.pnlNoiDung.Size = new System.Drawing.Size(1118, 768);
            this.pnlNoiDung.TabIndex = 1;
            this.pnlNoiDung.Controls.Add(this.pnlTrang);
            this.pnlNoiDung.Controls.Add(this.pnlDau);
            //
            // pnlTrang
            //
            this.pnlTrang.Name = "pnlTrang";
            this.pnlTrang.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.pnlTrang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTrang.Location = new System.Drawing.Point(0, 64);
            this.pnlTrang.Size = new System.Drawing.Size(1118, 704);
            this.pnlTrang.TabIndex = 1;
            //
            // pnlDau
            //
            this.pnlDau.Name = "pnlDau";
            this.pnlDau.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlDau.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlDau.Location = new System.Drawing.Point(0, 0);
            this.pnlDau.Size = new System.Drawing.Size(1118, 64);
            this.pnlDau.TabIndex = 0;
            this.pnlDau.Controls.Add(this.lblTieuDeTrang);
            this.pnlDau.Controls.Add(this.lblGio);
            this.pnlDau.Controls.Add(this.lblThongBao);
            //
            // lblTieuDeTrang
            //
            this.lblTieuDeTrang.Name = "lblTieuDeTrang";
            this.lblTieuDeTrang.AutoSize = false;
            this.lblTieuDeTrang.Location = new System.Drawing.Point(24, 16);
            this.lblTieuDeTrang.Size = new System.Drawing.Size(420, 32);
            this.lblTieuDeTrang.TabIndex = 0;
            this.lblTieuDeTrang.Text = "Bán hàng";
            this.lblTieuDeTrang.BackColor = System.Drawing.Color.Transparent;
            this.lblTieuDeTrang.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTieuDeTrang.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblTieuDeTrang.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblGio
            //
            this.lblGio.Name = "lblGio";
            this.lblGio.AutoSize = false;
            this.lblGio.Location = new System.Drawing.Point(818, 22);
            this.lblGio.Size = new System.Drawing.Size(280, 22);
            this.lblGio.TabIndex = 0;
            this.lblGio.Text = "";
            this.lblGio.BackColor = System.Drawing.Color.Transparent;
            this.lblGio.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblGio.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblGio.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblGio.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            //
            // lblThongBao
            //
            this.lblThongBao.Name = "lblThongBao";
            this.lblThongBao.AutoSize = false;
            this.lblThongBao.Location = new System.Drawing.Point(440, 20);
            this.lblThongBao.Size = new System.Drawing.Size(360, 26);
            this.lblThongBao.TabIndex = 0;
            this.lblThongBao.Text = "";
            this.lblThongBao.BackColor = System.Drawing.Color.Transparent;
            this.lblThongBao.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblThongBao.ForeColor = System.Drawing.Color.FromArgb(179, 0, 0);
            this.lblThongBao.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblThongBao.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblThongBao.Cursor = System.Windows.Forms.Cursors.Hand;
            //
            // pnlSidebar
            //
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(179, 0, 0);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Size = new System.Drawing.Size(248, 768);
            this.pnlSidebar.TabIndex = 0;
            this.pnlSidebar.Controls.Add(this.pnlLogo);
            this.pnlSidebar.Controls.Add(this.nmBanHang);
            this.pnlSidebar.Controls.Add(this.nmOnline);
            this.pnlSidebar.Controls.Add(this.nmDonHang);
            this.pnlSidebar.Controls.Add(this.nmLichSu);
            this.pnlSidebar.Controls.Add(this.pnlNguoiDung);
            //
            // pnlLogo
            //
            this.pnlLogo.Name = "pnlLogo";
            this.pnlLogo.BackColor = System.Drawing.Color.FromArgb(179, 0, 0);
            this.pnlLogo.Location = new System.Drawing.Point(0, 0);
            this.pnlLogo.Size = new System.Drawing.Size(248, 100);
            this.pnlLogo.TabIndex = 0;
            //
            // nmBanHang
            //
            this.nmBanHang.Name = "nmBanHang";
            this.nmBanHang.BieuTuong = HighlandsBanHang.Forms.BieuTuong.BanHang;
            this.nmBanHang.Location = new System.Drawing.Point(14, 118);
            this.nmBanHang.Size = new System.Drawing.Size(220, 46);
            this.nmBanHang.TabIndex = 1;
            this.nmBanHang.Text = "Bán hàng";
            this.nmBanHang.BackColor = System.Drawing.Color.FromArgb(179, 0, 0);
            this.nmBanHang.Click += new System.EventHandler(this.nmBanHang_Click);
            //
            // nmOnline
            //
            this.nmOnline.Name = "nmOnline";
            this.nmOnline.BieuTuong = HighlandsBanHang.Forms.BieuTuong.Online;
            this.nmOnline.Location = new System.Drawing.Point(14, 170);
            this.nmOnline.Size = new System.Drawing.Size(220, 46);
            this.nmOnline.TabIndex = 2;
            this.nmOnline.Text = "Đơn online";
            this.nmOnline.BackColor = System.Drawing.Color.FromArgb(179, 0, 0);
            this.nmOnline.Click += new System.EventHandler(this.nmOnline_Click);
            //
            // nmDonHang
            //
            this.nmDonHang.Name = "nmDonHang";
            this.nmDonHang.BieuTuong = HighlandsBanHang.Forms.BieuTuong.DonHang;
            this.nmDonHang.Location = new System.Drawing.Point(14, 222);
            this.nmDonHang.Size = new System.Drawing.Size(220, 46);
            this.nmDonHang.TabIndex = 3;
            this.nmDonHang.Text = "Quản lý đơn hàng";
            this.nmDonHang.BackColor = System.Drawing.Color.FromArgb(179, 0, 0);
            this.nmDonHang.Click += new System.EventHandler(this.nmDonHang_Click);
            //
            // nmLichSu
            //
            this.nmLichSu.Name = "nmLichSu";
            this.nmLichSu.BieuTuong = HighlandsBanHang.Forms.BieuTuong.LichSu;
            this.nmLichSu.Location = new System.Drawing.Point(14, 274);
            this.nmLichSu.Size = new System.Drawing.Size(220, 46);
            this.nmLichSu.TabIndex = 4;
            this.nmLichSu.Text = "Lịch sử giao dịch";
            this.nmLichSu.BackColor = System.Drawing.Color.FromArgb(179, 0, 0);
            this.nmLichSu.Click += new System.EventHandler(this.nmLichSu_Click);
            //
            // pnlNguoiDung
            //
            this.pnlNguoiDung.Name = "pnlNguoiDung";
            this.pnlNguoiDung.BackColor = System.Drawing.Color.FromArgb(179, 0, 0);
            this.pnlNguoiDung.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlNguoiDung.Location = new System.Drawing.Point(0, 616);
            this.pnlNguoiDung.Size = new System.Drawing.Size(248, 152);
            this.pnlNguoiDung.TabIndex = 5;
            this.pnlNguoiDung.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlNguoiDung.Controls.Add(this.lblTenNv);
            this.pnlNguoiDung.Controls.Add(this.lblVaiTro);
            this.pnlNguoiDung.Controls.Add(this.nmDangXuat);
            this.pnlNguoiDung.Click += new System.EventHandler(this.TheNguoiDung_Click);
            //
            // lblTenNv
            //
            this.lblTenNv.Name = "lblTenNv";
            this.lblTenNv.AutoSize = false;
            this.lblTenNv.Location = new System.Drawing.Point(68, 16);
            this.lblTenNv.Size = new System.Drawing.Size(168, 22);
            this.lblTenNv.TabIndex = 0;
            this.lblTenNv.Text = "";
            this.lblTenNv.BackColor = System.Drawing.Color.Transparent;
            this.lblTenNv.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTenNv.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.lblTenNv.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTenNv.Cursor = System.Windows.Forms.Cursors.Hand;
            //
            // lblVaiTro
            //
            this.lblVaiTro.Name = "lblVaiTro";
            this.lblVaiTro.AutoSize = false;
            this.lblVaiTro.Location = new System.Drawing.Point(68, 40);
            this.lblVaiTro.Size = new System.Drawing.Size(168, 20);
            this.lblVaiTro.TabIndex = 0;
            this.lblVaiTro.Text = "";
            this.lblVaiTro.BackColor = System.Drawing.Color.Transparent;
            this.lblVaiTro.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblVaiTro.ForeColor = System.Drawing.Color.FromArgb(254, 202, 202);
            this.lblVaiTro.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblVaiTro.Cursor = System.Windows.Forms.Cursors.Hand;
            //
            // nmDangXuat
            //
            this.nmDangXuat.Name = "nmDangXuat";
            this.nmDangXuat.BieuTuong = HighlandsBanHang.Forms.BieuTuong.DangXuat;
            this.nmDangXuat.Location = new System.Drawing.Point(14, 88);
            this.nmDangXuat.Size = new System.Drawing.Size(220, 46);
            this.nmDangXuat.TabIndex = 0;
            this.nmDangXuat.Text = "Đăng xuất";
            this.nmDangXuat.BackColor = System.Drawing.Color.FromArgb(179, 0, 0);
            this.nmDangXuat.Click += new System.EventHandler(this.nmDangXuat_Click);
            //
            // tmrGio
            //
            this.tmrGio.Enabled = true;
            this.tmrGio.Interval = 1000;
            this.tmrGio.Tick += new System.EventHandler(this.tmrGio_Tick);
            //
            // tmrOnline
            //
            this.tmrOnline.Enabled = false;
            this.tmrOnline.Interval = 8000;
            this.tmrOnline.Tick += new System.EventHandler(this.tmrOnline_Tick);
            //
            // ctxTaiKhoan
            //
            this.ctxTaiKhoan.Name = "ctxTaiKhoan";
            this.ctxTaiKhoan.ShowImageMargin = false;
            this.ctxTaiKhoan.Size = new System.Drawing.Size(180, 70);
            this.ctxTaiKhoan.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miDoiMatKhau,
            this.miNhanVien});
            //
            // miDoiMatKhau
            //
            this.miDoiMatKhau.Name = "miDoiMatKhau";
            this.miDoiMatKhau.Text = "Đổi mật khẩu";
            this.miDoiMatKhau.Click += new System.EventHandler(this.miDoiMatKhau_Click);
            //
            // miNhanVien
            //
            this.miNhanVien.Name = "miNhanVien";
            this.miNhanVien.Text = "Quản lý nhân viên";
            this.miNhanVien.Click += new System.EventHandler(this.miNhanVien_Click);
            //
            // FormKhung
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.ClientSize = new System.Drawing.Size(1366, 768);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FormKhung";
            this.Text = "Highlands Coffee - Bán hàng";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.MinimumSize = new System.Drawing.Size(1280, 720);
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.KeyPreview = true;
            this.Controls.Add(this.pnlNoiDung);
            this.Controls.Add(this.pnlSidebar);
            this.Load += new System.EventHandler(this.FormKhung_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormKhung_FormClosing);
            this.pnlNoiDung.ResumeLayout(false);
            this.pnlNoiDung.PerformLayout();
            this.pnlDau.ResumeLayout(false);
            this.pnlDau.PerformLayout();
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.pnlNguoiDung.ResumeLayout(false);
            this.pnlNguoiDung.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlNoiDung;
        private System.Windows.Forms.Panel pnlTrang;
        private System.Windows.Forms.Panel pnlDau;
        private System.Windows.Forms.Label lblTieuDeTrang;
        private System.Windows.Forms.Label lblGio;
        private System.Windows.Forms.Label lblThongBao;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlLogo;
        private NutMenu nmBanHang;
        private NutMenu nmOnline;
        private NutMenu nmDonHang;
        private NutMenu nmLichSu;
        private System.Windows.Forms.Panel pnlNguoiDung;
        private System.Windows.Forms.Label lblTenNv;
        private System.Windows.Forms.Label lblVaiTro;
        private NutMenu nmDangXuat;
        private System.Windows.Forms.Timer tmrGio;
        private System.Windows.Forms.Timer tmrOnline;
        private System.Windows.Forms.ContextMenuStrip ctxTaiKhoan;
        private System.Windows.Forms.ToolStripMenuItem miDoiMatKhau;
        private System.Windows.Forms.ToolStripMenuItem miNhanVien;
    }
}
