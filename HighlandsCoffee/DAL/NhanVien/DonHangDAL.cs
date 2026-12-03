using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using HighlandsBanHang.Models;
using Microsoft.Data.SqlClient;

namespace HighlandsBanHang.Data
{
    // Giá trong giỏ khác giá hiện tại trong DB (Quản lý vừa đổi giá): người dùng cần tải lại menu
    public class GiaThayDoiException : Exception
    {
        public GiaThayDoiException(string thongBao) : base(thongBao) { }
    }

    // Đơn không còn ở trạng thái cho phép thao tác (người khác vừa xử lý, đã thanh toán, đã hủy...)
    public class DonKhongHopLeException : Exception
    {
        public DonKhongHopLeException(string thongBao) : base(thongBao) { }
    }

    // Toàn bộ nghiệp vụ đơn hàng.
    //
    // QUY TẮC DOANH THU (để trang Thống kê của Quản lý luôn đúng mà không cần sửa Quản lý):
    //   don_hang / chi_tiet_don_hang chỉ được ghi trong GhiDoanhThu(), và chỉ khi đơn được THU TIỀN.
    //   Mỗi đơn chỉ ghi một lần: ràng buộc UNIQUE don_ban.don_hang_id + câu UPDATE có điều kiện trạng thái
    //   (kiểm tra số dòng bị ảnh hưởng) trong cùng giao dịch, nên hai máy bấm thu tiền cùng lúc vẫn không bị trùng.
    //   Đơn chưa thanh toán, đơn online chưa hoàn thành và đơn đã hủy chỉ nằm trong don_ban*.
    public static class DonHangDAL
    {
        public const string TienMat = "TIEN_MAT";
        public const string ChuyenKhoan = "CHUYEN_KHOAN";
        public const string The = "THE"; // chỉ còn ở đơn cũ, giao diện mới không dùng



        public static string TenPhuongThuc(string pt)
        {
            if (pt == TienMat) return "Tiền mặt";
            if (pt == ChuyenKhoan) return "Chuyển khoản";
            if (pt == The) return "Thẻ";
            return pt ?? "";
        }

        // ============================ ĐƠN TẠI QUẦY ============================

        // Lưu giỏ thành đơn CHƯA THANH TOÁN (tạo mới hoặc cập nhật đơn đang sửa). Không ghi doanh thu.
        public static long LuuTam(IList<DongGioHang> gio, KhuyenMai km, NhanVien nv, long? donId)
        {
            PhienKiemTra(nv, Quyen.BanHang);
            if (gio == null || gio.Count == 0) throw new Exception("Giỏ hàng đang trống");

            using (SqlConnection conn = Database.MoKetNoi())
            using (SqlTransaction tran = conn.BeginTransaction())
            {
                try
                {
                    long id;
                    if (donId == null)
                    {
                        id = TaoDonTam(conn, tran, nv);
                    }
                    else
                    {
                        id = donId.Value;
                        DonKhoa h = DocDonKhoa(conn, tran, id);
                        KiemTraDonTaiQuayChuaThu(h);
                        KiemTraQuyenSuaHuy(h, nv);
                    }

                    long tamTinh = TinhTamTinh(gio);
                    long giam = km != null ? km.TinhGiam(tamTinh) : 0;
                    GhiDong(conn, tran, id, gio);
                    int n = Lenh(conn, tran,
                        "UPDATE don_ban SET tam_tinh = @tam, giam_gia = @giam, tong_tien = @tong, "
                        + "ma_khuyen_mai = @ma, ten_khuyen_mai = @tenkm, ngay_cap_nhat = SYSDATETIME() "
                        + "WHERE id = @id AND nguon = N'TAI_QUAY' AND trang_thai = N'CHUA_THANH_TOAN' AND don_hang_id IS NULL",
                        Database.Tham("@tam", tamTinh), Database.Tham("@giam", giam), Database.Tham("@tong", tamTinh - giam),
                        Database.Tham("@ma", km == null || giam == 0 ? null : km.Ma),
                        Database.Tham("@tenkm", km == null || giam == 0 ? null : km.Ten),
                        Database.Tham("@id", id));
                    if (n != 1) throw new DonKhongHopLeException("Đơn #" + id + " không còn ở trạng thái chưa thanh toán.");

                    tran.Commit();
                    return id;
                }
                catch
                {
                    try { tran.Rollback(); } catch { }
                    throw;
                }
            }
        }

