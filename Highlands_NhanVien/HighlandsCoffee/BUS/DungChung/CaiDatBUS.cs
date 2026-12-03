using System;
using System.Collections.Generic;
using System.Data;
using HighlandsBanHang.Models;
using HighlandsBanHang.Services;
namespace Highlands.BUS;

public static class CaiDatBUS
{
    public static bool DaCaiDat() => global::HighlandsBanHang.Data.CaiDatCSDL.DaCaiDat();

    public static bool CoSanPham() => global::HighlandsBanHang.Data.CaiDatCSDL.CoSanPham();

    public static void CaiDat() => global::HighlandsBanHang.Data.CaiDatCSDL.CaiDat();

    public static void DongBoDonCu() => global::HighlandsBanHang.Data.CaiDatCSDL.DongBoDonCu();

    public static void NapMenuMau() => global::HighlandsBanHang.Data.CaiDatCSDL.NapMenuMau();
}
