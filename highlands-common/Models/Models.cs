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

    // ===================== Nhân viên & phân quyền =====================

    public static class VaiTro
    {
        public const string NhanVien = "NHAN_VIEN";
        public const string QuanLy = "QUAN_LY";

        public static string Ten(string ma)
        {
            return ma == QuanLy ? "Quản lý ca" : "Nhân viên";
        }
    }

    public enum Quyen
    {
        BanHang,            // bán trực tiếp, lưu đơn tạm
        XemDon,             // xem danh sách, chi tiết, lịch sử giao dịch
        SuaHuyDonCuaMinh,   // sửa/hủy đơn chưa thanh toán do chính mình tạo
        SuaHuyDonBatKy,     // sửa/hủy đơn chưa thanh toán của người khác
        XuLyDonOnline,      // xác nhận / hoàn thành / hủy đơn online
        InHoaDon,           // in và in lại hóa đơn
        QuanLyNhanVien      // thêm, khóa, đặt lại mật khẩu nhân viên
    }

    public class NhanVien
    {
        public long Id { get; set; }
        public string TenDangNhap { get; set; }
        public string HoTen { get; set; }
        public string VaiTro { get; set; }
        public bool HoatDong { get; set; }
        public DateTime? LanDangNhapCuoi { get; set; }

        public bool LaQuanLy
        {
            get { return VaiTro == Models.VaiTro.QuanLy; }
        }

        // Bảng phân quyền: nhân viên làm việc tại quầy; quản lý ca có thêm quyền can thiệp đơn của người khác và quản lý tài khoản
        public bool Co(Quyen q)
        {
            switch (q)
            {
                case Quyen.SuaHuyDonBatKy:
                case Quyen.QuanLyNhanVien:
                    return LaQuanLy;
                default:
                    return true;
            }
        }
    }

    // ===================== Đơn hàng (sổ don_ban) =====================

    public static class Nguon
    {
        public const string TaiQuay = "TAI_QUAY";
        public const string Online = "ONLINE";

        public static string Ten(string ma)
        {
            return ma == Online ? "Online" : "Tại quầy";
        }
    }

    public static class TrangThai
    {
        public const string ChuaThanhToan = "CHUA_THANH_TOAN";
        public const string DaThanhToan = "DA_THANH_TOAN";
        public const string ChoXacNhan = "CHO_XAC_NHAN";
        public const string DaXacNhan = "DA_XAC_NHAN";
        public const string HoanThanh = "HOAN_THANH";
        public const string DaHuy = "DA_HUY";

        public static string Ten(string ma)
        {
            switch (ma)
            {
                case ChuaThanhToan: return "Chưa thanh toán";
                case DaThanhToan: return "Đã thanh toán";
                case ChoXacNhan: return "Chờ xác nhận";
                case DaXacNhan: return "Đã xác nhận";
                case HoanThanh: return "Hoàn thành";
                case DaHuy: return "Đã hủy";
                default: return ma;
            }
        }

        // Đơn đã thu tiền (đã có doanh thu trong don_hang)
        public static bool DaThuTien(string ma)
        {
            return ma == DaThanhToan || ma == HoanThanh;
        }
    }

    public class ToppingDon
    {
        public long ToppingId { get; set; }
        public string Ten { get; set; }
        public long DonGia { get; set; }
    }

    public class DongDon
    {
        public long Id { get; set; }
        public long SanPhamId { get; set; }
        public string TenSanPham { get; set; }
        public string KichCo { get; set; }
        public int SoLuong { get; set; }
        public long DonGia { get; set; }
        public string GhiChu { get; set; }
        public List<ToppingDon> Toppings { get; set; } = new List<ToppingDon>();

        public long ThanhTien
        {
            get { return DonGia * SoLuong; }
        }

        public string MoTa()
        {
            List<string> p = new List<string>();
            if (!string.IsNullOrEmpty(KichCo)) p.Add("Size " + KichCo);
            if (Toppings.Count > 0)
            {
                List<string> t = new List<string>();
                foreach (ToppingDon tp in Toppings) t.Add(tp.Ten);
                p.Add("+ " + string.Join(", ", t.ToArray()));
            }
            if (!string.IsNullOrWhiteSpace(GhiChu)) p.Add("“" + GhiChu.Trim() + "”");
            return string.Join(" · ", p.ToArray());
        }
    }

    public class DonBan
    {
        public long Id { get; set; }
        public string Nguon { get; set; }
        public string TrangThai { get; set; }
        public string MaNgoai { get; set; }
        public string TenKhach { get; set; }
        public string SoDienThoai { get; set; }
        public string DiaChi { get; set; }
        public string GhiChu { get; set; }
        public long? NhanVienId { get; set; }
        public string TenNhanVien { get; set; }
        public long? NhanVienThuId { get; set; }
        public string TenNhanVienThu { get; set; }
        public DateTime NgayTao { get; set; }
        public DateTime NgayCapNhat { get; set; }
        public DateTime? NgayThanhToan { get; set; }
        public long TamTinh { get; set; }
        public long GiamGia { get; set; }
        public long TongTien { get; set; }
        public string MaKhuyenMai { get; set; }
        public string TenKhuyenMai { get; set; }
        public string PhuongThuc { get; set; }
        public long? TienKhachDua { get; set; }
        public long? TienThoi { get; set; }
        public long? DonHangId { get; set; }
        public string LyDoHuy { get; set; }
        public List<DongDon> Dong { get; set; } = new List<DongDon>();

        public bool LaOnline
        {
            get { return Nguon == Models.Nguon.Online; }
        }

        public bool DaThuTien
        {
            get { return Models.TrangThai.DaThuTien(TrangThai); }
        }

        // Số ly: lấy từ truy vấn danh sách; khi đã nạp chi tiết thì tính từ các dòng
        public int SoLy { get; set; }

        public int TongSoLy
        {
            get
            {
                if (Dong.Count == 0) return SoLy;
                int n = 0;
                foreach (DongDon d in Dong) n += d.SoLuong;
                return n;
            }
        }
    }

    // Bộ lọc tìm đơn
    public class DonLoc
    {
        public long? Ma { get; set; }
        public string TuKhoa { get; set; }        // tên khách / số điện thoại / mã ngoài
        public DateTime? TuNgay { get; set; }
        public DateTime? DenNgay { get; set; }
        public bool LocTheoNgayThanhToan { get; set; }
        public string TrangThai { get; set; }
        public string Nguon { get; set; }
        public string PhuongThuc { get; set; }
        public long? NhanVienId { get; set; }     // người tạo hoặc người thu
        public bool ChiDonDaThuTien { get; set; } // dùng cho Lịch sử giao dịch
        public int ToiDa { get; set; } = 500;
    }
}