        // Thu tiền và hoàn tất đơn tại quầy. donId == null: bán thẳng không qua đơn tạm.
        // Kiểm tra lại giá món, size, topping và khuyến mãi với DB ngay trước khi ghi.
        public static KetQuaThanhToan ThanhToan(IList<DongGioHang> gio, KhuyenMai km, NhanVien nv, long? donId, string phuongThuc, long? khachDua)
        {
            PhienKiemTra(nv, Quyen.BanHang);
            if (gio == null || gio.Count == 0) throw new Exception("Giỏ hàng đang trống");
            KiemTraPhuongThuc(phuongThuc);

            using (SqlConnection conn = Database.MoKetNoi())
            using (SqlTransaction tran = conn.BeginTransaction())
            {
                try
                {
                    // 1. Giá từng dòng
                    foreach (DongGioHang d in gio) KiemTraGia(conn, tran, d);

                    // 2. Khuyến mãi
                    long tamTinh = TinhTamTinh(gio);
                    long giam = 0;
                    KhuyenMai kmThat = null;
                    if (km != null)
                    {
                        kmThat = KhuyenMaiTrongGiaoDich(conn, tran, km.Id);
                        if (kmThat == null)
                            throw new GiaThayDoiException("Khuyến mãi \"" + km.Ten + "\" không còn hiệu lực.");
                        giam = kmThat.TinhGiam(tamTinh);
                        if (giam != km.TinhGiam(tamTinh))
                            throw new GiaThayDoiException("Khuyến mãi \"" + km.Ten + "\" vừa được thay đổi.");
                    }
                    long tong = tamTinh - giam;
                    long? thoi = TinhTienThoi(phuongThuc, tong, ref khachDua);

                    // 3. Đơn: dùng đơn tạm đang sửa (khóa dòng, kiểm tra trạng thái) hoặc tạo mới
                    long id;
                    if (donId == null)
                    {
                        id = TaoDonTam(conn, tran, nv);
                    }
                    else
                    {
                        id = donId.Value;
                        DonKhoa h = DocDonKhoa(conn, tran, id);
                        KiemTraDonTaiQuayChuaThu(h);
                        KiemTraQuyenSuaHuy(h, nv);
                    }
                    GhiDong(conn, tran, id, gio);

                    // 4. Chuyển sang Đã thanh toán (có điều kiện trạng thái -> không thu trùng)
                    int n = Lenh(conn, tran,
                        "UPDATE don_ban SET trang_thai = N'DA_THANH_TOAN', tam_tinh = @tam, giam_gia = @giam, tong_tien = @tong, "
                        + "ma_khuyen_mai = @ma, ten_khuyen_mai = @tenkm, phuong_thuc = @pt, tien_khach_dua = @khach, tien_thoi = @thoi, "
                        + "nhan_vien_thu_id = @nv, ngay_thanh_toan = SYSDATETIME(), ngay_cap_nhat = SYSDATETIME() "
                        + "WHERE id = @id AND nguon = N'TAI_QUAY' AND trang_thai = N'CHUA_THANH_TOAN' AND don_hang_id IS NULL",
                        Database.Tham("@tam", tamTinh), Database.Tham("@giam", giam), Database.Tham("@tong", tong),
                        Database.Tham("@ma", kmThat == null || giam == 0 ? null : kmThat.Ma),
                        Database.Tham("@tenkm", kmThat == null || giam == 0 ? null : kmThat.Ten),
                        Database.Tham("@pt", phuongThuc), Database.Tham("@khach", khachDua), Database.Tham("@thoi", thoi),
                        Database.Tham("@nv", nv.Id), Database.Tham("@id", id));
                    if (n != 1) throw new DonKhongHopLeException("Đơn #" + id + " vừa được xử lý ở nơi khác, không thể thu tiền lần nữa.");

                    // 5. Doanh thu cho Quản lý (đúng một lần)
                    DateTime tg = GhiDoanhThu(conn, tran, id, tong, giam,
                        kmThat == null || giam == 0 ? null : kmThat.Ma, kmThat == null || giam == 0 ? null : kmThat.Ten,
                        phuongThuc, khachDua, thoi, nv.HoTen);
                    NhatKy(conn, tran, id, nv.Id, donId == null ? null : TrangThai.ChuaThanhToan, TrangThai.DaThanhToan,
                        "Thu tiền " + TenPhuongThuc(phuongThuc));

                    tran.Commit();

                    KetQuaThanhToan kq = new KetQuaThanhToan();
                    kq.MaDon = id;
                    kq.ThoiGian = tg;
                    kq.TamTinh = tamTinh;
                    kq.Giam = giam;
                    kq.Tong = tong;
                    kq.KhuyenMai = kmThat;
                    return kq;
                }
                catch
                {
                    try { tran.Rollback(); } catch { }
                    throw;
                }
            }
        }

        // Hủy đơn tại quầy CHƯA thanh toán. Đơn đã thanh toán không được hủy/sửa.
        public static void Huy(long donId, NhanVien nv, string lyDo)
        {
            PhienKiemTra(nv, Quyen.SuaHuyDonCuaMinh);
            using (SqlConnection conn = Database.MoKetNoi())
            using (SqlTransaction tran = conn.BeginTransaction())
            {
                try
                {
                    DonKhoa h = DocDonKhoa(conn, tran, donId);
                    KiemTraDonTaiQuayChuaThu(h);
                    KiemTraQuyenSuaHuy(h, nv);
                    int n = Lenh(conn, tran,
                        "UPDATE don_ban SET trang_thai = N'DA_HUY', ly_do_huy = @ly, ngay_cap_nhat = SYSDATETIME() "
                        + "WHERE id = @id AND nguon = N'TAI_QUAY' AND trang_thai = N'CHUA_THANH_TOAN' AND don_hang_id IS NULL",
                        Database.Tham("@ly", CatLyDo(lyDo)), Database.Tham("@id", donId));
                    if (n != 1) throw new DonKhongHopLeException("Chỉ hủy được đơn chưa thanh toán.");
                    NhatKy(conn, tran, donId, nv.Id, TrangThai.ChuaThanhToan, TrangThai.DaHuy, CatLyDo(lyDo));
                    tran.Commit();
                }
                catch
                {
                    try { tran.Rollback(); } catch { }
                    throw;
                }
            }
        }

        // ============================ ĐƠN ONLINE ============================

        // Chờ xác nhận -> Đã xác nhận
        public static void XacNhanOnline(long donId, NhanVien nv)
        {
            PhienKiemTra(nv, Quyen.XuLyDonOnline);
            DoiTrangThaiOnline(donId, nv, TrangThai.ChoXacNhan, TrangThai.DaXacNhan, null, true);
        }

