using System;
using System.Collections.Generic;
using System.Data;
using HighlandsBanHang.Models;
using HighlandsBanHang.Services;
using Microsoft.Data.SqlClient;

namespace HighlandsBanHang.Data
{
    // Lỗi đăng nhập có thông báo thân thiện để hiện cho người dùng
    public class DangNhapException : Exception
    {
        public DangNhapException(string thongBao) : base(thongBao) { }
    }

    public static class NhanVienDAL
    {
        private const int SoLanSaiToiDa = 5;
        private const int PhutKhoa = 5;
        private const string Cot = "id, ten_dang_nhap, ho_ten, vai_tro, hoat_dong, lan_dang_nhap_cuoi";

        public static int Dem()
        {
            return Convert.ToInt32(Database.LayGiaTri("SELECT COUNT(*) FROM tai_khoan_nv"));
        }

        private static NhanVien TuDong(DataRow r)
        {
            NhanVien n = new NhanVien();
            n.Id = Convert.ToInt64(r["id"]);
            n.TenDangNhap = Convert.ToString(r["ten_dang_nhap"]);
            n.HoTen = Convert.ToString(r["ho_ten"]);
            n.VaiTro = Convert.ToString(r["vai_tro"]);
            n.HoatDong = Convert.ToBoolean(r["hoat_dong"]);
            if (r.Table.Columns.Contains("lan_dang_nhap_cuoi") && r["lan_dang_nhap_cuoi"] != DBNull.Value)
                n.LanDangNhapCuoi = Convert.ToDateTime(r["lan_dang_nhap_cuoi"]);
            return n;
        }

        // Xác thực. Sai quá 5 lần liên tiếp thì khóa 5 phút (tính theo giờ SQL Server).
        public static NhanVien DangNhap(string tenDangNhap, string matKhau)
        {
            string ten = (tenDangNhap ?? "").Trim();
            if (ten.Length == 0 || string.IsNullOrEmpty(matKhau))
                throw new DangNhapException("Hãy nhập tên đăng nhập và mật khẩu.");

            DataTable dt = Database.LayBang(
                "SELECT " + Cot + ", mat_khau_hash, so_lan_sai, khoa_den, SYSDATETIME() AS bay_gio "
                + "FROM tai_khoan_nv WHERE ten_dang_nhap = @u", Database.Tham("@u", ten));
            if (dt.Rows.Count == 0)
            {
                MatKhauHelper.TinhGiaDeCanBangThoiGian(matKhau);
                throw new DangNhapException("Sai tên đăng nhập hoặc mật khẩu.");
            }

            DataRow r = dt.Rows[0];
            NhanVien nv = TuDong(r);
            if (!nv.HoatDong)
                throw new DangNhapException("Tài khoản đã bị khóa. Hãy liên hệ quản lý.");
            if (r["khoa_den"] != DBNull.Value && Convert.ToDateTime(r["khoa_den"]) > Convert.ToDateTime(r["bay_gio"]))
                throw new DangNhapException("Tài khoản tạm khóa đến " + Convert.ToDateTime(r["khoa_den"]).ToString("HH:mm")
                    + " do nhập sai mật khẩu nhiều lần.");

            if (!MatKhauHelper.KiemTra(matKhau, Convert.ToString(r["mat_khau_hash"])))
            {
                Database.ThucThi(
                    "UPDATE tai_khoan_nv SET "
                    + "khoa_den = CASE WHEN so_lan_sai + 1 >= @max THEN DATEADD(MINUTE, @phut, SYSDATETIME()) ELSE khoa_den END, "
                    + "so_lan_sai = CASE WHEN so_lan_sai + 1 >= @max THEN 0 ELSE so_lan_sai + 1 END "
                    + "WHERE id = @id",
                    Database.Tham("@max", SoLanSaiToiDa), Database.Tham("@phut", PhutKhoa), Database.Tham("@id", nv.Id));
                throw new DangNhapException("Sai tên đăng nhập hoặc mật khẩu.");
            }

            Database.ThucThi(
                "UPDATE tai_khoan_nv SET so_lan_sai = 0, khoa_den = NULL, lan_dang_nhap_cuoi = SYSDATETIME() WHERE id = @id",
                Database.Tham("@id", nv.Id));
            return nv;
        }

