using System;
using System.Globalization;
using System.Text;
using Highlands.BUS;
using HighlandsBanHang.Models;

namespace HighlandsBanHang.Services
{
    // Dựng nội dung hóa đơn dạng chữ (khổ 40 ký tự, dùng font đều chữ khi hiển thị/in) từ đơn đã lưu trong DB.
    // Vì lấy từ DB nên in lần đầu và in lại luôn cho cùng một nội dung.
    public static class HoaDonBuilder
    {
        private const int Rong = 40;

        public static string Tao(DonBan d, bool inLai)
        {
            CultureInfo vi;
            try { vi = new CultureInfo("vi-VN"); }
            catch { vi = CultureInfo.InvariantCulture; }
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(Giua("HIGHLANDS COFFEE"));
            sb.AppendLine(Giua("HÓA ĐƠN BÁN HÀNG"));
            if (inLai) sb.AppendLine(Giua("(BẢN IN LẠI)"));
            sb.AppendLine(new string('-', Rong));
            sb.AppendLine("Số đơn : #" + d.Id + (d.LaOnline ? " (Online)" : ""));
            if (!string.IsNullOrEmpty(d.MaNgoai)) sb.AppendLine("Mã web : " + d.MaNgoai);
            DateTime tg = d.NgayThanhToan ?? d.NgayTao;
            sb.AppendLine("Ngày   : " + tg.ToString("dd/MM/yyyy HH:mm"));
            string thu = !string.IsNullOrEmpty(d.TenNhanVienThu) ? d.TenNhanVienThu : d.TenNhanVien;
            if (!string.IsNullOrWhiteSpace(thu)) sb.AppendLine("Thu ngân: " + thu.Trim());
            if (d.LaOnline)
            {
                if (!string.IsNullOrWhiteSpace(d.TenKhach)) sb.AppendLine("Khách  : " + d.TenKhach.Trim());
                if (!string.IsNullOrWhiteSpace(d.SoDienThoai)) sb.AppendLine("SĐT    : " + d.SoDienThoai.Trim());
            }
            sb.AppendLine(new string('-', Rong));

            foreach (DongDon x in d.Dong)
            {
                sb.AppendLine(x.TenSanPham);
                string mo = x.MoTa();
                if (mo.Length > 0) sb.AppendLine("  " + mo);
                sb.AppendLine(Hai("  " + x.SoLuong + " x " + x.DonGia.ToString("N0", vi), x.ThanhTien.ToString("N0", vi)));
            }

            sb.AppendLine(new string('-', Rong));
            sb.AppendLine(Hai("Tạm tính", d.TamTinh.ToString("N0", vi)));
            if (d.GiamGia > 0)
            {
                string ten = string.IsNullOrEmpty(d.TenKhuyenMai) ? "Khuyến mãi" : d.TenKhuyenMai;
                sb.AppendLine(Hai("Giảm (" + ten + ")", "-" + d.GiamGia.ToString("N0", vi)));
            }
            sb.AppendLine(Hai("TỔNG CỘNG", d.TongTien.ToString("N0", vi) + "đ"));
            sb.AppendLine(new string('-', Rong));
            if (d.DaThuTien)
            {
                sb.AppendLine("Thanh toán: " + DonHangBUS.TenPhuongThuc(d.PhuongThuc));
                if (d.PhuongThuc == DonHangBUS.TienMat && d.TienKhachDua != null)
                {
                    sb.AppendLine(Hai("Khách đưa", d.TienKhachDua.Value.ToString("N0", vi)));
                    sb.AppendLine(Hai("Tiền thừa", (d.TienThoi ?? 0).ToString("N0", vi)));
                }
            }
            else
            {
                sb.AppendLine("Trạng thái: " + TrangThai.Ten(d.TrangThai) + " (chưa thu tiền)");
            }
            sb.AppendLine(new string('-', Rong));
            sb.AppendLine(Giua("Cảm ơn quý khách!"));
            return sb.ToString();
        }

        private static string Giua(string s)
        {
            int le = Math.Max(0, (Rong - s.Length) / 2);
            return new string(' ', le) + s;
        }

        private static string Hai(string trai, string phai)
        {
            int cho = Rong - trai.Length - phai.Length;
            if (cho < 1)
            {
                int cat = Math.Max(0, Rong - phai.Length - 1);
                if (trai.Length > cat) trai = trai.Substring(0, cat);
                cho = Math.Max(1, Rong - trai.Length - phai.Length);
            }
            return trai + new string(' ', cho) + phai;
        }
    }
}
