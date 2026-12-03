using Highlands.BUS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Media;
using System.Threading.Tasks;
using System.Windows.Forms;
using HighlandsBanHang.Data;
using HighlandsBanHang.Models;
using HighlandsBanHang.Services;

namespace HighlandsBanHang.Forms
{
    // Khung chính sau khi đăng nhập: sidebar (logo, 4 mục + đăng xuất, thẻ nhân viên) và vùng nội dung chứa các màn hình.
    // Mỗi màn hình là một Form có Designer.cs riêng, được nhúng vào pnlTrang (giữ nguyên trạng thái khi chuyển qua lại,
    // ví dụ giỏ hàng đang bán dở không mất khi xem đơn online).
    public partial class FormKhung : Form
    {
        private enum Trang { BanHang, Online, DonHang, LichSu, SanPham, KhuyenMai, ThongKe }

        private readonly Dictionary<Trang, Func<Form>> trangQuanLy = new Dictionary<Trang, Func<Form>>();
        private readonly Dictionary<Trang, NutMenu> menuQuanLy = new Dictionary<Trang, NutMenu>();

        private readonly Dictionary<Trang, Form> cacTrang = new Dictionary<Trang, Form>();
        private Trang? hienTai;
        private bool nhanDangXuat;
        private int soChoCu = -1;
        private bool dangKiemTra;
        private int demLoi;

        // true: người dùng chọn Đăng xuất (Program quay lại màn hình đăng nhập); false: đóng ứng dụng
        public bool YeuCauDangXuat
        {
            get { return nhanDangXuat; }
        }

        public FormKhung() : this(null, null, null) { }

        // Dùng chung khung và nghiệp vụ nhân viên; chỉ quản lý được gắn các trang riêng.
        public FormKhung(Func<Form> sanPham, Func<Form> khuyenMai, Func<Form> thongKe)
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            Icon = LogoHelper.BieuTuong;
            // Dùng đúng màu đỏ nhận diện của bản gốc, kể cả khi Designer bị đổi màu.
            pnlSidebar.BackColor = pnlLogo.BackColor = pnlNguoiDung.BackColor = Theme.Brand;
            foreach (Control menu in new Control[] { nmBanHang, nmOnline, nmDonHang, nmLichSu, nmDangXuat })
                menu.BackColor = Theme.Brand;

            NhanVien nv = PhienLamViec.HienTai;
            if (sanPham != null || khuyenMai != null || thongKe != null)
            {
                if (nv?.VaiTro != VaiTro.QuanLy)
                    throw new UnauthorizedAccessException("Chỉ quản lý được mở các chức năng quản lý.");
                if (sanPham == null || khuyenMai == null || thongKe == null)
                    throw new ArgumentException("Thiếu trang quản lý.");
                trangQuanLy.Add(Trang.SanPham, sanPham);
                trangQuanLy.Add(Trang.KhuyenMai, khuyenMai);
                trangQuanLy.Add(Trang.ThongKe, thongKe);
                Text = "Highlands Coffee - Quản lý";
                TaoMenuQuanLy();
            }
            lblTenNv.Text = nv != null ? nv.HoTen : "";
            lblVaiTro.Text = nv != null ? VaiTro.Ten(nv.VaiTro) + "  ▾" : "";
            lblTenNv.Click += TheNguoiDung_Click;
            lblVaiTro.Click += TheNguoiDung_Click;
            nmOnline.Visible = nv != null && nv.Co(Quyen.XuLyDonOnline);
            nmDonHang.Visible = nv != null && nv.Co(Quyen.XemDon);
            nmLichSu.Visible = nv != null && nv.Co(Quyen.XemDon);
            miNhanVien.Visible = nv != null && nv.Co(Quyen.QuanLyNhanVien);
            ctxTaiKhoan.Items.Insert(0, new ToolStripMenuItem("Thông tin cá nhân", null, (s, e) =>
            {
                var n = PhienLamViec.HienTai;
                if (n != null) UiHelper.ThongTin(this, "Họ tên: " + n.HoTen + "\nTên đăng nhập: " + n.TenDangNhap + "\nVai trò: " + VaiTro.Ten(n.VaiTro));
            }));
            if (!nmOnline.Visible)
            {
                // dồn các mục phía dưới lên cho khỏi hở
                nmDonHang.Top = nmOnline.Top;
                nmLichSu.Top = nmDonHang.Top + 52;
            }

