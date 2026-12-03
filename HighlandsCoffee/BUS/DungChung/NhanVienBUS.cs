using System;
using System.Collections.Generic;
using System.Data;
using HighlandsBanHang.Models;
using HighlandsBanHang.Services;
namespace Highlands.BUS;

public static class NhanVienBUS
{
    public static int Dem() => global::HighlandsBanHang.Data.NhanVienDAL.Dem();

    public static NhanVien DangNhap(string tenDangNhap, string matKhau) => global::HighlandsBanHang.Data.NhanVienDAL.DangNhap(tenDangNhap, matKhau);

    public static NhanVien Tao(NhanVien nguoiTao, string tenDangNhap, string hoTen, string vaiTro, string matKhau) => global::HighlandsBanHang.Data.NhanVienDAL.Tao(nguoiTao, tenDangNhap, hoTen, vaiTro, matKhau);

    public static List<NhanVien> LayDanhSach() => global::HighlandsBanHang.Data.NhanVienDAL.LayDanhSach();

    public static void DatHoatDong(NhanVien nguoiLam, long id, bool hoatDong) => global::HighlandsBanHang.Data.NhanVienDAL.DatHoatDong(nguoiLam, id, hoatDong);

    public static void DatLaiMatKhau(NhanVien nguoiLam, long id, string matKhauMoi) => global::HighlandsBanHang.Data.NhanVienDAL.DatLaiMatKhau(nguoiLam, id, matKhauMoi);

    public static void DoiMatKhau(NhanVien nv, string matKhauCu, string matKhauMoi) => global::HighlandsBanHang.Data.NhanVienDAL.DoiMatKhau(nv, matKhauCu, matKhauMoi);

    public static bool VanConHoatDong(long id) => global::HighlandsBanHang.Data.NhanVienDAL.VanConHoatDong(id);
}
