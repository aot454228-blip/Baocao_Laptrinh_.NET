using System;
using System.Collections.Generic;
using System.Data;
using HighlandsBanHang.Models;
using HighlandsBanHang.Services;
namespace Highlands.BUS;

public static class MenuBUS
{
    public static bool CoTuyChon(SanPham sp) => global::HighlandsBanHang.Data.MenuDAL.CoTuyChon(sp);

    public static List<DanhMuc> LayDanhMuc() => global::HighlandsBanHang.Data.MenuDAL.LayDanhMuc();

    public static List<SanPham> LaySanPham() => global::HighlandsBanHang.Data.MenuDAL.LaySanPham();

    public static List<Topping> LayTopping() => global::HighlandsBanHang.Data.MenuDAL.LayTopping();

    public static List<KichCo> LayKichCo() => global::HighlandsBanHang.Data.MenuDAL.LayKichCo();

    public static string DauVanMenu() => global::HighlandsBanHang.Data.MenuDAL.DauVanMenu();
}
