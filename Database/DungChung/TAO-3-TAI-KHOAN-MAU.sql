-- Chỉ dùng cho bài tập lớn. Chạy sau khi ứng dụng đã cài đặt bảng.
-- Chọn HighlandsDB trong SSMS trước khi chạy; công cụ dùng kết nối hiện tại.
IF DB_NAME() <> N'HighlandsDB'
    THROW 50003, N'Hãy chọn đúng cơ sở dữ liệu HighlandsDB.', 1;
SET NOCOUNT ON;
IF OBJECT_ID(N'dbo.tai_khoan_nv',N'U') IS NULL OR OBJECT_ID(N'dbo.tai_khoan_kh',N'U') IS NULL
    THROW 50002, N'Thiếu bảng tài khoản. Chạy HighlandsApp tới màn hình đăng nhập trước, rồi chạy lại file này.', 1;
SET XACT_ABORT ON;
SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
BEGIN TRY
BEGIN TRAN;
IF EXISTS (SELECT 1 FROM dbo.tai_khoan_kh WHERE ten_dang_nhap IN ('ql001','nv001')) OR EXISTS (SELECT 1 FROM dbo.tai_khoan_nv WHERE ten_dang_nhap='kh001')
    THROW 50001, N'Tên đăng nhập trùng giữa hai bảng. Cần xử lý thủ công.', 1;
IF EXISTS (SELECT 1 FROM dbo.tai_khoan_nv WHERE ten_dang_nhap='ql001')
 UPDATE dbo.tai_khoan_nv SET mat_khau_hash='pbkdf2-sha256$120000$TaJeCvdDuXiEdiI0jzyG0Q==$0BZzQ+Uz9KsqUhkY7l2N8Z7u7AmBtP3mEmjRUQcrBng=', vai_tro='QUAN_LY', hoat_dong=1, so_lan_sai=0, khoa_den=NULL WHERE ten_dang_nhap='ql001';
ELSE
 INSERT dbo.tai_khoan_nv(ten_dang_nhap,ho_ten,vai_tro,mat_khau_hash) VALUES('ql001',N'Quản lý','QUAN_LY','pbkdf2-sha256$120000$TaJeCvdDuXiEdiI0jzyG0Q==$0BZzQ+Uz9KsqUhkY7l2N8Z7u7AmBtP3mEmjRUQcrBng=');
IF EXISTS (SELECT 1 FROM dbo.tai_khoan_nv WHERE ten_dang_nhap='nv001')
 UPDATE dbo.tai_khoan_nv SET mat_khau_hash='pbkdf2-sha256$120000$rayOldGyeAgilfDrCkurxA==$+iVKWBBDRAFoqxrIMV4GD9LOT9AKX3kf1wYolRhRCOA=', vai_tro='NHAN_VIEN', hoat_dong=1, so_lan_sai=0, khoa_den=NULL WHERE ten_dang_nhap='nv001';
ELSE
 INSERT dbo.tai_khoan_nv(ten_dang_nhap,ho_ten,vai_tro,mat_khau_hash) VALUES('nv001',N'Nhân viên','NHAN_VIEN','pbkdf2-sha256$120000$rayOldGyeAgilfDrCkurxA==$+iVKWBBDRAFoqxrIMV4GD9LOT9AKX3kf1wYolRhRCOA=');
IF EXISTS (SELECT 1 FROM dbo.tai_khoan_kh WHERE ten_dang_nhap='kh001')
 UPDATE dbo.tai_khoan_kh SET mat_khau_hash='pbkdf2-sha256$120000$0217SDnul+dFwUBg2kqNYg==$CgHef+z2q/3fIcC3s8GVps89hahUqizDi8uVHO5DZuo=', sai=0, khoa_den=NULL WHERE ten_dang_nhap='kh001';
ELSE
 INSERT dbo.tai_khoan_kh(ten_dang_nhap,ho_ten,mat_khau_hash,so_dien_thoai,dia_chi) VALUES('kh001',N'Khách hàng','pbkdf2-sha256$120000$0217SDnul+dFwUBg2kqNYg==$CgHef+z2q/3fIcC3s8GVps89hahUqizDi8uVHO5DZuo=','0900000001',N'Hà Nội');
COMMIT;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    THROW;
END CATCH;

SELECT @@SERVERNAME AS MayChu, DB_NAME() AS CoSoDuLieu;
SELECT ten_dang_nhap, vai_tro, hoat_dong, khoa_den FROM dbo.tai_khoan_nv WHERE ten_dang_nhap IN (N'ql001', N'nv001');
SELECT ten_dang_nhap, khoa_den FROM dbo.tai_khoan_kh WHERE ten_dang_nhap = N'kh001';
PRINT N'Đã thiết lập 3 tài khoản mẫu. Mật khẩu chung: 12345678.';

