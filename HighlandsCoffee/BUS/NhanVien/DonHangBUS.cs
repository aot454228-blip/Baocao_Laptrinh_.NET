using System;
using System.Collections.Generic;
using System.Data;
using HighlandsBanHang.Models;
using HighlandsBanHang.Services;
namespace Highlands.BUS;

public static class DonHangBUS
{
    public const string TienMat = global::HighlandsBanHang.Data.DonHangDAL.TienMat;

    public const string ChuyenKhoan = global::HighlandsBanHang.Data.DonHangDAL.ChuyenKhoan;

    public const string The = global::HighlandsBanHang.Data.DonHangDAL.The;

    public static string TenPhuongThuc(string pt) => global::HighlandsBanHang.Data.DonHangDAL.TenPhuongThuc(pt);

    public static long LuuTam(GioHang gio, KhuyenMai km, NhanVien nv, long? donId)
    {
        if (nv == null) throw new UnauthorizedAccessException("Chưa đăng nhập.");
        if (!nv.Co(Quyen.BanHang)) throw new UnauthorizedAccessException("Bạn không có quyền thực hiện thao tác này.");
        if (gio == null || gio.Rong) throw new Exception("Giỏ hàng đang trống");
        return global::HighlandsBanHang.Data.DonHangDAL.LuuTam(gio?.Dong, km, nv, donId);
    }

    public static KetQuaThanhToan ThanhToan(GioHang gio, KhuyenMai km, NhanVien nv, long? donId, string phuongThuc, long? khachDua)
    {
        if (nv == null) throw new UnauthorizedAccessException("Chưa đăng nhập.");
        if (!nv.Co(Quyen.BanHang)) throw new UnauthorizedAccessException("Bạn không có quyền thực hiện thao tác này.");
        if (gio == null || gio.Rong) throw new Exception("Giỏ hàng đang trống");
        return global::HighlandsBanHang.Data.DonHangDAL.ThanhToan(gio?.Dong, km, nv, donId, phuongThuc, khachDua);
    }

    public static void Huy(long donId, NhanVien nv, string lyDo)
    {
        if (nv == null) throw new UnauthorizedAccessException("Chưa đăng nhập.");
        if (!nv.Co(Quyen.SuaHuyDonCuaMinh)) throw new UnauthorizedAccessException("Bạn không có quyền thực hiện thao tác này.");
        global::HighlandsBanHang.Data.DonHangDAL.Huy(donId, nv, lyDo);
    }

    public static void XacNhanOnline(long donId, NhanVien nv)
    {
        if (nv == null) throw new UnauthorizedAccessException("Chưa đăng nhập.");
        if (!nv.Co(Quyen.XuLyDonOnline)) throw new UnauthorizedAccessException("Bạn không có quyền thực hiện thao tác này.");
        global::HighlandsBanHang.Data.DonHangDAL.XacNhanOnline(donId, nv);
    }

    public static void HuyOnline(long donId, NhanVien nv, string lyDo)
    {
        if (nv == null) throw new UnauthorizedAccessException("Chưa đăng nhập.");
        if (!nv.Co(Quyen.XuLyDonOnline)) throw new UnauthorizedAccessException("Bạn không có quyền thực hiện thao tác này.");
        global::HighlandsBanHang.Data.DonHangDAL.HuyOnline(donId, nv, lyDo);
    }

    public static KetQuaThanhToan HoanThanhOnline(long donId, NhanVien nv, string phuongThuc, long? khachDua)
    {
        if (nv == null) throw new UnauthorizedAccessException("Chưa đăng nhập.");
        if (!nv.Co(Quyen.XuLyDonOnline)) throw new UnauthorizedAccessException("Bạn không có quyền thực hiện thao tác này.");
        return global::HighlandsBanHang.Data.DonHangDAL.HoanThanhOnline(donId, nv, phuongThuc, khachDua);
    }

    public static int DemChoXacNhan() => global::HighlandsBanHang.Data.DonHangDAL.DemChoXacNhan();

    public static string DauVanDonOnline() => global::HighlandsBanHang.Data.DonHangDAL.DauVanDonOnline();

    public static List<DonBan> TimDon(DonLoc loc) => global::HighlandsBanHang.Data.DonHangDAL.TimDon(loc);

    public static DonBan LayChiTiet(long id) => global::HighlandsBanHang.Data.DonHangDAL.LayChiTiet(id);
}
