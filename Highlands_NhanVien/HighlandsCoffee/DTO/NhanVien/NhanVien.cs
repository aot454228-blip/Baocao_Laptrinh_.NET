using System;
using System.Collections.Generic;
using System.Text;

namespace HighlandsBanHang.Models
{
    // ===================== Nhân viên & phân quyền =====================

    public static class VaiTro
    {
        public const string NhanVien = "NHAN_VIEN";
        public const string QuanLy = "QUAN_LY";

        public static string Ten(string ma)
        {
            return ma == QuanLy ? "Quản lý ca" : "Nhân viên";
        }
    }

    public enum Quyen
    {
        BanHang,            // bán trực tiếp, lưu đơn tạm
        XemDon,             // xem danh sách, chi tiết, lịch sử giao dịch
        SuaHuyDonCuaMinh,   // sửa/hủy đơn chưa thanh toán do chính mình tạo
        SuaHuyDonBatKy,     // sửa/hủy đơn chưa thanh toán của người khác
        XuLyDonOnline,      // xác nhận / hoàn thành / hủy đơn online
        InHoaDon,           // in và in lại hóa đơn
        QuanLyNhanVien      // thêm, khóa, đặt lại mật khẩu nhân viên
    }

    public class NhanVien
    {
        public long Id { get; set; }
        public string TenDangNhap { get; set; }
        public string HoTen { get; set; }
        public string VaiTro { get; set; }
        public bool HoatDong { get; set; }
        public DateTime? LanDangNhapCuoi { get; set; }

        public bool LaQuanLy
        {
            get { return VaiTro == Models.VaiTro.QuanLy; }
        }

        // Bảng phân quyền: nhân viên làm việc tại quầy; quản lý ca có thêm quyền can thiệp đơn của người khác và quản lý tài khoản
        public bool Co(Quyen q)
        {
            switch (q)
            {
                case Quyen.SuaHuyDonBatKy:
                case Quyen.QuanLyNhanVien:
                    return LaQuanLy;
                default:
                    return true;
            }
        }
    }

}
