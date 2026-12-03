using System;
using HighlandsBanHang.Models;

namespace HighlandsBanHang.Services
{
    // Nhân viên đang đăng nhập trên máy này. Mọi thao tác ghi dữ liệu lấy người thực hiện từ đây.
    public static class PhienLamViec
    {
        public static NhanVien HienTai { get; private set; }

        public static bool DaDangNhap
        {
            get { return HienTai != null; }
        }

        public static void DangNhap(NhanVien nv)
        {
            HienTai = nv;
        }

        public static void DangXuat()
        {
            HienTai = null;
        }

        public static bool Co(Quyen q)
        {
            return HienTai != null && HienTai.Co(q);
        }

        // Ném lỗi nếu chưa đăng nhập hoặc không đủ quyền
        public static NhanVien Yeu(Quyen q)
        {
            if (HienTai == null) throw new UnauthorizedAccessException("Chưa đăng nhập.");
            if (!HienTai.Co(q)) throw new UnauthorizedAccessException("Bạn không có quyền thực hiện thao tác này.");
            return HienTai;
        }
    }
}
