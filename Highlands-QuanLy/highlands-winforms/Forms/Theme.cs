using System.Drawing.Drawing2D;
using System.Globalization;

namespace HighlandsWinForms.Forms
{
    // Màu sắc + các hàm vẽ dùng chung, lấy theo admin.css của bản Java
    public static class Theme
    {
        public static readonly Color Brand = Color.FromArgb(179, 0, 0);       // #b30000
        public static readonly Color BrandDark = Color.FromArgb(143, 0, 0);   // #8f0000
        public static readonly Color Topbar = Color.FromArgb(166, 25, 46);    // #a6192e
        public static readonly Color Nen = Color.FromArgb(244, 245, 247);     // #f4f5f7
        public static readonly Color Vien = Color.FromArgb(236, 238, 241);    // #eceef1
        public static readonly Color VienNut = Color.FromArgb(209, 213, 219); // #d1d5db
        public static readonly Color Muted = Color.FromArgb(107, 114, 128);   // #6b7280
        public static readonly Color Chu = Color.FromArgb(17, 24, 39);        // #111827
        public static readonly Color Ok = Color.FromArgb(22, 163, 74);        // #16a34a
        public static readonly Color Err = Color.FromArgb(220, 38, 38);       // #dc2626
        public static readonly Color Xanh = Color.FromArgb(37, 99, 235);      // #2563eb

        // Tạo khi cần (không tạo ngay lúc nạp class) để Design view không lỗi khi vẽ NutBam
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

        // Ảnh lưu trong DB dạng "/images/sp-1.jpg". Tìm theo thứ tự:
        //   1) đường dẫn file đầy đủ   2) thư mục chạy + wwwroot   3) tải từ địa chỉ dưới đây (bản Java đang chạy)
        public static string DiaChiAnh = "http://localhost:8080";

        // Màu badge danh mục (giống mảng MAU trong san-pham.html)
        public static readonly Color[][] MauDanhMuc =
        {
            new[] { Color.FromArgb(219, 234, 254), Color.FromArgb(29, 78, 216) },
            new[] { Color.FromArgb(254, 243, 199), Color.FromArgb(180, 83, 9) },
            new[] { Color.FromArgb(220, 252, 231), Color.FromArgb(21, 128, 61) },
            new[] { Color.FromArgb(252, 231, 243), Color.FromArgb(190, 24, 93) },
            new[] { Color.FromArgb(237, 233, 254), Color.FromArgb(109, 40, 217) },
            new[] { Color.FromArgb(207, 250, 254), Color.FromArgb(14, 116, 144) },
        };

        // ===== Định dạng =====
        public static string Tien(object v)
        {
            if (v == null || v == DBNull.Value) return "-";
            return Convert.ToDecimal(v).ToString("N0", Vi) + "đ";
        }

        public static string So(object v)
        {
            if (v == null || v == DBNull.Value) return "0";
            return Convert.ToDecimal(v).ToString("N0", Vi);
        }

        // ===== Hình học =====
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

