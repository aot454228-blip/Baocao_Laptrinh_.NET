using System;
using System.Collections.Generic;
using System.Data;
using HighlandsBanHang.Models;
using HighlandsBanHang.Services;
namespace Highlands.BUS;

public static class KhuyenMaiBUS
{
    public static List<KhuyenMai> LayDangHieuLuc() => global::HighlandsBanHang.Data.KhuyenMaiDAL.LayDangHieuLuc();

    public static KhuyenMai LayConHan(long id) => global::HighlandsBanHang.Data.KhuyenMaiDAL.LayConHan(id);

    public static KhuyenMai TuDong(DataRow r) => global::HighlandsBanHang.Data.KhuyenMaiDAL.TuDong(r);
}
