using System.Data;

namespace HighlandsWinForms.Data
{
    public static class ThongKeDAL
    {
        // Cột: ngay, tien
        public static DataTable DoanhThu(DateTime tu, DateTime den)
        {
            return Database.LayBang(
                "SELECT ngay_dat AS ngay, SUM(tong_tien) AS tien FROM don_hang "
                + "WHERE ngay_dat BETWEEN @tu AND @den GROUP BY ngay_dat ORDER BY ngay_dat",
                Database.Tham("@tu", tu.Date), Database.Tham("@den", den.Date));
        }

        // Cột: id, ten, so_luong, doanh_thu; bán nhiều nhất xếp trước
        public static DataTable BanChay(DateTime tu, DateTime den, int top)
        {
            int n = Math.Max(1, Math.Min(top, 50));
            return Database.LayBang(
                "SELECT TOP (@top) s.id, s.ten, SUM(c.so_luong) AS so_luong, SUM(c.so_luong * c.don_gia) AS doanh_thu "
                + "FROM chi_tiet_don_hang c "
                + "JOIN san_pham s ON s.id = c.san_pham_id "
                + "JOIN don_hang d ON d.id = c.don_hang_id "
                + "WHERE d.ngay_dat BETWEEN @tu AND @den "
                + "GROUP BY s.id, s.ten ORDER BY SUM(c.so_luong) DESC",
                Database.Tham("@top", n), Database.Tham("@tu", tu.Date), Database.Tham("@den", den.Date));
        }
    }
}