        public static void VeChamTron(Graphics g, Rectangle r, Color nen, Color chu, string chuVe, float coChu)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (SolidBrush b = new SolidBrush(nen))
            {
                g.FillEllipse(b, r);
            }
            using (Font f = new Font("Segoe UI", coChu, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, chuVe, f, r, chu,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
        }

        // ===== Badge (viên thuốc) =====
        public static void VeBadge(Graphics g, Rectangle o, string chuVe, Color nen, Color chu, bool giua)
        {
            using (Font f = new Font("Segoe UI", 7.5f, FontStyle.Bold))
            {
                Size s = TextRenderer.MeasureText(g, chuVe, f, new Size(1000, 100),
                    TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
                int w = s.Width + 20, h = 22;
                int x = giua ? o.X + (o.Width - w) / 2 : o.X + 8;
                int y = o.Y + (o.Height - h) / 2;
                Rectangle rr = new Rectangle(x, y, w, h);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath p = BoGoc(rr, h / 2))
                using (SolidBrush b = new SolidBrush(nen))
                {
                    g.FillPath(b, p);
                }
                TextRenderer.DrawText(g, chuVe, f, rr, chu,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                    | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            }
        }

        // ===== Icon sửa / xóa (vẽ theo path SVG của bản Java) =====
        // i = 0: sửa, i = 1: xóa
        public static Rectangle RectIcon(Rectangle o, int i)
        {
            int s = 16, gap = 14;
            int x0 = o.X + (o.Width - (s * 2 + gap)) / 2;
            return new Rectangle(x0 + i * (s + gap), o.Y + (o.Height - s) / 2, s, s);
        }

        public static void VeIconSua(Graphics g, Rectangle r)
        {
            GraphicsState st = g.Save();
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TranslateTransform(r.X, r.Y);
            float k = r.Width / 24f;
            g.ScaleTransform(k, k);
            using (Pen p = new Pen(Xanh, 2f))
            {
                p.LineJoin = LineJoin.Round;
                p.StartCap = LineCap.Round;
                p.EndCap = LineCap.Round;
                g.DrawLine(p, 12, 20, 21, 20);
                g.DrawPolygon(p, new PointF[]
                {
                    new PointF(16.5f, 3.5f), new PointF(19.5f, 6.5f), new PointF(7f, 19f),
                    new PointF(3f, 20f), new PointF(4f, 16f)
                });
            }
            g.Restore(st);
        }

        public static void VeIconXoa(Graphics g, Rectangle r)
        {
            GraphicsState st = g.Save();
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TranslateTransform(r.X, r.Y);
            float k = r.Width / 24f;
            g.ScaleTransform(k, k);
            using (Pen p = new Pen(Err, 2f))
            {
                p.LineJoin = LineJoin.Round;
                p.StartCap = LineCap.Round;
                p.EndCap = LineCap.Round;
                g.DrawLine(p, 3, 6, 21, 6);
                g.DrawLines(p, new PointF[] { new PointF(8, 6), new PointF(8, 4), new PointF(16, 4), new PointF(16, 6) });
                g.DrawLines(p, new PointF[] { new PointF(19, 6), new PointF(18, 20), new PointF(6, 20), new PointF(5, 6) });
            }
            g.Restore(st);
        }

        // ===== Ảnh thu nhỏ: hiện ảnh theo đường dẫn trong DB, không có thì "Chưa có ảnh" =====
        public static void VeThumb(Graphics g, Rectangle r, string url, Control ve)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath p = BoGoc(r, 8))
            {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(243, 244, 246)))
                {
                    g.FillPath(b, p);
                }
                Image im = LayAnh(url, ve);
                if (im != null)
                {
                    GraphicsState st = g.Save();
                    g.SetClip(p);
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    float k = Math.Max(r.Width / (float)im.Width, r.Height / (float)im.Height);
                    float w = im.Width * k, h = im.Height * k;
                    g.DrawImage(im, r.X + (r.Width - w) / 2, r.Y + (r.Height - h) / 2, w, h);
                    g.Restore(st);
                }
                else
                {
                    using (Font f = new Font("Segoe UI", 6.5f))
                    {
                        TextRenderer.DrawText(g, "Chưa có ảnh", f, r, Color.FromArgb(156, 163, 175),
                            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                            | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
                    }
                }
            }
        }

