using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;

namespace HighlandsBanHang.Forms
{
    // Màu sắc dùng chung (cùng bảng màu với phần Quản lý)
    public static class Theme
    {
        public static readonly Color Brand = Color.FromArgb(179, 0, 0);   // đỏ Highlands #B30000
        public static readonly Color BrandDark = Color.FromArgb(143, 0, 0);
        public static readonly Color Topbar = Color.FromArgb(166, 25, 46);
        public static readonly Color Nen = Color.FromArgb(244, 245, 247);
        public static readonly Color Vien = Color.FromArgb(236, 238, 241);
        public static readonly Color VienNut = Color.FromArgb(209, 213, 219);
        public static readonly Color Muted = Color.FromArgb(107, 114, 128);
        public static readonly Color Chu = Color.FromArgb(17, 24, 39);
        public static readonly Color Ok = Color.FromArgb(22, 163, 74);
        public static readonly Color Err = Color.FromArgb(220, 38, 38);

        private static CultureInfo vi;
        public static CultureInfo Vi
        {
            get
            {
                if (vi == null)
                {
                    try { vi = new CultureInfo("vi-VN"); }
                    catch { vi = CultureInfo.InvariantCulture; }
                }
                return vi;
            }
        }

        // Màu chữ/nhãn theo trạng thái đơn
        public static Color MauTrangThai(string ma)
        {
            switch (ma)
            {
                case "DA_THANH_TOAN":
                case "HOAN_THANH": return Color.FromArgb(22, 163, 74);
                case "CHO_XAC_NHAN":
                case "CHUA_THANH_TOAN": return Color.FromArgb(217, 119, 6);
                case "DA_XAC_NHAN": return Color.FromArgb(37, 99, 235);
                case "DA_HUY": return Color.FromArgb(120, 113, 108);
                default: return Chu;
            }
        }

        public static string Tien(long v)
        {
            return v.ToString("N0", Vi) + "đ";
        }

        public static GraphicsPath BoGoc(Rectangle r, int banKinh)
        {
            int d = Math.Max(1, Math.Min(banKinh * 2, Math.Min(r.Width, r.Height)));
            GraphicsPath p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }
}
