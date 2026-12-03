using System;
using System.Collections.Generic;
using System.Data;
using HighlandsBanHang.Models;

namespace HighlandsBanHang.Data
{
    // Chỉ ĐỌC menu (thêm/sửa món là việc của phần Quản lý)
    public static class MenuDAL
    {
        // Danh mục có tên chứa một trong các từ này thì món KHÔNG hỏi size/topping (bánh, đồ ăn)
        private static readonly string[] DanhMucKhongTuyChon = { "bánh", "banh", "snack", "đồ ăn", "do an" };

        public static bool CoTuyChon(SanPham sp)
        {
            string ten = (sp.DanhMuc ?? "").ToLowerInvariant();
            foreach (string t in DanhMucKhongTuyChon)
            {
                if (ten.Contains(t)) return false;
            }
            return true;
        }

        public static List<DanhMuc> LayDanhMuc()
        {
            DataTable dt = Database.LayBang("SELECT id, ten FROM danh_muc ORDER BY id");
            List<DanhMuc> ds = new List<DanhMuc>();
            foreach (DataRow r in dt.Rows)
            {
                DanhMuc d = new DanhMuc();
                d.Id = Convert.ToInt64(r["id"]);
                d.Ten = Convert.ToString(r["ten"]);
                ds.Add(d);
            }
            return ds;
        }

        public static List<SanPham> LaySanPham()
        {
            DataTable dt = Database.LayBang(
                "SELECT s.id, s.ten, s.gia, s.danh_muc_id, d.ten AS danh_muc, s.hinh_anh "
                + "FROM san_pham s JOIN danh_muc d ON d.id = s.danh_muc_id ORDER BY d.id, s.id");
            List<SanPham> ds = new List<SanPham>();
            foreach (DataRow r in dt.Rows)
            {
                SanPham s = new SanPham();
                s.Id = Convert.ToInt64(r["id"]);
                s.Ten = Convert.ToString(r["ten"]);
                s.Gia = Convert.ToInt64(r["gia"]);
                s.DanhMucId = Convert.ToInt64(r["danh_muc_id"]);
                s.DanhMuc = Convert.ToString(r["danh_muc"]);
                s.HinhAnh = r["hinh_anh"] == DBNull.Value ? null : Convert.ToString(r["hinh_anh"]);
                ds.Add(s);
            }
            return ds;
        }

        public static List<Topping> LayTopping()
        {
            DataTable dt = Database.LayBang("SELECT id, ten, gia, hinh_anh FROM topping ORDER BY ten");
            List<Topping> ds = new List<Topping>();
            foreach (DataRow r in dt.Rows)
            {
                Topping t = new Topping();
                t.Id = Convert.ToInt64(r["id"]);
                t.Ten = Convert.ToString(r["ten"]);
                t.Gia = Convert.ToInt64(r["gia"]);
                t.HinhAnh = r["hinh_anh"] == DBNull.Value ? null : Convert.ToString(r["hinh_anh"]);
                ds.Add(t);
            }
            return ds;
        }

        public static List<KichCo> LayKichCo()
        {
            DataTable dt = Database.LayBang("SELECT id, ma, ten, phu_thu FROM kich_co ORDER BY thu_tu, id");
            List<KichCo> ds = new List<KichCo>();
            foreach (DataRow r in dt.Rows)
            {
                KichCo k = new KichCo();
                k.Id = Convert.ToInt64(r["id"]);
                k.Ma = Convert.ToString(r["ma"]);
                k.Ten = Convert.ToString(r["ten"]);
                k.PhuThu = Convert.ToInt64(r["phu_thu"]);
                ds.Add(k);
            }
            return ds;
        }

        // Chuỗi "dấu vân tay" của menu + khuyến mãi: đổi khi Quản lý thêm/sửa/xóa món, topping, danh mục, size, khuyến mãi.
        // So sánh với lần trước để biết có cần tải lại menu không (rất nhẹ, chạy định kỳ).
        public static string DauVanMenu()
        {
            DataTable dt = Database.LayBang(
                "SELECT "
                + "(SELECT CONCAT(COUNT(*), '/', ISNULL(CHECKSUM_AGG(CHECKSUM(id, ten, gia, danh_muc_id, hinh_anh)), 0)) FROM san_pham) AS sp, "
                + "(SELECT CONCAT(COUNT(*), '/', ISNULL(CHECKSUM_AGG(CHECKSUM(id, ten, gia, hinh_anh)), 0)) FROM topping) AS tp, "
                + "(SELECT CONCAT(COUNT(*), '/', ISNULL(CHECKSUM_AGG(CHECKSUM(id, ten)), 0)) FROM danh_muc) AS dm, "
                + "(SELECT CONCAT(COUNT(*), '/', ISNULL(CHECKSUM_AGG(CHECKSUM(id, ma, ten, phu_thu)), 0)) FROM kich_co) AS kc, "
                + "(SELECT CONCAT(COUNT(*), '/', ISNULL(CHECKSUM_AGG(CHECKSUM(id, ten, ma, loai, phan_tram_giam, so_tien_giam, don_toi_thieu, ngay_bat_dau, ngay_ket_thuc)), 0)) FROM khuyen_mai) AS km, "
                + "CONVERT(VARCHAR(10), GETDATE(), 120) AS ngay");
            DataRow r = dt.Rows[0];
            return r["sp"] + "|" + r["tp"] + "|" + r["dm"] + "|" + r["kc"] + "|" + r["km"] + "|" + r["ngay"];
        }
    }
}
