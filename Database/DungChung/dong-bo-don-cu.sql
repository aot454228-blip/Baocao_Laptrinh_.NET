-- Đồng bộ các đơn ĐÃ THANH TOÁN có sẵn trong don_hang (do bản cũ, Quản lý hoặc Java tạo) vào sổ don_ban
-- để hiện trong Lịch sử giao dịch. Chỉ THÊM dòng mới vào don_ban*, không sửa/xóa don_hang. Chạy lại an toàn.
SET QUOTED_IDENTIFIER ON;
GO
INSERT INTO don_ban (nguon, trang_thai, ten_nhan_vien, ngay_tao, ngay_cap_nhat, ngay_thanh_toan,
                     tam_tinh, giam_gia, tong_tien, ma_khuyen_mai, ten_khuyen_mai,
                     phuong_thuc, tien_khach_dua, tien_thoi, don_hang_id)
SELECT N'TAI_QUAY', N'DA_THANH_TOAN', d.nhan_vien,
       ISNULL(d.thoi_gian, CAST(d.ngay_dat AS DATETIME2)), ISNULL(d.thoi_gian, CAST(d.ngay_dat AS DATETIME2)),
       ISNULL(d.thoi_gian, CAST(d.ngay_dat AS DATETIME2)),
       d.tong_tien + ISNULL(d.giam_gia, 0), ISNULL(d.giam_gia, 0), d.tong_tien, d.ma_khuyen_mai, d.ten_khuyen_mai,
       d.phuong_thuc, d.tien_khach_dua, d.tien_thoi, d.id
FROM don_hang d
WHERE NOT EXISTS (SELECT 1 FROM don_ban b WHERE b.don_hang_id = d.id);
GO
INSERT INTO don_ban_ct (don_ban_id, san_pham_id, ten_san_pham, kich_co, so_luong, don_gia, ghi_chu, chi_tiet_goc_id)
SELECT b.id, c.san_pham_id, s.ten, c.kich_co, c.so_luong, c.don_gia, c.ghi_chu, c.id
FROM don_ban b
JOIN chi_tiet_don_hang c ON c.don_hang_id = b.don_hang_id
JOIN san_pham s ON s.id = c.san_pham_id
WHERE b.don_hang_id IS NOT NULL
  AND NOT EXISTS (SELECT 1 FROM don_ban_ct x WHERE x.don_ban_id = b.id);
GO
INSERT INTO don_ban_topping (ct_id, topping_id, ten, don_gia)
SELECT x.id, t.topping_id, t.ten, t.don_gia
FROM don_ban_ct x
JOIN chi_tiet_topping t ON t.chi_tiet_id = x.chi_tiet_goc_id
WHERE x.chi_tiet_goc_id IS NOT NULL
  AND NOT EXISTS (SELECT 1 FROM don_ban_topping y WHERE y.ct_id = x.id);
GO
