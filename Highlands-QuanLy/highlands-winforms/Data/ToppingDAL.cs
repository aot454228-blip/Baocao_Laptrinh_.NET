using System.Data;
using Microsoft.Data.SqlClient;

namespace HighlandsWinForms.Data
{
    public static class ToppingDAL
    {
        public static DataTable LayTatCa()
        {
            return Database.LayBang("SELECT id, ten, gia, hinh_anh FROM topping ORDER BY id");
        }

        public static void Them(string ten, long gia, string hinhAnh)
        {
            KiemTra(ten, gia, 0);
            Database.ThucThi("INSERT INTO topping (ten, gia, hinh_anh) VALUES (@ten, @gia, @hinh)",
                Database.Tham("@ten", ten.Trim()),
                Database.Tham("@gia", gia),
                Database.Tham("@hinh", LamSachAnh(hinhAnh)));
        }

        public static void Sua(long id, string ten, long gia, string hinhAnh)
        {
            KiemTra(ten, gia, id);
            Database.ThucThi("UPDATE topping SET ten = @ten, gia = @gia, hinh_anh = @hinh WHERE id = @id",
                Database.Tham("@ten", ten.Trim()),
                Database.Tham("@gia", gia),
                Database.Tham("@hinh", LamSachAnh(hinhAnh)),
                Database.Tham("@id", id));
        }

        public static void Xoa(long id)
        {
            try
            {
                Database.ThucThi("DELETE FROM topping WHERE id = @id", Database.Tham("@id", id));
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547) // vi phạm khóa ngoại
                {
                    throw new Exception("Topping đang được sử dụng, không thể xóa");
                }
                throw;
            }
        }

        private static string LamSachAnh(string hinhAnh)
        {
            return string.IsNullOrWhiteSpace(hinhAnh) ? null : hinhAnh.Trim();
        }

        private static void KiemTra(string ten, long gia, long idHienTai)
        {
            if (string.IsNullOrWhiteSpace(ten))
            {
                throw new Exception("Tên topping không được để trống");
            }
            if (gia < 0)
            {
                throw new Exception("Giá topping không được âm");
            }
            int soTrung = Convert.ToInt32(Database.LayGiaTri(
                "SELECT COUNT(*) FROM topping WHERE ten = @ten AND id <> @id",
                Database.Tham("@ten", ten.Trim()), Database.Tham("@id", idHienTai)));
            if (soTrung > 0)
            {
                throw new Exception("Topping \"" + ten.Trim() + "\" đã tồn tại");
            }
        }
    }
}
