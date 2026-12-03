# HighlandsCommon

Thư viện .NET 8 Windows Forms dùng chung, không phải phân hệ thứ tư. Không tham chiếu ngược đến bất kỳ phân hệ nào.

- `Data`: kết nối SQL, khởi tạo lược đồ, thực đơn, khuyến mãi, tài khoản nội bộ.
- `Models`, `Services`: kiểu dữ liệu, giỏ hàng, băm mật khẩu, phiên nội bộ.
- `Forms`: giao diện dùng chung, logo và kết nối, đăng nhập nội bộ.
- `sql`: kịch bản nền dùng chung.
- `wwwroot`: hình ảnh và branding.

Namespace `HighlandsBanHang.*` của phần mã chuyển sang được giữ nguyên để không phá các form Designer. Assembly là `HighlandsCommon`. Khi tách repo, giữ nguyên thư mục này bên cạnh project phân hệ; không sửa riêng ba bản common nếu muốn tích hợp lại.

`Forms/FormChonMon.cs` và `Forms/FormChonMon.Designer.cs` nằm trong common để Khách hàng và Nhân viên dùng cùng hộp thoại chọn size/topping. Không sao chép lại hai file vào project Nhân viên.