        // Chờ xác nhận / Đã xác nhận -> Đã hủy (đơn đã hoàn thành thì không hủy được)
        public static void HuyOnline(long donId, NhanVien nv, string lyDo)
        {
            PhienKiemTra(nv, Quyen.XuLyDonOnline);
            using (SqlConnection conn = Database.MoKetNoi())
            using (SqlTransaction tran = conn.BeginTransaction())
            {
                try
                {
                    DonKhoa h = DocDonKhoa(conn, tran, donId);
                    if (h.Nguon != Nguon.Online) throw new DonKhongHopLeException("Đây không phải đơn online.");
                    if (h.TrangThai != TrangThai.ChoXacNhan && h.TrangThai != TrangThai.DaXacNhan)
                        throw new DonKhongHopLeException("Đơn đang ở trạng thái \"" + TrangThai.Ten(h.TrangThai) + "\", không thể hủy.");
                    int n = Lenh(conn, tran,
                        "UPDATE don_ban SET trang_thai = N'DA_HUY', ly_do_huy = @ly, ngay_cap_nhat = SYSDATETIME() "
                        + "WHERE id = @id AND nguon = N'ONLINE' AND trang_thai IN (N'CHO_XAC_NHAN', N'DA_XAC_NHAN') AND don_hang_id IS NULL",
                        Database.Tham("@ly", CatLyDo(lyDo)), Database.Tham("@id", donId));
                    if (n != 1) throw new DonKhongHopLeException("Đơn vừa được xử lý ở nơi khác.");
                    NhatKy(conn, tran, donId, nv.Id, h.TrangThai, TrangThai.DaHuy, CatLyDo(lyDo));
                    tran.Commit();
                }
                catch
                {
                    try { tran.Rollback(); } catch { }
                    throw;
                }
            }
        }

        // Đã xác nhận -> Hoàn thành, kèm XÁC NHẬN THU TIỀN. Ghi doanh thu đúng một lần.
        // Giá trong đơn online là giá khách đã đặt nên giữ nguyên; chỉ kiểm tra tổng tiền khớp chi tiết.
        public static KetQuaThanhToan HoanThanhOnline(long donId, NhanVien nv, string phuongThuc, long? khachDua)
        {
            PhienKiemTra(nv, Quyen.XuLyDonOnline);
            KiemTraPhuongThuc(phuongThuc);

            using (SqlConnection conn = Database.MoKetNoi())
            using (SqlTransaction tran = conn.BeginTransaction())
            {
                try
                {
                    DonKhoa h = DocDonKhoa(conn, tran, donId);
                    if (h.Nguon != Nguon.Online) throw new DonKhongHopLeException("Đây không phải đơn online.");
                    if (h.DonHangId != null || h.TrangThai == TrangThai.HoanThanh)
                        throw new DonKhongHopLeException("Đơn #" + donId + " đã hoàn thành và đã thu tiền trước đó.");
                    if (h.TrangThai != TrangThai.DaXacNhan)
                        throw new DonKhongHopLeException("Chỉ hoàn thành được đơn ở trạng thái \"Đã xác nhận\" (hiện là \""
                            + TrangThai.Ten(h.TrangThai) + "\").");

                    List<DongDon> dong = LayDong(conn, tran, donId);
                    if (dong.Count == 0) throw new DonKhongHopLeException("Đơn không có sản phẩm nào.");
                    long tam = 0;
                    foreach (DongDon d in dong) tam += d.ThanhTien;
                    if (tam != h.TamTinh || h.TamTinh - h.GiamGia != h.TongTien || h.TongTien < 0)
                        throw new DonKhongHopLeException("Tổng tiền đơn #" + donId + " không khớp với chi tiết sản phẩm. Hãy kiểm tra lại với phân hệ khách hàng.");

                    long tong = h.TongTien;
                    long? thoi = TinhTienThoi(phuongThuc, tong, ref khachDua);

                    int n = Lenh(conn, tran,
                        "UPDATE don_ban SET trang_thai = N'HOAN_THANH', phuong_thuc = @pt, tien_khach_dua = @khach, tien_thoi = @thoi, "
                        + "nhan_vien_thu_id = @nv, ngay_thanh_toan = SYSDATETIME(), ngay_cap_nhat = SYSDATETIME() "
                        + "WHERE id = @id AND nguon = N'ONLINE' AND trang_thai = N'DA_XAC_NHAN' AND don_hang_id IS NULL",
                        Database.Tham("@pt", phuongThuc), Database.Tham("@khach", khachDua), Database.Tham("@thoi", thoi),
                        Database.Tham("@nv", nv.Id), Database.Tham("@id", donId));
                    if (n != 1) throw new DonKhongHopLeException("Đơn #" + donId + " vừa được xử lý ở nơi khác, không thu tiền lần nữa.");

                    DateTime tg = GhiDoanhThu(conn, tran, donId, tong, h.GiamGia, h.MaKhuyenMai, h.TenKhuyenMai,
                        phuongThuc, khachDua, thoi, nv.HoTen);
                    NhatKy(conn, tran, donId, nv.Id, TrangThai.DaXacNhan, TrangThai.HoanThanh,
                        "Thu tiền " + TenPhuongThuc(phuongThuc));
                    tran.Commit();

                    KetQuaThanhToan kq = new KetQuaThanhToan();
                    kq.MaDon = donId;
                    kq.ThoiGian = tg;
                    kq.TamTinh = h.TamTinh;
                    kq.Giam = h.GiamGia;
                    kq.Tong = tong;
                    return kq;
                }
                catch
                {
                    try { tran.Rollback(); } catch { }
                    throw;
                }
            }
        }

