using System.Data;
using System.Text.RegularExpressions;
using HighlandsWinForms.Models;
using Microsoft.Data.SqlClient;

namespace HighlandsWinForms.Data
{
    public static class KhuyenMaiDAL
    {
        private const string PHAN_TRAM = "PHAN_TRAM"; // giảm theo %
        private const string GIAM_TIEN = "GIAM_TIEN"; // giảm số tiền cố định

        public static DataTable LayDanhSach(string tuKhoa)
        {
            string sql = "SELECT id, ten, ma, loai, phan_tram_giam, so_tien_giam, don_toi_thieu, "
                       + "ngay_bat_dau, ngay_ket_thuc, hinh_anh FROM khuyen_mai";
            List<SqlParameter> ps = new List<SqlParameter>();
            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                sql += " WHERE ten LIKE @q";
                ps.Add(Database.Tham("@q", "%" + tuKhoa.Trim() + "%"));
            }
            sql += " ORDER BY id";
            return Database.LayBang(sql, ps.ToArray());
        }

        public static void Them(KhuyenMai k)
        {
            KiemTraHopLe(k, 0);
            Database.ThucThi(
                "INSERT INTO khuyen_mai (ten, phan_tram_giam, ngay_bat_dau, ngay_ket_thuc, hinh_anh, ma, loai, so_tien_giam, don_toi_thieu) "
                + "VALUES (@ten, @pt, @bd, @kt, @hinh, @ma, @loai, @tien, @toithieu)",
                Tham(k));
        }

        public static void Sua(long id, KhuyenMai k)
        {
            KiemTraHopLe(k, id);
            SqlParameter[] ps = Tham(k);
            List<SqlParameter> ds = new List<SqlParameter>(ps);
            ds.Add(Database.Tham("@id", id));
            Database.ThucThi(
                "UPDATE khuyen_mai SET ten = @ten, phan_tram_giam = @pt, ngay_bat_dau = @bd, ngay_ket_thuc = @kt, "
                + "hinh_anh = @hinh, ma = @ma, loai = @loai, so_tien_giam = @tien, don_toi_thieu = @toithieu WHERE id = @id",
                ds.ToArray());
        }

        public static void Xoa(long id)
        {
            Database.ThucThi("DELETE FROM khuyen_mai WHERE id = @id", Database.Tham("@id", id));
        }

        private static SqlParameter[] Tham(KhuyenMai k)
        {
            return new SqlParameter[]
            {
                Database.Tham("@ten", k.Ten.Trim()),
                Database.Tham("@pt", k.PhanTramGiam),
                Database.Tham("@bd", k.NgayBatDau),
                Database.Tham("@kt", k.NgayKetThuc),
                Database.Tham("@hinh", string.IsNullOrWhiteSpace(k.HinhAnh) ? null : k.HinhAnh.Trim()),
                Database.Tham("@ma", k.Ma),
                Database.Tham("@loai", k.Loai),
                Database.Tham("@tien", k.SoTienGiam),
                Database.Tham("@toithieu", k.DonToiThieu)
            };
        }

        // Các điều kiện (hình thoi) trong biểu đồ hoạt động nằm ở đây
        // idHienTai = id đang sửa (0 khi thêm mới), dùng để kiểm tra trùng mã
        private static void KiemTraHopLe(KhuyenMai k, long idHienTai)
        {
            if (string.IsNullOrWhiteSpace(k.Ten))
            {
                throw new Exception("Tên khuyến mãi không được để trống");
            }

            // Loại giảm: để trống thì coi như giảm theo %
            string loai = string.IsNullOrWhiteSpace(k.Loai) ? PHAN_TRAM : k.Loai.Trim().ToUpper();
            if (loai != PHAN_TRAM && loai != GIAM_TIEN)
            {
                throw new Exception("Loại giảm không hợp lệ");
            }
            k.Loai = loai;

            if (loai == PHAN_TRAM)
            {
                if (k.PhanTramGiam <= 0 || k.PhanTramGiam > 100)
                {
                    throw new Exception("Phần trăm giảm phải trong khoảng (0, 100]");
                }
                k.SoTienGiam = null;
            }
            else
            {
                if (k.SoTienGiam == null || k.SoTienGiam <= 0)
                {
                    throw new Exception("Số tiền giảm phải lớn hơn 0");
                }
                k.PhanTramGiam = 0;
            }

            if (k.DonToiThieu != null && k.DonToiThieu < 0)
            {
                throw new Exception("Đơn tối thiểu không được âm");
            }

            // Mã: có thể để trống; nếu có thì chỉ gồm chữ không dấu, số, - hoặc _ và không được trùng
            string ma = k.Ma == null ? "" : k.Ma.Trim();
            if (ma == "")
            {
                k.Ma = null;
            }
            else
            {
                if (ma.Length > 50 || !Regex.IsMatch(ma, "^[A-Za-z0-9_-]+$"))
                {
                    throw new Exception("Mã chỉ gồm chữ không dấu, số, dấu - hoặc _ (tối đa 50 ký tự)");
                }
                ma = ma.ToUpper();
                int soTrung = Convert.ToInt32(Database.LayGiaTri(
                    "SELECT COUNT(*) FROM khuyen_mai WHERE ma = @ma AND id <> @id",
                    Database.Tham("@ma", ma), Database.Tham("@id", idHienTai)));
                if (soTrung > 0)
                {
                    throw new Exception("Mã \"" + ma + "\" đã tồn tại");
                }
                k.Ma = ma;
            }

            if (k.NgayBatDau != null && k.NgayKetThuc != null && k.NgayKetThuc < k.NgayBatDau)
            {
                throw new Exception("Ngày kết thúc phải sau ngày bắt đầu");
            }
        }
    }
}
