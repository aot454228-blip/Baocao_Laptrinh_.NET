using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace HighlandsWinForms.Forms
{
    // Các control tự vẽ. Sau khi Build, chúng xuất hiện trong Toolbox (mục "HighlandsWinForms Components")
    // và kéo thả vào form như control thường.

    // Thẻ trắng bo góc (class "card" trong CSS)
    public class CardPanel : Panel
    {
        [DefaultValue(12)]
        public int BanKinh { get; set; } = 12;

        public CardPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent != null ? Parent.BackColor : SystemColors.Control);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath p = Theme.BoGoc(new Rectangle(0, 0, Width - 1, Height - 1), BanKinh))
            using (SolidBrush b = new SolidBrush(BackColor))
            using (Pen pen = new Pen(Theme.Vien))
            {
                e.Graphics.FillPath(b, p);
                e.Graphics.DrawPath(pen, p);
            }
            base.OnPaint(e);
        }
    }

    // Biến Panel thường thành "thẻ trắng bo góc" khi chạy app.
    // Designer dùng Panel chuẩn nên luôn hiện đủ control bên trong.
    public static class TheBoGoc
    {
        public static void Ap(Panel p, int banKinh)
        {
            typeof(Control).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                ?.SetValue(p, true);
            p.Paint += delegate (object s, PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.Clear(p.Parent != null ? p.Parent.BackColor : SystemColors.Control);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath gp = Theme.BoGoc(new Rectangle(0, 0, p.Width - 1, p.Height - 1), banKinh))
                using (SolidBrush b = new SolidBrush(p.BackColor))
                using (Pen pen = new Pen(Theme.Vien))
                {
                    g.FillPath(b, gp);
                    g.DrawPath(pen, gp);
                }
            };
            p.Resize += delegate { p.Invalidate(); };
        }
    }

    public enum KieuNut { Thuong, Chinh, Pill, PillChon, Menu, MenuChon }

    // Nút: Chinh = nút đỏ (btn primary), Thuong = nút trắng viền xám, Pill = nhãn tab,
    // Menu/MenuChon = mục menu ở sidebar
    // Biến Button thường thành nút Highlands (bo góc, đổi màu khi rê chuột) khi chạy app.
    // Trong Design view đây vẫn là Button chuẩn nên bấm chọn/sửa Text bình thường.
    public static class NutKieu
    {
        private class Trang { public KieuNut Kieu; public bool Hover; }
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Button, Trang> bang =
            new System.Runtime.CompilerServices.ConditionalWeakTable<Button, Trang>();

        public static void Ap(Button b, KieuNut kieu)
        {
            Trang t;
            if (!bang.TryGetValue(b, out t))
            {
                t = new Trang();
                bang.Add(b, t);
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.Cursor = Cursors.Hand;
                b.UseVisualStyleBackColor = false;
                typeof(Control).GetProperty("DoubleBuffered",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                    ?.SetValue(b, true);
                b.MouseEnter += delegate { t.Hover = true; b.Invalidate(); };
                b.MouseLeave += delegate { t.Hover = false; b.Invalidate(); };
                b.Paint += delegate (object s, PaintEventArgs e) { Ve(b, t, e.Graphics); };
            }
            t.Kieu = kieu;
            b.Invalidate();
        }

        // Panel trong suốt không phải là màu nền thực tế để xóa vùng vẽ.
        // Tìm nền đục gần nhất để các góc bo không bị đen khi vẽ đệm.
        internal static Color MauNenThuc(Control nut)
        {
            for (Control cha = nut.Parent; cha != null; cha = cha.Parent)
            {
                Color mau = cha.BackColor;
                if (!mau.IsEmpty && mau.A == 255) return mau;
            }
            return SystemColors.Control;
        }

        private static void Ve(Button b, Trang t, Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(MauNenThuc(b));

            Color nen, vien, chu;
            bool dam = false, traiMenu = false;
            int banKinh = 8;
            Color xam = Color.FromArgb(243, 244, 246);

            switch (t.Kieu)
            {
                case KieuNut.Chinh:
                    nen = t.Hover ? Theme.BrandDark : Theme.Brand; vien = nen; chu = Color.White; dam = true; break;
                case KieuNut.Pill:
                    nen = t.Hover ? xam : Color.White; vien = Theme.VienNut; chu = Theme.Chu; banKinh = b.Height / 2; break;
                case KieuNut.PillChon:
                    nen = Theme.Brand; vien = Theme.Brand; chu = Color.White; banKinh = b.Height / 2; break;
                case KieuNut.Menu:
                    nen = t.Hover ? xam : Color.Empty; vien = Color.Empty; chu = Color.FromArgb(55, 65, 81);
                    traiMenu = true; banKinh = 10; break;
                case KieuNut.MenuChon:
                    nen = Theme.Brand; vien = Color.Empty; chu = Color.White; traiMenu = true; banKinh = 10; break;
                default:
                    nen = t.Hover ? xam : Color.White; vien = Theme.VienNut; chu = Theme.Chu; break;
            }
            if (!b.Enabled) chu = Color.FromArgb(156, 163, 175);

            Rectangle r = new Rectangle(0, 0, b.Width - 1, b.Height - 1);
            using (GraphicsPath p = Theme.BoGoc(r, banKinh))
            {
                if (!nen.IsEmpty)
                {
                    using (SolidBrush br = new SolidBrush(nen)) g.FillPath(br, p);
                }
                if (!vien.IsEmpty)
                {
                    using (Pen pen = new Pen(vien)) g.DrawPath(pen, p);
                }
            }

            TextFormatFlags f = TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis;
            Rectangle rt = b.ClientRectangle;
            if (traiMenu)
            {
                f |= TextFormatFlags.Left;
                rt = new Rectangle(14, 0, b.Width - 14, b.Height);
            }
            else
            {
                f |= TextFormatFlags.HorizontalCenter;
            }
            using (Font ft = new Font(b.Font, dam ? FontStyle.Bold : FontStyle.Regular))
            {
                TextRenderer.DrawText(g, b.Text, ft, rt, chu, f);
            }
        }
    }

    public class NutBam : Button
    {
        private bool hover;
        private KieuNut kieu = KieuNut.Thuong;

        [DefaultValue(KieuNut.Thuong)]
        public KieuNut Kieu
        {
            get { return kieu; }
            set { kieu = value; Invalidate(); }
        }

        public NutBam()
        {
            DoubleBuffered = true;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            UseVisualStyleBackColor = false;
        }

        protected override bool ShowFocusCues { get { return false; } }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(NutKieu.MauNenThuc(this));

            Color nen, vien, chu;
            bool dam = false, traiMenu = false;
            int banKinh = 8;
            Color xam = Color.FromArgb(243, 244, 246);

            switch (kieu)
            {
                case KieuNut.Chinh:
                    nen = hover ? Theme.BrandDark : Theme.Brand; vien = nen; chu = Color.White; dam = true; break;
                case KieuNut.Pill:
                    nen = hover ? xam : Color.White; vien = Theme.VienNut; chu = Theme.Chu; banKinh = Height / 2; break;
                case KieuNut.PillChon:
                    nen = Theme.Brand; vien = Theme.Brand; chu = Color.White; banKinh = Height / 2; break;
                case KieuNut.Menu:
                    nen = hover ? xam : Color.Empty; vien = Color.Empty; chu = Color.FromArgb(55, 65, 81);
                    traiMenu = true; banKinh = 10; break;
                case KieuNut.MenuChon:
                    nen = Theme.Brand; vien = Color.Empty; chu = Color.White; traiMenu = true; banKinh = 10; break;
                default:
                    nen = hover ? xam : Color.White; vien = Theme.VienNut; chu = Theme.Chu; break;
            }
            if (!Enabled) chu = Color.FromArgb(156, 163, 175);

            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath p = Theme.BoGoc(r, banKinh))
            {
                if (!nen.IsEmpty)
                {
                    using (SolidBrush b = new SolidBrush(nen)) g.FillPath(b, p);
                }
                if (!vien.IsEmpty)
                {
                    using (Pen pen = new Pen(vien)) g.DrawPath(pen, p);
                }
            }

            TextFormatFlags f = TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis;
            Rectangle rt = ClientRectangle;
            if (traiMenu)
            {
                f |= TextFormatFlags.Left;
                rt = new Rectangle(14, 0, Width - 14, Height);
            }
            else
            {
                f |= TextFormatFlags.HorizontalCenter;
            }
            using (Font ft = new Font(Font, dam ? FontStyle.Bold : FontStyle.Regular))
            {
                TextRenderer.DrawText(g, Text, ft, rt, chu, f);
            }
        }
    }

    // Thanh thông báo xanh/đỏ phía trên (div#msg trong CSS). Gọi Hien("...", true/false)
    public class ThanhThongBao : Panel
    {
        private readonly Label lbl = new Label();
        private readonly System.Windows.Forms.Timer tm = new System.Windows.Forms.Timer();

        public ThanhThongBao()
        {
            Height = 52;
            Visible = false;
            BackColor = Color.Transparent;
            lbl.Dock = DockStyle.Top;
            lbl.Height = 38;
            lbl.Padding = new Padding(14, 0, 0, 0);
            lbl.TextAlign = ContentAlignment.MiddleLeft;
            lbl.UseMnemonic = false;
            Controls.Add(lbl);
            tm.Interval = 3000;
            tm.Tick += (s, e) => An();
        }

        public void Hien(string noiDung, bool thanhCong)
        {
            lbl.BackColor = thanhCong ? Color.FromArgb(220, 252, 231) : Color.FromArgb(254, 226, 226);
            lbl.ForeColor = thanhCong ? Color.FromArgb(21, 128, 61) : Theme.Err;
            lbl.Text = noiDung;
            Visible = true;
            tm.Stop();
            if (thanhCong) tm.Start();
        }

        public void An()
        {
            tm.Stop();
            Visible = false;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) tm.Dispose();
            base.Dispose(disposing);
        }
    }

    // Ô xem trước ảnh (class "thumb"): gán DuongDan thì tự hiện ảnh
    public class KhungAnh : Control
    {
        private string duongDan = "";

        [DefaultValue("")]
        public string DuongDan
        {
            get { return duongDan; }
            set { duongDan = value ?? ""; Invalidate(); }
        }

        public KhungAnh()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            Size = new Size(48, 48);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent != null ? Parent.BackColor : Color.White);
            Theme.VeThumb(e.Graphics, new Rectangle(0, 0, Width - 1, Height - 1), duongDan, this);
        }
    }
}
