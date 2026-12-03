using System;
using HighlandsKhachHang;
using System.Collections.Generic;
using System.Data;
using HighlandsBanHang.Models;
using HighlandsBanHang.Services;
namespace Highlands.BUS;

public static class KhachBUS
{
    public static void Install() => global::HighlandsKhachHang.KhachDAL.Install();

    public static void Register(string login, string pw, string name, string phone, string addr) => global::HighlandsKhachHang.KhachDAL.Register(login, pw, name, phone, addr);

    public static long Login(string login, string pw) => global::HighlandsKhachHang.KhachDAL.Login(login, pw);

    public static KhachHangDTO Profile(long id) => global::HighlandsKhachHang.KhachDAL.Profile(id);

    public static void Update(long id, string name, string phone, string addr) => global::HighlandsKhachHang.KhachDAL.Update(id, name, phone, addr);

    public static void ChangePassword(long id, string old, string pw) => global::HighlandsKhachHang.KhachDAL.ChangePassword(id, old, pw);

    public static KhuyenMai Promo(string code) => global::HighlandsKhachHang.KhachDAL.Promo(code);

    public static long Order(long user, GioHang cart, string name, string phone, string addr, string note, string method, KhuyenMai promo, string key)
    {
        if (cart == null || cart.Rong) throw new InvalidOperationException("Giỏ hàng trống.");
        if (method != "TIEN_MAT" && method != "CHUYEN_KHOAN") throw new InvalidOperationException("Phương thức không hợp lệ.");
        return global::HighlandsKhachHang.KhachDAL.Order(user, cart?.Dong, name, phone, addr, note, method, promo, key);
    }

    public static DataTable Orders(long user) => global::HighlandsKhachHang.KhachDAL.Orders(user);

    public static DataTable Details(long u, long id) => global::HighlandsKhachHang.KhachDAL.Details(u, id);

    public static void Cancel(long u, long id) => global::HighlandsKhachHang.KhachDAL.Cancel(u, id);

    public static DataTable Purchased(long u) => global::HighlandsKhachHang.KhachDAL.Purchased(u);

    public static void Review(long u, long line, int stars, string content)
    {
        if (stars < 1 || stars > 5) throw new InvalidOperationException("Chọn từ 1 đến 5 sao.");
        if ((content ?? "").Trim().Length > 500) throw new InvalidOperationException("Nhận xét tối đa 500 ký tự.");
        global::HighlandsKhachHang.KhachDAL.Review(u, line, stars, content);
    }

    public static void Feedback(long u, string content) => global::HighlandsKhachHang.KhachDAL.Feedback(u, content);
}
