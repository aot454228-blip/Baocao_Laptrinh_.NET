namespace HighlandsWinForms.Forms
{
    // Khung chính: thanh đỏ trên cùng + sidebar trái + vùng nội dung (giống layout của bản Java)
    public partial class FormChinh : Form
    {
        private Form dangMo;

        public FormChinh()
        {
            InitializeComponent();
            if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime)
            {
                Icon = HighlandsBanHang.Forms.LogoHelper.BieuTuong;
                WindowState = FormWindowState.Maximized;
                lblTopbar.AutoEllipsis = true;
                Theme.DiaChiAnh = HighlandsBanHang.Data.Database.CauHinh.DiaChiAnh;
                lblMeTen.Text = "Quản lý";
                lblMeTen.AutoSize = false;
                lblMeTen.Size = new Size(Math.Max(1, pnlMe.ClientSize.Width - lblMeTen.Left - 8), Math.Max(lblMeTen.Font.Height + 2, lblMePhu.Top - lblMeTen.Top));
                lblMeTen.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                lblMeTen.AutoEllipsis = true;
                lblMeTen.UseMnemonic = false;
                lblMePhu.Text = "Quản lý cửa hàng";
                pnlDot.Visible = lblLogoTen.Visible = false;
                lblLogoPhu.Text = "QUẢN LÝ";
                lblLogoPhu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                lblLogoPhu.Location = new Point(pnlLogo.Width * 119 / 230, (pnlLogo.Height - lblLogoPhu.PreferredHeight) / 2);
                pnlLogo.Paint += (s,e) => HighlandsBanHang.Forms.LogoHelper.Ve(e.Graphics,new Rectangle(pnlLogo.Width * 14 / 230, pnlLogo.Height * 4 / 72, pnlLogo.Width * 100 / 230, pnlLogo.Height * 64 / 72),false);
            }
            NutKieu.Ap(btnMenuKhuyenMai, KieuNut.MenuChon);
            NutKieu.Ap(btnMenuSanPham, KieuNut.Menu);
            NutKieu.Ap(btnMenuThongKe, KieuNut.Menu);
        }

        private void FormChinh_Load(object sender, EventArgs e)
        {
            // Bản Java mở trang Khuyến mãi đầu tiên
            btnMenuKhuyenMai_Click(sender, e);
        }

        // Thay nội dung giữa, tô đỏ mục menu đang chọn, đổi tiêu đề thanh đỏ
        private void MoTrang(Form trang, string tieuDe, Button nutChon)
        {
            pnlNoiDung.SuspendLayout();
            if (dangMo != null)
            {
                pnlNoiDung.Controls.Remove(dangMo);
                dangMo.Dispose();
            }
            dangMo = trang;
            // Form nhúng vào panel: phải đặt TopLevel = false trước khi Add
            trang.TopLevel = false;
            trang.FormBorderStyle = FormBorderStyle.None;
            trang.Dock = DockStyle.Fill;
            pnlNoiDung.Controls.Add(trang);
            pnlNoiDung.ResumeLayout();
            trang.Show();

            lblTopbar.Text = tieuDe;
            NutKieu.Ap(btnMenuThongKe, btnMenuThongKe == nutChon ? KieuNut.MenuChon : KieuNut.Menu);
            NutKieu.Ap(btnMenuSanPham, btnMenuSanPham == nutChon ? KieuNut.MenuChon : KieuNut.Menu);
            NutKieu.Ap(btnMenuKhuyenMai, btnMenuKhuyenMai == nutChon ? KieuNut.MenuChon : KieuNut.Menu);
        }

        private void btnMenuThongKe_Click(object sender, EventArgs e)
        {
            MoTrang(new FormThongKe(), "Highlands - Thống kê", btnMenuThongKe);
        }

        private void btnMenuSanPham_Click(object sender, EventArgs e)
        {
            MoTrang(new FormQuanLySanPham(), "Highlands - Quản lý sản phẩm", btnMenuSanPham);
        }

        private void btnMenuKhuyenMai_Click(object sender, EventArgs e)
        {
            MoTrang(new FormQuanLyKhuyenMai(), "Highlands - Quản lý khuyến mãi", btnMenuKhuyenMai);
        }

        // ----- Vẽ các chi tiết nhỏ của sidebar -----
        private void pnlDot_Paint(object sender, PaintEventArgs e)
        {
            Theme.VeChamTron(e.Graphics, new Rectangle(0, 0, pnlDot.Width - 1, pnlDot.Height - 1),
                Theme.Brand, Color.White, "H", 10.5f);
        }

        private void pnlAvatar_Paint(object sender, PaintEventArgs e)
        {
            Theme.VeChamTron(e.Graphics, new Rectangle(0, 0, pnlAvatar.Width - 1, pnlAvatar.Height - 1),
                Color.FromArgb(253, 232, 232), Theme.Brand, "Q", 8.5f);
        }

        private void pnlMe_Paint(object sender, PaintEventArgs e)
        {
            using (Pen p = new Pen(Theme.Vien))
            {
                e.Graphics.DrawLine(p, 8, 0, pnlMe.Width - 8, 0);
            }
        }

        private void pnlSidebar_Paint(object sender, PaintEventArgs e)
        {
            using (Pen p = new Pen(Theme.Vien))
            {
                e.Graphics.DrawLine(p, pnlSidebar.Width - 1, 0, pnlSidebar.Width - 1, pnlSidebar.Height);
            }
        }
    }
}
