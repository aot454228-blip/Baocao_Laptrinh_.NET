using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using HighlandsBanHang.Models;

namespace HighlandsBanHang.Forms
{
    public enum KieuNut { Thuong, Chinh, Nguy, Pill, PillChon }

    // Nút bo góc tự vẽ, có sẵn vài kiểu màu; kéo từ Toolbox rồi chọn Kieu trong Properties
    public class NutBam : Button
    {
        private KieuNut kieu = KieuNut.Thuong;
        private bool hover, nhan;

        [DefaultValue(KieuNut.Thuong)]
        [Category("Appearance")]
        public KieuNut Kieu
        {
            get { return kieu; }
            set { kieu = value; CapNhat(); Invalidate(); }
        }

        public NutBam()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            Cursor = Cursors.Hand;
            UseVisualStyleBackColor = false;
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            Size = new Size(96, 34);
            CapNhat();
        }

        private void CapNhat()
        {
            FlatAppearance.BorderSize = 1;
            switch (kieu)
            {
                case KieuNut.Chinh:
                case KieuNut.PillChon:
                    BackColor = Theme.Brand; ForeColor = Color.White;
                    FlatAppearance.BorderColor = Theme.Brand;
                    FlatAppearance.MouseOverBackColor = Theme.BrandDark;
                    FlatAppearance.MouseDownBackColor = Color.FromArgb(110, 0, 0);
                    break;
                case KieuNut.Nguy:
                    BackColor = Color.White; ForeColor = Theme.Err;
                    FlatAppearance.BorderColor = Color.FromArgb(252, 165, 165);
                    FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 242, 242);
                    FlatAppearance.MouseDownBackColor = Color.FromArgb(254, 226, 226);
                    break;
                default:
                    BackColor = Color.White; ForeColor = Theme.Chu;
                    FlatAppearance.BorderColor = Theme.VienNut;
                    FlatAppearance.MouseOverBackColor = Color.FromArgb(249, 250, 251);
                    FlatAppearance.MouseDownBackColor = Theme.Vien;
                    break;
            }
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; nhan = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { nhan = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { nhan = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

        protected override void OnPaint(PaintEventArgs pe)
        {
            Graphics g = pe.Graphics;
            g.Clear(Parent != null ? Parent.BackColor : SystemColors.Control);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color nen = BackColor, vien = FlatAppearance.BorderColor, chu = ForeColor;
            if (!Enabled)
            {
                nen = Color.FromArgb(243, 244, 246); vien = Theme.Vien; chu = Color.FromArgb(156, 163, 175);
            }
            else if (nhan) nen = FlatAppearance.MouseDownBackColor;
            else if (hover) nen = FlatAppearance.MouseOverBackColor;

            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            int bk = (kieu == KieuNut.Pill || kieu == KieuNut.PillChon) ? r.Height / 2 : 8;
            using (GraphicsPath p = Theme.BoGoc(r, bk))
            using (SolidBrush b = new SolidBrush(nen))
            using (Pen pen = new Pen(vien))
            {
                g.FillPath(b, p);
                g.DrawPath(pen, p);
            }
            TextRenderer.DrawText(g, Text, Font, new Rectangle(0, 0, Width, Height), chu,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
        }
    }

    public enum BieuTuong { BanHang, Online, DonHang, LichSu, DangXuat, GioHang, CaNhan, DanhGia }

    // Mục menu ở sidebar: biểu tượng vẽ tay, trạng thái đang chọn, huy hiệu số đếm (ví dụ số đơn online chờ xác nhận)
    public class NutMenu : Control
    {
        private bool chon, hover, nhan;
        private int soDem;
        private BieuTuong bieuTuong;

        [DefaultValue(false)]
        public bool Chon
        {
            get { return chon; }
            set { chon = value; Invalidate(); }
        }

        [DefaultValue(0)]
        public int SoDem
        {
            get { return soDem; }
            set { soDem = value; Invalidate(); }
        }

        [DefaultValue(BieuTuong.BanHang)]
        public BieuTuong BieuTuong
        {
            get { return bieuTuong; }
            set { bieuTuong = value; Invalidate(); }
        }

        public NutMenu()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            Size = new Size(220, 46);
            Cursor = Cursors.Hand;
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            ForeColor = Color.White;
            TabStop = true;
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; nhan = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { nhan = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { nhan = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

        protected override bool IsInputKey(Keys keyData)
        {
            return keyData == Keys.Enter || base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
            {
                e.Handled = true;
                OnClick(EventArgs.Empty);
            }
            base.OnKeyDown(e);
        }

        protected override void OnPaint(PaintEventArgs pe)
        {
            Graphics g = pe.Graphics;
            g.Clear(Parent != null ? Parent.BackColor : Theme.Brand);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle r = new Rectangle(0, 2, Width - 1, Height - 5);
            if (chon || hover || nhan)
            {
                int alpha = chon ? 255 : (nhan ? 60 : 36);
                using (GraphicsPath p = Theme.BoGoc(r, 10))
                using (SolidBrush b = new SolidBrush(chon ? Color.White : Color.FromArgb(alpha, 255, 255, 255)))
                {
                    g.FillPath(b, p);
                }
            }

            Color mau = !Enabled ? Color.FromArgb(200, 150, 150) : (chon ? Theme.Brand : Color.White);
            VeBieuTuong(g, new Rectangle(16, (Height - 22) / 2, 22, 22), mau);
            Rectangle rt = new Rectangle(52, 0, Width - 52 - (soDem > 0 ? 44 : 10), Height);
            TextRenderer.DrawText(g, Text, Font, rt, mau,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);

            if (soDem > 0)
            {
                string s = soDem > 99 ? "99+" : soDem.ToString();
                Rectangle rb = new Rectangle(Width - 40, (Height - 22) / 2, 28, 22);
                using (GraphicsPath p = Theme.BoGoc(rb, 11))
                using (SolidBrush b = new SolidBrush(chon ? Theme.Brand : Color.White))
                {
                    g.FillPath(b, p);
                }
                using (Font f = new Font("Segoe UI", 8.5f, FontStyle.Bold))
                {
                    TextRenderer.DrawText(g, s, f, rb, chon ? Color.White : Theme.Brand,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }
            }
            if (Focused && ShowFocusCues)
            {
                using (Pen p = new Pen(Color.FromArgb(180, 255, 255, 255)) { DashStyle = DashStyle.Dot })
                {
                    g.DrawRectangle(p, 2, 4, Width - 6, Height - 9);
                }
            }
        }

        private void VeBieuTuong(Graphics g, Rectangle r, Color mau)
        {
            using (Pen p = new Pen(mau, 1.9f))
            using (SolidBrush b = new SolidBrush(mau))
            {
                p.StartCap = p.EndCap = LineCap.Round;
                p.LineJoin = LineJoin.Round;
                float x = r.X, y = r.Y, w = r.Width, h = r.Height;
                switch (bieuTuong)
                {
                    case BieuTuong.BanHang: // ly cà phê
                        g.DrawPolygon(p, new PointF[] { new PointF(x + 3, y + 7), new PointF(x + w - 5, y + 7), new PointF(x + w - 8, y + h - 3), new PointF(x + 6, y + h - 3) });
                        g.DrawArc(p, x + w - 8, y + 9, 7, 7, -90, 180);
                        g.DrawLine(p, x + 7, y + 1, x + 7, y + 4);
                        g.DrawLine(p, x + 12, y + 1, x + 12, y + 4);
                        break;
                    case BieuTuong.Online: // quả cầu
                        g.DrawEllipse(p, x + 2, y + 2, w - 4, h - 4);
                        g.DrawEllipse(p, x + w / 2 - 4, y + 2, 8, h - 4);
                        g.DrawLine(p, x + 2, y + h / 2, x + w - 2, y + h / 2);
                        break;
                    case BieuTuong.DonHang: // tờ phiếu
                        g.DrawRectangle(p, x + 4, y + 2, w - 8, h - 4);
                        g.DrawLine(p, x + 8, y + 8, x + w - 8, y + 8);
                        g.DrawLine(p, x + 8, y + 12, x + w - 8, y + 12);
                        g.DrawLine(p, x + 8, y + 16, x + w - 12, y + 16);
                        break;
                    case BieuTuong.LichSu: // đồng hồ
                        g.DrawEllipse(p, x + 2, y + 2, w - 4, h - 4);
                        g.DrawLine(p, x + w / 2, y + 6, x + w / 2, y + h / 2);
                        g.DrawLine(p, x + w / 2, y + h / 2, x + w - 7, y + h / 2 + 3);
                        break;
                    case BieuTuong.GioHang: // giỏ hàng
                        g.DrawLines(p, new PointF[] { new PointF(x+1,y+3), new PointF(x+5,y+3), new PointF(x+8,y+14), new PointF(x+17,y+14), new PointF(x+20,y+6), new PointF(x+6,y+6) });
                        g.DrawEllipse(p,x+8,y+17,3,3);
                        g.DrawEllipse(p,x+16,y+17,3,3);
                        break;
                    case BieuTuong.CaNhan: // hồ sơ cá nhân
                        g.DrawEllipse(p,x+7,y+2,8,8);
                        g.DrawArc(p,x+3,y+11,16,14,180,180);
                        break;
                    case BieuTuong.DanhGia: // ngôi sao đánh giá
                        var sao = new PointF[10];
                        for(int i=0;i<10;i++)
                        {
                            double a=-Math.PI/2+i*Math.PI/5;
                            float radius=i%2==0?9f:4f;
                            sao[i]=new PointF(x+w/2+(float)Math.Cos(a)*radius,y+h/2+(float)Math.Sin(a)*radius);
                        }
                        g.DrawPolygon(p,sao);
                        break;
                    case BieuTuong.DangXuat: // cửa + mũi tên
                        g.DrawLines(p, new PointF[] { new PointF(x + 9, y + 3), new PointF(x + 3, y + 3), new PointF(x + 3, y + h - 3), new PointF(x + 9, y + h - 3) });
                        g.DrawLine(p, x + 8, y + h / 2, x + w - 3, y + h / 2);
                        g.DrawLines(p, new PointF[] { new PointF(x + w - 8, y + h / 2 - 5), new PointF(x + w - 3, y + h / 2), new PointF(x + w - 8, y + h / 2 + 5) });
                        break;
                }
            }
        }
    }

    // Ô bo góc có viền: đặt TextBox (BorderStyle = None) vào trong
    public class OBo : Panel
    {
        private int banKinh = 10;

        [DefaultValue(10)]
        public int BanKinh
        {
            get { return banKinh; }
            set { banKinh = value; DatVung(); Invalidate(); }
        }

        public OBo()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            DatVung();
        }

        private void DatVung()
        {
            if (Width < 4 || Height < 4) return;
            using (GraphicsPath p = Theme.BoGoc(new Rectangle(0, 0, Width, Height), banKinh))
            {
                Region = new Region(p);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath p = Theme.BoGoc(new Rectangle(0, 0, Width - 1, Height - 1), banKinh))
            using (Pen pen = new Pen(ContainsFocus ? Theme.Brand : Theme.VienNut))
            {
                e.Graphics.DrawPath(pen, p);
            }
        }

        protected override void OnControlAdded(ControlEventArgs e)
        {
            base.OnControlAdded(e);
            e.Control.GotFocus += (s, x) => Invalidate();
            e.Control.LostFocus += (s, x) => Invalidate();
        }
    }

    // Thẻ sản phẩm (ảnh + tên + giá). Bấm vào thẻ = sự kiện Click.
    public class TheSanPham : Control
    {
        private SanPham sanPham;
        private Image anh;
        private bool hover;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public SanPham SanPham
        {
            get { return sanPham; }
            set
            {
                sanPham = value;
                anh = null;
                Invalidate();
                if (sanPham != null) NapAnh();
            }
        }

        public TheSanPham()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            Size = new Size(212, 244);
            Cursor = Cursors.Hand;
            Font = new Font("Segoe UI", 9.5f);
            TabStop = true;
        }

        private async void NapAnh()
        {
            SanPham dang = sanPham;
            string path = dang == null ? null : dang.HinhAnh;
            Image tam = AnhLoader.TrongBoNho(path);
            if (tam == null && !string.IsNullOrWhiteSpace(path))
            {
                try { tam = await AnhLoader.LayAsync(path); }
                catch { tam = null; }
            }
            if (IsDisposed || sanPham != dang) return;
            anh = tam;
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

        protected override bool IsInputKey(Keys keyData)
        {
            return keyData == Keys.Enter || base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
            {
                e.Handled = true;
                OnClick(EventArgs.Empty);
            }
            base.OnKeyDown(e);
        }

        protected override void OnPaint(PaintEventArgs pe)
        {
            Graphics g = pe.Graphics;
            g.Clear(Parent != null ? Parent.BackColor : Theme.Nen);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle r = new Rectangle(3, 3, Width - 8, Height - 10);
            // bóng đổ mềm (3 lớp)
            for (int i = 3; i >= 1; i--)
            {
                Rectangle rs = new Rectangle(r.X - i + 1, r.Y + (hover ? 5 : 3) - i + 2, r.Width + 2 * i - 2, r.Height + 2 * i - 2);
                using (GraphicsPath ps = Theme.BoGoc(rs, 16 + i))
                using (SolidBrush b = new SolidBrush(Color.FromArgb(hover ? 14 : 8, 60, 30, 10)))
                {
                    g.FillPath(b, ps);
                }
            }
            GraphicsPath the = Theme.BoGoc(r, 16);
            using (SolidBrush b = new SolidBrush(Color.White))
            {
                g.FillPath(b, the);
            }

            // ảnh tràn viền phía trên
            Rectangle ra = new Rectangle(r.X, r.Y, r.Width, Math.Max(80, r.Height - 106));
            GraphicsState st = g.Save();
            g.SetClip(the, CombineMode.Intersect);
            g.SetClip(ra, CombineMode.Intersect);
            if (anh != null)
            {
                float tl = Math.Max((float)ra.Width / anh.Width, (float)ra.Height / anh.Height);
                int w = (int)(anh.Width * tl), h = (int)(anh.Height * tl);
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(anh, ra.X + (ra.Width - w) / 2, ra.Y + (ra.Height - h) / 2, w, h);
            }
            else
            {
                using (LinearGradientBrush lb = new LinearGradientBrush(ra,
                    Color.FromArgb(240, 226, 210), Color.FromArgb(252, 245, 236), 70f))
                {
                    g.FillRectangle(lb, ra);
                }
                string chuDau = (sanPham != null && !string.IsNullOrEmpty(sanPham.Ten)) ? sanPham.Ten.Substring(0, 1).ToUpper() : "?";
                using (Font f = new Font("Segoe UI", 34f, FontStyle.Bold))
                {
                    TextRenderer.DrawText(g, chuDau, f, ra, Color.FromArgb(214, 190, 165),
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }
            }
            g.Restore(st);

            using (Pen pen = new Pen(hover || Focused ? Theme.Brand : Theme.Vien, hover || Focused ? 2f : 1f))
            {
                g.DrawPath(pen, the);
            }
            the.Dispose();

            if (sanPham == null) return;

            // nhãn danh mục
            if (!string.IsNullOrEmpty(sanPham.DanhMuc))
            {
                using (Font f = new Font("Segoe UI", 8f, FontStyle.Bold))
                {
                    Size sz = TextRenderer.MeasureText(g, sanPham.DanhMuc, f, new Size(200, 20),
                        TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
                    Rectangle rbg = new Rectangle(ra.X + 10, ra.Y + 10, Math.Min(sz.Width + 16, ra.Width - 20), 22);
                    using (GraphicsPath pg = Theme.BoGoc(rbg, 11))
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(235, 255, 255, 255)))
                    {
                        g.FillPath(b, pg);
                    }
                    TextRenderer.DrawText(g, sanPham.DanhMuc, f, rbg, Theme.BrandDark,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding
                        | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
                }
            }

            Rectangle rt = new Rectangle(r.X + 14, ra.Bottom + 10, r.Width - 28, 40);
            using (Font f = new Font("Segoe UI", 10.5f, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, sanPham.Ten, f, rt, Theme.Chu,
                    TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.Left | TextFormatFlags.Top);
            }
            Rectangle rg = new Rectangle(r.X + 14, r.Bottom - 40, r.Width - 70, 28);
            using (Font f = new Font("Segoe UI", 12.5f, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, Theme.Tien(sanPham.Gia), f, rg, Theme.Brand,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            Rectangle rp = new Rectangle(r.Right - 48, r.Bottom - 46, 34, 34);
            using (SolidBrush b = new SolidBrush(hover ? Theme.BrandDark : Theme.Brand))
            using (Pen pw = new Pen(Color.White, 2.4f))
            {
                g.FillEllipse(b, rp);
                int cx = rp.X + rp.Width / 2, cy = rp.Y + rp.Height / 2;
                g.DrawLine(pw, cx - 7, cy, cx + 7, cy);
                g.DrawLine(pw, cx, cy - 7, cx, cy + 7);
            }
        }
    }
}
