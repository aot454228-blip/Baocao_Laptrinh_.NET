# Highlands-QuanLy

Chỉ gồm phần **Quản lý**: quản lý sản phẩm (kèm danh mục, topping), quản lý khuyến mãi và thống kê.

Mở `HighlandsWinForms.sln` bằng Visual Studio 2022 (.NET 8); chọn `HighlandsWinForms` làm Startup Project, F5.
Dùng đúng HighlandsDB; không commit mật khẩu.

- `highlands-winforms`: 3 trang quản lý + khung chính.
- `highlands-common`: chỉ giữ phần dùng chung tối thiểu (kết nối SQL Server, cài bảng, logo/giao diện).

Dữ liệu thống kê mẫu: `highlands-winforms/sql/du-lieu-thong-ke-mau.sql` (chỉ chạy trên CSDL thử nghiệm). Không cần đăng nhập.
