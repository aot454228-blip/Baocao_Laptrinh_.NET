-- Menu mẫu để chạy thử. Chỉ thêm món chưa có (theo tên), chạy lại an toàn.
-- Ứng dụng sẽ hỏi có nạp file này không khi CSDL chưa có sản phẩm nào.
-- SSMS-ONLY
USE HighlandsDB;
GO
INSERT INTO danh_muc (ten)
SELECT v.ten FROM (VALUES (N'Cà phê'), (N'Trà'), (N'Freeze'), (N'Bánh')) v(ten)
WHERE NOT EXISTS (SELECT 1 FROM danh_muc d WHERE d.ten = v.ten);
GO
INSERT INTO san_pham (ten, gia, danh_muc_id)
SELECT v.ten, v.gia, d.id
FROM (VALUES
    (N'Phin Sữa Đá', 29000, N'Cà phê'),
    (N'Phin Đen Đá', 29000, N'Cà phê'),
    (N'Bạc Xỉu', 29000, N'Cà phê'),
    (N'Cà phê Espresso', 35000, N'Cà phê'),
    (N'Latte', 45000, N'Cà phê'),
    (N'Cappuccino', 45000, N'Cà phê'),
    (N'Trà Sen Vàng', 45000, N'Trà'),
    (N'Trà Thạch Đào', 45000, N'Trà'),
    (N'Trà Xanh Đậu Đỏ', 45000, N'Trà'),
    (N'Trà Vải', 45000, N'Trà'),
    (N'Freeze Trà Xanh', 59000, N'Freeze'),
    (N'Cookies & Cream', 59000, N'Freeze'),
    (N'Classic Phin Freeze', 55000, N'Freeze'),
    (N'Bánh Mì Que', 19000, N'Bánh'),
    (N'Bánh Tiramisu', 35000, N'Bánh'),
    (N'Bánh Phô Mai Chanh Dây', 35000, N'Bánh')
) v(ten, gia, dm)
JOIN danh_muc d ON d.ten = v.dm
WHERE NOT EXISTS (SELECT 1 FROM san_pham s WHERE s.ten = v.ten AND s.danh_muc_id = d.id);
GO
INSERT INTO topping (ten, gia)
SELECT v.ten, v.gia FROM (VALUES
    (N'Shot Espresso', 10000), (N'Trân châu trắng', 10000), (N'Thạch cà phê', 10000),
    (N'Thạch đào', 10000), (N'Pudding trứng', 10000), (N'Kem Macchiato', 12000)
) v(ten, gia)
WHERE NOT EXISTS (SELECT 1 FROM topping t WHERE t.ten = v.ten);
GO
