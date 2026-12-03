using System;
using System.Data;
namespace HighlandsBanHang.Data;
public static class TaiKhoanDAL
{
    public static DataTable TimLoaiTaiKhoan(string ten) => Database.LayBang(@"SELECT 1 AS noi_bo FROM dbo.tai_khoan_nv WHERE ten_dang_nhap=@u
                UNION ALL SELECT 0 FROM dbo.tai_khoan_kh WHERE ten_dang_nhap=@u", Database.Tham("@u",ten));
    public static string TenMayChu() => Convert.ToString(Database.LayGiaTri("SELECT CONVERT(nvarchar(128), SERVERPROPERTY('ServerName'))"));
    public static string TenCoSoDuLieu() => Convert.ToString(Database.LayGiaTri("SELECT DB_NAME()"));
    public static void ThietLapTaiKhoanMau()
    {
        using var stream = typeof(TaiKhoanDAL).Assembly.GetManifestResourceStream("demo-accounts.sql")
            ?? throw new InvalidOperationException("Thiếu script thiết lập tài khoản mẫu.");
        using var reader = new System.IO.StreamReader(stream);
        Database.ThucThi(reader.ReadToEnd());
    }
    public static string KiemTraDoManh(string matKhau) => MatKhauHelper.KiemTraDoManh(matKhau);
    public static void CanBangThoiGian(string matKhau) => MatKhauHelper.TinhGiaDeCanBangThoiGian(matKhau);
}
