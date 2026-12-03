using System.Data;
using Microsoft.Data.SqlClient;

namespace HighlandsWinForms.Data
{
    public static class SanPhamDAL
    {
        // Xem và tìm kiếm: theo tên, theo danh mục, hoặc cả hai
        public static DataTable LayDanhSach(string tuKhoa, long? danhMucId)
        {
            string sql = "SELECT s.id, s.ten, s.gia, d.ten AS danh_muc, s.danh_muc_id, s.hinh_anh "
                       + "FROM san_pham s JOIN danh_muc d ON d.id = s.danh_muc_id WHERE 1 = 1";
            List<SqlParameter> ps = new List<SqlParameter>();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                sql += " AND s.ten LIKE @q";
                ps.Add(Database.Tham("@q", "%" + tuKhoa.Trim() + "%"));
            }
            if (danhMucId != null)
            {
                sql += " AND s.danh_muc_id = @dm";
                ps.Add(Database.Tham("@dm", danhMucId.Value));
            }
            sql += " ORDER BY s.id";
            return Database.LayBang(sql, ps.ToArray());
        }

        public static void Them(string ten, long gia, long danhMucId, string hinhAnh)
        {
            KiemTra(ten, gia, danhMucId, 0);
            Database.ThucThi(
                "INSERT INTO san_pham (ten, gia, danh_muc_id, hinh_anh) VALUES (@ten, @gia, @dm, @hinh)",
                Database.Tham("@ten", ten.Trim()),
                Database.Tham("@gia", gia),
                Database.Tham("@dm", danhMucId),
                Database.Tham("@hinh", LamSachAnh(hinhAnh)));
        }

        public static void Sua(long id, string ten, long gia, long danhMucId, string hinhAnh)
        {
            KiemTra(ten, gia, danhMucId, id);
            Database.ThucThi(
                "UPDATE san_pham SET ten = @ten, gia = @gia, danh_muc_id = @dm, hinh_anh = @hinh WHERE id = @id",
                Database.Tham("@ten", ten.Trim()),
                Database.Tham("@gia", gia),
                Database.Tham("@dm", danhMucId),
                Database.Tham("@hinh", LamSachAnh(hinhAnh)),
                Database.Tham("@id", id));
        }

        public static void Xoa(long id)
        {
            try
            {
                Database.ThucThi("DELETE FROM san_pham WHERE id = @id", Database.Tham("@id", id));
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547) // vi phạm khóa ngoại
                {
                    throw new Exception("Sản phẩm đã có trong đơn hàng, không thể xóa");
                }
                throw;
            }
        }

        private static string LamSachAnh(string hinhAnh)
        {
            return string.IsNullOrWhiteSpace(hinhAnh) ? null : hinhAnh.Trim();
        }

        private static void KiemTra(string ten, long gia, long danhMucId, long idHienTai)
        {
            if (string.IsNullOrWhiteSpace(ten))
            {
                throw new Exception("Tên sản phẩm không được để trống");
            }
            if (gia <= 0)
            {
                throw new Exception("Giá sản phẩm phải lớn hơn 0");
            }
            if (danhMucId <= 0)
            {
                throw new Exception("Vui lòng chọn danh mục");
            }
            int coDanhMuc = Convert.ToInt32(Database.LayGiaTri(
                "SELECT COUNT(*) FROM danh_muc WHERE id = @dm", Database.Tham("@dm", danhMucId)));
            if (coDanhMuc == 0)
            {
                throw new Exception("Danh mục không tồn tại");
            }
            int soTrung = Convert.ToInt32(Database.LayGiaTri(
                "SELECT COUNT(*) FROM san_pham WHERE ten = @ten AND danh_muc_id = @dm AND id <> @id",
                Database.Tham("@ten", ten.Trim()), Database.Tham("@dm", danhMucId), Database.Tham("@id", idHienTai)));
            if (soTrung > 0)
            {
                throw new Exception("Sản phẩm \"" + ten.Trim() + "\" đã có trong danh mục này");
            }
        }
    }
}
