using System;
using System.Collections.Generic;
using System.Text;

namespace HighlandsBanHang.Models
{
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
