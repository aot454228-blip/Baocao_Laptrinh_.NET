using System;
using System.Drawing;
using System.IO;

using System.Windows.Forms;

namespace HighlandsBanHang.Forms
{
    // Logo nhúng: bản vector tái tạo theo mẫu chính thức; tùy chọn ảnh gốc riêng.
    // Đặt file vào thư mục chạy:  wwwroot\branding\logo-trang.png  (logo bản trắng/nền trong suốt, dùng trên nền đỏ)
    //                              wwwroot\branding\logo.png        (logo bản màu, dùng trên nền trắng)
    // Không phụ thuộc mạng hay cache cũ.
    public static class LogoHelper
    {
        private static Image logoTrang, logoMau;
        private static bool daNap;
        public const string NguonLogo = "https://help.highlandscoffee.com.vn/hc/theming_assets/01KPZ78970RCVEW3PTKYQ8X5KH";
        private static string LogoCache => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HighlandsCoffee", "branding", "logo.png");

        private static string LogoOverride => Path.Combine(Path.GetDirectoryName(LogoCache), "logo-official-v2.png");
        private static string LogoPack => Path.Combine(AppContext.BaseDirectory, "wwwroot", "branding", "logo-official.png");
        private static bool CoAnhThay => File.Exists(LogoOverride) || File.Exists(LogoPack);
        private static Icon bieuTuong;
        public static Icon BieuTuong
        {
            get { if (bieuTuong == null) { using (var stream = typeof(LogoHelper).Assembly.GetManifestResourceStream("Highlands.Brand.Icon")) { if (stream != null) using (var icon = new Icon(stream)) bieuTuong = (Icon)icon.Clone(); } } return bieuTuong; }
        }

        // Import a real image selected by the user. Keep it on this machine even when offline.
        public static bool ChonLogo(IWin32Window owner)
        {
            using (var dialog = new OpenFileDialog { Title = "Chọn ảnh logo Highlands Coffee", Filter = "Ảnh logo|*.png;*.jpg;*.jpeg;*.bmp|Tất cả file|*.*", CheckFileExists = true })
            {
                if (dialog.ShowDialog(owner) != DialogResult.OK) return false;
                using (var source = Image.FromFile(dialog.FileName))
                using (var bitmap = new Bitmap(source))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(LogoOverride));
                    bitmap.Save(LogoOverride, System.Drawing.Imaging.ImageFormat.Png);
                }
                daNap = false;
                Nap();
                return true;
            }
        }

        // Nạp tài nguyên nhúng khi khởi động; không yêu cầu mạng.
        public static void ChuanBi()
        {
            Nap();
        }

        private static void Nap()
        {
            if (daNap) return;
            daNap = true;
            logoTrang?.Dispose(); logoMau?.Dispose();
            logoTrang = CoAnhThay ? null : Doc("logo-trang.png");
            logoMau = Doc("logo.png");
            if (logoMau == null) logoMau = Doc("logo.png", false);
            if (logoTrang == null && logoMau == null) logoTrang = Doc("logo-trang.png", false);
        }

        private static Image Doc(string ten, bool dungAnhThay = true)
        {
            try
            {
                string f = ten == "logo.png" && dungAnhThay ? (File.Exists(LogoOverride) ? LogoOverride : LogoPack) : null;
                using (Stream ms = f != null && File.Exists(f) ? new MemoryStream(File.ReadAllBytes(f)) : typeof(LogoHelper).Assembly.GetManifestResourceStream(ten == "logo.png" ? "Highlands.Brand.Color" : "Highlands.Brand.White"))
                {
                    if (ms == null) return null;
                    using (Image g = Image.FromStream(ms))
                {
                    return new Bitmap(g);
                }
                }
            }
            catch
            {
                return null;
            }
        }

        public static bool CoLogo
        {
            get { Nap(); return logoTrang != null || logoMau != null; }
        }

        // Vẽ logo vừa khít vào khung r (giữ tỉ lệ). nenDo = true: dùng bản trắng; chưa có bản trắng thì đặt bản màu lên một nền trắng bo tròn.
        public static void Ve(Graphics g, Rectangle r, bool nenDo)
        {
            if (r.Width <= 0 || r.Height <= 0) return;
            Nap();
            Image img = nenDo ? (logoTrang ?? logoMau) : (logoMau ?? logoTrang);
            if (img == null)
            {
                Color mau = nenDo ? Color.White : Theme.Brand;
                float co = Math.Max(10f, r.Height * 0.34f);
                using (Font f0 = new Font("Georgia", co, FontStyle.Bold))
                {
                    float w0 = g.MeasureString("HIGHLANDS", f0).Width;
                    if (w0 > r.Width) co = co * r.Width / w0 * 0.92f;
                }
                using (Font f = new Font("Georgia", co, FontStyle.Bold))
                {
                    System.Windows.Forms.TextRenderer.DrawText(g, "HIGHLANDS", f, new Rectangle(r.X, r.Y, r.Width, r.Height / 2 + 4), mau,
                        System.Windows.Forms.TextFormatFlags.Left | System.Windows.Forms.TextFormatFlags.Bottom | System.Windows.Forms.TextFormatFlags.NoPadding);
                }
                using (Font f = new Font("Segoe UI", Math.Max(8f, r.Height * 0.2f), FontStyle.Bold))
                {
                    System.Windows.Forms.TextRenderer.DrawText(g, "COFFEE", f, new Rectangle(r.X + 2, r.Y + r.Height / 2 + 2, r.Width, r.Height / 2),
                        mau, System.Windows.Forms.TextFormatFlags.Left | System.Windows.Forms.TextFormatFlags.Top | System.Windows.Forms.TextFormatFlags.NoPadding);
                }
                return;
            }

            bool datTrenNenTrang = nenDo && logoTrang == null;
            float tl = Math.Min((float)r.Width / img.Width, (float)r.Height / img.Height);
            int w = Math.Max(1,(int)(img.Width * tl)), h = Math.Max(1,(int)(img.Height * tl));
            Rectangle d = new Rectangle(r.X + (r.Width - w) / 2, r.Y + (r.Height - h) / 2, w, h);
            if (datTrenNenTrang)
            {
                Rectangle plate = Rectangle.Inflate(d, 10, 8);
                using (System.Drawing.Drawing2D.GraphicsPath p = Theme.BoGoc(plate, 10))
                using (SolidBrush b = new SolidBrush(Color.White))
                {
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    g.FillPath(b, p);
                }
            }
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            g.DrawImage(img, d);
        }
    }
}
