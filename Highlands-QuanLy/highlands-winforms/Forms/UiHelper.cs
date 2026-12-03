using System.Globalization;

namespace HighlandsWinForms.Forms
{
    // Các hàm nhỏ dùng chung cho các form
    public static class UiHelper
    {
        public static void BaoLoi(Exception ex)
        {
            MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void ChuaChon()
        {
            MessageBox.Show("Vui lòng chọn một dòng trong bảng", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static bool XacNhanXoa()
        {
            return MessageBox.Show("Bạn có chắc muốn xóa?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        public static void DatTieuDe(DataGridView g, string cot, string tieuDe)
        {
            if (g.Columns.Contains(cot))
            {
                g.Columns[cot].HeaderText = tieuDe;
            }
        }

        public static void DinhDang(DataGridView g, string cot, string dinhDang)
        {
            if (g.Columns.Contains(cot))
            {
                g.Columns[cot].DefaultCellStyle.Format = dinhDang;
            }
        }


        // Báo lỗi ở một ô nhập: chỉ ghi chữ đỏ vào nhãn lỗi + đưa con trỏ về đúng ô đó (không hiện hộp thoại).
        // Luôn trả về false để dùng: return UiHelper.LoiO(...);
        public static bool LoiO(Control o, Label nhanLoi, string thongBao)
        {
            if (nhanLoi != null)
            {
                nhanLoi.Text = thongBao;
            }
            o.Focus();
            TextBox t = o as TextBox;
            if (t != null)
            {
                t.SelectAll();
            }
            return false;
        }

        // Giá trị ô trong bảng -> chuỗi ("" nếu NULL)
        public static string Chuoi(object v)
        {
            if (v == null || v == DBNull.Value)
            {
                return "";
            }
            return v.ToString();
        }

        // Ô nhập số nguyên: để trống = null, sai định dạng = báo lỗi
        public static long? DocSoNguyen(string s, string tenTruong)
        {
            s = s == null ? "" : s.Trim().Replace(".", "").Replace(",", "").Replace(" ", "");
            if (s == "")
            {
                return null;
            }
            long v;
            if (!long.TryParse(s, out v))
            {
                throw new Exception(tenTruong + " phải là số");
            }
            return v;
        }

        public static double? DocSoThuc(string s, string tenTruong)
        {
            s = s == null ? "" : s.Trim().Replace(",", ".");
            if (s == "")
            {
                return null;
            }
            double v;
            if (!double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out v))
            {
                throw new Exception(tenTruong + " phải là số");
            }
            return v;
        }

        // Đưa giá trị ngày từ bảng lên DateTimePicker (NULL = bỏ tick)
        public static void GanNgay(DateTimePicker d, object v)
        {
            if (v == null || v == DBNull.Value)
            {
                d.Checked = false;
            }
            else
            {
                d.Value = Convert.ToDateTime(v);
                d.Checked = true;
            }
        }
    }
}
