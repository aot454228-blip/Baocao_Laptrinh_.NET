using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace HighlandsBanHang.Forms
{
    // Nạp ảnh sản phẩm (DB lưu dạng "/images/xxx.jpg"). Tìm theo thứ tự:
    //   1) đường dẫn file đầy đủ  2) <thư mục exe>\wwwroot\...  3) tải từ DiaChiAnh (bản Java đang chạy)
    // Chạy nền, có cache; ảnh lỗi chỉ thử một lần nên SQL/web tắt cũng không làm treo giao diện.
    public static class AnhLoader
    {
        public static string DiaChiAnh = "http://localhost:8080";

        private static readonly Dictionary<string, Image> boNho = new Dictionary<string, Image>();
        private static readonly HashSet<string> daLoi = new HashSet<string>();
        private static readonly SemaphoreSlim gioiHan = new SemaphoreSlim(4);
        private static HttpClient http;

        public static Image TrongBoNho(string duongDan)
        {
            if (string.IsNullOrWhiteSpace(duongDan)) return null;
            Image img;
            lock (boNho)
            {
                boNho.TryGetValue(duongDan, out img);
            }
            return img;
        }

        public static async Task<Image> LayAsync(string duongDan)
        {
            if (string.IsNullOrWhiteSpace(duongDan)) return null;
            Image co = TrongBoNho(duongDan);
            if (co != null) return co;
            lock (boNho)
            {
                if (daLoi.Contains(duongDan)) return null;
            }

            Image kq = null;
            await gioiHan.WaitAsync();
            try
            {
                kq = await Task.Run(() => DocTuDia(duongDan));
                if (kq == null) kq = await TaiTuMang(duongDan);
            }
            catch
            {
                kq = null;
            }
            finally
            {
                gioiHan.Release();
            }

            lock (boNho)
            {
                if (kq == null) daLoi.Add(duongDan);
                else boNho[duongDan] = kq;
            }
            return kq;
        }

        private static Image DocTuDia(string duongDan)
        {
            try
            {
                List<string> ungVien = new List<string>();
                string sach = duongDan.Trim();
                if (Path.IsPathRooted(sach) && !sach.StartsWith("/")) ungVien.Add(sach);
                string tuongDoi = sach.TrimStart('/', '\\').Replace('/', Path.DirectorySeparatorChar);
                if (!sach.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                {
                    ungVien.Add(Path.Combine(AppContext.BaseDirectory, "wwwroot", tuongDoi));
                    ungVien.Add(Path.Combine(AppContext.BaseDirectory, tuongDoi));
                }
                foreach (string f in ungVien)
                {
                    if (File.Exists(f)) return TuBytes(File.ReadAllBytes(f));
                }
            }
            catch
            {
            }
            return null;
        }

        private static async Task<Image> TaiTuMang(string duongDan)
        {
            string url;
            string sach = duongDan.Trim();
            if (sach.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || sach.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                url = sach;
            else if (string.IsNullOrWhiteSpace(DiaChiAnh))
                return null;
            else
                url = DiaChiAnh.TrimEnd('/') + "/" + sach.TrimStart('/');

            if (http == null)
            {
                http = new HttpClient();
                http.Timeout = TimeSpan.FromSeconds(3);
            }
            byte[] b = await http.GetByteArrayAsync(url);
            return TuBytes(b);
        }

        // Thu nhỏ về tối đa 240x240 cho nhẹ bộ nhớ
        private static Image TuBytes(byte[] b)
        {
            using (MemoryStream ms = new MemoryStream(b))
            using (Image goc = Image.FromStream(ms))
            {
                float tiLe = Math.Min(1f, Math.Min(240f / goc.Width, 240f / goc.Height));
                int w = Math.Max(1, (int)(goc.Width * tiLe));
                int h = Math.Max(1, (int)(goc.Height * tiLe));
                Bitmap bm = new Bitmap(w, h);
                using (Graphics g = Graphics.FromImage(bm))
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.DrawImage(goc, 0, 0, w, h);
                }
                return bm;
            }
        }
    }
}