        private static void DoiTrangThaiOnline(long donId, NhanVien nv, string tu, string den, string ghiChu, bool nhanDon)
        {
            using (SqlConnection conn = Database.MoKetNoi())
            using (SqlTransaction tran = conn.BeginTransaction())
            {
                try
                {
                    DonKhoa h = DocDonKhoa(conn, tran, donId);
                    if (h.Nguon != Nguon.Online) throw new DonKhongHopLeException("Đây không phải đơn online.");
                    if (h.TrangThai != tu)
                        throw new DonKhongHopLeException("Đơn đang ở trạng thái \"" + TrangThai.Ten(h.TrangThai) + "\", không thể chuyển sang \"" + TrangThai.Ten(den) + "\".");
                    int n = Lenh(conn, tran,
                        "UPDATE don_ban SET trang_thai = @den, ngay_cap_nhat = SYSDATETIME(), "
                        + "nhan_vien_id = CASE WHEN @nhan = 1 AND nhan_vien_id IS NULL THEN @nv ELSE nhan_vien_id END, "
                        + "ten_nhan_vien = CASE WHEN @nhan = 1 AND nhan_vien_id IS NULL THEN @ten ELSE ten_nhan_vien END "
                        + "WHERE id = @id AND nguon = N'ONLINE' AND trang_thai = @tu AND don_hang_id IS NULL",
                        Database.Tham("@den", den), Database.Tham("@tu", tu), Database.Tham("@nhan", nhanDon ? 1 : 0),
                        Database.Tham("@nv", nv.Id), Database.Tham("@ten", nv.HoTen), Database.Tham("@id", donId));
                    if (n != 1) throw new DonKhongHopLeException("Đơn vừa được xử lý ở nơi khác.");
                    NhatKy(conn, tran, donId, nv.Id, tu, den, ghiChu);
                    tran.Commit();
                }
                catch
                {
                    try { tran.Rollback(); } catch { }
                    throw;
                }
            }
        }

        public static int DemChoXacNhan()
        {
            return Convert.ToInt32(Database.LayGiaTri(
                "SELECT COUNT(*) FROM don_ban WHERE nguon = N'ONLINE' AND trang_thai = N'CHO_XAC_NHAN'"));
        }

        // Dấu vân tay danh sách đơn online: đổi khi có đơn mới hoặc đơn đổi trạng thái -> màn hình tự làm mới
        public static string DauVanDonOnline()
        {
            DataTable dt = Database.LayBang(
                "SELECT COUNT(*) AS n, ISNULL(MAX(id), 0) AS max_id, ISNULL(CONVERT(VARCHAR(30), MAX(ngay_cap_nhat), 121), '') AS cap_nhat "
                + "FROM don_ban WHERE nguon = N'ONLINE'");
            DataRow r = dt.Rows[0];
            return r["n"] + "|" + r["max_id"] + "|" + r["cap_nhat"];
        }

        // ============================ TRA CỨU ============================

        private const string CotDon =
            "b.id, b.nguon, b.trang_thai, b.ma_ngoai, b.ten_khach, b.so_dien_thoai, b.dia_chi, b.ghi_chu, "
            + "b.nhan_vien_id, b.ten_nhan_vien, b.nhan_vien_thu_id, t.ho_ten AS ten_nhan_vien_thu, "
            + "b.ngay_tao, b.ngay_cap_nhat, b.ngay_thanh_toan, b.tam_tinh, b.giam_gia, b.tong_tien, "
            + "b.ma_khuyen_mai, b.ten_khuyen_mai, b.phuong_thuc, b.tien_khach_dua, b.tien_thoi, b.don_hang_id, b.ly_do_huy, "
            + "(SELECT ISNULL(SUM(c.so_luong), 0) FROM don_ban_ct c WHERE c.don_ban_id = b.id) AS so_ly";

        private const string TuDon = "FROM don_ban b LEFT JOIN tai_khoan_nv t ON t.id = b.nhan_vien_thu_id ";

