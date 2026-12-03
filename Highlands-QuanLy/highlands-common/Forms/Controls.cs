using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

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
}
