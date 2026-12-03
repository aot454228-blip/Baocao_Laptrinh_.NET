using System;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace HighlandsBanHang.Forms
{
    public static class UiHelper
    {
        // "Cà Phê Sữa" -> "ca phe sua" (tìm kiếm không phân biệt dấu/hoa thường)
        public static string BoDau(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            string n = s.Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder();
            foreach (char c in n)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(c);
            }
            return sb.ToString().Replace('đ', 'd').Replace('Đ', 'D').ToLowerInvariant();
        }

        // Số nguyên từ chuỗi có dấu chấm/phẩy ngăn cách ("1.250.000" -> 1250000); rỗng/lỗi -> 0
        public static long DocTien(string s)
        {
            if (string.IsNullOrEmpty(s)) return 0;
            StringBuilder sb = new StringBuilder();
            foreach (char c in s)
            {
                if (c >= '0' && c <= '9') sb.Append(c);
            }
            if (sb.Length == 0 || sb.Length > 12) return 0;
            return long.Parse(sb.ToString());
        }

        [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        // Chữ gợi ý mờ trong ô nhập (EM_SETCUEBANNER). Không hỗ trợ thì bỏ qua.
        public static void GoiY(TextBox t, string chu)
        {
            Action dat = () =>
            {
                try { SendMessage(t.Handle, 0x1501, (IntPtr)1, chu); } catch { }
            };
            if (t.IsHandleCreated) dat(); else t.HandleCreated += (s, e) => dat();
        }

        // Cắt panel (và mọi control con) theo góc bo
        public static void BoGocPanel(Control c, int banKinh)
        {
            Action ap = () =>
            {
                if (c.Width < 4 || c.Height < 4) return;
                using (System.Drawing.Drawing2D.GraphicsPath p = Theme.BoGoc(new Rectangle(0, 0, c.Width, c.Height), banKinh))
                {
                    c.Region = new Region(p);
                }
            };
            c.SizeChanged += (s, e) => ap();
            ap();
        }

        public static void Loi(IWin32Window cha, string noiDung)
        {
            MessageBox.Show(cha, noiDung, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void ThongTin(IWin32Window cha, string noiDung)
        {
            MessageBox.Show(cha, noiDung, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static bool Hoi(IWin32Window cha, string noiDung)
        {
            return MessageBox.Show(cha, noiDung, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        // Kiểu bảng chung (header xám, dòng cao, không viền)
        public static void KieuBang(DataGridView g)
        {
            g.EnableHeadersVisualStyles = false;
            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.None;
            g.CellBorderStyle = DataGridViewCellBorderStyle.None;
            g.GridColor = Theme.Vien;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Theme.Muted;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.Muted;
            g.ColumnHeadersHeight = 32;
            g.DefaultCellStyle.Font = new Font("Segoe UI", 10f);
            g.DefaultCellStyle.ForeColor = Theme.Chu;
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(254, 226, 226);
            g.DefaultCellStyle.SelectionForeColor = Theme.Chu;
            g.DefaultCellStyle.Padding = new Padding(4, 4, 4, 4);
            g.RowTemplate.MinimumHeight = 44;
        }
    }
}