        // Danh sách đơn (chưa kèm dòng sản phẩm), mới nhất trước
        public static List<DonBan> TimDon(DonLoc loc)
        {
            StringBuilder sql = new StringBuilder();
            List<SqlParameter> ps = new List<SqlParameter>();
            int top = Math.Max(1, Math.Min(loc.ToiDa, 2000));
            sql.Append("SELECT TOP (" + top + ") " + CotDon + " " + TuDon + "WHERE 1 = 1 ");

            if (loc.Ma != null) { sql.Append("AND b.id = @ma "); ps.Add(Database.Tham("@ma", loc.Ma.Value)); }
            if (!string.IsNullOrWhiteSpace(loc.TuKhoa))
            {
                sql.Append("AND (b.ten_khach LIKE @kw ESCAPE '\\' OR b.so_dien_thoai LIKE @kw ESCAPE '\\' OR b.ma_ngoai LIKE @kw ESCAPE '\\') ");
                ps.Add(Database.Tham("@kw", "%" + Thoat(loc.TuKhoa.Trim()) + "%"));
            }
            string cotNgay = loc.LocTheoNgayThanhToan ? "b.ngay_thanh_toan" : "b.ngay_tao";
            if (loc.TuNgay != null) { sql.Append("AND " + cotNgay + " >= @tu "); ps.Add(Database.Tham("@tu", loc.TuNgay.Value.Date)); }
            if (loc.DenNgay != null) { sql.Append("AND " + cotNgay + " < @den "); ps.Add(Database.Tham("@den", loc.DenNgay.Value.Date.AddDays(1))); }
            if (!string.IsNullOrEmpty(loc.TrangThai)) { sql.Append("AND b.trang_thai = @tt "); ps.Add(Database.Tham("@tt", loc.TrangThai)); }
            if (!string.IsNullOrEmpty(loc.Nguon)) { sql.Append("AND b.nguon = @ng "); ps.Add(Database.Tham("@ng", loc.Nguon)); }
            if (!string.IsNullOrEmpty(loc.PhuongThuc)) { sql.Append("AND b.phuong_thuc = @pt "); ps.Add(Database.Tham("@pt", loc.PhuongThuc)); }
            if (loc.NhanVienId != null)
            {
                sql.Append("AND (b.nhan_vien_id = @nv OR b.nhan_vien_thu_id = @nv) ");
                ps.Add(Database.Tham("@nv", loc.NhanVienId.Value));
            }
            if (loc.ChiDonDaThuTien) sql.Append("AND b.trang_thai IN (N'DA_THANH_TOAN', N'HOAN_THANH') ");
            sql.Append(loc.LocTheoNgayThanhToan
                ? "ORDER BY b.ngay_thanh_toan DESC, b.id DESC"
                : "ORDER BY b.ngay_tao DESC, b.id DESC");

            DataTable dt = Database.LayBang(sql.ToString(), ps.ToArray());
            List<DonBan> ds = new List<DonBan>();
            foreach (DataRow r in dt.Rows) ds.Add(TuDong(r));
            return ds;
        }

        // Một đơn đầy đủ (dòng sản phẩm + topping); null nếu không có
        public static DonBan LayChiTiet(long id)
        {
            using (SqlConnection conn = Database.MoKetNoi())
            {
                DataTable dt = Bang(conn, null, "SELECT " + CotDon + " " + TuDon + "WHERE b.id = @id", Database.Tham("@id", id));
                if (dt.Rows.Count == 0) return null;
                DonBan d = TuDong(dt.Rows[0]);
                d.Dong = LayDong(conn, null, id);
                return d;
            }
        }

        // ============================ NỘI BỘ ============================

        private static long TinhTamTinh(IList<DongGioHang> dong)
        {
            long t = 0;
            foreach (DongGioHang d in dong) t += d.ThanhTien;
            return t;
        }

        private static void PhienKiemTra(NhanVien nv, Quyen q)
        {
            if (nv == null) throw new UnauthorizedAccessException("Chưa đăng nhập.");
            if (!nv.Co(q)) throw new UnauthorizedAccessException("Bạn không có quyền thực hiện thao tác này.");
        }

        private static void KiemTraPhuongThuc(string pt)
        {
            if (pt != TienMat && pt != ChuyenKhoan) throw new Exception("Phương thức thanh toán không hợp lệ");
        }

        // Tiền mặt: bắt buộc khách đưa >= tổng, trả về tiền thừa. Chuyển khoản: không có tiền khách đưa/tiền thừa.
        private static long? TinhTienThoi(string pt, long tong, ref long? khachDua)
        {
            if (pt == TienMat)
            {
                if (khachDua == null || khachDua.Value < tong) throw new Exception("Tiền khách đưa chưa đủ");
                return khachDua.Value - tong;
            }
            khachDua = null;
            return null;
        }

        private static string CatLyDo(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return null;
            s = s.Trim();
            return s.Length > 200 ? s.Substring(0, 200) : s;
        }

