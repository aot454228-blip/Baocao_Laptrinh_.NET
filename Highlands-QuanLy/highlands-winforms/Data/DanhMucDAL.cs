using System.Data;

namespace HighlandsWinForms.Data
{
    public static class DanhMucDAL
    {
        public static DataTable LayTatCa()
        {
            return Database.LayBang("SELECT id, ten FROM danh_muc ORDER BY id");
        }

        public static void Them(string ten)
        {
            KiemTra(ten, 0);
            Database.ThucThi("INSERT INTO danh_muc (ten) VALUES (@ten)",
                Database.Tham("@ten", ten.Trim()));
        }

        public static void Sua(long id, string ten)
        {
            KiemTra(ten, id);
            Database.ThucThi("UPDATE danh_muc SET ten = @ten WHERE id = @id",
                Database.Tham("@ten", ten.Trim()), Database.Tham("@id", id));
        }

        public static void Xoa(long id)
        {
            int soSanPham = Convert.ToInt32(Database.LayGiaTri(
                "SELECT COUNT(*) FROM san_pham WHERE danh_muc_id = @id", Database.Tham("@id", id)));
            if (soSanPham > 0)
            {
                throw new Exception("Danh mục đang có sản phẩm, hãy xóa hoặc chuyển sản phẩm trước");
            }
            Database.ThucThi("DELETE FROM danh_muc WHERE id = @id", Database.Tham("@id", id));
        }

        // idHienTai = id đang sửa (0 khi thêm mới), dùng để kiểm tra trùng tên
        private static void KiemTra(string ten, long idHienTai)
        {
            if (string.IsNullOrWhiteSpace(ten))
            {
                throw new Exception("Tên danh mục không được để trống");
            }
            int soTrung = Convert.ToInt32(Database.LayGiaTri(
                "SELECT COUNT(*) FROM danh_muc WHERE ten = @ten AND id <> @id",
                Database.Tham("@ten", ten.Trim()), Database.Tham("@id", idHienTai)));
            if (soTrung > 0)
            {
                throw new Exception("Danh mục \"" + ten.Trim() + "\" đã tồn tại");
            }
        }
    }
}
