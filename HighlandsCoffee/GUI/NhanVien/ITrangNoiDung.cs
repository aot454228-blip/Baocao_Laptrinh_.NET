using System.Windows.Forms;

namespace HighlandsBanHang.Forms
{
    // Màn hình được nhúng vào khung chính (FormKhung): khung gọi các hàm này khi chuyển trang, đăng xuất, đóng ứng dụng.
    public interface ITrangNoiDung
    {
        // Tải lại dữ liệu khi trang được mở lại
        void LamMoi();

        // false = trang đang có việc dang dở (ví dụ giỏ hàng chưa thanh toán) và người dùng chọn ở lại
        bool ChoPhepRoi(string lyDo);

        // Phím tắt do khung chuyển tiếp (F9, F3...). true = đã xử lý.
        bool XuLyPhim(Keys phim);
    }
}
