using System;
using System.Collections.Generic;
using System.Data;
using HighlandsBanHang.Models;

namespace HighlandsBanHang.Data
{
    // Chỉ ĐỌC khuyến mãi do phần Quản lý tạo
    public static class KhuyenMaiDAL
    {
        // Điều kiện còn hiệu lực theo ngày của SQL Server (để mọi máy bán hàng dùng cùng một ngày)
        public const string DieuKienConHan =
            "(ngay_bat_dau IS NULL OR ngay_bat_dau <= CAST(GETDATE() AS DATE)) "
            + "AND (ngay_ket_thuc IS NULL OR ngay_ket_thuc >= CAST(GETDATE() AS DATE))";

        private const string Cot = "id, ten, ma, loai, phan_tram_giam, so_tien_giam, don_toi_thieu";

        public static List<KhuyenMai> LayDangHieuLuc()
        {
            DataTable dt = Database.LayBang("SELECT " + Cot + " FROM khuyen_mai WHERE " + DieuKienConHan + " ORDER BY ten");
            List<KhuyenMai> ds = new List<KhuyenMai>();
            foreach (DataRow r in dt.Rows) ds.Add(TuDong(r));
            return ds;
        }

        // Dùng khi lưu đơn: đọc lại từ DB để chắc chắn khuyến mãi vẫn còn hạn / chưa bị sửa
        public static KhuyenMai LayConHan(long id)
        {
            DataTable dt = Database.LayBang(
                "SELECT " + Cot + " FROM khuyen_mai WHERE id = @id AND " + DieuKienConHan,
                Database.Tham("@id", id));
            return dt.Rows.Count == 0 ? null : TuDong(dt.Rows[0]);
        }

        public static KhuyenMai TuDong(DataRow r)
        {
            KhuyenMai k = new KhuyenMai();
            k.Id = Convert.ToInt64(r["id"]);
            k.Ten = Convert.ToString(r["ten"]);
            k.Ma = r["ma"] == DBNull.Value ? null : Convert.ToString(r["ma"]);
            k.Loai = r["loai"] == DBNull.Value ? KhuyenMai.PhanTram : Convert.ToString(r["loai"]);
            k.PhanTramGiam = r["phan_tram_giam"] == DBNull.Value ? 0 : Convert.ToDouble(r["phan_tram_giam"]);
            k.SoTienGiam = r["so_tien_giam"] == DBNull.Value ? (long?)null : Convert.ToInt64(r["so_tien_giam"]);
            k.DonToiThieu = r["don_toi_thieu"] == DBNull.Value ? (long?)null : Convert.ToInt64(r["don_toi_thieu"]);
            return k;
        }
    }
}
