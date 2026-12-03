using Highlands.BUS;
using System;
using System.Windows.Forms;
using HighlandsBanHang.Data;
using HighlandsBanHang.Forms;
namespace HighlandsBanHang
{
    public static class Startup
    {
        // Chưa có tài khoản nào (lần chạy đầu): bắt buộc tạo tài khoản Quản lý ca. Không có mật khẩu mặc định trong mã nguồn.
        public static bool ThietLapLanDau()
        {
            try
            {
                if (NhanVienBUS.Dem() > 0) return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không đọc được danh sách tài khoản:\n" + ex.Message, "Lỗi cơ sở dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            using (FormTaiKhoan f = new FormTaiKhoan(null, true))
            {
                return f.ShowDialog() == DialogResult.OK;
            }
        }

        // 1) Kết nối SQL Server (hỏi người dùng nếu cần)  2) tự cài bảng còn thiếu  3) gợi ý nạp menu mẫu
        public static bool KetNoiVaCaiDat()
        {
            CauHinhKetNoi cfg = CauHinhKetNoi.Tai();

            // Chỉ tự thử kết nối khi không cần hỏi mật khẩu: Windows Auth, chuỗi từ biến môi trường, hoặc đã có mật khẩu từ biến môi trường
            string loi = null;
            bool ketNoiDuoc = false;
            bool thuNgay = cfg.ChuoiRieng != null || cfg.DungWindows || !string.IsNullOrEmpty(cfg.MatKhau);
            if (thuNgay)
            {
                try
                {
                    KetNoiBUS.ThuKetNoi(cfg);
                    ketNoiDuoc = true;
                }
                catch (Exception ex)
                {
                    loi = ex.Message;
                }
            }

            if (!ketNoiDuoc)
            {
                using (FormKetNoi f = new FormKetNoi(cfg, loi))
                {
                    if (f.ShowDialog() != DialogResult.OK) return false;
                    cfg = f.CauHinh; // hộp thoại đã kiểm tra kết nối thành công
                }
            }
            KetNoiBUS.DatCauHinh(cfg);
            AnhLoader.DiaChiAnh = cfg.DiaChiAnh;

            try
            {
                if (!CaiDatBUS.DaCaiDat()) CaiDatBUS.CaiDat();
                CaiDatBUS.DongBoDonCu(); // chỉ chạy khi còn đơn cũ chưa có trong sổ đơn
                if (!CaiDatBUS.CoSanPham()
                    && MessageBox.Show("Cơ sở dữ liệu chưa có sản phẩm nào.\nNạp menu mẫu (cà phê, trà, freeze, bánh, topping) để chạy thử?",
                        "Menu trống", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    CaiDatBUS.NapMenuMau();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không cài đặt/cập nhật được cấu trúc CSDL (có thể tài khoản thiếu quyền tạo bảng).\n"
                    + "Hãy nhờ quản trị viên chạy file Database\\ScriptDB.sql trong SSMS rồi mở lại ứng dụng.\n\nChi tiết: " + ex.Message,
                    "Lỗi cơ sở dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }
    }
}
