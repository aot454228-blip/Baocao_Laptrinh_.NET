using System;
using System.Collections.Generic;
using System.Text;

namespace HighlandsBanHang.Models
{
    public class DanhMuc
    {
        public long Id { get; set; }
        public string Ten { get; set; }
    }

    public class SanPham
    {
        public long Id { get; set; }
        public string Ten { get; set; }
        public long Gia { get; set; }
        public long DanhMucId { get; set; }
        public string DanhMuc { get; set; }
        public string HinhAnh { get; set; }
    }

    public class Topping
    {
        public long Id { get; set; }
        public string Ten { get; set; }
        public long Gia { get; set; }
        public string HinhAnh { get; set; }
    }

    public class KichCo
    {
        public long Id { get; set; }
        public string Ma { get; set; }
        public string Ten { get; set; }
        public long PhuThu { get; set; }
    }

    public class KhuyenMai
    {
        public const string PhanTram = "PHAN_TRAM";
        public const string GiamTien = "GIAM_TIEN";

        public long Id { get; set; }
        public string Ten { get; set; }
        public string Ma { get; set; }
        public string Loai { get; set; }
        public double PhanTramGiam { get; set; }
        public long? SoTienGiam { get; set; }
        public long? DonToiThieu { get; set; }

        public bool LaGiamTien
        {
            get { return string.Equals(Loai, GiamTien, StringComparison.OrdinalIgnoreCase); }
        }

        // Số tiền giảm cho đơn có tạm tính = tamTinh; 0 nếu chưa đủ đơn tối thiểu
        public long TinhGiam(long tamTinh)
        {
            if (tamTinh <= 0) return 0;
            if (DonToiThieu != null && tamTinh < DonToiThieu.Value) return 0;
            long giam;
            if (LaGiamTien)
            {
                giam = SoTienGiam ?? 0;
            }
            else
            {
                giam = (long)Math.Round(tamTinh * PhanTramGiam / 100.0, MidpointRounding.AwayFromZero);
            }
            if (giam < 0) giam = 0;
            return Math.Min(giam, tamTinh);
        }

        public string MoTaGiam()
        {
            if (LaGiamTien) return "-" + (SoTienGiam ?? 0).ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("vi-VN")) + "đ";
            return "-" + PhanTramGiam.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) + "%";
        }

        public override string ToString()
        {
            string s = Ten + " (" + MoTaGiam() + ")";
            if (!string.IsNullOrEmpty(Ma)) s += " [" + Ma + "]";
            return s;
        }
    }

    // Một dòng trong giỏ: 1 món + size + topping + số lượng
    public class DongGioHang
    {
        public const int ToiDaMoiDong = 99;
        public SanPham SanPham { get; set; }
        public KichCo KichCo { get; set; }          // null nếu món không có size
        public List<Topping> Toppings { get; set; } = new List<Topping>();
        public int SoLuong { get; set; } = 1;
        public string GhiChu { get; set; }

        // Đơn giá 1 ly = giá gốc + phụ thu size + topping
        public long DonGia
        {
            get
            {
                long t = SanPham.Gia + (KichCo != null ? KichCo.PhuThu : 0);
                foreach (Topping tp in Toppings) t += tp.Gia;
                return t;
            }
        }

        public long ThanhTien
        {
            get { return DonGia * SoLuong; }
        }

        public string MoTa()
        {
            List<string> p = new List<string>();
            if (KichCo != null) p.Add("Size " + KichCo.Ma);
            if (Toppings.Count > 0)
            {
                List<string> t = new List<string>();
                foreach (Topping tp in Toppings) t.Add(tp.Ten);
                p.Add("+ " + string.Join(", ", t.ToArray()));
            }
            if (!string.IsNullOrWhiteSpace(GhiChu)) p.Add("“" + GhiChu.Trim() + "”");
            return string.Join(" · ", p.ToArray());
        }

        // Hai dòng giống nhau (cùng món, size, topping, ghi chú) thì gộp số lượng
        public string Khoa()
        {
            List<long> ids = new List<long>();
            foreach (Topping tp in Toppings) ids.Add(tp.Id);
            ids.Sort();
            StringBuilder sb = new StringBuilder();
            sb.Append(SanPham.Id).Append('|').Append(KichCo != null ? KichCo.Ma : "").Append('|');
            foreach (long id in ids) sb.Append(id).Append(',');
            sb.Append('|').Append((GhiChu ?? "").Trim());
            return sb.ToString();
        }
    }

}