            pnlLogo.Paint += (s, e) => LogoHelper.Ve(e.Graphics, new Rectangle(14, 7, Math.Max(1,pnlLogo.Width-28), Math.Max(1,pnlLogo.Height-14)), true);
            pnlNguoiDung.Paint += VeTheNguoiDung;
            pnlDau.Paint += (s, e) =>
            {
                using (Pen p = new Pen(Theme.Vien)) e.Graphics.DrawLine(p, 0, pnlDau.Height - 1, pnlDau.Width, pnlDau.Height - 1);
            };
            void FitHeader()
            {
                int pad=LayoutHelper.Px(pnlDau,20), gap=LayoutHelper.Px(pnlDau,12);
                int w=Math.Max(1,pnlDau.ClientSize.Width-2*pad-2*gap);
                int clock=Math.Min(LayoutHelper.Px(pnlDau,230),w/3);
                int notice=Math.Min(LayoutHelper.Px(pnlDau,310),w/3);
                int title=Math.Max(1,w-clock-notice);
                int h=pnlDau.ClientSize.Height;
                lblTieuDeTrang.SetBounds(pad,0,title,h);
                lblThongBao.SetBounds(pad+title+gap,0,notice,h);
                lblGio.SetBounds(pad+title+notice+2*gap,0,clock,h);
                lblTieuDeTrang.AutoEllipsis=lblThongBao.AutoEllipsis=lblGio.AutoEllipsis=true;
                lblTieuDeTrang.Anchor=lblThongBao.Anchor=lblGio.Anchor=AnchorStyles.Top|AnchorStyles.Left;
            }
            pnlDau.SizeChanged+=(s,e)=>FitHeader(); FitHeader();
            lblThongBao.Click += (s, e) => Mo(Trang.Online);
            tmrGio_Tick(null, EventArgs.Empty);
        }