        // Tạo tài khoản. Tài khoản ĐẦU TIÊN (bảng còn trống) được tạo làm Quản lý ca, không cần đăng nhập;
        // các tài khoản sau chỉ Quản lý ca được tạo.
        public static NhanVien Tao(NhanVien nguoiTao, string tenDangNhap, string hoTen, string vaiTro, string matKhau)
        {
            bool dauTien = Dem() == 0;
            if (!dauTien && (nguoiTao == null || !nguoiTao.Co(Quyen.QuanLyNhanVien)))
                throw new UnauthorizedAccessException("Chỉ quản lý ca mới được tạo tài khoản.");

            string ten = (tenDangNhap ?? "").Trim();
            string ht = (hoTen ?? "").Trim();
            if (Convert.ToInt32(Database.LayGiaTri("SELECT CASE WHEN OBJECT_ID(N'dbo.tai_khoan_kh',N'U') IS NULL THEN 0 ELSE 1 END")) == 1 &&
                Convert.ToInt32(Database.LayGiaTri("SELECT COUNT(*) FROM dbo.tai_khoan_kh WHERE ten_dang_nhap=@u", Database.Tham("@u",ten))) > 0)
                throw new ArgumentException("Tên đăng nhập đã được khách hàng sử dụng.");
            if (ten.Length < 3 || ten.Length > 50) throw new ArgumentException("Tên đăng nhập từ 3 đến 50 ký tự.");
            foreach (char c in ten)
            {
                if (!(char.IsLetterOrDigit(c) || c == '.' || c == '_' || c == '-'))
                    throw new ArgumentException("Tên đăng nhập chỉ gồm chữ, số và các ký tự . _ -");
            }
            if (ht.Length == 0 || ht.Length > 100) throw new ArgumentException("Hãy nhập họ tên (tối đa 100 ký tự).");
            string loi = MatKhauHelper.KiemTraDoManh(matKhau);
            if (loi != null) throw new ArgumentException(loi);
            string vt = dauTien ? VaiTro.QuanLy : (vaiTro == VaiTro.QuanLy ? VaiTro.QuanLy : VaiTro.NhanVien);

            try
            {
                object id = Database.LayGiaTri(
                    "INSERT INTO tai_khoan_nv (ten_dang_nhap, ho_ten, vai_tro, mat_khau_hash) VALUES (@u, @h, @v, @m); "
                    + "SELECT CAST(SCOPE_IDENTITY() AS BIGINT);",
                    Database.Tham("@u", ten), Database.Tham("@h", ht), Database.Tham("@v", vt),
                    Database.Tham("@m", MatKhauHelper.Bam(matKhau)));
                NhanVien nv = new NhanVien();
                nv.Id = Convert.ToInt64(id);
                nv.TenDangNhap = ten;
                nv.HoTen = ht;
                nv.VaiTro = vt;
                nv.HoatDong = true;
                return nv;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627) throw new ArgumentException("Tên đăng nhập \"" + ten + "\" đã tồn tại.");
                throw;
            }
        }

        public static List<NhanVien> LayDanhSach()
        {
            DataTable dt = Database.LayBang("SELECT " + Cot + " FROM tai_khoan_nv ORDER BY ho_ten, id");
            List<NhanVien> ds = new List<NhanVien>();
            foreach (DataRow r in dt.Rows) ds.Add(TuDong(r));
            return ds;
        }

        public static void DatHoatDong(NhanVien nguoiLam, long id, bool hoatDong)
        {
            if (nguoiLam == null || !nguoiLam.Co(Quyen.QuanLyNhanVien))
                throw new UnauthorizedAccessException("Chỉ quản lý ca mới được khóa/mở tài khoản.");
            if (!hoatDong)
            {
                if (id == nguoiLam.Id) throw new ArgumentException("Không thể tự khóa tài khoản đang đăng nhập.");
                // luôn còn ít nhất một quản lý ca hoạt động
                int con = Convert.ToInt32(Database.LayGiaTri(
                    "SELECT COUNT(*) FROM tai_khoan_nv WHERE vai_tro = N'QUAN_LY' AND hoat_dong = 1 AND id <> @id",
                    Database.Tham("@id", id)));
                if (con == 0) throw new ArgumentException("Phải còn ít nhất một quản lý ca đang hoạt động.");
            }
            Database.ThucThi("UPDATE tai_khoan_nv SET hoat_dong = @h, so_lan_sai = 0, khoa_den = NULL WHERE id = @id",
                Database.Tham("@h", hoatDong), Database.Tham("@id", id));
        }

        public static void DatLaiMatKhau(NhanVien nguoiLam, long id, string matKhauMoi)
        {
            if (nguoiLam == null || !nguoiLam.Co(Quyen.QuanLyNhanVien))
                throw new UnauthorizedAccessException("Chỉ quản lý ca mới được đặt lại mật khẩu.");
            string loi = MatKhauHelper.KiemTraDoManh(matKhauMoi);
            if (loi != null) throw new ArgumentException(loi);
            Database.ThucThi("UPDATE tai_khoan_nv SET mat_khau_hash = @m, so_lan_sai = 0, khoa_den = NULL WHERE id = @id",
                Database.Tham("@m", MatKhauHelper.Bam(matKhauMoi)), Database.Tham("@id", id));
        }

        public static void DoiMatKhau(NhanVien nv, string matKhauCu, string matKhauMoi)
        {
            if (nv == null) throw new UnauthorizedAccessException("Chưa đăng nhập.");
            string loi = MatKhauHelper.KiemTraDoManh(matKhauMoi);
            if (loi != null) throw new ArgumentException(loi);
            object h = Database.LayGiaTri("SELECT mat_khau_hash FROM tai_khoan_nv WHERE id = @id", Database.Tham("@id", nv.Id));
            if (h == null || !MatKhauHelper.KiemTra(matKhauCu, Convert.ToString(h)))
                throw new ArgumentException("Mật khẩu hiện tại không đúng.");
            Database.ThucThi("UPDATE tai_khoan_nv SET mat_khau_hash = @m WHERE id = @id",
                Database.Tham("@m", MatKhauHelper.Bam(matKhauMoi)), Database.Tham("@id", nv.Id));
        }

        // Kiểm tra tài khoản đang đăng nhập còn hợp lệ (bị khóa giữa ca thì bắt đăng nhập lại)
        public static bool VanConHoatDong(long id)
        {
            object v = Database.LayGiaTri("SELECT hoat_dong FROM tai_khoan_nv WHERE id = @id", Database.Tham("@id", id));
            return v != null && Convert.ToBoolean(v);
        }
    }
}