        private static readonly Dictionary<string, Image> boNho = new Dictionary<string, Image>();
        private static readonly HashSet<string> dangTai = new HashSet<string>();
        private static HttpClient httpClient;
        private static HttpClient http
        {
            get { return httpClient ?? (httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(3) }); }
        }

        // Trả về ảnh nếu đã có trong bộ nhớ; nếu chưa thì tải nền rồi vẽ lại control "ve"
        public static Image LayAnh(string url, Control ve)
        {
            if (string.IsNullOrWhiteSpace(url)) return null;
            url = url.Trim();
            lock (boNho)
            {
                Image co;
                if (boNho.TryGetValue(url, out co)) return co;
                if (!dangTai.Add(url)) return null;
            }
            Task.Run(() =>
            {
                Image kq = null;
                try { kq = TaiAnh(url); } catch { }
                lock (boNho)
                {
                    boNho[url] = kq;
                    dangTai.Remove(url);
                }
                if (kq != null && ve != null && !ve.IsDisposed && ve.IsHandleCreated)
                {
                    try { ve.BeginInvoke(new Action(() => ve.Invalidate())); } catch { }
                }
            });
            return null;
        }

        private static Image TaiAnh(string url)
        {
            byte[] data = null;
            if (url.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
                || url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                data = http.GetByteArrayAsync(url).GetAwaiter().GetResult();
            }
            else
            {
                if (File.Exists(url))
                {
                    data = File.ReadAllBytes(url);
                }
                else
                {
                    string tuongDoi = url.TrimStart('/', '\\').Replace('/', Path.DirectorySeparatorChar);
                    string[] thuMuc = { AppContext.BaseDirectory, Path.Combine(AppContext.BaseDirectory, "wwwroot") };
                    foreach (string t in thuMuc)
                    {
                        string f = Path.Combine(t, tuongDoi);
                        if (File.Exists(f)) { data = File.ReadAllBytes(f); break; }
                    }
                    if (data == null)
                    {
                        data = http.GetByteArrayAsync(DiaChiAnh.TrimEnd('/') + "/" + url.TrimStart('/')).GetAwaiter().GetResult();
                    }
                }
            }
            using (MemoryStream ms = new MemoryStream(data))
            using (Image goc = Image.FromStream(ms))
            {
                return new Bitmap(goc);
            }
        }

        // ===== Kiểu bảng giống thẻ bảng trong admin.css =====
        // Kiểu bảng đã nằm trong Designer (kéo thả/chỉnh trong Design view được).
        // Hàm này chỉ gắn phần vẽ đường kẻ dưới tiêu đề, là thứ Designer không làm được.
        public static void GanVeTieuDe(DataGridView g)
        {
            g.AutoGenerateColumns = false;
            g.CellPainting -= VeTieuDeBang;
            g.CellPainting += VeTieuDeBang;
        }

        // Giữ kiểu tiêu đề cũ, nhưng dùng header thật khi chạy để luôn khớp cột khi cuộn.
        // Các Label trong Designer vẫn được giữ để chỉnh tên cột như trước.
        public static void GanTieuDe(DataGridView g, Panel pnl)
        {
            g.AutoGenerateColumns = false;
            foreach (Control c in pnl.Controls)
            {
                if (c is not Label l || l.Tag is not string ten || !g.Columns.Contains(ten)) continue;
                DataGridViewColumn col = g.Columns[ten];
                col.HeaderText = l.Text;
                l.TextChanged += (s, e) => col.HeaderText = l.Text;
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
                // Cho phép cuộn ngang thay vì ép chữ trong cột quá hẹp.
                string mau = col.Name switch
                {
                    "colBatDau" or "colKetThuc" or "colNgay" => "2026-12-31",
                    "colGiam" or "colGia" or "colTien" or "colToiThieu" or "colDoanhThu" => "999.999.999 đ",
                    _ => col.HeaderText
                };
                if (col.AutoSizeMode != DataGridViewAutoSizeColumnMode.None)
                {
                    int can = TextRenderer.MeasureText(mau, g.Font).Width + g.DefaultCellStyle.Padding.Horizontal + 6;
                    int dau = TextRenderer.MeasureText(col.HeaderText, g.ColumnHeadersDefaultCellStyle.Font).Width
                        + g.ColumnHeadersDefaultCellStyle.Padding.Horizontal + 6;
                    col.MinimumWidth = Math.Max(col.MinimumWidth, Math.Max(can, dau));
                }
            }
            g.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            g.ColumnHeadersHeight = Math.Max(42, pnl.Height);
            g.ColumnHeadersVisible = true;
            g.ShowCellToolTips = true;
            pnl.Visible = false;
            GanVeTieuDe(g);
        }

        public static void KieuBang(DataGridView g, int chieuCaoDong)
        {
            g.AutoGenerateColumns = false;
            g.BorderStyle = BorderStyle.None;
            g.BackgroundColor = Color.White;
            g.EnableHeadersVisualStyles = false;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.GridColor = Vien;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 42;
            g.RowHeadersVisible = false;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.ReadOnly = true;
            g.MultiSelect = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.RowTemplate.Height = chieuCaoDong;

            DataGridViewCellStyle h = g.ColumnHeadersDefaultCellStyle;
            h.BackColor = Color.White;
            h.ForeColor = Muted;
            h.SelectionBackColor = Color.White;
            h.SelectionForeColor = Muted;
            h.Font = new Font("Segoe UI", 7.5f, FontStyle.Bold);
            h.Alignment = DataGridViewContentAlignment.MiddleLeft;
            h.Padding = new Padding(8, 0, 8, 0);

            DataGridViewCellStyle d = g.DefaultCellStyle;
            d.BackColor = Color.White;
            d.ForeColor = Chu;
            d.SelectionBackColor = Color.FromArgb(254, 242, 242);
            d.SelectionForeColor = Chu;
            d.Font = new Font("Segoe UI", 9.75f);
            d.Padding = new Padding(8, 0, 8, 0);

            // đường kẻ dưới hàng tiêu đề
            g.CellPainting -= VeTieuDeBang;
            g.CellPainting += VeTieuDeBang;
        }

        private static void VeTieuDeBang(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex != -1) return;
            e.Paint(e.ClipBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.Border);
            using (Pen p = new Pen(Vien))
            {
                e.Graphics.DrawLine(p, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1);
            }
            e.Handled = true;
        }

        // Căn giữa / phải cho cả tiêu đề và ô
        public static void CanCot(DataGridViewColumn c, DataGridViewContentAlignment kieu)
        {
            c.DefaultCellStyle.Alignment = kieu;
            c.HeaderCell.Style.Alignment = kieu;
        }
    }
}