        private void TaoMenuQuanLy()
        {
            // Logo và thẻ tài khoản luôn cố định, chỉ vùng menu cuộn khi màn hình thấp.
            var menu = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, AutoScroll = true, FlowDirection = FlowDirection.TopDown,
                WrapContents = false, BackColor = Theme.Brand, TabStop = false,
                Padding = new Padding(8, 6, 8, 6)
            };
            pnlSidebar.SuspendLayout();
            pnlLogo.Dock = DockStyle.Top;
            pnlSidebar.Controls.Add(menu);
            pnlSidebar.Controls.SetChildIndex(menu, 0);
            void TieuDe(string text)
            {
                menu.Controls.Add(new Label { Text = text, AutoSize = true,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(254, 202, 202),
                    Margin = new Padding(8, 10, 0, 2) });
            }
            void Them(Trang trang, string text, BieuTuong icon)
            {
                var nut = new NutMenu { Text = text, BieuTuong = icon, BackColor = Theme.Brand,
                    AccessibleName = text, AccessibleRole = AccessibleRole.PushButton };
                nut.Click += (s, e) => Mo(trang);
                menuQuanLy.Add(trang, nut);
                menu.Controls.Add(nut);
            }
            TieuDe("QUẢN LÝ");
            Them(Trang.ThongKe, "Thống kê", BieuTuong.LichSu);
            Them(Trang.SanPham, "Sản phẩm & Menu", BieuTuong.GioHang);
            Them(Trang.KhuyenMai, "Khuyến mãi", BieuTuong.DanhGia);
            TieuDe("NGHIỆP VỤ BÁN HÀNG");
            foreach (var nut in new[] { nmBanHang, nmOnline, nmDonHang, nmLichSu }) menu.Controls.Add(nut);
            bool fitting = false;
            void Fit()
            {
                if (fitting || menu.ClientSize.Width <= 0) return;
                fitting = true;
                try
                {
                    int gap = LayoutHelper.Px(menu, 8);
                    int width = Math.Max(1, menu.ClientSize.Width - 2 * gap - SystemInformation.VerticalScrollBarWidth - 4);
                    menu.Padding = new Padding(gap, 4, gap, 4);
                    foreach (Control control in menu.Controls)
                    {
                        if (control is NutMenu nut)
                        {
                            nut.Margin = new Padding(2, 1, 2, 1);
                            nut.Size = new Size(width, Math.Max(LayoutHelper.Px(menu, 42), nut.Font.Height + 14));
                        }
                        else if (control is Label label) label.MaximumSize = new Size(width, 0);
                    }
                }
                finally { fitting = false; }
            }
            menu.SizeChanged += (s, e) => Fit();
            menu.HandleCreated += (s, e) => Fit();
            pnlSidebar.ResumeLayout(true);
            Fit();
        }

        private void VeTheNguoiDung(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (Pen p = new Pen(Color.FromArgb(70, 255, 255, 255)))
            {
                g.DrawLine(p, 16, 0, pnlNguoiDung.Width - 16, 0);
            }
            Rectangle av = new Rectangle(16, 14, 44, 44);
            using (SolidBrush b = new SolidBrush(Color.White)) g.FillEllipse(b, av);
            string ten = lblTenNv.Text.Trim();
            string chu = ten.Length > 0 ? ten.Substring(ten.LastIndexOf(' ') + 1, 1).ToUpperInvariant() : "?";
            using (Font f = new Font("Segoe UI", 15f, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, chu, f, av, Theme.Brand,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
        }

        private void FormKhung_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            Mo(trangQuanLy.Count > 0 ? Trang.ThongKe : Trang.BanHang);
            KiemTraDonOnline();
            tmrOnline.Start();
        }

        // ================= CHUYỂN TRANG =================

        private Form TaoTrang(Trang t)
        {
            Form f;
            if (trangQuanLy.TryGetValue(t, out var factory))
            {
                if (PhienLamViec.HienTai?.VaiTro != VaiTro.QuanLy)
                    throw new UnauthorizedAccessException("Chỉ quản lý được mở trang này.");
                f = factory();
            }
            else switch (t)
            {
                case Trang.Online:
                    f = new FormDonOnline();
                    break;
                case Trang.DonHang:
                    FormQuanLyDon ql = new FormQuanLyDon();
                    ql.YeuCauMoDon += MoDonDeSua;
                    f = ql;
                    break;
                case Trang.LichSu:
                    f = new FormLichSuGiaoDich();
                    break;
                default:
                    f = new FormBanHang();
                    break;
            }
            f.TopLevel = false;
            f.FormBorderStyle = FormBorderStyle.None;
            f.Dock = DockStyle.Fill;
            pnlTrang.Controls.Add(f);
            return f;
        }

        private void Mo(Trang t)
        {
            if (trangQuanLy.ContainsKey(t) && PhienLamViec.HienTai?.VaiTro != VaiTro.QuanLy) return;
            // Làm mới trang quản lý mỗi lần quay lại (đơn bán mới, doanh thu, menu mới).
            // Các trang nhân viên vẫn giữ nguyên, đặc biệt là giỏ hàng bán dở.
            if (trangQuanLy.ContainsKey(t) && hienTai != t && cacTrang.TryGetValue(t, out var cu))
            {
                cacTrang.Remove(t);
                pnlTrang.Controls.Remove(cu);
                cu.Dispose();
            }
            Form f;
            bool moi = false;
            if (!cacTrang.TryGetValue(t, out f))
            {
                f = TaoTrang(t);
                cacTrang[t] = f;
                moi = true;
            }
            foreach (KeyValuePair<Trang, Form> kv in cacTrang)
            {
                if (kv.Key != t) kv.Value.Visible = false;
            }
            f.Visible = true;
            f.BringToFront();
            if (moi) f.Show();
            else if (hienTai != t)
            {
                ITrangNoiDung n = f as ITrangNoiDung;
                if (n != null) n.LamMoi();
            }
            hienTai = t;

            nmBanHang.Chon = t == Trang.BanHang;
            nmOnline.Chon = t == Trang.Online;
            nmDonHang.Chon = t == Trang.DonHang;
            nmLichSu.Chon = t == Trang.LichSu;
            foreach (var kv in menuQuanLy) kv.Value.Chon = kv.Key == t;
            switch (t)
            {
                case Trang.BanHang: lblTieuDeTrang.Text = "Bán hàng"; break;
                case Trang.Online: lblTieuDeTrang.Text = "Đơn online"; lblThongBao.Text = ""; break;
                case Trang.DonHang: lblTieuDeTrang.Text = "Quản lý đơn hàng"; break;
                case Trang.SanPham: lblTieuDeTrang.Text = "Sản phẩm & Menu"; break;
                case Trang.KhuyenMai: lblTieuDeTrang.Text = "Khuyến mãi"; break;
                case Trang.ThongKe: lblTieuDeTrang.Text = "Thống kê"; break;
                default: lblTieuDeTrang.Text = "Lịch sử giao dịch"; break;
            }
        }

        private void nmBanHang_Click(object sender, EventArgs e) { Mo(Trang.BanHang); }
        private void nmOnline_Click(object sender, EventArgs e) { Mo(Trang.Online); }
        private void nmDonHang_Click(object sender, EventArgs e) { Mo(Trang.DonHang); }
        private void nmLichSu_Click(object sender, EventArgs e) { Mo(Trang.LichSu); }

        // Từ Quản lý đơn hàng: mở đơn chưa thanh toán vào màn Bán hàng để sửa / thanh toán
        private void MoDonDeSua(long id)
        {
            Mo(Trang.BanHang);
            FormBanHang bh = cacTrang[Trang.BanHang] as FormBanHang;
            if (bh != null && !bh.NapDonDeSua(id)) Mo(Trang.DonHang);
        }

        // ================= PHÍM TẮT =================

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (hienTai != null && (keyData == Keys.F9 || keyData == Keys.F3))
            {
                ITrangNoiDung n = cacTrang[hienTai.Value] as ITrangNoiDung;
                if (n != null && n.XuLyPhim(keyData)) return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // ================= ĐỒNG HỒ / ĐƠN ONLINE =================

        private void tmrGio_Tick(object sender, EventArgs e)
        {
            lblGio.Text = DateTime.Now.ToString("HH:mm:ss  dd/MM/yyyy");
        }

        private async void tmrOnline_Tick(object sender, EventArgs e)
        {
            await KiemTraDonOnlineAsync();
        }

        private void KiemTraDonOnline()
        {
            var _ = KiemTraDonOnlineAsync();
        }

        // Cập nhật huy hiệu số đơn chờ xác nhận, báo khi có đơn mới, và kiểm tra tài khoản còn hợp lệ giữa ca
        private async Task KiemTraDonOnlineAsync()
        {
            if (dangKiemTra || IsDisposed || nhanDangXuat) return;
            dangKiemTra = true;
            try
            {
                NhanVien nv = PhienLamViec.HienTai;
                if (nv == null) return;
                bool conHoatDong = await Task.Run(() => NhanVienBUS.VanConHoatDong(nv.Id));
                if (IsDisposed || Disposing || nhanDangXuat || !ReferenceEquals(nv, PhienLamViec.HienTai)) return;
                if (!conHoatDong)
                {
                    tmrOnline.Stop();
                    UiHelper.ThongTin(this, "Tài khoản của bạn đã bị khóa hoặc không còn tồn tại. Vui lòng đăng nhập lại.");
                    nhanDangXuat = true;
                    Close();
                    return;
                }
                if (nv.Co(Quyen.XuLyDonOnline))
                {
                    int so = await Task.Run(() => DonHangBUS.DemChoXacNhan());
                    if (IsDisposed || Disposing || nhanDangXuat || !ReferenceEquals(nv, PhienLamViec.HienTai)) return;
                    nmOnline.SoDem = so;
                    if (soChoCu >= 0 && so > soChoCu && hienTai != Trang.Online)
                    {
                        lblThongBao.Text = "● Có đơn online mới (" + so + " chờ xác nhận)";
                        try { SystemSounds.Asterisk.Play(); } catch { }
                    }
                    soChoCu = so;
                }
                demLoi = 0;
            }
            catch
            {
                // mất kết nối tạm thời: bỏ qua, lần sau thử lại (báo nhẹ sau nhiều lần liên tiếp)
                demLoi++;
                if (demLoi == 3) lblThongBao.Text = "Mất kết nối cơ sở dữ liệu...";
            }
            finally
            {
                dangKiemTra = false;
            }
        }

        // ================= TÀI KHOẢN =================

        private void TheNguoiDung_Click(object sender, EventArgs e)
        {
            ctxTaiKhoan.Show(pnlNguoiDung, new Point(12, 0 - ctxTaiKhoan.Height - 4));
        }

        private void miDoiMatKhau_Click(object sender, EventArgs e)
        {
            using (FormDoiMatKhau f = new FormDoiMatKhau(PhienLamViec.HienTai, null))
            {
                if (f.ShowDialog(this) == DialogResult.OK) UiHelper.ThongTin(this, "Đã đổi mật khẩu.");
            }
        }

        private void miNhanVien_Click(object sender, EventArgs e)
        {
            if (!PhienLamViec.Co(Quyen.QuanLyNhanVien)) return;
            using (FormNhanVien f = new FormNhanVien())
            {
                f.ShowDialog(this);
            }
        }

        // ================= ĐĂNG XUẤT / ĐÓNG =================

        private bool ChoPhepRoiTatCa(string lyDo)
        {
            foreach (Form f in cacTrang.Values)
            {
                ITrangNoiDung n = f as ITrangNoiDung;
                if (n != null && !n.ChoPhepRoi(lyDo)) return false;
            }
            return true;
        }

        private void nmDangXuat_Click(object sender, EventArgs e)
        {
            if (!ChoPhepRoiTatCa("Đăng xuất")) return;
            if (!UiHelper.Hoi(this, "Đăng xuất khỏi tài khoản " + PhienLamViec.HienTai.HoTen + "?")) return;
            nhanDangXuat = true;
            Close();
        }

        private void FormKhung_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (nhanDangXuat) { tmrOnline.Stop(); return; }
            if (e.CloseReason == CloseReason.UserClosing)
            {
                if (!ChoPhepRoiTatCa("Thoát") || !UiHelper.Hoi(this, "Thoát chương trình bán hàng?"))
                {
                    e.Cancel = true;
                    return;
                }
            }
            tmrOnline.Stop();
        }
    }
}