        private static string Thoat(string s)
        {
            return s.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_").Replace("[", "\\[");
        }

        private class DonKhoa
        {
            public long Id;
            public string Nguon;
            public string TrangThai;
            public long? NhanVienId;
            public long? DonHangId;
            public long TamTinh;
            public long GiamGia;
            public long TongTien;
            public string MaKhuyenMai;
            public string TenKhuyenMai;
        }

        // Đọc đơn và KHÓA dòng đó đến hết giao dịch -> hai máy xử lý cùng một đơn sẽ lần lượt, không song song
        private static DonKhoa DocDonKhoa(SqlConnection conn, SqlTransaction tran, long id)
        {
            DataTable dt = Bang(conn, tran,
                "SELECT id, nguon, trang_thai, nhan_vien_id, don_hang_id, tam_tinh, giam_gia, tong_tien, ma_khuyen_mai, ten_khuyen_mai "
                + "FROM don_ban WITH (UPDLOCK, ROWLOCK) WHERE id = @id", Database.Tham("@id", id));
            if (dt.Rows.Count == 0) throw new DonKhongHopLeException("Không tìm thấy đơn #" + id + ".");
            DataRow r = dt.Rows[0];
            DonKhoa h = new DonKhoa();
            h.Id = id;
            h.Nguon = Convert.ToString(r["nguon"]);
            h.TrangThai = Convert.ToString(r["trang_thai"]);
            h.NhanVienId = r["nhan_vien_id"] == DBNull.Value ? (long?)null : Convert.ToInt64(r["nhan_vien_id"]);
            h.DonHangId = r["don_hang_id"] == DBNull.Value ? (long?)null : Convert.ToInt64(r["don_hang_id"]);
            h.TamTinh = Convert.ToInt64(r["tam_tinh"]);
            h.GiamGia = Convert.ToInt64(r["giam_gia"]);
            h.TongTien = Convert.ToInt64(r["tong_tien"]);
            h.MaKhuyenMai = r["ma_khuyen_mai"] == DBNull.Value ? null : Convert.ToString(r["ma_khuyen_mai"]);
            h.TenKhuyenMai = r["ten_khuyen_mai"] == DBNull.Value ? null : Convert.ToString(r["ten_khuyen_mai"]);
            return h;
        }

        private static void KiemTraDonTaiQuayChuaThu(DonKhoa h)
        {
            if (h.Nguon != Nguon.TaiQuay)
                throw new DonKhongHopLeException("Đơn #" + h.Id + " là đơn online, hãy xử lý ở mục Đơn online.");
            if (h.TrangThai != TrangThai.ChuaThanhToan || h.DonHangId != null)
                throw new DonKhongHopLeException("Đơn #" + h.Id + " đang ở trạng thái \"" + TrangThai.Ten(h.TrangThai)
                    + "\" nên không thể sửa, hủy hoặc thu tiền lại.");
        }

        private static void KiemTraQuyenSuaHuy(DonKhoa h, NhanVien nv)
        {
            if (h.NhanVienId != null && h.NhanVienId.Value == nv.Id && nv.Co(Quyen.SuaHuyDonCuaMinh)) return;
            if (nv.Co(Quyen.SuaHuyDonBatKy)) return;
            throw new UnauthorizedAccessException("Chỉ người tạo đơn hoặc quản lý ca mới được sửa/hủy đơn này.");
        }

        private static long TaoDonTam(SqlConnection conn, SqlTransaction tran, NhanVien nv)
        {
            object id = Vo(conn, tran,
                "INSERT INTO don_ban (nguon, trang_thai, nhan_vien_id, ten_nhan_vien) "
                + "VALUES (N'TAI_QUAY', N'CHUA_THANH_TOAN', @nv, @ten); SELECT CAST(SCOPE_IDENTITY() AS BIGINT);",
                Database.Tham("@nv", nv.Id), Database.Tham("@ten", nv.HoTen));
            long n = Convert.ToInt64(id);
            NhatKy(conn, tran, n, nv.Id, null, TrangThai.ChuaThanhToan, "Tạo đơn");
            return n;
        }

        // Thay toàn bộ dòng sản phẩm/topping của đơn bằng nội dung giỏ hàng
        private static void GhiDong(SqlConnection conn, SqlTransaction tran, long donId, IList<DongGioHang> gio)
        {
            Lenh(conn, tran,
                "DELETE t FROM don_ban_topping t JOIN don_ban_ct c ON c.id = t.ct_id WHERE c.don_ban_id = @id",
                Database.Tham("@id", donId));
            Lenh(conn, tran, "DELETE FROM don_ban_ct WHERE don_ban_id = @id", Database.Tham("@id", donId));

            foreach (DongGioHang d in gio)
            {
                string gc = string.IsNullOrWhiteSpace(d.GhiChu) ? null : d.GhiChu.Trim();
                if (gc != null && gc.Length > 200) gc = gc.Substring(0, 200);
                object ct = Vo(conn, tran,
                    "INSERT INTO don_ban_ct (don_ban_id, san_pham_id, ten_san_pham, kich_co, so_luong, don_gia, ghi_chu) "
                    + "VALUES (@dh, @sp, @ten, @kc, @sl, @gia, @gc); SELECT CAST(SCOPE_IDENTITY() AS BIGINT);",
                    Database.Tham("@dh", donId), Database.Tham("@sp", d.SanPham.Id), Database.Tham("@ten", d.SanPham.Ten),
                    Database.Tham("@kc", d.KichCo == null ? null : d.KichCo.Ma), Database.Tham("@sl", d.SoLuong),
                    Database.Tham("@gia", d.DonGia), Database.Tham("@gc", gc));
                long ctId = Convert.ToInt64(ct);
                foreach (Topping tp in d.Toppings)
                {
                    Lenh(conn, tran,
                        "INSERT INTO don_ban_topping (ct_id, topping_id, ten, don_gia) VALUES (@ct, @tp, @ten, @gia)",
                        Database.Tham("@ct", ctId), Database.Tham("@tp", tp.Id), Database.Tham("@ten", tp.Ten),
                        Database.Tham("@gia", tp.Gia));
                }
            }
        }

        // DUY NHẤT nơi ghi don_hang / chi_tiet_don_hang / chi_tiet_topping (dữ liệu Quản lý dùng để thống kê).
        // Chỉ được gọi sau khi UPDATE don_ban sang trạng thái đã thu tiền thành công trong CÙNG giao dịch.
        private static DateTime GhiDoanhThu(SqlConnection conn, SqlTransaction tran, long donId, long tong, long giam,
            string maKm, string tenKm, string pt, long? khachDua, long? thoi, string tenNhanVien)
        {
            long dhId;
            DateTime thoiGian;
            using (SqlCommand cmd = new SqlCommand(
                "INSERT INTO don_hang (ngay_dat, tong_tien, thoi_gian, giam_gia, ma_khuyen_mai, ten_khuyen_mai, "
                + "phuong_thuc, tien_khach_dua, tien_thoi, nhan_vien) "
                + "VALUES (CAST(SYSDATETIME() AS DATE), @tong, SYSDATETIME(), @giam, @ma, @tenkm, @pt, @khach, @thoi, @nv); "
                + "SELECT CAST(SCOPE_IDENTITY() AS BIGINT), SYSDATETIME();", conn, tran))
            {
                cmd.Parameters.Add(Database.Tham("@tong", tong));
                cmd.Parameters.Add(Database.Tham("@giam", giam));
                cmd.Parameters.Add(Database.Tham("@ma", maKm));
                cmd.Parameters.Add(Database.Tham("@tenkm", tenKm));
                cmd.Parameters.Add(Database.Tham("@pt", pt));
                cmd.Parameters.Add(Database.Tham("@khach", khachDua));
                cmd.Parameters.Add(Database.Tham("@thoi", thoi));
                cmd.Parameters.Add(Database.Tham("@nv", string.IsNullOrWhiteSpace(tenNhanVien) ? null : tenNhanVien.Trim()));
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    rd.Read();
                    dhId = rd.GetInt64(0);
                    thoiGian = rd.GetDateTime(1);
                }
            }

            foreach (DongDon d in LayDong(conn, tran, donId))
            {
                object sp = Vo(conn, tran, "SELECT id FROM san_pham WHERE id = @id", Database.Tham("@id", d.SanPhamId));
                if (sp == null)
                    throw new DonKhongHopLeException("Món \"" + d.TenSanPham + "\" không còn trong hệ thống nên không thể ghi nhận doanh thu. "
                        + "Hãy hủy đơn hoặc nhờ Quản lý khôi phục món.");

                object ct = Vo(conn, tran,
                    "INSERT INTO chi_tiet_don_hang (don_hang_id, san_pham_id, so_luong, don_gia, kich_co, ghi_chu) "
                    + "VALUES (@dh, @sp, @sl, @gia, @kc, @gc); SELECT CAST(SCOPE_IDENTITY() AS BIGINT);",
                    Database.Tham("@dh", dhId), Database.Tham("@sp", d.SanPhamId), Database.Tham("@sl", d.SoLuong),
                    Database.Tham("@gia", d.DonGia), Database.Tham("@kc", string.IsNullOrEmpty(d.KichCo) ? null : d.KichCo),
                    Database.Tham("@gc", d.GhiChu));
                long ctId = Convert.ToInt64(ct);

                // Phân tích topping chỉ để tham khảo (đã nằm sẵn trong don_gia); bỏ qua topping đã bị Quản lý xóa
                Lenh(conn, tran,
                    "INSERT INTO chi_tiet_topping (chi_tiet_id, topping_id, ten, so_luong, don_gia) "
                    + "SELECT @ct, t.topping_id, t.ten, 1, t.don_gia FROM don_ban_topping t "
                    + "WHERE t.ct_id = @src AND EXISTS (SELECT 1 FROM topping x WHERE x.id = t.topping_id)",
                    Database.Tham("@ct", ctId), Database.Tham("@src", d.Id));
                Lenh(conn, tran, "UPDATE don_ban_ct SET chi_tiet_goc_id = @ct WHERE id = @src",
                    Database.Tham("@ct", ctId), Database.Tham("@src", d.Id));
            }

            int n = Lenh(conn, tran, "UPDATE don_ban SET don_hang_id = @dh WHERE id = @id AND don_hang_id IS NULL",
                Database.Tham("@dh", dhId), Database.Tham("@id", donId));
            if (n != 1) throw new DonKhongHopLeException("Đơn #" + donId + " đã được ghi nhận doanh thu trước đó.");
            return thoiGian;
        }

        private static void NhatKy(SqlConnection conn, SqlTransaction tran, long donId, long nvId, string tu, string den, string ghiChu)
        {
            Lenh(conn, tran,
                "INSERT INTO don_ban_nhat_ky (don_ban_id, nhan_vien_id, tu_trang_thai, den_trang_thai, ghi_chu) "
                + "VALUES (@id, @nv, @tu, @den, @gc)",
                Database.Tham("@id", donId), Database.Tham("@nv", nvId), Database.Tham("@tu", tu),
                Database.Tham("@den", den), Database.Tham("@gc", ghiChu));
        }

        private static List<DongDon> LayDong(SqlConnection conn, SqlTransaction tran, long donId)
        {
            DataTable ct = Bang(conn, tran,
                "SELECT id, san_pham_id, ten_san_pham, kich_co, so_luong, don_gia, ghi_chu FROM don_ban_ct WHERE don_ban_id = @id ORDER BY id",
                Database.Tham("@id", donId));
            DataTable tp = Bang(conn, tran,
                "SELECT t.ct_id, t.topping_id, t.ten, t.don_gia FROM don_ban_topping t JOIN don_ban_ct c ON c.id = t.ct_id "
                + "WHERE c.don_ban_id = @id ORDER BY t.id", Database.Tham("@id", donId));

            List<DongDon> ds = new List<DongDon>();
            foreach (DataRow r in ct.Rows)
            {
                DongDon d = new DongDon();
                d.Id = Convert.ToInt64(r["id"]);
                d.SanPhamId = Convert.ToInt64(r["san_pham_id"]);
                d.TenSanPham = Convert.ToString(r["ten_san_pham"]);
                d.KichCo = r["kich_co"] == DBNull.Value ? null : Convert.ToString(r["kich_co"]);
                d.SoLuong = Convert.ToInt32(r["so_luong"]);
                d.DonGia = Convert.ToInt64(r["don_gia"]);
                d.GhiChu = r["ghi_chu"] == DBNull.Value ? null : Convert.ToString(r["ghi_chu"]);
                foreach (DataRow t in tp.Select("ct_id = " + d.Id))
                {
                    ToppingDon x = new ToppingDon();
                    x.ToppingId = Convert.ToInt64(t["topping_id"]);
                    x.Ten = Convert.ToString(t["ten"]);
                    x.DonGia = Convert.ToInt64(t["don_gia"]);
                    d.Toppings.Add(x);
                }
                ds.Add(d);
            }
            return ds;
        }

        private static DonBan TuDong(DataRow r)
        {
            DonBan d = new DonBan();
            d.Id = Convert.ToInt64(r["id"]);
            d.Nguon = Convert.ToString(r["nguon"]);
            d.TrangThai = Convert.ToString(r["trang_thai"]);
            d.MaNgoai = Chuoi(r, "ma_ngoai");
            d.TenKhach = Chuoi(r, "ten_khach");
            d.SoDienThoai = Chuoi(r, "so_dien_thoai");
            d.DiaChi = Chuoi(r, "dia_chi");
            d.GhiChu = Chuoi(r, "ghi_chu");
            d.NhanVienId = So(r, "nhan_vien_id");
            d.TenNhanVien = Chuoi(r, "ten_nhan_vien");
            d.NhanVienThuId = So(r, "nhan_vien_thu_id");
            d.TenNhanVienThu = Chuoi(r, "ten_nhan_vien_thu");
            d.NgayTao = Convert.ToDateTime(r["ngay_tao"]);
            d.NgayCapNhat = Convert.ToDateTime(r["ngay_cap_nhat"]);
            d.NgayThanhToan = r["ngay_thanh_toan"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["ngay_thanh_toan"]);
            d.TamTinh = Convert.ToInt64(r["tam_tinh"]);
            d.GiamGia = Convert.ToInt64(r["giam_gia"]);
            d.TongTien = Convert.ToInt64(r["tong_tien"]);
            d.MaKhuyenMai = Chuoi(r, "ma_khuyen_mai");
            d.TenKhuyenMai = Chuoi(r, "ten_khuyen_mai");
            d.PhuongThuc = Chuoi(r, "phuong_thuc");
            d.TienKhachDua = So(r, "tien_khach_dua");
            d.TienThoi = So(r, "tien_thoi");
            d.DonHangId = So(r, "don_hang_id");
            d.LyDoHuy = Chuoi(r, "ly_do_huy");
            d.SoLy = Convert.ToInt32(r["so_ly"]);
            return d;
        }

        private static string Chuoi(DataRow r, string c)
        {
            return r[c] == DBNull.Value ? null : Convert.ToString(r[c]);
        }

        private static long? So(DataRow r, string c)
        {
            return r[c] == DBNull.Value ? (long?)null : Convert.ToInt64(r[c]);
        }

        // ---- Kiểm tra giá với DB (đơn tại quầy) ----

        private static void KiemTraGia(SqlConnection conn, SqlTransaction tran, DongGioHang d)
        {
            if (d.SoLuong < 1 || d.SoLuong > DongGioHang.ToiDaMoiDong)
                throw new Exception("Số lượng của \"" + d.SanPham.Ten + "\" không hợp lệ");

            object gia = Vo(conn, tran, "SELECT gia FROM san_pham WHERE id = @id", Database.Tham("@id", d.SanPham.Id));
            if (gia == null)
                throw new GiaThayDoiException("Món \"" + d.SanPham.Ten + "\" không còn trong menu.");

            long donGia = Convert.ToInt64(gia);
            if (d.KichCo != null)
            {
                object pt = Vo(conn, tran, "SELECT phu_thu FROM kich_co WHERE ma = @ma", Database.Tham("@ma", d.KichCo.Ma));
                if (pt == null)
                    throw new GiaThayDoiException("Size " + d.KichCo.Ma + " không còn tồn tại.");
                donGia += Convert.ToInt64(pt);
            }
            foreach (Topping tp in d.Toppings)
            {
                object g = Vo(conn, tran, "SELECT gia FROM topping WHERE id = @id", Database.Tham("@id", tp.Id));
                if (g == null)
                    throw new GiaThayDoiException("Topping \"" + tp.Ten + "\" không còn trong menu.");
                donGia += Convert.ToInt64(g);
            }
            if (donGia != d.DonGia)
                throw new GiaThayDoiException("Giá của \"" + d.SanPham.Ten + "\" vừa được thay đổi.");
        }

        private static KhuyenMai KhuyenMaiTrongGiaoDich(SqlConnection conn, SqlTransaction tran, long id)
        {
            DataTable dt = Bang(conn, tran,
                "SELECT id, ten, ma, loai, phan_tram_giam, so_tien_giam, don_toi_thieu FROM khuyen_mai WHERE id = @id AND "
                + KhuyenMaiDAL.DieuKienConHan, Database.Tham("@id", id));
            return dt.Rows.Count == 0 ? null : KhuyenMaiDAL.TuDong(dt.Rows[0]);
        }

        // ---- Hàm tiện ích chạy lệnh trong giao dịch (tran có thể null) ----

        private static DataTable Bang(SqlConnection conn, SqlTransaction tran, string sql, params SqlParameter[] ps)
        {
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddRange(ps);
                DataTable dt = new DataTable();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    dt.Load(rd);
                }
                return dt;
            }
        }

        private static int Lenh(SqlConnection conn, SqlTransaction tran, string sql, params SqlParameter[] ps)
        {
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddRange(ps);
                return cmd.ExecuteNonQuery();
            }
        }

        private static object Vo(SqlConnection conn, SqlTransaction tran, string sql, params SqlParameter[] ps)
        {
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddRange(ps);
                object v = cmd.ExecuteScalar();
                return v == DBNull.Value ? null : v;
            }
        }
    }
}
