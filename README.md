# Highlands Coffee — Quản lý cửa hàng

Bài tập lớn Lập trình .NET, Trường Đại học Điện lực. Ứng dụng C# WinForms (.NET 8), ADO.NET, SQL Server; một cửa hàng, một ứng dụng, ba vai trò. Không phải phần mềm chính thức của Highlands Coffee.

## 1. Thông tin sinh viên

Giảng viên: ThS. Cấn Đức Điệp. Lớp D19CNPM3, khóa 2024–2029.

| Họ và tên | Mã sinh viên | Phần phụ trách |
|---|---|---|
| Mai Thị Nguyệt Ánh | 24810310188 | Quản lý: sản phẩm, danh mục, topping, khuyến mãi, thống kê |
| Ngô Trung Chiến | 24810310198 | Nhân viên: đăng nhập, bán hàng, đơn hàng, thanh toán, tra cứu |
| Nguyễn Trường Giang | 24810310 (cần xác nhận đủ mã) | Khách hàng: đăng ký, đặt hàng, hồ sơ, đánh giá, phản hồi, tìm kiếm |

## 2. Hình ảnh kết quả thực tế

Chưa có ảnh chụp của bản mã nguồn này. Sau khi chạy thành công trên Windows, chụp đúng năm màn hình sau, lưu tại `images/` rồi nhúng vào README bằng cú pháp Markdown `![Tên ảnh](images/ten_anh.png)`; không dùng ảnh giả hoặc ảnh phiên bản cũ làm bằng chứng kiểm thử.

| Ảnh cần chụp | Đường dẫn |
|---|---|
| Màn hình chính của ứng dụng | `images/01_main_screen.png` |
| Quản lý sản phẩm (CRUD) | `images/02_crud_screen.png` |
| Bán hàng hoặc thanh toán | `images/03_transaction_screen.png` |
| Thống kê doanh thu và Top 5 | `images/04_report_screen.png` |
| Minh họa xử lý lỗi / an toàn dữ liệu | `images/05_error_handling.png` |

## 3. Kiến trúc và chức năng

```text
Highlands.sln
Database/
  ScriptDB.sql               # Cài đặt đầy đủ và dữ liệu mẫu khi DB chưa có sản phẩm
  DungChung/                 # SQL chạy có kiểm soát từ app
  QuanLy/                    # Ràng buộc UNIQUE tùy chọn
  KhachHang/                 # SQL khách hàng
HighlandsCoffee/
  DTO/                       # Các kiểu dữ liệu
  DAL/                       # Truy vấn SQL, giao dịch
  BUS/                       # Kiểm tra quyền, nghiệp vụ, giỏ hàng
  GUI/                       # WinForms, cấu hình, tài nguyên
```

