using System;
using HighlandsBanHang.Data;
using System.Collections.Generic;
using System.Data;
using HighlandsBanHang.Models;
using HighlandsBanHang.Services;
namespace Highlands.BUS;

public static class TaiKhoanBUS
{
    public static DataTable TimLoaiTaiKhoan(string ten) => global::HighlandsBanHang.Data.TaiKhoanDAL.TimLoaiTaiKhoan(ten);

    public static string TenMayChu() => global::HighlandsBanHang.Data.TaiKhoanDAL.TenMayChu();

    public static string TenCoSoDuLieu() => global::HighlandsBanHang.Data.TaiKhoanDAL.TenCoSoDuLieu();

    public static void ThietLapTaiKhoanMau() => global::HighlandsBanHang.Data.TaiKhoanDAL.ThietLapTaiKhoanMau();

    public static string KiemTraDoManh(string matKhau) => global::HighlandsBanHang.Data.TaiKhoanDAL.KiemTraDoManh(matKhau);

    public static void CanBangThoiGian(string matKhau) => global::HighlandsBanHang.Data.TaiKhoanDAL.CanBangThoiGian(matKhau);
    public static KetQuaDangNhap DangNhap(string ten, string matKhau)
    {
        var matches = TimLoaiTaiKhoan(ten);
        if (matches.Rows.Count == 0)
        {
            CanBangThoiGian(matKhau);
            throw new DangNhapException("Sai tên đăng nhập hoặc mật khẩu.");
        }
        if (matches.Rows.Count != 1)
            throw new DangNhapException("Tên đăng nhập bị trùng giữa hai loại tài khoản. Hãy liên hệ quản lý.");
        if (Convert.ToInt32(matches.Rows[0]["noi_bo"]) == 0)
            return new KetQuaDangNhap { LaKhachHang = true, MaKhachHang = KhachBUS.Login(ten, matKhau) };
        var nv = NhanVienBUS.DangNhap(ten, matKhau);
        if (nv.VaiTro != VaiTro.QuanLy && nv.VaiTro != VaiTro.NhanVien)
            throw new DangNhapException("Vai trò tài khoản không hợp lệ.");
        return new KetQuaDangNhap { NhanVien = nv };
    }
}
